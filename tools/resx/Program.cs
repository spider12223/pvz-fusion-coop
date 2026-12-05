// Read data out of a .NET assembly statically (nothing is loaded or run).
//   resx <assembly.dll> <resource name> <out file>      one embedded resource to a file
//   resx <assembly.dll> --all <out folder>               every embedded resource into a folder
//   resx <assembly.dll> --field <name prefix> <count>    a static array initializer's data (<PrivateImplementationDetails>) as int32s
//   resx --restore <folder of built mod DLLs> <folder of .csproj projects>
//        puts every <EmbeddedResource Include=... LogicalName=...> of every project back in place, taken from the built DLL
//        with that project's AssemblyName (community/: the asset bundles git doesn't track)
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Xml.Linq;

if (args[0] == "--restore") return Restore(args[1], args[2]);

using var fs = File.OpenRead(args[0]);
using var pe = new PEReader(fs);
var md = pe.GetMetadataReader();
if (args[1] == "--all") // every embedded resource into a folder
{
    Directory.CreateDirectory(args[2]);
    var block0 = pe.GetSectionData(pe.PEHeaders.CorHeader.ResourcesDirectory.RelativeVirtualAddress);
    foreach (var h in md.ManifestResources)
    {
        var r = md.GetManifestResource(h);
        if (!r.Implementation.IsNil) continue;
        var rd = block0.GetReader(); rd.Offset = (int)r.Offset;
        int len = rd.ReadInt32();
        File.WriteAllBytes(Path.Combine(args[2], md.GetString(r.Name)), rd.ReadBytes(len));
    }
    return 0;
}
if (args[1] == "--field")
{
    foreach (var h in md.FieldDefinitions)
    {
        var f = md.GetFieldDefinition(h);
        if (!md.GetString(f.Name).StartsWith(args[2])) continue;
        var r = pe.GetSectionData(f.GetRelativeVirtualAddress()).GetReader();
        Console.WriteLine(string.Join(", ", Enumerable.Range(0, int.Parse(args[3])).Select(_ => r.ReadInt32())));
        return 0;
    }
    Console.Error.WriteLine("field not found");
    return 1;
}
foreach (var h in md.ManifestResources)
{
    var r = md.GetManifestResource(h);
    if (md.GetString(r.Name) != args[1] || !r.Implementation.IsNil) continue;
    var block = pe.GetSectionData(pe.PEHeaders.CorHeader.ResourcesDirectory.RelativeVirtualAddress).GetReader();
    block.Offset = (int)r.Offset;
    int len = block.ReadInt32();
    File.WriteAllBytes(args[2], block.ReadBytes(len));
    Console.WriteLine($"{args[1]}: {len} bytes");
    return 0;
}
Console.Error.WriteLine("resource not found: " + args[1]);
return 1;

static int Restore(string dllDir, string root)
{
    int projects = 0, written = 0, missing = 0;
    foreach (var csproj in Directory.EnumerateFiles(root, "*.csproj", SearchOption.AllDirectories))
    {
        var x = XDocument.Load(csproj);
        var items = x.Descendants("EmbeddedResource")
            .Select(e => (Include: (string)e.Attribute("Include"), Logical: (string)e.Attribute("LogicalName") ?? (string)e.Attribute("Include")))
            .ToList();
        if (items.Count == 0) continue;
        projects++;
        string name = x.Descendants("AssemblyName").FirstOrDefault()?.Value ?? Path.GetFileNameWithoutExtension(csproj);
        string dll = Path.Combine(dllDir, name + ".dll");
        if (!File.Exists(dll)) { Console.Error.WriteLine($"no {name}.dll in {dllDir}"); missing += items.Count; continue; }
        using var f = File.OpenRead(dll);
        using var pe = new PEReader(f);
        var md = pe.GetMetadataReader();
        var block = pe.GetSectionData(pe.PEHeaders.CorHeader.ResourcesDirectory.RelativeVirtualAddress);
        var byName = new Dictionary<string, ManifestResource>();
        foreach (var h in md.ManifestResources)
        {
            var r = md.GetManifestResource(h);
            if (r.Implementation.IsNil) byName[md.GetString(r.Name)] = r;
        }
        foreach (var (include, logical) in items)
        {
            if (!byName.TryGetValue(logical, out var r)) { Console.Error.WriteLine($"{name}: no resource {logical}"); missing++; continue; }
            var rd = block.GetReader();
            rd.Offset = (int)r.Offset;
            int len = rd.ReadInt32();
            string target = Path.Combine(Path.GetDirectoryName(csproj), include.Replace('/', Path.DirectorySeparatorChar));
            Directory.CreateDirectory(Path.GetDirectoryName(target));
            File.WriteAllBytes(target, rd.ReadBytes(len));
            written++;
        }
    }
    Console.WriteLine($"{written} resources restored in {projects} projects" + (missing > 0 ? $", {missing} missing" : ""));
    return missing > 0 ? 1 : 0;
}
