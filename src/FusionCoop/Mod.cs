using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;
using FusionCoop.Core.Net;
using FusionCoop.Core.Protocol;
using FusionCoop.Core.Saves;
using FusionCoop.Core.Session;
using FusionCoop.Core.Sync;
using FusionCoop.Game;
using FusionCoop.Hooks;
using FusionCoop.UI;
using Il2Cpp;
using MelonLoader;
using UnityEngine;

[assembly: MelonInfo(typeof(FusionCoop.Mod), "FusionCoop", "0.1.0", "FusionCoop")]
[assembly: MelonGame("LanPiaoPiao", "PlantsVsZombiesRH")]

namespace FusionCoop;

/// <summary>Entry point: owns the session and pumps it every frame on the game thread.</summary>
public sealed class Mod : MelonMod
{
    public static string ModHash { get; private set; } = "";
    /// <summary>Set when this game build lacks some hooks; hosting and joining are refused with this text.</summary>
    public static string? Broken { get; private set; }
    public static HostSession? Host { get; private set; }
    public static JoinSession? Join { get; private set; }
    internal static readonly GameBridge Bridge = new();
    static Mod? _i;

    readonly GameBridge _bridge = Bridge;
    internal static Mod? Instance => _i;
    StartGameBtn? _rockBtn;
    bool _rockBypass;
    double _lastRock = -10;
    HostServer? _server;
    JoinClient? _client;
    Task<JoinClient>? _connecting;
    bool _hadRunInBackground, _autoStarted, _wasOut, _hostPaused;
    double _lastBeat;

    public override void OnInitializeMelon()
    {
        _i = this;
        Prefs.Init();
        Log.Init(Prefs.LogLevel.Value);
        ModHash = HashOf(typeof(Mod).Assembly.Location);
        var missing = HookCheck.Missing();
        if (missing.Count == 0)
            Log.Info($"FusionCoop {ModHash} on game {Application.version}: all {HookList.All.Count} hooks found");
        else
        {
            Broken = $"This mod does not match your game version (missing: {string.Join(", ", missing)}).";
            Log.Warn(Broken);
            foreach (var t in HookCheck.MissingArgs())
                Log.Warn($"HookList entry {t} has no parameter list, but the game's {t.Member} takes parameters: list them in HookList.cs");
        }
        var sw = System.Diagnostics.Stopwatch.StartNew();
        ActionHooks.Apply(HarmonyInstance);
        Log.Info($"action hooks: {ActionHooks.Count} actions in {sw.ElapsedMilliseconds} ms");
    }

    public override void OnUpdate()
    {
        double now = Time.realtimeSinceStartupAsDouble;
        MenuSign.Tick(now);
        MultiplayerPanel.Update();

        if (!_autoStarted && Prefs.AutoStart.Value is "host" or "join" or "panel" && MenuSign.MenuUp)
        {
            _autoStarted = true; // tests go through the panel, like a player
            if (Prefs.AutoStart.Value == "panel") MultiplayerPanel.Open();
            else MultiplayerPanel.AutoStart(host: Prefs.AutoStart.Value == "host");
        }

        FinishConnecting();
        if (_rockBtn != null && Host is { InLevel: true } waiting && waiting.Lobby.AllReady && waiting.TryStartBattle(force: false)) PressLetsRock();
        TestDriver.Tick();
        FriendCursors.Tick(now);
        DevStats.Tick(now);
        if (now - _lastBeat >= 2) { _lastBeat = now; Log.Debug($"beat frame={Time.frameCount} focused={Application.isFocused} runInBackground={Application.runInBackground}"); }
        float dt = Time.unscaledDeltaTime;
        try
        {
            Host?.Tick(now, dt);
            Join?.Tick(now, dt);
        }
        catch (Exception e) { Log.Error($"session tick failed: {e}"); }
        if (Join is { OutOfSync: true } && !_wasOut) Log.Info($"out of sync; my zombies: {Bridge.DumpZombies()}");
        _wasOut = Join?.OutOfSync ?? false;
        if (Join is { Connected: false }) Leave(null);
    }

    public override void OnLateUpdate()
    {
        float ts = Time.timeScale;
        if (Host is { InLevel: true } hp && (ts <= 0f) != _hostPaused)
        {
            // the host opened or closed its pause menu: everyone's game pauses or goes on with it
            _hostPaused = ts <= 0f;
            hp.OnSpeedChanged(_hostPaused ? 0f : ts);
            if (!_hostPaused) Bridge.LevelSpeed = ts;
            return;
        }
        if (Host == null) _hostPaused = false;
        if (ts <= 0f || Math.Abs(ts - Bridge.LevelSpeed) <= 0.001f) return; // paused, or unchanged
        if (Host is { InLevel: true } h)
        {
            // the host changed speed (its button, a hotkey, the game's own slow-motion): everyone follows
            Bridge.LevelSpeed = ts;
            h.OnSpeedChanged(ts);
        }
        else if (Party.JoinerInLevel) Time.timeScale = Bridge.LevelSpeed; // joiners play at the host's speed
    }

    public override void OnGUI()
    {
        FriendCursors.Draw();
        DevStats.Draw();
        MultiplayerPanel.Draw(); // on top
    }

    public override void OnApplicationQuit() => Leave(null);

    static readonly HashSet<int> _mowersAnnounced = new();
    internal static bool MowerGone(int lane) => _mowersAnnounced.Contains(lane);
    static readonly Dictionary<(int handle, int type), (double at, bool added, float value)> _effectSent = new();

    /// <summary>
    /// The host's plant or zombie got or lost a status effect: tell everyone. Some effects are refreshed every frame,
    /// so the same (entity, effect, state) is sent at most 4 times a second.
    /// </summary>
    /// <summary>The host's zombie (flashing for <paramref name="flash"/> s) or plant got hit.</summary>
    internal static void OnHostHit(UnityEngine.Object entity, float flash)
    {
        if (Host is not { InLevel: true } h || entity == null) return;
        h.OnHit(Bridge.HandleOf(entity), flash);
        GameBridge.Hits++;
        if (flash > 0) GameBridge.LastFlash = flash;
    }

    /// <summary>The host's zombie was mind-controlled, ate garlic, or changed lane (<see cref="ZombieCalls"/>).</summary>
    internal static void OnHostZombieCall(Zombie z, byte call, int arg, byte flags)
    {
        if (Host is not { InLevel: true } h || z == null) return;
        h.OnZombieCall(Bridge.HandleOf(z), call, arg, flags);
        if (Prefs.DevStats.Value) Log.Info($"[zombie] host call {call} arg {arg} flags {flags} on {z.theZombieType}");
    }

    internal static void OnHostEffect(UnityEngine.Object entity, int type, bool added, float duration, float value)
    {
        if (Host is not { InLevel: true } h || entity == null) return;
        int handle = Bridge.HandleOf(entity);
        double now = Time.realtimeSinceStartupAsDouble;
        if (_effectSent.TryGetValue((handle, type), out var last) && last.added == added && Math.Abs(last.value - value) < 0.001f && now - last.at < 0.25) return;
        _effectSent[(handle, type)] = (now, added, value);
        h.OnEffect(handle, type, added, duration, value);
        if (Prefs.DevStats.Value) Log.Info($"[effect] host {(EffectType)type} {(added ? "on" : "off")} #{handle} {duration:F1}s {value:F2}");
    }

    /// <summary>The host's mower in this lane just started (by contact or by StartMove): tell everyone once.</summary>
    internal static void OnHostMowerStarted(int row)
    {
        if (Host is not { InLevel: true } h || !_mowersAnnounced.Add(row)) return;
        Log.Debug($"[mower] host lane {row} started");
        h.OnMowerStarted(row);
    }

    /// <summary>EnterGame postfix: the host's game just built a level board.</summary>
    internal static void OnHostEnteredLevel()
    {
        if (Host == null || Bridge.CurrentLevel is not { } lvl) return;
        Bridge.ResetHandles();
        _mowersAnnounced.Clear();
        _effectSent.Clear();
        WaveCues.Reset();
        Bridge.LevelSpeed = lvl.Speed;
        if (!Host.StartLevel(lvl)) Bridge.ReturnToMenu();
    }

    /// <summary>Let's Rock waits until everyone pressed it; the host can press twice within 3 s to start anyway.</summary>
    internal static bool OnLetsRock(StartGameBtn btn)
    {
        var m = _i;
        if (m == null || m._rockBypass) return true;
        double now = Time.realtimeSinceStartupAsDouble;
        if (Host is { InLevel: true } h)
        {
            bool force = now - m._lastRock < 3;
            m._lastRock = now;
            if (h.TryStartBattle(force)) { m._rockBtn = null; return true; }
            h.SetLocalReady(true);
            m._rockBtn = btn;
            Notice("Waiting for everyone to press Let's Rock. Press it again to start anyway.");
            return false;
        }
        if (Join is { InLevel: true } j)
        {
            m._rockBtn = btn;
            j.SetReady(true);
            Notice("Ready. Waiting for the host to start.");
            return false;
        }
        return true;
    }

    internal void PressLetsRock()
    {
        var btn = _rockBtn ?? UnityEngine.Object.FindObjectOfType<StartGameBtn>();
        _rockBtn = null;
        if (btn == null) return;
        _rockBypass = true;
        try { btn.OnMouseUp(); }
        finally { _rockBypass = false; }
    }

    public void StartHost()
    {
        if (!CanStart()) return;
        try
        {
            BackupSaves();
            _server = new HostServer(Prefs.Port.Value);
            _server.Start();
            var lobby = new Lobby();
            lobby.Add(Prefs.Name.Value);
            Host = new HostSession(_server, _bridge, lobby, ModHash, Prefs.Password.Value, _bridge.UnlockedPlants());
            Host.Notice += Notice;
            Host.Log += Log.Debug;
            RunInBackground(true);
            Notice($"Hosting on port {_server.Port}. Friends join with your Radmin IP.");
        }
        catch (Exception e)
        {
            Notice($"Could not host: {e.Message}");
            Leave(null);
        }
    }

    /// <summary>A join is on its way (the host's PC has not answered yet).</summary>
    public static bool Connecting => _i?._connecting != null;

    public void StartJoin(string ip, int port)
    {
        if (!CanStart()) return;
        Notice($"Joining {ip}:{port}...");
        _connecting = JoinClient.ConnectAsync(ip, port, TimeSpan.FromSeconds(5));
    }

    void FinishConnecting()
    {
        if (_connecting is not { IsCompleted: true } t) return;
        _connecting = null;
        if (t.IsFaulted) { Notice(t.Exception!.InnerException?.Message ?? "Could not reach the host."); return; }
        try
        {
            BackupSaves();
            _client = t.Result;
            Join = new JoinSession(_client, _bridge, new Hello(Handshake.Protocol, ModHash, _bridge.GameVersion, Prefs.Name.Value, Prefs.Password.Value));
            Join.Notice += Notice;
            Join.Log += Log.Debug;
            Join.BattleStarted += PressLetsRock;
            RunInBackground(true);
        }
        catch (Exception e)
        {
            Notice($"Could not join: {e.Message}");
            Leave(null);
        }
    }

    public void Leave(string? why)
    {
        if (_connecting is { } pending)
        {
            _connecting = null; // cancelled: a connection that still arrives is closed
            pending.ContinueWith(t => { if (t.Status == TaskStatus.RanToCompletion) t.Result.Dispose(); });
        }
        if (Host == null && Join == null && _server == null && _client == null) { if (why != null) Notice(why); return; }
        try { Join?.Leave(); } catch (Exception) { }
        _client?.Dispose();
        _server?.Dispose();
        _client = null;
        _server = null;
        Host = null;
        Join = null;
        RunInBackground(false);
        if (why != null) Notice(why);
    }

    bool CanStart()
    {
        if (Broken != null) { Notice(Broken); return false; }
        if (Host != null || Join != null || _connecting != null) { Notice("Already in a party: leave it on the Multiplayer sign first."); return false; }
        return true;
    }

    /// <summary>Unity games pause when their window loses focus; in a party that would freeze everyone.</summary>
    void RunInBackground(bool inParty)
    {
        if (inParty) { _hadRunInBackground = Application.runInBackground; Application.runInBackground = true; }
        else Application.runInBackground = _hadRunInBackground;
    }

    static void BackupSaves()
    {
        var path = SaveBackup.Run(Application.persistentDataPath, Path.Combine(Log.Folder, "save-backups"), DateTime.Now);
        Log.Info(path == null ? "no save folder to back up" : $"saves backed up to {path}");
    }

    internal static void Notice(string m)
    {
        Log.Info($"[notice] {m}");
        MultiplayerPanel.Toast(m);
    }

    /// <summary>This build plus the mods installed next to it (name and size): players need the same plants to stay in sync.</summary>
    static string HashOf(string path)
    {
        try
        {
            var mods = Directory.GetFiles(Path.GetDirectoryName(path)!, "*.dll")
                .Where(f => !string.Equals(f, path, StringComparison.OrdinalIgnoreCase))
                .Select(f => $"{Path.GetFileName(f).ToLowerInvariant()}:{new FileInfo(f).Length}")
                .OrderBy(s => s, StringComparer.Ordinal);
            var bytes = File.ReadAllBytes(path).Concat(System.Text.Encoding.UTF8.GetBytes(string.Join("\n", mods))).ToArray();
            return Convert.ToHexString(SHA256.HashData(bytes))[..12].ToLowerInvariant();
        }
        catch (Exception) { return "unknown"; }
    }
}
