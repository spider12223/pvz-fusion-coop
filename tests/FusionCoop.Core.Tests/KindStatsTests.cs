using FusionCoop.Core.Sync;
using Xunit;

namespace FusionCoop.Core.Tests;

public class KindStatsTests
{
    [Fact]
    public void Worst_sample_keeps_its_net_id()
    {
        var s = new KindStats();
        s.Add(0.1f, false, 7);
        s.Add(0.9f, true, 42);
        s.Add(0.3f, false, 9);
        Assert.Equal((3, 0.9f, (ushort)42, 1), (s.Samples, s.MaxError, s.WorstNetId, s.HpMismatches));
        Assert.Equal(1.3f / 3, s.MeanError, 4);
        s.Reset();
        Assert.Equal((0, 0f, (ushort)0), (s.Samples, s.MaxError, s.WorstNetId));
    }
}
