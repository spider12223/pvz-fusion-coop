using System.Collections.Generic;
using Il2Cpp;
using Il2CppTMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FusionCoop.UI;

/// <summary>
/// The "Multiplayer" sign: the small empty plank under "If this is not you, click here" in the main menu
/// (MainMenu(Clone)/Nameboard2 on 4.1, the same spot FusionMP uses) gets the label and opens the panel.
/// If the plank is missing, a plain Multiplayer button in the corner does the same.
/// </summary>
internal static class MenuSign
{
    const string Label = "FusionCoop_Multiplayer";
    static MainMenu? _menu;
    static RectTransform? _plank;
    static Image? _image;
    static double _nextLook;
    static bool _warned;
    static readonly List<Collider2D> _blocked = new();

    /// <summary>The main menu is on screen.</summary>
    public static bool MenuUp => _menu != null;
    /// <summary>The menu is up but has no plank for the sign: the panel draws a corner button instead.</summary>
    public static bool NeedsFallback { get; private set; }

    public static void Tick(double now)
    {
        if (_menu == null)
        {
            _plank = null;
            _blocked.Clear(); // they went with the menu
            if (now < _nextLook) return;
            _nextLook = now + 0.5;
            _menu = UnityEngine.Object.FindObjectOfType<MainMenu>();
            if (_menu == null) { NeedsFallback = false; return; }
            Install();
        }
        if (_plank == null || _image == null) return;
        bool over = !MultiplayerPanel.IsOpen && RectTransformUtility.RectangleContainsScreenPoint(_plank, Input.mousePosition, Camera.main);
        _image.color = over ? new Color(1f, 0.95f, 0.7f) : Color.white;
        if (over && Input.GetMouseButtonUp(0)) MultiplayerPanel.Open();
    }

    static void Install()
    {
        var plank = _menu!.transform.Find("Nameboard2");
        var name = _menu.transform.Find("Playername");
        if (plank == null || name == null)
        {
            NeedsFallback = true;
            if (!_warned) { _warned = true; Log.Warn("[ui] main menu has no Nameboard2/Playername: using a corner Multiplayer button"); }
            return;
        }
        NeedsFallback = false;
        _plank = plank.GetComponent<RectTransform>();
        _image = plank.GetComponent<Image>();
        if (plank.Find(Label) != null) return;

        plank.localScale = Vector3.one * 1.6f; // the plank is small; the word must be readable
        var go = UnityEngine.Object.Instantiate(name.gameObject, plank, false);
        go.name = Label;
        var text = go.GetComponent<TMP_Text>();
        text.text = "Multiplayer";
        text.enableWordWrapping = false;
        text.enableAutoSizing = true;
        text.fontSizeMin = 8;
        text.fontSizeMax = 24;
        text.alignment = TextAlignmentOptions.Center;
        text.raycastTarget = false;
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.offsetMin = new Vector2(5, 3);
        rt.offsetMax = new Vector2(-5, -3);
        rt.localScale = Vector3.one;
        rt.localRotation = Quaternion.identity;
        go.SetActive(true);
        Log.Info("[ui] Multiplayer sign installed");
    }

    /// <summary>While the panel is open, the menu's own buttons (clicked through their colliders) don't react.</summary>
    public static void BlockMenu(bool block)
    {
        if (block && _menu != null && _blocked.Count == 0)
        {
            foreach (var c in _menu.GetComponentsInChildren<Collider2D>())
                if (c.enabled) { c.enabled = false; _blocked.Add(c); }
        }
        else if (!block)
        {
            foreach (var c in _blocked) if (c != null) c.enabled = true;
            _blocked.Clear();
        }
    }
}
