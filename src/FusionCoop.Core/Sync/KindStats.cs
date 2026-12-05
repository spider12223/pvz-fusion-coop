namespace FusionCoop.Core.Sync;

/// <summary>Position error between a joiner's copies and the host's, for one kind of object.</summary>
public sealed class KindStats
{
    public int Samples { get; private set; }
    public float MaxError { get; private set; }
    public float MeanError => Samples == 0 ? 0 : _sum / Samples;
    public int HpMismatches { get; private set; }
    float _sum;

    public void Add(float error, bool hpDiffers)
    {
        Samples++;
        _sum += error;
        if (error > MaxError) MaxError = error;
        if (hpDiffers) HpMismatches++;
    }

    public void Reset()
    {
        Samples = 0;
        _sum = 0;
        MaxError = 0;
        HpMismatches = 0;
    }

    public override string ToString() => Samples == 0 ? "-" : $"{Samples} samples, mean {MeanError:F3}, max {MaxError:F3}, hp diff {HpMismatches}";
}
