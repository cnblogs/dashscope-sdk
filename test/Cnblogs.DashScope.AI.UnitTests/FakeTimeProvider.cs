namespace Cnblogs.DashScope.AI.UnitTests;

/// <summary>
/// A clock the tests move by hand: to let the retry interval of the model lookups pass, to time
/// a lookup out, or to step through the polling of a task. The timers created through the clock
/// fire when the time is advanced.
/// </summary>
internal sealed class FakeTimeProvider : TimeProvider
{
    private readonly object _timersLock = new();
    private readonly List<FakeTimer> _timers = [];

    public DateTimeOffset Now { get; private set; } = new(2026, 11, 26, 12, 0, 0, TimeSpan.Zero);

    /// <summary>
    /// How many timers were created through the clock, i.e. how many waits started on it.
    /// </summary>
    public int TimerCount
    {
        get
        {
            lock (_timersLock)
            {
                return _timers.Count;
            }
        }
    }

    /// <inheritdoc />
    public override DateTimeOffset GetUtcNow() => Now;

    /// <summary>
    /// Moves the clock forward and fires the timers that fell due.
    /// </summary>
    public void Advance(TimeSpan interval)
    {
        Now += interval;

        // a timer that fires may start the next wait right away (a polling loop), which creates a
        // new timer: fire the ones that exist now, the new one is not due in this pass anyway
        FakeTimer[] timers;
        lock (_timersLock)
        {
            timers = _timers.ToArray();
        }

        foreach (var timer in timers)
        {
            timer.FireIfDue(Now);
        }
    }

    /// <inheritdoc />
    public override ITimer CreateTimer(TimerCallback callback, object? state, TimeSpan dueTime, TimeSpan period)
    {
        var timer = new FakeTimer(this, callback, state);
        lock (_timersLock)
        {
            _timers.Add(timer);
        }

        timer.Change(dueTime, period);
        return timer;
    }
}
