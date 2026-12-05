using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using UnityEngine;

namespace FusionCoop.UI;

/// <summary>
/// The Multiplayer panel (opened from the sign) and the short messages shown at the top of the screen.
/// Host: name, port, password, Host. Friend: name, the host's IP, password, Join. In a party: who is in it, Leave.
/// </summary>
internal static class MultiplayerPanel
{
    public static bool IsOpen { get; private set; }

    static readonly TextBox Name = new(Prefs.Name.Value, 16), Ip = new(Prefs.LastIp.Value, 64),
        Port = new(Prefs.Port.Value.ToString(), 5), Password = new(Prefs.Password.Value, 32, masked: true);
    static readonly TextBox[] Order = { Name, Ip, Password, Port };
    static TextBox? _focus;
    static string? _radminIp, _lanIp;
    static readonly List<(string text, double until)> _toasts = new();

    public static void Open()
    {
        if (IsOpen) return;
        IsOpen = true;
        _focus = Mod.Host == null && Mod.Join == null ? Name : null;
        Ip.Submit = JoinClicked;
        Name.Submit = Password.Submit = Port.Submit = null;
        (_radminIp, _lanIp) = LocalIps();
        MenuSign.BlockMenu(true);
    }

    public static void Close()
    {
        if (!IsOpen) return;
        IsOpen = false;
        _focus = null;
        MenuSign.BlockMenu(false);
    }

    /// <summary>A message at the top of the screen for a few seconds (the panel shows the latest too).</summary>
    public static void Toast(string text)
    {
        _toasts.Add((text, Time.realtimeSinceStartupAsDouble + 5));
        if (_toasts.Count > 3) _toasts.RemoveAt(0);
    }

    /// <summary>OnUpdate: clicks and typing.</summary>
    public static void Update()
    {
        if (IsOpen && !MenuSign.MenuUp) Close(); // a level started
        if (!IsOpen && MenuSign.MenuUp && Input.GetKeyDown(KeyCode.F8)) Open(); // the same as clicking the sign
        bool clicked = Gui.Click();
        if (!IsOpen) return;
        if (Input.GetKeyDown(KeyCode.Escape)) { Close(); return; }
        if (Input.GetKeyDown(KeyCode.Tab) && _focus != null) _focus = Order[(Array.IndexOf(Order, _focus) + 1) % Order.Length];
        else _focus?.Type();
        if (!clicked && Input.GetMouseButtonDown(0)) _focus = null;
    }

    /// <summary>OnGUI.</summary>
    public static void Draw()
    {
        Gui.BeginFrame();
        DrawToasts();
        if (!IsOpen && MenuSign.NeedsFallback && MenuSign.MenuUp)
            Gui.Button(new Rect(12 * Gui.S, 12 * Gui.S, 190 * Gui.S, 44 * Gui.S), "Multiplayer", Open);
        if (IsOpen) DrawPanel();
    }

    static void DrawPanel()
    {
        float s = Gui.S, w = 640 * s, h = 560 * s;
        var r = new Rect((Screen.width - w) / 2, (Screen.height - h) / 2, w, h);
        GUI.Box(new Rect(0, 0, Screen.width, Screen.height), "", Gui.Box(new Color(0, 0, 0, 0.45f)));
        GUI.Box(r, "", Gui.Box(Gui.Wood, 4));
        Gui.Clickable(r, () => { }); // clicks on the panel stay on the panel
        Gui.Outlined(new Rect(r.x, r.y + 14 * s, r.width, 50 * s), "Multiplayer", 38, Gui.Gold, TextAnchor.MiddleCenter);
        Gui.Button(new Rect(r.xMax - 54 * s, r.y + 12 * s, 42 * s, 42 * s), "X", Close);

        float x = r.x + 32 * s, y = r.y + 80 * s, fw = w - 64 * s;
        if (Mod.Host != null) DrawHosting(x, ref y, fw);
        else if (Mod.Join != null) DrawJoined(x, ref y, fw);
        else if (Mod.Connecting) DrawConnecting(x, ref y, fw);
        else DrawSetup(x, ref y, fw);

        if (_toasts.Count > 0)
            Gui.Label(new Rect(x, r.yMax - 70 * s, fw, 56 * s), _toasts[^1].text, Gui.Text(19, Gui.Gold, FontStyle.Bold, TextAnchor.MiddleCenter, wrap: true));
    }

    static void DrawSetup(float x, ref float y, float fw)
    {
        float s = Gui.S, row = 46 * s;
        Caption(x, ref y, "Your name");
        Field(Name, new Rect(x, y, fw, row)); y += row + 18 * s;

        Caption(x, ref y, "Join a friend: their Radmin IP");
        Field(Ip, new Rect(x, y, fw - 170 * s, row));
        Gui.Button(new Rect(x + fw - 160 * s, y, 160 * s, row), "Join", JoinClicked);
        y += row + 18 * s;

        Caption(x, ref y, "Password (optional, the same for everyone)");
        Field(Password, new Rect(x, y, fw - 170 * s, row)); y += row + 26 * s;

        Gui.Label(new Rect(x, y, 70 * s, row), "Port", Gui.Text(20, Color.white));
        Field(Port, new Rect(x + 70 * s, y, 110 * s, row));
        Gui.Button(new Rect(x + fw - 260 * s, y, 260 * s, row), "Host a game", HostClicked);
        y += row + 12 * s;
        Gui.Label(new Rect(x, y, fw, 30 * s), _radminIp != null ? $"Your Radmin IP: {_radminIp}" : "Radmin VPN not found: friends outside your home network can't reach you.",
            Gui.Text(18, new Color(0.9f, 0.85f, 0.75f), FontStyle.Normal));
    }

    static void DrawConnecting(float x, ref float y, float fw)
    {
        float s = Gui.S;
        Gui.Label(new Rect(x, y, fw, 60 * s), $"Joining {Prefs.LastIp.Value}...", Gui.Text(24, Color.white, FontStyle.Bold, TextAnchor.MiddleCenter));
        y += 80 * s;
        Gui.Button(new Rect(x + fw / 2 - 110 * s, y, 220 * s, 46 * s), "Cancel", () => Mod.Instance?.Leave(null));
    }

    static void DrawHosting(float x, ref float y, float fw)
    {
        float s = Gui.S;
        string ip = _radminIp ?? _lanIp ?? "your IP";
        Gui.Label(new Rect(x, y, fw, 34 * s), $"You are hosting. Friends join with: {ip}", Gui.Text(22, Color.white));
        if (_radminIp != null || _lanIp != null)
            Gui.Button(new Rect(x + fw - 120 * s, y + 38 * s, 120 * s, 36 * s), "Copy IP", () => Copy(ip));
        y += 46 * s;
        Players(x, ref y, fw, Mod.Host!.Lobby.Players.Select(p => (p.Id, p.Name, (int)p.Color)), me: 0);
        Hint(x, ref y, fw, "Close this panel and pick any level: everyone goes with you. Everyone presses Let's Rock to start.");
        Gui.Button(new Rect(x, y, 220 * Gui.S, 46 * s), "Leave party", () => Mod.Instance?.Leave("You closed the party."));
        Gui.Button(new Rect(x + fw - 220 * s, y, 220 * s, 46 * s), "Close", Close);
    }

    static void DrawJoined(float x, ref float y, float fw)
    {
        float s = Gui.S;
        var j = Mod.Join!;
        bool inParty = j.PlayerId != 255;
        Gui.Label(new Rect(x, y, fw, 34 * s), inParty ? $"In the party at {Prefs.LastIp.Value}" : "Waiting for the host to let you in...", Gui.Text(22, Color.white));
        y += 46 * s;
        Players(x, ref y, fw, j.Players.Select(p => (p.Id, p.Name, (int)p.Color)), me: j.PlayerId);
        Hint(x, ref y, fw, "The host picks the level; your game follows. Pick your cards and press Let's Rock.");
        Gui.Button(new Rect(x, y, 220 * s, 46 * s), "Leave party", () => Mod.Instance?.Leave("You left the party."));
        Gui.Button(new Rect(x + fw - 220 * s, y, 220 * s, 46 * s), "Close", Close);
    }

    static void Players(float x, ref float y, float fw, IEnumerable<(byte id, string name, int color)> players, byte me)
    {
        float s = Gui.S, row = 34 * s;
        GUI.Box(new Rect(x, y, fw, row * 6 + 12 * s), "", Gui.Box(Gui.WoodDark, 2));
        float py = y + 6 * s;
        foreach (var (id, name, color) in players)
        {
            GUI.Box(new Rect(x + 14 * s, py + row / 2 - 10 * s, 20 * s, 20 * s), "", FriendCursors.DotStyle(color));
            string tags = (id == 0 ? "  (host)" : "") + (id == me ? "  (you)" : "");
            Gui.Label(new Rect(x + 46 * s, py, fw - 60 * s, row), name + tags, Gui.Text(21, Color.white));
            py += row;
        }
        y += row * 6 + 24 * s;
    }

    static void Caption(float x, ref float y, string text)
    {
        Gui.Label(new Rect(x, y, 600 * Gui.S, 28 * Gui.S), text, Gui.Text(19, new Color(1f, 0.93f, 0.8f)));
        y += 30 * Gui.S;
    }

    static void Hint(float x, ref float y, float fw, string text)
    {
        Gui.Label(new Rect(x, y, fw, 56 * Gui.S), text, Gui.Text(18, new Color(0.95f, 0.9f, 0.8f), FontStyle.Normal, TextAnchor.UpperLeft, wrap: true));
        y += 66 * Gui.S;
    }

    static void Field(TextBox box, Rect r) => box.Draw(r, _focus == box, () => _focus = box);

    static void DrawToasts()
    {
        double now = Time.realtimeSinceStartupAsDouble;
        _toasts.RemoveAll(t => t.until < now);
        if (IsOpen) return;
        float s = Gui.S, y = 70 * s;
        foreach (var (text, _) in _toasts)
        {
            var r = new Rect(Screen.width / 2 - 380 * s, y, 760 * s, 44 * s);
            GUI.Box(r, "", Gui.Box(new Color(0, 0, 0, 0.6f), 0));
            Gui.Outlined(r, text, 21, Color.white, TextAnchor.MiddleCenter);
            y += 50 * s;
        }
    }

    /// <summary>Tests: open the panel and press Host or Join with the saved settings.</summary>
    public static void AutoStart(bool host)
    {
        Open();
        if (host) HostClicked(); else JoinClicked();
    }

    static bool SaveCommon()
    {
        string name = Name.Value.Trim();
        if (name.Length == 0) { Toast("Enter your name first."); _focus = Name; return false; }
        Prefs.Name.Value = name;
        Prefs.Password.Value = Password.Value;
        if (!int.TryParse(Port.Value.Trim(), out int port) || port is < 1 or > 65535) { Toast("The port must be a number from 1 to 65535 (normally 7777)."); _focus = Port; return false; }
        Prefs.Port.Value = port;
        return true;
    }

    static void HostClicked()
    {
        if (!SaveCommon()) return;
        MelonLoader.MelonPreferences.Save();
        Mod.Instance?.StartHost();
        (_radminIp, _lanIp) = LocalIps();
    }

    static void JoinClicked()
    {
        if (!SaveCommon()) return;
        string ip = Ip.Value.Trim();
        if (ip.Length == 0) { Toast("Enter the host's Radmin IP (it starts with 26.)."); _focus = Ip; return; }
        Prefs.LastIp.Value = ip;
        MelonLoader.MelonPreferences.Save();
        _focus = null;
        Mod.Instance?.StartJoin(ip, Prefs.Port.Value);
    }

    static void Copy(string text)
    {
        try { GUIUtility.systemCopyBuffer = text; Toast($"Copied {text}. Send it to your friends."); }
        catch (Exception) { Toast($"Could not copy. Your IP is {text}."); }
    }

    /// <summary>Radmin VPN gives every PC a 26.x.x.x address; the home network one is the fallback.</summary>
    static (string? radmin, string? lan) LocalIps()
    {
        string? radmin = null, lan = null;
        try
        {
            foreach (var nic in NetworkInterface.GetAllNetworkInterfaces())
            {
                if (nic.OperationalStatus != OperationalStatus.Up) continue;
                foreach (var a in nic.GetIPProperties().UnicastAddresses)
                {
                    if (a.Address.AddressFamily != AddressFamily.InterNetwork || System.Net.IPAddress.IsLoopback(a.Address)) continue;
                    var b = a.Address.GetAddressBytes();
                    if (b[0] == 26) radmin ??= a.Address.ToString();
                    else if (b[0] == 10 || b[0] == 192 && b[1] == 168 || b[0] == 172 && b[1] is >= 16 and <= 31) lan ??= a.Address.ToString();
                }
            }
        }
        catch (Exception e) { Log.Warn($"[ui] could not list this PC's addresses: {e.Message}"); }
        return (radmin, lan);
    }
}
