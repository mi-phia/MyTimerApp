using System.Windows;
using System.Windows.Threading;
using MyTimerApp.Core;

namespace MyTimerApp.Wpf
{
    public partial class MainWindow : Window
    {
        // タイマー本体
        private CountdownTimer _timer =
            new(TimeSpan.FromMinutes(25));

        // 画面更新用タイマー
        private readonly DispatcherTimer _displayTimer = new()
        {
            Interval = TimeSpan.FromMilliseconds(100)
        };

        // 設定時間の保存・読み込み
        private readonly TimerPresetStorage _presetStorage = new();

        // 設定時間の一覧
        private List<TimerPreset> _presets = new();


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