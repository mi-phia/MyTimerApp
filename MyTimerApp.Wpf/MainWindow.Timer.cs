using System.Windows;

namespace MyTimerApp.Wpf
{
    public partial class MainWindow
    {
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


    }
}