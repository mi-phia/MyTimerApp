using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using MyTimerApp.Core;

namespace MyTimerApp.Wpf
{
    public partial class MainWindow
    {
        // 【時間を変更】ボタンを押したときの処理
        private void SetTimeButton_Click(object sender, RoutedEventArgs e)
        {
            if (!TryGetInputDuration(out TimeSpan duration))
            {
                return;
            }

            // 新しいタイマーを生成
            _timer = new CountdownTimer(duration);

            // 画面を更新
            UpdateTimeDisplay();
            UpdateButtonStates();
        }

        // 時間の入力が適切かの検証まとめ
        private bool TryGetInputDuration(out TimeSpan duration)
        {
            duration = TimeSpan.Zero;

            // 時・分・秒を整数に変換
            if (!int.TryParse(HoursInput.Text, out int hours) ||
                !int.TryParse(MinutesInput.Text, out int minutes) ||
                !int.TryParse(SecondsInput.Text, out int seconds))
            {
                MessageBox.Show("時・分・秒には整数を入力してください。");
                return false;
            }

            // 入力範囲を確認
            if (hours < 0 || hours > 99 ||
                minutes < 0 || minutes > 59 ||
                seconds < 0 || seconds > 59)
            {
                MessageBox.Show("時間は0～99、分と秒は0～59で入力してください。");
                return false;
            }

            // すべて0の場合は設定しない
            if (hours == 0 && minutes == 0 && seconds == 0)
            {
                MessageBox.Show("設定時間は1秒以上にしてください。");
                return false;
            }

            // 入力値から時間を作成
            duration = new TimeSpan(hours, minutes, seconds);

            return true;
        }

        // マウスクリックでフォーカスを取得したとき
        private void TimeInput_PreviewMouseLeftButtonDown(
            object sender,
            MouseButtonEventArgs e)
        {
            if (sender is TextBox textBox &&
                !textBox.IsKeyboardFocusWithin)
            {
                // マウスイベントの処理を終了してから、フォーカスを取得する
                e.Handled = true;
                textBox.Focus();
            }
        }

        // キーボードでフォーカスを取得したとき
        private void TimeInput_GotKeyboardFocus(
            object sender,
            KeyboardFocusChangedEventArgs e)
        {
            if (sender is TextBox textBox)
            {
                textBox.SelectAll();
            }
        }
    }
}