using System.Windows;
using System.Windows.Threading;
using AppTimer = global::MyTimerApp.Core.CountdownTimer;

namespace MyTimerApp.Wpf
{
    public partial class MainWindow : Window
    {
        // タイマー本体
        private readonly AppTimer _timer =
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
                TimeSpan.FromSeconds(remainingSeconds).ToString(@"mm\:ss");

            ElapsedTimeText.Text =
                TimeSpan.FromSeconds(elapsedSeconds).ToString(@"mm\:ss");
        }

        // ボタンの有効・無効を更新
        private void UpdateButtonStates()
        {
            StartButton.IsEnabled =
                !_timer.IsRunning && !_timer.IsCompleted;

            PauseButton.IsEnabled =
                _timer.IsRunning;
        }
    }
}