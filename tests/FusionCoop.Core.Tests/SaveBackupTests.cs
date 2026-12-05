using FusionCoop.Core.Saves;
using Xunit;

namespace FusionCoop.Core.Tests;

public class SaveBackupTests : IDisposable
{
    readonly string _root = Path.Combine(Path.GetTempPath(), "fc-save-" + Guid.NewGuid().ToString("N"));
    string Saves => Path.Combine(_root, "saves");
    string Backups => Path.Combine(_root, "backups");

    public SaveBackupTests()
    {
        Directory.CreateDirectory(Path.Combine(Saves, "sub"));
        File.WriteAllText(Path.Combine(Saves, "player.json"), "{\"sun\":1}");
        File.WriteAllText(Path.Combine(Saves, "sub", "garden.json"), "g");
    }

    public void Dispose() { try { Directory.Delete(_root, true); } catch { } }

    [Fact]
    public void Copies_every_file_into_a_timestamped_folder()
    {
        var path = SaveBackup.Run(Saves, Backups, new DateTime(2026, 12, 5, 13, 4, 5));
        Assert.Equal(Path.Combine(Backups, "20261205-130405"), path);
        Assert.Equal("{\"sun\":1}", File.ReadAllText(Path.Combine(path!, "player.json")));
        Assert.Equal("g", File.ReadAllText(Path.Combine(path!, "sub", "garden.json")));
    }

    [Fact]
    public void Keeps_only_the_newest_10()
    {
        var t = new DateTime(2026, 12, 5, 10, 0, 0);
        for (int i = 0; i < 13; i++) SaveBackup.Run(Saves, Backups, t.AddMinutes(i));
        var kept = Directory.GetDirectories(Backups).Select(Path.GetFileName).OrderBy(n => n).ToList();
        Assert.Equal(10, kept.Count);
        Assert.Equal("20261205-100300", kept[0]);   // the 3 oldest are gone
        Assert.Equal("20261205-101200", kept[^1]);
    }

    [Fact]
    public void Two_runs_in_the_same_second_both_survive()
    {
        var t = new DateTime(2026, 12, 5, 13, 4, 5);
        var a = SaveBackup.Run(Saves, Backups, t);
        var b = SaveBackup.Run(Saves, Backups, t);
        Assert.NotEqual(a, b);
        Assert.True(Directory.Exists(a) && Directory.Exists(b));
    }

    [Fact]
    public void Missing_save_folder_returns_null_and_creates_nothing()
    {
        Assert.Null(SaveBackup.Run(Path.Combine(_root, "nope"), Backups, DateTime.Now));
        Assert.False(Directory.Exists(Backups));
    }

    [Fact]
    public void Folders_it_did_not_make_are_left_alone()
    {
        Directory.CreateDirectory(Path.Combine(Backups, "my notes"));
        var t = new DateTime(2026, 12, 5, 10, 0, 0);
        for (int i = 0; i < 12; i++) SaveBackup.Run(Saves, Backups, t.AddMinutes(i));
        Assert.True(Directory.Exists(Path.Combine(Backups, "my notes")));
    }
}
