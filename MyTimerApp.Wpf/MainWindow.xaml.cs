using System.IO;
using System.Windows;
using System.Windows.Threading;
using AppTimer = global::MyTimerApp.Core.CountdownTimer;

namespace MyTimerApp.Wpf
{
    public partial class MainWindow : Window
    {
        // タイマー本体
        private AppTimer _timer =
            new(TimeSpan.FromMinutes(25));

        // 画面更新用タイマー
        private readonly DispatcherTimer _displayTimer = new()
        {
            Interval = TimeSpan.FromMilliseconds(100)
        };

        // 設定時間の保存・読み込み
        private readonly MyTimerApp.Core.TimerPresetStorage _presetStorage = new();

        // 設定時間の一覧
        private List<MyTimerApp.Core.TimerPreset> _presets = new();


        public MainWindow()
        {
            InitializeComponent();

            // 時間設定一覧の読み込み
            LoadPresets();

            // 画面更新のイベントを登録
            _displayTimer.Tick += DisplayTimer_Tick;

            UpdateTimeDisplay();
            UpdateButtonStates();
        }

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


        // 開始・再開
        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            if (_timer.IsCompleted) return;

            _timer.Start();
            _displayTimer.Start();

            UpdateButtonStates();
        }

        // 一時停止
        private void PauseButton_Click(object sender, RoutedEventArgs e)
        {
            _timer.Pause();
            _displayTimer.Stop();

            UpdateTimeDisplay();
            UpdateButtonStates();
        }

        // リセット
        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            _timer.Reset();
            _displayTimer.Stop();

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

            // 時・分・秒を整数に変換
            if (!int.TryParse(HoursInput.Text, out int hours) ||
                !int.TryParse(MinutesInput.Text, out int minutes) ||
                !int.TryParse(SecondsInput.Text, out int seconds))
            {
                MessageBox.Show("時・分・秒には整数を入力してください。");
                return;
            }

            // 入力範囲を確認
            if (hours < 0 || hours > 99 ||
                minutes < 0 || minutes > 59 ||
                seconds < 0 || seconds > 59)
            {
                MessageBox.Show("時間は0～99、分と秒は0～59で入力してください。");
                return;
            }

            // すべて0の場合は保存しない
            if (hours == 0 && minutes == 0 && seconds == 0)
            {
                MessageBox.Show("設定時間は1秒以上にしてください。");
                return;
            }

            // 新しい設定を作成
            var preset = new MyTimerApp.Core.TimerPreset
            {
                Name = name,
                Duration = new TimeSpan(hours, minutes, seconds)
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

            // 時・分・秒を整数に変換
            if (!int.TryParse(HoursInput.Text, out int hours) ||
                !int.TryParse(MinutesInput.Text, out int minutes) ||
                !int.TryParse(SecondsInput.Text, out int seconds))
            {
                MessageBox.Show("時・分・秒には整数を入力してください。");
                return;
            }

            // 入力範囲を確認
            if (hours < 0 || hours > 99 ||
                minutes < 0 || minutes > 59 ||
                seconds < 0 || seconds > 59)
            {
                MessageBox.Show("時間は0～99、分と秒は0～59で入力してください。");
                return;
            }

            if (hours == 0 && minutes == 0 && seconds == 0)
            {
                MessageBox.Show("設定時間は1秒以上にしてください。");
                return;
            }

            // 変更前の設定を保存しておく
            string oldName = preset.Name;
            TimeSpan oldDuration = preset.Duration;

            // 選択した設定の内容を変更
            preset.Name = name;
            preset.Duration = new TimeSpan(hours, minutes, seconds);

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

            // 一覧の表示を更新
            PresetComboBox.Items.Refresh();
            PresetComboBox.SelectedItem = preset;

            // 編集後の時間でタイマーを作り直す
            _timer = new AppTimer(preset.Duration);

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

        // 保存済み設定を選択したとき
        private void PresetComboBox_SelectionChanged(
            object sender,
            System.Windows.Controls.SelectionChangedEventArgs e)
        {
            // 選択された設定を取得
            if (PresetComboBox.SelectedItem is not MyTimerApp.Core.TimerPreset preset)
            {
                return;
            }

            // タイマーを新しく作り直す
            _timer = new AppTimer(preset.Duration);

            // 入力欄にも設定時間を反映
            HoursInput.Text = ((int)preset.Duration.TotalHours).ToString("00");
            MinutesInput.Text = preset.Duration.Minutes.ToString("00");
            SecondsInput.Text = preset.Duration.Seconds.ToString("00");

            PresetNameInput.Text = preset.Name;

            // 画面を更新
            UpdateTimeDisplay();
            UpdateButtonStates();
        }



        // 設定時間の変更
        private void SetTimeButton_Click(object sender, RoutedEventArgs e)
        {
            // 入力値を整数に変換
            if (!int.TryParse(HoursInput.Text, out int hours) ||
                !int.TryParse(MinutesInput.Text, out int minutes) ||
                !int.TryParse(SecondsInput.Text, out int seconds))
            {
                MessageBox.Show("時・分・秒には整数を入力してください。");
                return;
            }

            // 入力範囲を確認
            if (hours < 0 || hours > 99 ||
                minutes < 0 || minutes > 59 ||
                seconds < 0 || seconds > 59)
            {
                MessageBox.Show("時間は0～99、分と秒は0～59で入力してください。");
                return;
            }

            // すべて0の場合は設定しない
            if (hours == 0 && minutes == 0 && seconds == 0)
            {
                MessageBox.Show("設定時間は1秒以上にしてください。");
                return;
            }

            // TimeSpanを生成
            TimeSpan duration = new(hours, minutes, seconds);

            // 新しいタイマーを生成
            _timer = new AppTimer(duration);

            // 画面を更新
            UpdateTimeDisplay();
            UpdateButtonStates();
        }

        // 画面の定期更新
        private void DisplayTimer_Tick(object? sender, EventArgs e)
        {
            UpdateTimeDisplay();

            if (_timer.IsCompleted)
            {
                _timer.Pause();
                _displayTimer.Stop();

                UpdateButtonStates();

                MessageBox.Show(
                    "設定時間が終了しました。",
                    "MyTimerApp");
            }
        }

        // 時間表示の更新
        private void UpdateTimeDisplay()
        {
            // 経過時間を一度だけ取得
            int elapsedSeconds = (int)_timer.Elapsed.TotalSeconds;

            // 残り時間を取得（秒未満は切り上げ）
            int remainingSeconds =
                (int)Math.Ceiling(_timer.Remaining.TotalSeconds);

            RemainingTimeText.Text =
                FormatTime(TimeSpan.FromSeconds(remainingSeconds));

            ElapsedTimeText.Text =
                FormatTime(TimeSpan.FromSeconds(elapsedSeconds));
        }

        // 時間を時・分・秒の形式に変換する
        private static string FormatTime(TimeSpan time)
        {
            return $"{(int)time.TotalHours:00}:{time.Minutes:00}:{time.Seconds:00}";
        }

        // ボタンの有効・無効を更新
        private void UpdateButtonStates()
        {
            StartButton.IsEnabled =
                !_timer.IsRunning && !_timer.IsCompleted;

            PauseButton.IsEnabled =
                _timer.IsRunning;

            // 計測中は設定時間を変更できないようにする
            bool canEditDuration = !_timer.IsRunning;

            HoursInput.IsEnabled = canEditDuration;
            MinutesInput.IsEnabled = canEditDuration;
            SecondsInput.IsEnabled = canEditDuration;
            SetTimeButton.IsEnabled = canEditDuration;

            PresetComboBox.IsEnabled = canEditDuration;
            SavePresetButton.IsEnabled = canEditDuration;
            PresetNameInput.IsEnabled = canEditDuration;
            UpdatePresetButton.IsEnabled =
                canEditDuration && PresetComboBox.SelectedItem != null;
            DeletePresetButton.IsEnabled =
                canEditDuration && PresetComboBox.SelectedItem != null;
        }
    }
}