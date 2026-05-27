namespace DeskWorkout.Services;

public class TimerService : ITimerService
{
    private IDispatcherTimer? _timer;
    private TimeSpan _remaining;
    private int _intervalMinutes;

    public event EventHandler<TimeSpan>? Tick;
    public event EventHandler? TimerElapsed;

    public TimeSpan Remaining => _remaining;
    public bool IsRunning => _timer?.IsRunning ?? false;

    public void Start(int intervalMinutes)
    {
        _intervalMinutes = intervalMinutes;
        _remaining = TimeSpan.FromMinutes(intervalMinutes);

        _timer?.Stop();
        _timer = Application.Current?.Dispatcher.CreateTimer();
        if (_timer == null) return;

        _timer.Interval = TimeSpan.FromSeconds(1);
        _timer.Tick += OnTick;
        _timer.Start();
    }

    public void Pause()
    {
        _timer?.Stop();
    }

    public void Resume()
    {
        _timer?.Start();
    }

    public void Reset(int intervalMinutes)
    {
        _timer?.Stop();
        _intervalMinutes = intervalMinutes;
        _remaining = TimeSpan.FromMinutes(intervalMinutes);
        Tick?.Invoke(this, _remaining);
    }

    private void OnTick(object? sender, EventArgs e)
    {
        _remaining = _remaining.Subtract(TimeSpan.FromSeconds(1));

        if (_remaining <= TimeSpan.Zero)
        {
            _timer?.Stop();
            _remaining = TimeSpan.Zero;
            Tick?.Invoke(this, _remaining);
            TimerElapsed?.Invoke(this, EventArgs.Empty);
        }
        else
        {
            Tick?.Invoke(this, _remaining);
        }
    }
}
