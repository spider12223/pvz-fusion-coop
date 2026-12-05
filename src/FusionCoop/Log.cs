using System;
using System.IO;
using MelonLoader;
using MelonLoader.Utils;

namespace FusionCoop;

/// <summary>Writes to the MelonLoader console and to UserData\FusionCoop\logs\yyyyMMdd-HHmmss.log.</summary>
internal static class Log
{
    static StreamWriter? _file;
    static int _min = 1; // 0 Debug, 1 Info, 2 Warn, 3 Error

    public static string Folder => Path.Combine(MelonEnvironment.UserDataDirectory, "FusionCoop");

    public static void Init(string level)
    {
        _min = level.ToLowerInvariant() switch { "debug" => 0, "warn" => 2, "error" => 3, _ => 1 };
        try
        {
            var dir = Path.Combine(Folder, "logs");
            Directory.CreateDirectory(dir);
            _file = new StreamWriter(Path.Combine(dir, DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".log")) { AutoFlush = true };
        }
        catch (Exception e) { MelonLogger.Warning($"FusionCoop log file not available: {e.Message}"); }
    }

    public static void Debug(string m) => Write(0, m);
    public static void Info(string m) => Write(1, m);
    public static void Warn(string m) => Write(2, m);
    public static void Error(string m) => Write(3, m);

    static void Write(int level, string m)
    {
        if (level < _min) return;
        string tag = level switch { 0 => "DEBUG", 1 => "INFO", 2 => "WARN", _ => "ERROR" };
        try { _file?.WriteLine($"{DateTime.Now:HH:mm:ss.fff} {tag} {m}"); } catch (Exception) { }
        if (level >= 3) MelonLogger.Error(m);
        else if (level == 2) MelonLogger.Warning(m);
        else MelonLogger.Msg(m);
    }
}
