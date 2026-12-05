# Translating on-screen Chinese text inside ported PvZ Fusion mods (C# source)

Some community mods draw their own UI (panels, buttons, labels, pop-up messages) with Chinese text written straight in
the source. Translate that text to English in the mod's `.cs` files, then rebuild.

## Translate (only these)
String literals that end up **on screen**: assigned to `.text`, passed to `GUI.Label/Button/Box/Toggle/Window`,
`GUILayout.*`, `MakeText(...)`, `ShowText(...)`, `InGameText...`, tooltip/notice/toast helpers, and strings built for those
(including pieces concatenated or interpolated into them, e.g. `$"冷却 {n} 秒"` -> `$"Cooldown {n} s"`).

## Never change
- Anything not shown to the player: log messages (`Log...`, `MelonLogger`, `Debug.Log`), exception messages.
- Strings used as names or keys: `GameObject.Find("...")`, `transform.Find`, `.name ==`, `Contains("...")` on names,
  animator states/parameters (`Play("...")`, `SetTrigger`, `SetBool`...), asset or prefab names (`GetAsset<...>("...")`,
  `Resources.Load`), file names and paths, config/preference section and key names, dictionary keys, `switch`/`case`
  values, anything compared with `==` or `Equals`.
- When unsure whether a string is only displayed, leave it.
- Code logic, numbers, `{...}` interpolation holes, `\n`, rich-text tags (`<color=...>`, `<b>`, `<size=...>`).

## Style
Short, natural English, as a game UI would say it. Keep it about as compact as the Chinese where it sits in a fixed-size
box (buttons, small labels): abbreviate if needed ("Cooldown 5 s", "Lv 3"). Plant names in PvZ style (Peashooter,
Wall-nut, Gatling Pea, Ultimate ..., Super ...). Chinese punctuation becomes English punctuation.

## Rules
- Edit only `.cs` files inside the mod folders you were given. Never edit `MelonEntry.cs` or the `.csproj`.
- After editing a mod, build it: `dotnet build "<mod folder>/<Mod>.csproj" -c Release -clp:ErrorsOnly` (the .csproj in
  the mod folder has the same name as the folder). It must build with 0 errors.
- Don't run the game or anything else; don't download anything.

Final answer: one line per mod: `<Mod>: <n> strings translated, builds OK` (or what went wrong).
