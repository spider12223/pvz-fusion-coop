namespace FusionCoop.Core.Sync;

/// <summary>Dev builds: how a joiner's animations compare with the host's, for one kind of object.</summary>
public sealed class AnimStats
{
    public int Samples { get; private set; }
    int _sameClip, _speedMismatch;
    float _phaseSum;

    /// <summary>Share of samples playing the same animation state as the host.</summary>
    public float SameClipShare => Samples == 0 ? 0 : (float)_sameClip / Samples;
    /// <summary>When the clip matches: mean distance in the cycle (0 = same frame, 0.5 = half a cycle apart).</summary>
    public float MeanPhaseDiff => _sameClip == 0 ? 0 : _phaseSum / _sameClip;
    /// <summary>Share of samples whose animator plays faster or slower than the host's.</summary>
    public float SpeedMismatchShare => Samples == 0 ? 0 : (float)_speedMismatch / Samples;

    public void Add(in AnimInfo host, in AnimInfo mine)
    {
        Samples++;
        if (MathF.Abs(host.Speed - mine.Speed) > 0.05f) _speedMismatch++;
        if (host.StateHash != mine.StateHash) return;
        _sameClip++;
        float d = MathF.Abs(Frac(host.NormalizedTime) - Frac(mine.NormalizedTime));
        _phaseSum += MathF.Min(d, 1 - d); // cycles wrap around
    }

    public void Reset()
    {
        Samples = 0;
        _sameClip = 0;
        _speedMismatch = 0;
        _phaseSum = 0;
    }

    static float Frac(float t) => t - MathF.Floor(t);

    public override string ToString() => Samples == 0 ? "-"
        : $"{Samples} samples, same clip {SameClipShare:P0}, phase diff {MeanPhaseDiff:F3}, speed differs {SpeedMismatchShare:P0}";
}
