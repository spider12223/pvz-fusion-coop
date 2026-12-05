using MelonLoader;

namespace FusionCoop;

/// <summary>Settings in UserData\MelonPreferences.cfg, section [FusionCoop].</summary>
internal static class Prefs
{
    public static MelonPreferences_Entry<string> Name = null!, Password = null!, LastIp = null!, LogLevel = null!, AutoStart = null!, AutoTest = null!;
    public static MelonPreferences_Entry<int> Port = null!;

    public static void Init()
    {
        var c = MelonPreferences.CreateCategory("FusionCoop");
        Name = c.CreateEntry("Name", "Player");
        Port = c.CreateEntry("Port", 7777);
        Password = c.CreateEntry("Password", "");
        LastIp = c.CreateEntry("LastIp", "127.0.0.1");
        LogLevel = c.CreateEntry("LogLevel", "Info", description: "Debug, Info, Warn or Error");
        AutoStart = c.CreateEntry("AutoStart", "", description: "For testing: \"host\" or \"join\" right after the game starts", is_hidden: true);
        AutoTest = c.CreateEntry("AutoTest", "", description: "For testing: \"host\" or \"join\" runs the scripted two-copy test", is_hidden: true);
    }
}
