using System.Diagnostics;

namespace MyTimerApp.Core
{
    public class CountdownTimer
    {
        // 時間計測用
        private readonly Stopwatch _stopwatch = new();


        // 設定時間
        public TimeSpan Duration { get; }

        // 経過時間
        public TimeSpan Elapsed
        {
            get
            {
                TimeSpan elapsed = _stopwatch.Elapsed;

                // 設定時間を超えないようにする
                return elapsed > Duration ? Duration : elapsed;
            }
        }

        // 残り時間
        public TimeSpan Remaining => Duration - Elapsed;

        // 計測中かどうか
        public bool IsRunning => _stopwatch.IsRunning && !IsCompleted;

        // 終了したかどうか
        public bool IsCompleted => _stopwatch.Elapsed >= Duration;


        // コンストラクター
        public CountdownTimer(TimeSpan duration)
        {
            // 設定時間が0以下の場合はエラーにする
            if (duration <= TimeSpan.Zero)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(duration),
                    "タイマー時間は0より大きくしてください。");
            }

            Duration = duration;
        }


        // 開始・再開
        public void Start()
        {
            // 終了している場合は開始しない
            if (IsCompleted)
            {
                return;
            }

            _stopwatch.Start();
        }

        // 一時停止
        public void Pause()
        {
            _stopwatch.Stop();
        }

        // リセット
        public void Reset()
        {
            _stopwatch.Reset();
        }
    }
}