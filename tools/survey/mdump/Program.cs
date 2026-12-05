// Dumps token, type, method, and CachedScanResults ranges for every method of a generated proxy assembly.
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Reflection.PortableExecutable;
using var fs = File.OpenRead(args[0]);
using var pe = new PEReader(fs);
var md = pe.GetMetadataReader();
using var outw = new StreamWriter(args[1]);
string TypeName(TypeDefinitionHandle h)
{
    var t = md.GetTypeDefinition(h);
    var n = md.GetString(t.Name);
    var decl = t.GetDeclaringType();
    if (!decl.IsNil) return TypeName(decl) + "+" + n;
    var ns = md.GetString(t.Namespace);
    return ns.Length > 0 ? ns + "." + n : n;
}
foreach (var th in md.TypeDefinitions)
{
    var tn = TypeName(th);
    foreach (var mh in md.GetTypeDefinition(th).GetMethods())
    {
        var m = md.GetMethodDefinition(mh);
        int token = MetadataTokens.GetToken(mh);
        string ranges = "";
        foreach (var ah in m.GetCustomAttributes())
        {
            var a = md.GetCustomAttribute(ah);
            if (a.Constructor.Kind != HandleKind.MemberReference) continue;
            var mr = md.GetMemberReference((MemberReferenceHandle)a.Constructor);
            if (mr.Parent.Kind != HandleKind.TypeReference) continue;
            var an = md.GetString(md.GetTypeReference((TypeReferenceHandle)mr.Parent).Name);
            if (an != "CachedScanResultsAttribute") continue;
            var br = md.GetBlobReader(a.Value);
            br.ReadUInt16(); // prolog
            int named = br.ReadUInt16();
            var d = new Dictionary<string, long>();
            for (int i = 0; i < named; i++)
            {
                br.ReadByte(); // field/property
                var typ = br.ReadByte();
                var name = br.ReadSerializedString();
                long v = typ == 0x08 ? br.ReadInt32() : typ == 0x0A ? br.ReadInt64() : 0;
                d[name] = v;
            }
            ranges = $"{d.GetValueOrDefault("XrefRangeStart")} {d.GetValueOrDefault("XrefRangeEnd")} {d.GetValueOrDefault("RefRangeStart")} {d.GetValueOrDefault("RefRangeEnd")}";
        }
        outw.WriteLine($"{token}\t{tn}\t{md.GetString(m.Name)}\t{ranges}");
    }
}
