using System.Text.RegularExpressions;

namespace FusionCoop.Core.Saves;

/// <summary>Copies the game's save folder before a session, keeping the newest backups.</summary>
public static class SaveBackup
{
    public const int Keep = 10;
    static readonly Regex Ours = new(@"^\d{8}-\d{6}(-\d+)?$");

    /// <summary>Copies <paramref name="saveDir"/> to backupRoot/yyyyMMdd-HHmmss. Returns the new folder, or null if there is nothing to back up.</summary>
    public static string? Run(string saveDir, string backupRoot, DateTime now, int keep = Keep)
    {
        if (!Directory.Exists(saveDir)) return null;
        string name = now.ToString("yyyyMMdd-HHmmss"), dest = Path.Combine(backupRoot, name);
        for (int i = 1; Directory.Exists(dest); i++) dest = Path.Combine(backupRoot, $"{name}-{i}");
        Copy(saveDir, dest);
        Prune(backupRoot, keep);
        return dest;
    }

    static void Copy(string from, string to)
    {
        Directory.CreateDirectory(to);
        foreach (var f in Directory.GetFiles(from)) File.Copy(f, Path.Combine(to, Path.GetFileName(f)));
        foreach (var d in Directory.GetDirectories(from)) Copy(d, Path.Combine(to, Path.GetFileName(d)));
    }

    /// <summary>Deletes our oldest backups beyond <paramref name="keep"/>; folders we didn't name are never touched.</summary>
    static void Prune(string root, int keep)
    {
        var ours = Directory.GetDirectories(root)
            .Where(d => Ours.IsMatch(Path.GetFileName(d)))
            .OrderByDescending(d => Path.GetFileName(d), StringComparer.Ordinal) // timestamp names sort by time
            .ToList();
        foreach (var old in ours.Skip(keep)) Directory.Delete(old, recursive: true);
    }
}
