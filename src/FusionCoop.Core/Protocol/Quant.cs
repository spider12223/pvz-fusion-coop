namespace FusionCoop.Core.Protocol;

/// <summary>Packs a lawn coordinate in [-32, 32] into 16 bits (step ~0.001).</summary>
public static class Quant
{
    public const float Min = -32f, Max = 32f;
    const float Scale = ushort.MaxValue / (Max - Min);

    public static ushort Pack(float v) => (ushort)MathF.Round((Math.Clamp(v, Min, Max) - Min) * Scale);
    public static float Unpack(ushort q) => q / Scale + Min;
}
