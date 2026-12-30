using System;

namespace Syobon.Core;

/// <summary>
/// Deterministic Stopwatch-driven accumulator supporting 30 TPS normal and 60 TPS fast-forward.
/// </summary>
public sealed class FixedTimestepClock
{
    private const int MaxCatchUpTicks = 4;
    private double _accumulator;
    private long _lastTimestamp;
    private bool _started;

    public long TickCount { get; private set; }

    public void Reset(long currentTimestamp)
    {
        _lastTimestamp = currentTimestamp;
        _accumulator = 0.0;
        _started = true;
    }

    public int ConsumeDueTicks(long currentTimestamp, double tickFrequency, int targetTps)
    {
        if (!_started)
        {
            Reset(currentTimestamp);
            return 0;
        }

        double deltaSeconds = (currentTimestamp - _lastTimestamp) / tickFrequency;
        _lastTimestamp = currentTimestamp;
        if (deltaSeconds < 0.0)
        {
            deltaSeconds = 0.0;
        }

        // Clamp stall spikes so the simulation cannot spiral after pause/debugger/drag.
        double stepSeconds = 1.0 / Math.Max(1, targetTps);
        double maxAccum = stepSeconds * MaxCatchUpTicks;
        _accumulator += deltaSeconds;
        if (_accumulator > maxAccum)
        {
            _accumulator = maxAccum;
        }

        int due = 0;
        while (_accumulator >= stepSeconds && due < MaxCatchUpTicks)
        {
            _accumulator -= stepSeconds;
            due++;
            TickCount++;
        }

        return due;
    }

    public double RemainingWaitMs(int targetTps)
    {
        double stepSeconds = 1.0 / Math.Max(1, targetTps);
        double remaining = stepSeconds - _accumulator;
        return remaining > 0.0 ? remaining * 1000.0 : 0.0;
    }
}
