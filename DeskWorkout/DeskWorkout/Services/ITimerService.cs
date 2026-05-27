namespace DeskWorkout.Services;

public interface ITimerService
{
    event EventHandler<TimeSpan>? Tick;
    event EventHandler? TimerElapsed;
    TimeSpan Remaining { get; }
    bool IsRunning { get; }
    void Start(int intervalMinutes);
    void Pause();
    void Resume();
    void Reset(int intervalMinutes);
}
