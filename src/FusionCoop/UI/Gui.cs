using System;
using System.Collections.Generic;
using UnityEngine;

namespace FusionCoop.UI;

/// <summary>
/// IMGUI helpers that only use what this game's build keeps (GUI.Box and GUI.Label with styles; GUI.DrawTexture is
/// stripped). Clicks and typing are read from Input in Update, so no IMGUI control logic is needed either.
/// </summary>
internal static class Gui
{
    /// <summary>Layout is designed for 1080 lines; everything scales with the window.</summary>
    public static float S => Math.Max(0.6f, Screen.height / 1080f);

    static readonly Dictionary<(Color, int), GUIStyle> _boxes = new();
    static readonly Dictionary<(int, Color, FontStyle, TextAnchor, bool), GUIStyle> _texts = new();
    static readonly List<(Rect r, Action click)> _hits = new();

    public static readonly Color Wood = new(0.33f, 0.21f, 0.11f, 0.97f), WoodDark = new(0.16f, 0.10f, 0.05f, 0.97f),
        Field = new(0.98f, 0.95f, 0.85f, 1f), FieldFocus = new(1f, 1f, 0.75f, 1f), Green = new(0.27f, 0.55f, 0.16f, 1f),
        ButtonHover = new(0.36f, 0.68f, 0.22f, 1f), ButtonGrey = new(0.42f, 0.36f, 0.30f, 1f), Gold = new(1f, 0.86f, 0.35f),
        Ink = new(0.18f, 0.12f, 0.06f);

    /// <summary>A flat colored box with an optional dark border of <paramref name="border"/> pixels.</summary>
    public static GUIStyle Box(Color c, int border = 0)
    {
        if (_boxes.TryGetValue((c, border), out var st) && st.normal.background != null) return st;
        const int n = 16;
        var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { hideFlags = HideFlags.HideAndDontSave };
        var edge = new Color(0.08f, 0.05f, 0.02f, c.a);
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
                t.SetPixel(x, y, x < border || y < border || x >= n - border || y >= n - border ? edge : c);
        t.Apply();
        st = new GUIStyle { border = new RectOffset(border, border, border, border) };
        st.normal.background = t;
        return _boxes[(c, border)] = st;
    }

    public static GUIStyle Text(float size, Color color, FontStyle fs = FontStyle.Bold, TextAnchor anchor = TextAnchor.MiddleLeft, bool wrap = false)
    {
        int px = Math.Max(8, (int)Math.Round(size * S));
        if (_texts.TryGetValue((px, color, fs, anchor, wrap), out var st)) return st;
        st = new GUIStyle { fontSize = px, fontStyle = fs, alignment = anchor, wordWrap = wrap };
        st.normal.textColor = color;
        return _texts[(px, color, fs, anchor, wrap)] = st;
    }

    public static void Label(Rect r, string text, GUIStyle st) => GUI.Label(r, text, st);

    /// <summary>Text with a dark outline, readable on any background.</summary>
    public static void Outlined(Rect r, string text, float size, Color color, TextAnchor anchor = TextAnchor.MiddleLeft)
    {
        var dark = Text(size, Color.black, FontStyle.Bold, anchor);
        for (int dx = -1; dx <= 1; dx++)
            for (int dy = -1; dy <= 1; dy++)
                if (dx != 0 || dy != 0) GUI.Label(new Rect(r.x + dx * 2, r.y + dy * 2, r.width, r.height), text, dark);
        GUI.Label(r, text, Text(size, color, FontStyle.Bold, anchor));
    }

    /// <summary>Called at the start of every OnGUI: clickable areas are collected again.</summary>
    public static void BeginFrame() => _hits.Clear();

    public static bool Hovered(Rect r) => r.Contains(Mouse());

    public static void Button(Rect r, string text, Action click, bool enabled = true)
    {
        var bg = !enabled ? ButtonGrey : Hovered(r) ? ButtonHover : Green;
        GUI.Box(r, "", Box(bg, 2));
        Label(r, text, Text(22, enabled ? Color.white : new Color(0.8f, 0.8f, 0.8f), FontStyle.Bold, TextAnchor.MiddleCenter));
        if (enabled) _hits.Add((r, click));
    }

    public static void Clickable(Rect r, Action click) => _hits.Add((r, click));

    /// <summary>Update: run the clickable area under a left click, if any. True when one was hit.</summary>
    public static bool Click()
    {
        if (!Input.GetMouseButtonDown(0)) return false;
        var p = Mouse();
        for (int i = _hits.Count - 1; i >= 0; i--)
            if (_hits[i].r.Contains(p))
            {
                try { _hits[i].click(); }
                catch (Exception e) { Log.Warn($"[ui] click failed: {e.Message}"); }
                return true;
            }
        return false;
    }

    /// <summary>The mouse in GUI coordinates (y down).</summary>
    public static Vector2 Mouse() => new(Input.mousePosition.x, Screen.height - Input.mousePosition.y);
}

/// <summary>A one-line text box: click to focus, type, Backspace, Ctrl+V; Enter runs <see cref="Submit"/>.</summary>
internal sealed class TextBox
{
    public string Value;
    public readonly int Max;
    public readonly bool Masked;
    public Action? Submit;

    public TextBox(string value, int max, bool masked = false)
    {
        Value = value.Length > max ? value[..max] : value;
        Max = max;
        Masked = masked;
    }

    public void Draw(Rect r, bool focused, Action focus)
    {
        GUI.Box(r, "", Gui.Box(focused ? Gui.FieldFocus : Gui.Field, 2));
        string shown = Masked ? new string('*', Value.Length) : Value;
        if (focused && (int)(Time.unscaledTime * 2) % 2 == 0) shown += "|";
        var inner = new Rect(r.x + 8 * Gui.S, r.y, r.width - 16 * Gui.S, r.height);
        Gui.Label(inner, shown, Gui.Text(21, Gui.Ink, FontStyle.Normal));
        Gui.Clickable(r, focus);
    }

    /// <summary>Update: apply this frame's typing.</summary>
    public void Type()
    {
        bool ctrl = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);
        if (ctrl && Input.GetKeyDown(KeyCode.V))
        {
            string clip = "";
            try { clip = GUIUtility.systemCopyBuffer ?? ""; } catch (Exception) { }
            foreach (char c in clip) Add(c);
            return;
        }
        foreach (char c in Input.inputString)
        {
            if (c == '\b') { if (Value.Length > 0) Value = Value[..^1]; }
            else if (c is '\n' or '\r') Submit?.Invoke();
            else if (!ctrl) Add(c);
        }
    }

    void Add(char c)
    {
        if (!char.IsControl(c) && Value.Length < Max) Value += c;
    }
}
