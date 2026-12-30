using System.IO;
using System.Windows;
using System.Windows.Controls;
using MyTimerApp.Core;

namespace MyTimerApp.Wpf
{
    public partial class MainWindow
    {
        // 設定時間を読み込む
        private void LoadPresets()
        {
            try
            {
                _presets = _presetStorage.Load();
            }
            catch (InvalidDataException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "設定ファイルの読み込み",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                _presets = new();
            }

            PresetComboBox.ItemsSource = _presets;
        }


        // 保存済み設定を選択したとき
        private void PresetComboBox_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            // 選択された設定を取得
            if (PresetComboBox.SelectedItem is not MyTimerApp.Core.TimerPreset preset)
            {
                return;
            }

            // タイマーを新しく作り直す
            _timer = new CountdownTimer(preset.Duration);

            // 入力欄にも設定時間を反映
            HoursInput.Text = ((int)preset.Duration.TotalHours).ToString("00");
            MinutesInput.Text = preset.Duration.Minutes.ToString("00");
            SecondsInput.Text = preset.Duration.Seconds.ToString("00");

            PresetNameInput.Text = preset.Name;

            // 画面を更新
            UpdateTimeDisplay();
            UpdateButtonStates();
        }

        // 設定時間を保存する
        private void SavePresetButton_Click(object sender, RoutedEventArgs e)
        {
            // 設定名を取得
            string name = PresetNameInput.Text.Trim();

            // 設定名が空の場合は保存しない
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("設定名を入力してください。");
                return;
            }

            if (!TryGetInputDuration(out TimeSpan duration))
            {
                return;
            }

            // 既存の設定と同じ内容なら保存しない
            if (_presets.Any(existingPreset =>
                existingPreset.Name == name &&
                existingPreset.Duration == duration))
            {
                MessageBox.Show(
                    "同じ名前と時間の設定が既に登録されています。");

                return;
            }

            // 新しい設定を作成
            var preset = new TimerPreset
            {
                Name = name,
                Duration = duration
            };

            // 設定一覧に追加
            _presets.Add(preset);

            // JSONファイルに保存
            try
            {
                _presetStorage.Save(_presets);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                // 保存に失敗した設定を一覧から取り除く
                _presets.Remove(preset);

                MessageBox.Show(
                    $"設定を保存できませんでした。\n{ex.Message}",
                    "設定の保存",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);

                return;
            }

            // 画面の一覧を更新
            PresetComboBox.Items.Refresh();

            // 保存した設定を選択
            PresetComboBox.SelectedItem = preset;

            MessageBox.Show("設定を保存しました。");
        }

        // 選択した設定を更新する
        private void UpdatePresetButton_Click(object sender, RoutedEventArgs e)
        {
            // 計測中は編集しない
            if (_timer.IsRunning)
            {
                MessageBox.Show("計測中は設定を編集できません。");
                return;
            }

            // 選択されている設定を取得
            if (PresetComboBox.SelectedItem is not MyTimerApp.Core.TimerPreset preset)
            {
                MessageBox.Show("編集する設定を選択してください。");
                return;
            }

            // 設定名を取得
            string name = PresetNameInput.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("設定名を入力してください。");
                return;
            }

            if (!TryGetInputDuration(out TimeSpan duration))
            {
                return;
            }

            // 変更前の設定を保存しておく
            string oldName = preset.Name;
            TimeSpan oldDuration = preset.Duration;

            // 選択した設定の内容を変更
            preset.Name = name;
            preset.Duration = duration;

            // JSONファイルに保存
            try
            {
                _presetStorage.Save(_presets);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                // 保存に失敗した場合は変更前の状態に戻す
                preset.Name = oldName;
                preset.Duration = oldDuration;

                MessageBox.Show(
                    $"設定を更新できませんでした。\n{ex.Message}",
                    "設定の更新",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);

                return;
            }

            // いったん選択を解除
            PresetComboBox.SelectedItem = null;

            // 一覧の表示を更新
            PresetComboBox.Items.Refresh();
            PresetComboBox.SelectedItem = preset;

            // 編集後の時間でタイマーを作り直す
            _timer = new CountdownTimer(preset.Duration);

            // 時間表示とボタンの状態を更新
            UpdateTimeDisplay();
            UpdateButtonStates();

            MessageBox.Show("設定を更新しました。");
        }

        // 選択した設定を削除する
        private void DeletePresetButton_Click(object sender, RoutedEventArgs e)
        {
            // 計測中は削除しない
            if (_timer.IsRunning)
            {
                MessageBox.Show("計測中は削除できません。");
                return;
            }

            // 選択されている設定を取得
            if (PresetComboBox.SelectedItem is not MyTimerApp.Core.TimerPreset preset)
            {
                MessageBox.Show("削除する設定を選択してください。");
                return;
            }

            // 削除してよいか確認
            MessageBoxResult result = MessageBox.Show(
                $"「{preset.Name}」を削除しますか？",
                "設定の削除",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
            {
                return;
            }

            // 削除後の設定一覧を一時的に作成
            var temporaryPresets =
                new List<MyTimerApp.Core.TimerPreset>(_presets);

            temporaryPresets.Remove(preset);

            // JSONファイルに保存
            try
            {
                _presetStorage.Save(temporaryPresets);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show(
                    $"設定を削除できませんでした。\n{ex.Message}",
                    "設定の削除",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);

                return;
            }

            // 保存成功後に選択を解除
            PresetComboBox.SelectedItem = null;

            // 設定一覧から削除
            _presets.Remove(preset);

            // 画面を更新
            PresetComboBox.Items.Refresh();
            PresetNameInput.Clear();

            UpdateButtonStates();

            MessageBox.Show("設定を削除しました。");
        }
    }
}