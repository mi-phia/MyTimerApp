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


        public MainWindow()
        {
            InitializeComponent();

            // 画面更新のイベントを登録
            _displayTimer.Tick += DisplayTimer_Tick;

            UpdateTimeDisplay();
            UpdateButtonStates();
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
        }
    }
}