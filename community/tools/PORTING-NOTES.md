# Porting notes: BepInEx mods for PvZ Fusion 4.0.5 -> MelonLoader on PvZ Fusion 4.2

How a mod gets here: decompile it (`decompile-one.sh`), run `port.py` (machine rewrite: CustomizeLib.MelonLoader or
MengxiLib, `using Il2Cpp;`, MelonLoader entry in `MelonEntry.cs`, auto-fixers), then fix what is left by hand: the real
4.0.5 -> 4.2 differences below. port.py writes them to `errors.txt` in the mod's folder. These notes were written as
instructions for helper agents that fixed the leftovers; they are the checklist for doing it by hand too.

Paths below are relative to the repo. CustomizeLib mods live in `community/mods-customizelib/<Mod>/`, MengxiLib mods in
`community/mods-mengxilib/<Mod>/`. Build one: `dotnet build community/mods-customizelib/<Mod>/<Mod>.csproj -c Release -clp:ErrorsOnly`
(the asset bundles must be restored first: docs/HANDOFF.md).

## Rules
- Edit only files inside the mod's folder. Never edit `MelonEntry.cs` or the `.csproj`.
- Keep the mod's behaviour. Change only what 4.2 needs. Do not delete features to make it compile,
  unless the notes below say the 4.0.5 feature no longer exists; then say so in your report.
- Never run the game or any program from the mod. Never download anything.
- If a fix needs something the game or CustomizeLib.MelonLoader doesn't have (see "Give up" below), stop and report it.

## Reference material
- 4.2 type list (every type, nested as Outer+Inner): `community/tools/data/types42.txt`
- Any 4.2 game class: `ilspycmd -t Il2Cpp.<Class> "<4.2 game>/MelonLoader/Il2CppAssemblies/Assembly-CSharp.dll"`
  (4.0.5: the same against a 4.0.5 install's interop assemblies). Compare both when a member is missing: that is how
  BoardAction.SetDoom, CreateParticle, ParticleManager, SquashPumpkin and BoardEntity below were worked out.
- CustomizeLib.MelonLoader source (what the mods build against): https://github.com/Hubtech280/CustomizeLib.Melonloader
- The BepInEx CustomizeLib the mods were written for: decompile `CustomizeLib.BepInEx.dll` from the 4.0.5 Mods Only pack.

## Known 4.0.5 -> 4.2 changes
- `BoardAction.SetDoom`:
  - 4.0.5: `SetDoom(int col, int row, bool setPit, bool iceDoom = false, Vector2 position = default, int damage = 1800, int effect = 0, Il2CppSystem.Action<Zombie> action = null, bool existParticle = true, PlantType fromType = Nothing, int id = 25)`
  - 4.2:   `SetDoom(int col, int row, bool setPit, Vector2 position = default, int damage = 1800, List<DoomEffect> effects = null, bool existParticle = true, PlantType fromType = Nothing, ParticleType particleType = ParticleType.Doom)`
  - Map: drop `iceDoom` and `effect`; `action` has no direct equivalent (pass `null` for effects; if the old call passed a real action
    or iceDoom = true, note it in the report); old `id` (int particle id) -> `(ParticleType)id`.
- `CreateParticle` (static class) is gone in 4.2. Use `ParticleManager.Instance.SetParticle(ParticleType type, Vector2 position, int layerRow = 11, bool lim = true, float scale = 0f)`.
  Old `CreateParticle.SetParticle(int type, Vector3 pos, int row, bool setLayer)` returned a GameObject; the new one returns a
  `Particle` (a component: use `.gameObject` where a GameObject is needed). Pass `(ParticleType)type`, `(Vector2)pos`, `row`.
- `BoardEntity.plantArray` -> `BoardEntity.plants`.
- Nested in 4.2: `Zombie.ZombieColor`, `Zombie.KnockBackReason`, `Plant.DieReason`, `Board.BoardTag`, `PlantDataManager.PlantData`,
  `ZombieDataManager.ZombieData`. `BgType` exists only as `TravelBuffOptionButton.BgType` / `TravelStoreWindow.BgType`.
- `SquashPumpkin` was rebuilt in 4.2: fields `littleSquash`, `squashPrefab_*`, `Squash` are gone (it has `summoner`, `hasSquashPot`).
  Code that depends on them can't be ported by renaming: give up (report "SquashPumpkin rework").
- `int` -> enum (`BoxType`, `BulletType`, ...): add an explicit cast.
- `Vector2?`/`float?` -> `Il2CppSystem.Nullable<T>`: `new Il2CppSystem.Nullable<Vector2>(value)` (or pass `default` for null).
- `CustomizeLib.MelonLoader.ID` -> another enum (e.g. `ZombieTimer`): `(ZombieTimer)(int)id`.
- Decompiler leftovers: `X.op_Implicit(y)` -> `(X)(y)`; `Il2CppArrayBase<T>.op_Implicit(arr)` -> `arr.ToArray()` or keep the
  Il2Cpp array; `KeyValuePair<,>`/`Dictionary<,>`/`ValueTuple<,>` ambiguous -> use `Il2CppSystem.Collections.Generic.` when the
  value comes from a game (Il2Cpp) collection, `System.Collections.Generic.` for the mod's own collections.

## Give up (report, don't hack) when
- The mod needs `BuffConfig` (missing from CustomizeLib.MelonLoader).
- The mod depends on removed game classes with no 4.2 equivalent: `Radiation`, `DoomType`, `GameInfo`, `Doom`, the old `SquashPumpkin` fields.
- More than ~40 errors remain after the easy fixes.

## MengxiLib mods (`community/mods-mengxilib/<Mod>/`)
These were written for MengxiLib (a CustomizeLib fork). They now build against `MengxiLib.MelonLoader`
(namespace `MengxiLib.MelonLoader`, ported source: `community/MengxiLib/`) and CustomizeLib.MelonLoader.
Build one: `dotnet build community/mods-mengxilib/<Mod>/<Mod>.csproj -c Release -clp:ErrorsOnly`.
Never run port.py on a mod that is already here (it deletes and regenerates the mod folder). For the original 4.0.5 code,
decompile the mod's DLL from the Mods Only pack (decompile-one.sh).
Already done automatically, don't redo: `CreateParticle.SetParticle` -> `global::MengxiLib.MelonLoader.ParticleBridge.Spawn/SpawnLegacy`
(they return a GameObject), old 11-argument `SetDoom` -> 4.2 via `DoomCompat.Effects(iceDoom, action)`, `GameAPP.particlePrefab[id]`
-> `GameAPP.resourcesManager.particlePrefabs[ParticleManager.GetLegacyType(id)]`, `plantArray` -> `plants`.
- `GameAPP.particlePrefab` used without an index (e.g. `.Length`, assignment): 4.2 keeps prefabs only in
  `GameAPP.resourcesManager.particlePrefabs` (a Dictionary<ParticleType, GameObject>).
- `Bullet.Update()` no longer exists in 4.2 (movement is in `FixedUpdate`): in a Bullet subclass make `public override void Update()`
  a plain `public void Update()` (Unity still calls it) and delete `base.Update();` calls in it.
- `StartCoroutine(someIEnumerator)` (System IEnumerator) -> `MelonCoroutines.Start(someIEnumerator)` (returns object);
  a matching `StopCoroutine(x)` -> `MelonCoroutines.Stop(x)`; a field of type `Coroutine` that stores it becomes `object`.
- BepInEx `BasePlugin.AddComponent<T>()` / bare `AddComponent<T>()` in the plugin class: `if (!ClassInjector.IsTypeRegisteredInIl2Cpp<T>())
  ClassInjector.RegisterTypeInIl2Cpp<T>(); var go = new GameObject(typeof(T).Name); Object.DontDestroyOnLoad(go); go.hideFlags = HideFlags.HideAndDontSave; go.AddComponent<T>();`
  (`using Il2CppInterop.Runtime.Injection;`).
- BepInEx config: `Config.Bind(section, key, defaultValue, description)` returning `ConfigEntry<T>` ->
  `MelonPreferences.CreateCategory(section).CreateEntry(key, defaultValue, description: description)` returning
  `MelonPreferences_Entry<T>` (`.Value` works the same). Make a category once per section name.
- Decompiler leftovers: `Nullable x` (type argument lost) -> `T?` with the right T from how it is used; `_003F` in a generic argument
  is a lost type: work out the real type from the usage or from `decomp2/<Mod>/`; enum compared with int -> cast `(int)`.
- A missing type name that 4.2 nests (e.g. `Status`): look for `+Status` in `types42.txt` and pick the owner that fits.
- MengxiLib's `BuffBgType` converts to/from `TravelBuffOptionButton.BgType` and `TravelStoreWindow.BgType`.
- `Radiation`, `DoomType`, `Doom` (static doom helper) are gone: give up.

## Report (one line per mod)
`<Mod>: OK` or `<Mod>: GAVE UP - <reason>`, plus one short line on anything whose behaviour changed (e.g. "SetDoom action dropped").
