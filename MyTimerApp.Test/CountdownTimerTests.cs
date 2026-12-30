using Timer = global::MyTimerApp.Core.CountdownTimer;

namespace MyTimerApp.Test;

public class CountdownTimerTests
{
    // タイマー作成直後に、すべてのプロパティが初期状態であることを確認する。
    [Fact]
    public void InitialState_IsCorrect()
    {
        var timer = new Timer(TimeSpan.FromSeconds(10));

        Assert.Equal(TimeSpan.Zero, timer.Elapsed);
        Assert.Equal(TimeSpan.FromSeconds(10), timer.Remaining);
        Assert.False(timer.IsRunning);
        Assert.False(timer.IsCompleted);
    }

    // 設定時間が0以下の場合に例外が発生することを確認する。
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Constructor_ThrowsWhenDurationIsNotPositive(int durationMilliseconds)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new Timer(TimeSpan.FromMilliseconds(durationMilliseconds)));
    }

    // 開始後に一時停止すると、経過時間が増えなくなることを確認する。
    [Fact]
    public void StartAndPause_StopsCounting()
    {
        var timer = new Timer(TimeSpan.FromSeconds(10));

        timer.Start();

        System.Threading.Thread.Sleep(100);

        timer.Pause();

        TimeSpan pausedElapsed = timer.Elapsed;

        System.Threading.Thread.Sleep(100);

        Assert.False(timer.IsRunning);
        Assert.True(pausedElapsed > TimeSpan.Zero);
        Assert.Equal(pausedElapsed, timer.Elapsed);
    }

    // 一時停止後に再開すると、停止前の経過時間から計測が続くことを確認する。
    [Fact]
    public void Resume_ContinuesCounting()
    {
        var timer = new Timer(TimeSpan.FromSeconds(10));

        timer.Start();

        System.Threading.Thread.Sleep(100);

        timer.Pause();

        TimeSpan pausedElapsed = timer.Elapsed;

        timer.Start();

        System.Threading.Thread.Sleep(100);

        timer.Pause();

        Assert.True(timer.Elapsed > pausedElapsed);
        Assert.False(timer.IsRunning);
    }

    // リセットすると経過時間が0になり、初期状態に戻ることを確認する。
    [Fact]
    public void Reset_ReturnsToInitialState()
    {
        var timer = new Timer(TimeSpan.FromSeconds(10));

        timer.Start();

        System.Threading.Thread.Sleep(100);

        timer.Reset();

        Assert.Equal(TimeSpan.Zero, timer.Elapsed);
        Assert.Equal(TimeSpan.FromSeconds(10), timer.Remaining);
        Assert.False(timer.IsRunning);
        Assert.False(timer.IsCompleted);
    }

    // 設定時間に到達すると、終了状態となり、計測中ではなくなることを確認する。
    [Fact]
    public void Timer_CompletedWhenDurationExpires()
    {
        var timer = new Timer(TimeSpan.FromMilliseconds(200));

        timer.Start();

        System.Threading.Thread.Sleep(300);

        Assert.False(timer.IsRunning);
        Assert.True(timer.IsCompleted);
        Assert.Equal(TimeSpan.Zero, timer.Remaining);
        Assert.Equal(TimeSpan.FromMilliseconds(200), timer.Elapsed);
    }
}