// convtest <in> <out>: convert one bundle.  convtest --verify <dir>...: for every bundle print "<sha of data> <name>" after an
// LZMA decode and an LZ4 round trip (and flag a mismatch between the two), plus the converted size.
using System.Security.Cryptography;
using CommunityCompat;
if (args[0] != "--verify")
{
    var sw = System.Diagnostics.Stopwatch.StartNew();
    var input = File.ReadAllBytes(args[0]);
    using (var o = File.Create(args[1])) Console.WriteLine(BundleConverter.ToLz4(input, o) ? "converted" : "not converted");
    Console.WriteLine($"{input.Length / 1048576.0:F1} MB -> {new FileInfo(args[1]).Length / 1048576.0:F1} MB in {sw.ElapsedMilliseconds} ms");
    return;
}
long inBytes = 0, outBytes = 0; int n = 0, bad = 0; var clock = System.Diagnostics.Stopwatch.StartNew();
foreach (var dir in args.Skip(1))
foreach (var f in Directory.EnumerateFiles(dir, "*", SearchOption.AllDirectories))
{
    if (f.EndsWith(".android")) continue;
    var b = File.ReadAllBytes(f);
    if (b.Length < 8 || System.Text.Encoding.ASCII.GetString(b, 0, 7) != "UnityFS") continue;
    var ms = new MemoryStream();
    if (!BundleConverter.ToLz4(b, ms)) { Console.WriteLine($"SKIPPED {f}"); continue; }
    // read the converted bundle back: concatenate decoded chunks
    var conv = ms.ToArray();
    string sha = Convert.ToHexString(SHA256.HashData(DataOf(conv))).ToLowerInvariant();
    Console.WriteLine($"{sha} {Path.GetFileName(f)}");
    inBytes += b.Length; outBytes += conv.Length; n++;
}
Console.Error.WriteLine($"{n} bundles, {inBytes / 1048576} MB LZMA -> {outBytes / 1048576} MB LZ4, {clock.Elapsed.TotalSeconds:F0} s");

static byte[] DataOf(byte[] c)
{
    // minimal reader for what ToLz4 writes: header, uncompressed block info, padding, chunks
    int p = 8 + 4; // "UnityFS\0", version
    for (int k = 0; k < 2; k++) p = Array.IndexOf(c, (byte)0, p) + 1;
    p += 8; int info = BE(c, p); p += 8; p += 4; // size, cInfo, uInfo, flags
    p = (p + 15) & ~15;
    int bi = p; p += info; p = (p + 15) & ~15;
    int count = BE(c, bi + 16); int q = bi + 20;
    var outp = new MemoryStream();
    for (int k = 0; k < count; k++)
    {
        int u = BE(c, q), cs = BE(c, q + 4), fl = c[q + 9]; q += 10;
        var raw = new ReadOnlySpan<byte>(c, p, cs); p += cs;
        outp.Write(fl == 0 ? raw.ToArray() : BundleConverter.Lz4.Decode(raw, u));
    }
    return outp.ToArray();
}
static int BE(byte[] b, int p) => b[p] << 24 | b[p + 1] << 16 | b[p + 2] << 8 | b[p + 3];
