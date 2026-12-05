using System;
using System.Collections.Generic;
using System.Linq;
using FusionCoop.Core.Protocol;
using FusionCoop.Hooks;
using Il2Cpp;
using UnityEngine;

namespace FusionCoop;

/// <summary>
/// During a level: sends this player's mouse (and what it holds), and shows every other player's mouse as a dot in
/// their lobby color with their name. A plant they hold follows their dot as a faded copy of the game's own planting
/// preview, a tool as a faded copy of its icon. (This game's build has no GUI.DrawTexture: the dot is a box style.)
/// </summary>
internal static class FriendCursors
{
    sealed class Shown
    {
        public Vector2 Pos;
        public byte Held;
        public int HeldType = int.MinValue;
        public GameObject? Ghost;
    }

    /// <summary>Lobby color index -> dot color.</summary>
    static readonly Color[] Palette =
    {
        new(0.95f, 0.30f, 0.30f), new(0.30f, 0.55f, 0.95f), new(0.35f, 0.80f, 0.35f),
        new(0.95f, 0.75f, 0.15f), new(0.70f, 0.40f, 0.90f), new(0.20f, 0.80f, 0.80f),
    };
    const float GhostAlpha = 0.5f, DotSize = 24;
    /// <summary>Held plants show at this share of their planted size; tools at this height (their bank icons have wide margins).</summary>
    const float PlantScale = 0.6f, ToolHeight = 1.2f;

    static readonly Dictionary<byte, Shown> _shown = new();
    static readonly Dictionary<int, GUIStyle> _dots = new();
    static readonly List<byte> _gone = new();
    static readonly List<(Vector2 screen, string name, Color color)> _draw = new();
    static GUIStyle? _label;
    static bool _drawFailed;

    /// <summary>OnUpdate: send our own cursor, follow the others.</summary>
    public static void Tick(double now)
    {
        var cam = Camera.main;
        var board = Mod.Host?.Cursors ?? Mod.Join?.Cursors;
        _draw.Clear();
        if (!Party.InLevel || board == null || cam == null || Board.Instance == null) { Clear(); return; }

        if (Own(cam, now, out float x, out float y, out byte held, out int heldType))
        {
            if (Mod.Host != null) Mod.Host.SendCursor(now, x, y, held, heldType);
            else Mod.Join?.SendCursor(now, x, y, held, heldType);
        }

        float k = 1 - Mathf.Exp(-20f * Time.unscaledDeltaTime); // smooth 15 updates a second into every frame
        foreach (var (id, c) in board.All)
        {
            if (!_shown.TryGetValue(id, out var s))
            {
                _shown[id] = s = new Shown { Pos = new Vector2(c.X, c.Y) };
                Log.Info($"[cursor] showing player {id} ({NameOf(id)})");
            }
            s.Pos = Vector2.Lerp(s.Pos, new Vector2(c.X, c.Y), k);
            if (s.Held != c.Held || s.HeldType != c.HeldType) Hold(s, c.Held, c.HeldType);
            if (s.Ghost != null) s.Ghost.transform.position = new Vector3(s.Pos.x, s.Pos.y, s.Ghost.transform.position.z);
            var sp = cam.WorldToScreenPoint(new Vector3(s.Pos.x, s.Pos.y, 0));
            _draw.Add((new Vector2(sp.x, Screen.height - sp.y), NameOf(id), ColorOf(id)));
        }
        _gone.Clear();
        foreach (var id in _shown.Keys) if (!board.All.ContainsKey(id)) _gone.Add(id);
        foreach (var id in _gone) Remove(id);
    }

    /// <summary>OnGUI: the dots, names and held tools, above everything.</summary>
    public static void Draw()
    {
        if (_draw.Count == 0 || _drawFailed) return;
        try { DrawAll(); }
        catch (Exception e) { _drawFailed = true; Log.Warn($"[cursor] drawing cursors failed, they stay hidden: {e.Message}"); }
    }

    static void DrawAll()
    {
        _label ??= new GUIStyle { fontSize = 19, fontStyle = FontStyle.Bold };
        foreach (var (p, name, color) in _draw)
        {
            GUI.Box(new Rect(p.x - DotSize / 2, p.y - DotSize / 2, DotSize, DotSize), "", Dot(color));
            var at = new Rect(p.x + DotSize / 2 + 4, p.y - 4, 260, 28);
            _label.normal.textColor = Color.black; // a dark outline all round, then the name in the player's color
            for (int dx = -1; dx <= 1; dx++)
                for (int dy = -1; dy <= 1; dy++)
                    if (dx != 0 || dy != 0) GUI.Label(new Rect(at.x + dx * 2, at.y + dy * 2, at.width, at.height), name, _label);
            _label.normal.textColor = Color.Lerp(color, Color.white, 0.55f);
            GUI.Label(at, name, _label);
        }
    }

    static bool Own(Camera cam, double now, out float x, out float y, out byte held, out int heldType)
    {
        x = y = 0; held = CursorHeld.None; heldType = 0;
        if (TestDriver.ScriptedCursor(now, out x, out y, out held, out heldType)) return true;
        var m = Input.mousePosition;
        if (m.x < 0 || m.y < 0 || m.x > Screen.width || m.y > Screen.height) return false; // outside the window: keep the last one
        var w = cam.ScreenToWorldPoint(m);
        if (!float.IsFinite(w.x) || !float.IsFinite(w.y)) return false;
        (x, y) = (w.x, w.y);
        var mouse = Mouse.Instance;
        if (mouse == null) return true;
        if (mouse.thePlantOnGlove != null) { held = CursorHeld.Glove; heldType = (int)mouse.thePlantOnGlove.thePlantType; }
        else if (mouse.theCardOnMouse != null) { held = CursorHeld.Plant; heldType = (int)mouse.theCardOnMouse.thePlantType; }
        else if (mouse.theItemOnMouse is { } item)
        {
            if (item.GetComponent<Shovel>() != null) held = CursorHeld.Shovel;
            else if (item.GetComponent<Glove>() != null) { held = CursorHeld.Glove; heldType = -1; }
            else if (item.GetComponent<Hammer>() != null) held = CursorHeld.Hammer;
        }
        return true;
    }

    /// <summary>What the player now holds: a plant shows as the game's planting preview; a tool as its icon.</summary>
    static void Hold(Shown s, byte held, int heldType)
    {
        if (s.Ghost != null) UnityEngine.Object.Destroy(s.Ghost);
        s.Ghost = null;
        s.Held = held;
        s.HeldType = heldType;
        try
        {
            bool plant = held == CursorHeld.Plant || (held == CursorHeld.Glove && heldType >= 0);
            if (plant && GameAPP.resourcesManager?.plantPreviews is { } previews && previews.ContainsKey((PlantType)heldType))
            {
                s.Ghost = Ghostly(UnityEngine.Object.Instantiate(previews[(PlantType)heldType]));
                s.Ghost.transform.localScale *= PlantScale;
            }
            else if (held == CursorHeld.Shovel) s.Ghost = ToolGhost(IconOf<Shovel>(held));
            else if (held == CursorHeld.Glove) s.Ghost = ToolGhost(IconOf<Glove>(held));
            else if (held == CursorHeld.Hammer) s.Ghost = ToolGhost(IconOf<Hammer>(held));
            if (s.Ghost == null && held is CursorHeld.Shovel or CursorHeld.Glove or CursorHeld.Hammer) ProbeTool(held);
        }
        catch (Exception e) { Log.Warn($"[cursor] could not show what player holds ({held}, {heldType}): {e.Message}"); }
    }

    static GameObject Ghostly(GameObject go)
    {
        go.name = "FusionCoop_CursorGhost";
        foreach (var col in go.GetComponentsInChildren<Collider2D>(true)) col.enabled = false;
        int top = SortingLayer.layers.Length > 0 ? SortingLayer.layers[SortingLayer.layers.Length - 1].id : 0;
        foreach (var r in go.GetComponentsInChildren<SpriteRenderer>(true))
        {
            r.sortingLayerID = top;
            r.sortingOrder = 30000 + Math.Clamp(r.sortingOrder, -100, 100);
            var c = r.color;
            c.a *= GhostAlpha;
            r.color = c;
        }
        return go;
    }

    static readonly HashSet<byte> _probed = new();

    /// <summary>No icon found for a tool: log what this game has by that name (once per tool), to find the right one.</summary>
    static void ProbeTool(byte held)
    {
        if (!_probed.Add(held)) return;
        string key = held == CursorHeld.Shovel ? "hovel" : held == CursorHeld.Glove ? "love" : "ammer";
        var hits = Resources.FindObjectsOfTypeAll<Transform>()
            .Where(t => t.name.Contains(key))
            .Take(15)
            .Select(t =>
            {
                var sr = t.GetComponent<SpriteRenderer>();
                var img = t.GetComponent<UnityEngine.UI.Image>();
                var comps = string.Join(",", t.GetComponents<Component>().Select(c => c.GetIl2CppType().Name));
                return $"{t.name}<{(t.parent != null ? t.parent.name : "-")}> active={t.gameObject.activeInHierarchy} " +
                       $"sr={(sr != null && sr.sprite != null ? sr.sprite.name : "-")} img={(img != null && img.sprite != null ? img.sprite.name : "-")} [{comps}]";
            });
        Log.Info($"[cursor] no icon for tool {held}; candidates: {string.Join(" | ", hits)}");
    }

    /// <summary>A tool's icon as a faded sprite in the world, about a plant's height whatever its own scale.</summary>
    static GameObject? ToolGhost(Sprite? icon)
    {
        if (icon == null) return null;
        var go = new GameObject("tool");
        go.AddComponent<SpriteRenderer>().sprite = icon;
        float h = icon.bounds.size.y;
        if (h > 0) go.transform.localScale = Vector3.one * (ToolHeight / h);
        return Ghostly(go);
    }

    static readonly Dictionary<byte, Sprite> _icons = new();

    /// <summary>
    /// The tool's icon in the tool bank (on 4.1: ShovelBank/Shovel has the "Shovel" image, HammerBank/Hammer/hammer
    /// the "Hammer" one). Those objects can be inactive, so inactive ones are searched too.
    /// </summary>
    static Sprite? IconOf<T>(byte held) where T : Component
    {
        if (_icons.TryGetValue(held, out var known) && known != null) return known;
        foreach (var tool in Resources.FindObjectsOfTypeAll<T>())
        {
            foreach (var img in tool.GetComponentsInChildren<UnityEngine.UI.Image>(true))
                if (img.sprite != null) return _icons[held] = img.sprite;
            foreach (var sr in tool.GetComponentsInChildren<SpriteRenderer>(true))
                if (sr.sprite != null) return _icons[held] = sr.sprite;
        }
        return null;
    }

    static string NameOf(byte id) =>
        Mod.Host?.Lobby.Players.FirstOrDefault(p => p.Id == id)?.Name
        ?? Mod.Join?.Players.FirstOrDefault(p => p.Id == id).Name
        ?? $"Player {id}";

    static Color ColorOf(byte id)
    {
        int c = Mod.Host?.Lobby.Players.FirstOrDefault(p => p.Id == id)?.Color
                ?? Mod.Join?.Players.FirstOrDefault(p => p.Id == id).Color ?? id;
        return Palette[c % Palette.Length];
    }

    /// <summary>The dot of the player with this lobby color.</summary>
    internal static GUIStyle DotStyle(int lobbyColor) => Dot(Palette[lobbyColor % Palette.Length]);

    /// <summary>A round dot with a dark ring, as a box style (one per color).</summary>
    static GUIStyle Dot(Color color)
    {
        int key = color.GetHashCode();
        if (_dots.TryGetValue(key, out var style) && style.normal.background != null) return style;
        const int n = 32;
        var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { hideFlags = HideFlags.HideAndDontSave };
        for (int py = 0; py < n; py++)
            for (int px = 0; px < n; px++)
            {
                float d = Mathf.Sqrt((px - 15.5f) * (px - 15.5f) + (py - 15.5f) * (py - 15.5f));
                t.SetPixel(px, py, d < 11 ? color : d < 15 ? new Color(0, 0, 0, 0.85f) : Color.clear);
            }
        t.Apply();
        style = new GUIStyle();
        style.normal.background = t;
        return _dots[key] = style;
    }

    static void Remove(byte id)
    {
        if (_shown.Remove(id, out var s) && s.Ghost != null) UnityEngine.Object.Destroy(s.Ghost);
    }

    static void Clear()
    {
        foreach (var id in _shown.Keys.ToList()) Remove(id);
    }
}
