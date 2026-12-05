# Visuals, effects, audio-visual events and UI: sync inventory

Source: decompiled proxies at `C:\Users\admin\AppData\Local\Temp\claude\s\671517941305\scratchpad\survey\src41\` (paths below are relative to that root, `Il2Cpp/...` unless stated, line numbers from the proxy files).
Caller and callee data: MelonLoader xref cache (`C:\Games\PvZF41\MelonLoader\Il2CppAssemblies\MethodXrefScanCache.db`), read with `scratchpad\tools\xref.py`. Usage: `python -I xref.py methods.tsv <Il2CppAssemblies dir> Type.Method ...`, or `... --rev Name ...` for "who calls X". Counts in brackets are real call sites from that cache, not from the proxy `[CallerCount]` attribute alone.

Already synced and skipped (per task): plant, zombie and bullet existence and positions, health numbers, death reasons, animator state, explosion actions, game speed, sun total. Waves, flags, fog, light, stats and mowers are covered in `board.md`; status effect logic is covered in `zombies.md`. This file covers only what is shown or heard.

## 0. Assumptions this file relies on

- A joiner runs the same visual classes as the host (InGameUI, CardUI, LevelProgress, ParticleManager, GameAPP.PlaySound and so on) but does not run host-only gameplay code. Anything that happens inside a gameplay callback on the host (`Bullet_*.HitZombie`, `Zombie.TakeDamage`, `BoardSpawner.SummonZombies`) therefore has no visual or audio on the joiner unless a host event replays it. **Verify** this with the mod's current design before implementing; if a joiner does run a hit callback, its effects will double up.
- "Cosmetic-ok locally" means the effect can differ in detail (pitch, jitter, phase) without the game state differing.
- Per-client options (`GameConfig`, section 15) change what is shown. Each client must honor its own options, while the event that drives the effect must come from the host.
- Property getters on `GameConfig` have no xref callers in the cache (they are inlined or have no static call sites). Where a getter is named below, the reader sites are **unverified**. Confirm with a runtime postfix.

## 1. Particles

### 1.1 What exists

- `ParticleManager` (`Il2Cpp/ParticleManager.cs:14`), singleton `ParticleManager.Instance` (line 131).
  - `Particle SetParticle(ParticleType particleType, Vector2 position, int layerRow = 11, bool lim = true, float scale = 0f)` (line 191). **437 call sites** (399 distinct bodies).
  - `CreateParticle(ParticleType)` (private), `GetParticle`, `ReleaseParticle`, `DestoryParticle` (pool management, lines 233-257). `GetParticleLayerName(int row)` (line 208, static) maps a row to a sorting layer name.
  - Pool state: static `particleLayerNames` and an object pool.
- `ParticleType` (`Il2Cpp/ParticleType.cs`), 172 members. Hit and death bursts are named `*Splat`, `BombCloud*`, `Fume*`, `Melon*`, `Butter*`, `Doom*`, `Ice*`, `Fire*`, `Shield*`, `Pow`, `ShockWave`, `Perfect`/`Great`/`Good` (rating text), and `Lava*`/`Lightning*`. Examples: `PeaSplat`, `IceDoomSplat`, `MelonSplat_fire`, `BombCloud_white_poison`.
- `CreateParticle` (`Il2Cpp/CreateParticle.cs`), a second, older spawner:
  - `static GameObject SetParticle(int theParticleType, Vector3 position, int row, bool setLayer = true)` (line 51). **239 call sites** (219 distinct bodies).
  - `static void SetLayer(GameObject obj, int row)` (line 78), `static string GetParticleLayerName(int row)` (line 66).
- `Garden.SetParticle(ParticleType, Vector2)` (`Il2Cpp/Garden.cs:957`) and `ObsidianImpZombie.SetParticle()` (line 67): local to garden and one zombie.
- `PlantFireEffect.OnUpdate` (`Il2Cpp/PlantFireEffect.cs`): per-frame, calls `ParticleManager.SetParticle`, `Plant.FlashOnce`, `GameAPP.PlaySound`, `Bullet.Die`, and `UnityEngine.Random.RandomRangeInt`. It is a status effect ticking on each client.
- `FreezeEffect.OnRemove` (`Il2Cpp/FreezeEffect.cs`) and `PortalEffect.OnStart` (`Il2Cpp/PortalEffect.cs`) also spawn particles. `KelpEffect.OnStart`, `ButterEffect.OnStart` and `ColdEffect.OnStart` spawn sprites or play sounds.

### 1.2 Triggers (callers)

- Bullet hits: `Bullet_*.HitZombie`, `Bullet_*.HitLand`, `Bullet.JumpLand` (for example `Bullet_butter.HitLand`, `Bullet_cabbage.HitZombie`, `Bullet_doom_throw.Explode`). Most of the 437 and 239 sites are here.
- Explosions and deaths: `BoardAction.*` (shake and burst helpers), `FruitObject.SliceEvent`, `LoonManager.GetLoon`.
- Status effects listed above.
- Board points: `Board.GetPoint` (25 call sites, mostly travel and invest buffs) calls `CreateItem`-style effects through `FruitNinjaMenu` and `PlaySound`. `Board.ShowPointEffect` has 0 callers in the cache.

### 1.3 Why it can differ

- Triggered by host-side hit and death code, so a joiner shows nothing unless the event is replayed.
- `PlantFireEffect.OnUpdate` picks random targets and random offsets (`Random.RandomRangeInt`). Two clients produce different fire bursts for the same plant.
- `ParticleManager` pooling: a joiner's pool state is independent, so the same particle can come out a different count or layer.

### 1.4 Proposed sync

- **Event `Fx(kind, particleType, x, y, row, scale, seed?)` from the host** for every gameplay-coupled burst (hits, death, explosion, status start and end). The joiner calls `ParticleManager.SetParticle` with the same arguments. Pass `layerRow` explicitly; do not rely on the default `11`.
- **Cosmetic-ok locally**: ambient particles and anything with no gameplay meaning (ambient fume loops, `PlantFireEffect` jitter).
- `PlantFireEffect.OnUpdate`'s damage and bullet removal are gameplay. Check them against `plants.md`, not here.

**Priority: HIGH** for the hit and death bursts (they are how a player sees that a hit landed). **MEDIUM** for status-start and status-end bursts. **LOW** for ambient particles.

## 2. Screen shake and camera

- `ScreenShake.TriggerShake(float duration = 0.15f)` (`Il2Cpp/ScreenShake.cs:135`, static). **64 call sites** (63 distinct bodies). Examples from the cache: `Bullet_cannon.HitLand`, `BilliardBall.OnTriggerEnter2D`, `BrickBall.OnCollisionEnter2D`, `BoardAction.CreateFireLine`, `BoardAction.CreateCherryExplode`, `BoardAction.SetDoom`, `BigStar.Crash`, `BlackHole.AnimDesotry`, `SubMelon.Die`, `DeathMine.Explode`, `PotatoMine.Explode`, `TorchMine.DieEvent`, `CherryNut.DieEvent`, `IceMine.OnTriggerStay2D`, `DoomPuff.Explode`, `PetGargantuar.AnimAttack`, `SolarBomb.Update`, `LavaEnvironment._LavaExplode`.
- `ScreenShake.CheckShake()` (line 124, static, 2 callers: `ScreenShake.Update` and `TriggerShake`). This is where the per-client option is checked.
- `ScreenShake.shakeDuration` (line 43), `shakeMagnitude` (line 57), `originalPosition` (line 29): static, global to the camera.
- `ScreenShine.StartEmit` (`Il2Cpp/ScreenShine.cs:79`, 1 caller: `Board+_TempAddLightLevel`) and `EndEmit` (3 callers: `Board+_TempAddLightLevel`, `Board.Die`). A screen-light flash tied to a temporary light level.
- `CameraManager.Update` (`Il2Cpp/CameraManager.cs`): per-frame camera follow. The cache folds it into a shared body; do not patch.
- `InitBoard.RightMoveCamera` / `LeftMoveCamera` (intro pan, called from `InitBoard+_StartInit_d__15.MoveNext`, `Il2Cpp/InitBoard.cs:2239`).
- `GameConfig.cameraSize` (`Il2Cpp/GameConfig.cs:130`, float, per-client zoom). `InGameUI.OnCameraScaleButtonClick` (local).

### 2.1 Why it can differ

- `TriggerShake` is a static global. It is called from host code, so a joiner shakes only if the event reaches it.
- `disableScreenShake` (`GameConfig.cs:442`) is per-client. A host shake, relayed correctly, is still skipped on a client that turned it off. That is intended, but it means shake state must never feed back into game state.
- `cameraSize` changes how much of the lawn is visible. Gameplay uses world coordinates (for example zombie spawn at `x = 9.9f` in `CreateZombie.SetZombie`), so it does not change game state. It does change what a player can see.

### 2.2 Proposed sync

- **Event `Shake(duration)`** emitted by the host wherever it calls `TriggerShake`. The joiner calls `TriggerShake` itself, and `CheckShake` respects its own `disableScreenShake`.
- `ScreenShine` follows `Board` light state, which belongs in `board.md` section 12.
- Camera position, zoom and intro pan: cosmetic-ok locally.

**Priority: MEDIUM** for `Shake` events (big impact on feel, easy to send). **LOW** for camera and intro pan.

## 3. Flashes and tints

- `Plant.FlashOnce()` (`Il2Cpp/Plant.cs:4160`). **107 call sites** (91 distinct bodies). Called from bullet hit code (`Bullet.Rebound`, `Bullet.CheckPlant`, `Bullet_hypnoPe*.HitPlant`, `Bullet_ironPea.HitPlant`), from `PlantFireEffect.OnUpdate`, and from `TravelRoguePlant.Synchronize`.
- `Plant.FlashUpdate()` (line 4295, per frame), `Plant.SetBrightness(float)` (line 4283, virtual), `Plant.isFlashing` (line 3093, state).
- `Zombie.FlashUpdate()` (`Il2Cpp/Zombie.cs:4160`), `Zombie.SetBrightness(float)` (line 4171).
- `Zombie.UpdateColor(ZombieColor)` (line 4425, virtual; 1 caller `UltimateEndoflameZombie.UpdateColor`), `Zombie.GetColor(ZombieColor)` (line 4450), `Zombie.GetMixColor(List<Color>)` (line 4437). Status tints on zombies follow the `ZombieColor` enum.
- `Plant.SetColor(Color)` (line 3883, virtual; 1 caller `UmbrellaSquash.SetColor`).
- `Plant.SetWheat()` (line 4400; 1 caller `Plant.WheatUpdate`). Changes the material to a wheat look. **Depends on `GameConfig.wheatColor` (`GameConfig.cs:299`), a per-client option.**
- `FlashEffect` (`Il2Cpp/FlashEffect.cs`): generic sprite brightness flash on a list of `SpriteRenderer`s. Constructor `FlashEffect(List<SpriteRenderer>)` at line 71, 8 callers (`Grave.Start`, `Player.Start`, `RuleLine.Awake`, and others). `SetBrightness` (1 caller, `FlashEffect.OnFixedUpdate`). Used for graves and rule lines.
- `GridItem.Flash(float b)` (`Il2Cpp/GridItem.cs:252`), `GridItem.FlashUpdate()` (line 241): board-cell tint.
- Mine warnings: `PotatoMine.OnFlash()` (`PotatoMine.cs:188`, virtual), `IceMine.OnFlash()` (`IceMine.cs:527`), `KelpMine_water.FlashLight()` (`KelpMine_water.cs:296`), `Bucket.Flash()` (`Bucket.cs:570`), `Brain.FlashOnce()` (`Brain.cs:464`). Blink timers for armed mines.
- Per-client options: `GameConfig.distablexplodeFlash` (`GameConfig.cs:325`, explosion flash), `GameConfig.disableSolarStarEffect` (`GameConfig.cs:338`).

### 3.1 Why it can differ

- The flash is driven by local per-frame timers (`FlashUpdate`), so the phase of a flash on a joiner is independent of the host.
- `FlashOnce` is only called by host hit code, so a joiner shows no hit flash without an event.
- `wheatColor`, `distablexplodeFlash` and `disableSolarStarEffect` are per-client and change the look.

### 3.2 Proposed sync

- Hit flash: the host's `Fx`/`Hit` event (section 1.4) calls `FlashOnce` on the joiner.
- Status tints (`UpdateColor`, `SetColor`): follow from the synced status (zombies.md section 1).
- Mine warnings: send the armed state from the host; blink phase is cosmetic-ok locally.
- Option-driven looks: cosmetic-ok locally.

**Priority: HIGH** for hit flash (the main feedback on a hit). **MEDIUM** for status tints (follows status sync). **LOW** for graves, rule lines, grid tints, option-driven looks.

## 4. Shadows

- `Bullet.shadow` (`Il2Cpp/Bullet.cs:371`, property of type `Transform`). Set in code; `BulletMovement.ShadowUpdate()` (`Il2Cpp/BulletMovement.cs:84`, virtual; overridden by `MoveWay_free`, `MoveWay_right2`, `MoveWay_sin`, `MoveWay_smoothTrack`, `MoveWay_stable`, `MoveWay_superGatling`, `MoveWay_track`). Runs per frame from the bullet's own position.
- `BaseBulletMovement.SetShadowBelowBullet(float offsetY = -0.7f)` (`Il2Cpp/BaseBulletMovement.cs:24`). Sets the shadow offset.
- Plant and zombie shadows are not in the code (no `Plant` or `Zombie` member named `shadow`). They are prefab children. They follow the entity transform.
- Other shadow members: `LittleSquash.shadow` (`LittleSquash.cs:97`), `PuffSquash.shadow` (`PuffSquash.cs:54`), `IFVWingman.shadow` (`IFVWingman.cs:131`), `ImpZombie.realShadow` (`ImpZombie.cs:436`), `GoldSquash.isShadowClone` (`GoldSquash.cs:294`), `GoldSquash.shadowClones` (line 320), `UltimateFootballDrownBoss.shadowSprites` (line 2293).
- UI shadows: `TheCard.shadow` (`TheCard.cs:133`), `PropCard.shadow` (`PropCard.cs:134`), `GardenCard.shadow` (`GardenCard.cs:79`), `DroppedTreasureCard.shadow` (`DroppedTreasureCard.cs:61`). Local UI.
- `LightShadowManager` (`Il2Cpp/LightShadowManager.cs:10`): `Update` (0 callers, Unity), `SwitchWorld()` (calls `Board.SmoothlyChangeMap`). Light world switch; see `board.md` section 12.
- `Board.lightShadow` (`Board.cs:554`, a `BoardTag` bit).

### 4.1 Why it can differ

- Bullet and entity shadows follow positions that are already synced, so they follow automatically.
- `ImpZombie.realShadow` and the squash shadows toggle on jump or state. Those toggles are local, so a joiner can show a shadow the host has not drawn.

### 4.2 Proposed sync

- Positions: follow automatically (already synced).
- Jump and state-driven shadow toggles (`LittleSquash`, `PuffSquash`, `IFVWingman`, `ImpZombie`): follow the synced state that drives the jump (zombies.md section 2.7 for jumps).
- UI shadows: cosmetic-ok locally.

**Priority: LOW** for bullet and entity shadows (follows automatically). **MEDIUM** for the squash and imp shadow toggles (only visible when the state differs).

## 5. Damage numbers and health text

### 5.1 Damage numbers (the main gap)

- `DamageReporter.Report(PlantType thePlantType, long damage, Vector2 position, Nullable<Color> color = null)` (`Il2Cpp/DamageReporter.cs:264`). **7 call sites** (5 distinct bodies): `Zombie.TakeDamage`, `Zombie.Charred`, `Zombie.ForceCarred`, `Bullet_lunarEssence.HitLand`, `BaseBuff1AdvBuff...OnZombieTakeDamage`.
- Inside `Report`: calls `NumberPopManager.get_Instance` and `NumberPopManager.SetPopUp`, and also `Plant.ModifyDamage`, `Lawnf.TravelInvest`, `Lawnf.TravelAdvanced`, `DamageReporter.StealHealth`. **So `Report` is gameplay as well as visual.**
- `NumberPopManager.SetPopUp(Board board, Vector2 position, string text, Color color, MoveType moveType = Default)` (`Il2Cpp/NumberPopManager.cs:448`). **3 call sites**: `DamageReporter.Report`, `MiniPet.GetExperience`, `PetGargantuar.AnimAttack`. Uses `ObjectPool<NumberPop>` and `UnityEngine.Random.Range` for position jitter.
- `NumberPopManager` also has `DefaultUpdate(Board, NumberPop)` (async, `_DefaultUpdate_d__1`), `CreatePop()`, `GetBullet`/`ReleaseBullet`/`DestoryBullet`.
- `DamageReporter.GetDamage(PlantType)` (line 279, 3 callers), `DamageReporter.StealHealth(float)` (line 304).
- `GameConfig.damagePop` (`GameConfig.cs:455`, per-client toggle for the numbers).

**Why it differs:** a joiner never computes the damage, so it has no number to show. Even if the host's number is sent, the position jitter from `Random.Range` differs per client, which is cosmetic.

**Proposed sync:** event `DamagePop(value: long, plantType, x, y, colorRGBA, moveType)` from the host inside `DamageReporter.Report`. Each client calls `SetPopUp` only if its own `damagePop` is on. Jitter is cosmetic-ok locally.

**Priority: HIGH.** Without this the joiner sees no damage numbers at all.

### 5.2 Bullet damage label

- `Board.showBulletDamage` (`Board.cs:3708`, per board) and `GameConfig.showBulletDamage` (`GameConfig.cs:429`, per client).
- `DamageHUD` (`Il2Cpp/DamageHUD.cs:11`): `Bullet follow` (line 25), `TextMeshProUGUI text` (line 40), `Awake` (69), `Update` (80), `PositionUpdate` (91). It follows one bullet and shows its damage text. Its constructor has 118 folded callers (a prefab component).

**Proposed sync:** the `DamagePop` event covers the value; the label follows the bullet position (already synced) and the damage value comes from the event.

**Priority: MEDIUM.**

### 5.3 Health text and bars

- `Plant.InitText()` (`Il2Cpp/Plant.cs:3967`, 0 callers), `Plant.UpdateText()` (line 3989, virtual; overridden by `WaterShulk`, `WaterBamboo`, `WaterSpruce`). Calls `HealthSlider.set_HealthValue`, `set_ShieldValue` and `UpdateText`.
- `Zombie.UpdateHealthText()` (`Il2Cpp/Zombie.cs:4988`, virtual, 0 callers). Calls `String.Format` and `String.Concat`.
- `Board.ShowPlantHealth()` (`Board.cs:4825`) and `Board.ShowZombieHealth()`: toggled by key (`Board.Update` uses `Input.GetKeyDownInt`) and by `InGameUI.OnShowPlantHealthButtonClick` and `OnShowZombieHealthButtonClick`. Local UI toggles.
- `GameConfig.enableBossHealthSlider` (`GameConfig.cs:234`), `GameConfig.disableHealthToData` (`GameConfig.cs:416`).

**Why it differs:** the displayed numbers come from synced health, so they match. Whether they are visible is a per-client toggle.

**Priority: LOW** (follows synced health; toggles are local).

## 6. Sounds and music

### 6.1 Sound entry points

- `GameAPP.PlaySound(SoundType soundType, float theVolume = 0.5f, float pitch = 1f)` (`Il2Cpp/GameAPP.cs:1490`). **159 call sites** (143 distinct bodies).
- `GameAPP.PlaySound(int theSoundID, float theVolume = 0.5f, float pitch = 1f)` (`Il2Cpp/GameAPP.cs:1503`). **1153 call sites** (1073 distinct bodies). This is the main one.
- `GameAPP._PlaySound_d__71` (state machine) calls `SoundManager.GetSoundPitch(int, float)` (`Il2Cpp/SoundManager.cs:390`), `SoundManager.GetSoundStartTime(int)` and `SoundManager.PlaySound(AudioClip, ...)` (`SoundManager.cs:415`).
- `SoundType` (`Il2Cpp/SoundType.cs`): `ReadySetPlant = 31` (line 38), plus the others.
- `ButtonSoundType` (`Il2Cpp/ButtonSoundType.cs`): UI button sounds.

### 6.2 Gameplay sounds

- Bullets: `Bullet_*.HitZombie` / `HitLand` (for example `Bullet_butter.HitLand`, `Bullet_pea_chomper.HitZombie`, `Bullet_poisonSpark.HitLand`). Hits, bounces and land sounds.
- Zombie hits: `Zombie.BodyTakeDamage` (`Il2Cpp/Zombie.cs:3948`) calls `GameAPP.PlaySound`.
- Board: `Board.NewZombieUpdate` (`Il2Cpp/Board.cs:5142`) plays a sound on huge waves and wave spawns; `Board.GetPoint` plays one; `Board.EnterNextRound`, `Board.CreateSolar`, `Board.CreateLunar`.
- Mower: `Mower.MoveWaterUpdate`, `Mower.StartMove`, `SolarMower.AnimShoot`.
- Status effects: `ColdEffect.OnStart`, `KelpEffect.OnStart`, and others (see section 1.1 list).
- Shovel: `Shovel.OnClick` and `Shovel.Use` (`Il2Cpp/Shovel.cs:209`) call `GameAPP.PlaySound`.
- Prize: `PrizeMgr.Clicked` (`Il2Cpp/PrizeMgr.cs:747`) calls `GameAPP.PlaySound`.
- Lose: `UIMgr.EnterLoseMenu` (`Il2Cpp/UIMgr.cs:307`) calls `GameAPP.PlaySound`.

### 6.3 Why it can differ

- Sounds are triggered by host hit and effect code, so a joiner is silent for those events unless they are replayed.
- **Pitch is random per client.** `SoundManager.GetSoundPitch` calls `UnityEngine.Random.Range` (1 caller). Two clients get different pitches for the same sound.
- Volume: `GameConfig.gameSoundVolume` (`GameConfig.cs:182`) and `gameMusicVolume` (`GameConfig.cs:169`) are per client.
- `GameConfig.ra2Sound` (`GameConfig.cs:377`): the name suggests a sound-set switch. Unverified.

### 6.4 Proposed sync

- **Event `Sfx(soundId, x, y, pitchSeed?)`** from the host for every gameplay-coupled sound. The joiner calls `GameAPP.PlaySound(id, volume, pitch)` with its own volume. Pitch can be cosmetic-ok locally (set `pitch` to 1 on joiners for consistency, or send the host's pitch).
- UI sounds (`ButtonSoundType`, menus, almanac): cosmetic-ok locally.
- Pass the sound id through the same event as the visual it accompanies (section 1.4), so the two stay in step.

**Priority: HIGH** for hit and death sounds (the joiner has no audio feedback without them). **MEDIUM** for status and board sounds. **LOW** for pitch randomness and UI sounds.

### 6.5 Music

- `MusicUpdater.MusicUpdate()` (`Il2Cpp/MusicUpdater.cs:159`, called from `GameAPP.Update`): calls `DayMusicUpdate` and `NightMusicUpdate` (lines after 159). Uses `Time.get_time` and `Time.get_unscaledDeltaTime`. **A local clock**, not board state. Day and night loops and drum timing drift per client.
- `GameAPP.PlayMusic` (36 call sites): `InitBoard+_StartInit_d__15.MoveNext`, `UIMgr.EnterGame`, `UIMgr.EnterMainMenu`, `UIMgr.EnterTravelGame`, `PrizeMgr.GoBack`, and others.
- `PreludeMusic` (`Il2Cpp/PreludeMusic.cs`): `Awake`, `OnActive`, `MoveNext` (coroutine), `PreludeOver`.
- `SoundManager.TryGetMusicDrum` (called from `GameAPP.PlayMusic`).

**Proposed sync:** music is cosmetic-ok locally, but the day or night switch and the level music should follow the host's `Board` state. Send `MusicState(isNight, drumOn)` on change.

**Priority: LOW** (cosmetic, but a visible mismatch on day and night transitions). **MEDIUM** if `board.md` section 12 (map and light switch) is synced.

## 7. Ready Set Plant intro

- `InitBoard.StartInit()` (`Il2Cpp/InitBoard.cs:2239`) is an async state machine (`InitBoard+_StartInit_d__15.MoveNext`). Its callees (from the cache): `InitBoard.InitZombieFromList`, `InitBoard.AddCard`, `InitBoard.RightMoveCamera`, `InitBoard.LeftMoveCamera`, `InitBoard.ShowSeedBank`, `InitBoard.ShowBottom`, `InitBoard.WaitPlayerSelect`, `InitBoard.InitMower`, `ShootingAlmanacSelectionHint.Create`, `FogMgr.MoveFog`, `CreateZombie.SetZombie`, `Lawnf.SetZombieHealth`, **`GameAPP.PlaySound`** (the Ready Set Plant sound), `GameAPP.PlayMusic`, `Resources.Load` and `Object.Instantiate`.
- `InitBoard.ready` (`InitBoard.cs:2013`, bool): the "player may start" flag. `WaitPlayerSelect` polls it.
- `InitBoard.CreateCard(PlantType, bool shadow = true, bool quick = false)` (line 2471) and `CreateCard(ZombieType, bool shadow)` (line 2500).
- `InitBoard.PreSelectCard` (called from `PreSelect`): pre-selected cards.

**Why it can differ:** the intro runs on every client that loads the level. Card selection (`WaitPlayerSelect`), the camera pan and the sound all run locally. A joiner that runs its own `WaitPlayerSelect` can block, or can pick a different starting card set.

**Proposed sync:** the host sends `LevelStart(wave, seed?)`. The joiner skips its own card selection and intro state machine (or runs only the camera pan and the sound on the host's signal). The pre-selected cards come from the host's `InGameUI` bank state (section 8).

**Priority: HIGH** (decides whether a joiner can start the level at all). **LOW** for the camera pan and the sound.

## 8. Card UI, seed packets, card bank

### 8.1 CardUI state (`Il2Cpp/CardUI.cs`)

| Member | Line | What it is |
|---|---|---|
| `int theSeedType` | ~ | seed type |
| `PlantType thePlantType`, `ZombieType theZombieType` | ~ | the card's plant or zombie |
| `int theSeedCost` | 145 | in-level cost (includes snow and night extras `snowAddCost`, `nightAddCost`) |
| `bool isAvailable` | 212 | availability flag |
| `float CD` | 225 | current cooldown |
| `float fullCD` | 238 | full cooldown |
| `bool disabled` | 342 | disabled flag |
| `int usedTimes`, `int maxUsedTimes` | ~ | per-card usage limit |
| `int Durability`, `int MaxDurability` | 639 | durability limit |
| `bool isSelected`, `preSelected`, `isPickUp`, `isExtra`, `onCardBank`, `safe`, `fromSystem`, `useLimited`, `mixAnim` | ~ | state flags |
| `int thePlantLevel` | ~ | card level (`CardUI.SetLevel` → `SetImage`) |

Methods: `CardUI.Update()` (Unity, 0 callers), `CardUI.CDUpdate()` (called from `SpecialCard.CDUpdate`), `CardUI.UseOnce()` (called from `Mouse.TryToSetPlantByCard`, the host placement path), `CardUI.PutDown()` (6 callers), `CardUI.PickUp()`, `CardUI.Die()` (10 callers), `CardUI.ChangeCardSprite()` (9 callers), `CardUI.SetImage()` (9 callers), `CardUI.SetLevel(int)` (1 caller, `Board.GetHappyRandomCard`), `CardUI.OnMouseDown`, `OnMouseEnter`, `OnMouseExit`.

### 8.2 Card bank (`Il2Cpp/InGameUI.cs`)

- `InGameUI.AddCardToBank(CardUI card, bool quick = false)` (line 1652, **11 call sites**: `InitBoard.PreSelect`, `InitBoard.CreateCard`, `Board.GetHappyRandomCard`, `Mouse.AddNewCard`, `InGameBtn.GetLastCards`, `SeedLibrary.SetTreasureCard`, `AddPlantCardNode.Execute`).
- `InGameUI.RemoveCardFromBank(CardUI)` (5 call sites). `CardSlotManager.AddCard` / `RemoveCard` underneath.
- `InGameUI.UnlockCard` (1 caller, `DroppedCard.PickUp`).
- `InGameUI.UpdateSunDisplay()` (line 1619, called from `InGameUI.Update`): sets the sun text from `Board.theSun`. **Follows automatically** once the sun total is synced (already synced).
- `InGameBtn.ShowCards()` (0 callers, Unity button), `InGameBtn.GetLastCards()`, `InGameBtn.SpeedTrigger()` (`Il2Cpp/InGameBtn.cs:471`, writes `Time.timeScale`; section 10).
- `Mouse.TryToSetPlantByCard` (`Il2Cpp/Mouse.cs:999`), `Mouse.SetPlantFromCard` (line 972): host placement path.

### 8.3 Why it can differ

- **Cooldown.** `CD` and `fullCD` are driven by each client's own `Update` and `Time.deltaTime`. If the host places a plant and the joiner's `UseOnce` does not run, the joiner's card stays available while the host's is on cooldown. Joiners click cards the host then rejects, or they see a card ready that is not.
- **Availability.** `isAvailable`, `disabled`, `usedTimes`, `Durability` change with the same events.
- **Cost.** `theSeedCost` includes board-level extras (`snowAddCost`, `nightAddCost`). Follows if board tags are synced.
- **Bank.** Which cards a player holds (`AddCardToBank`) is decided by `InitBoard` and by picks (`Mouse.AddNewCard`). If each client picks its own cards, the bank differs by design. **Decide this:** shared card bank with host state, or per-player banks.
- Greyed-out and "cannot afford" overlays are derived from `theSun` and `theSeedCost`: they follow.

### 8.4 Proposed sync

- Event `CardUsed(slotIndex, plantType, cdStart)` from the host on placement. The joiner sets `CD = fullCD` and the same `usedTimes`/`Durability`. Or send the CD remaining per card each second and let the joiner count down from that.
- Event `CardBank(slots[])` on change (add, remove, level change) if the bank is shared.
- Greyed-out and affordability: derived, no sync needed.

**Priority: HIGH** for cooldown and availability (the joiner's main action is pressing a card). **MEDIUM** for bank contents and card-level sprites. **LOW** for sun display (follows).

## 9. Shovel, glove and cursor

- `Shovel.Use(Mouse mouse)` (`Il2Cpp/Shovel.cs:209`, override of `InGameTool.Use`): calls `InGameTool.PutDown`, `Mouse.ClearItemOnMouse`, `Mouse.GetPlantsOnMouse`, `Physics2D.RaycastAll`, `GardenPlant.Die`, `GameAPP.PlaySound`, `Shovel.ReturnPlantToGarden`, `CreateItem.SetCoin` (via `PayBackSun`) and `Lawnf.GetUpgradedPlantCost`. The plant removal itself is `Plant.Die(ByShovel)` (already synced). The shovel sound and the sun payback are visuals to replay.
- `Shovel.PayBackSun(Plant)` (line 221): spawns sun. Synced as suns.
- `Shovel.OnClick` (calls `InGameTool.PickUp`, `GameAPP.PlaySound`), `Shovel.OnUpdate`, `Shovel.ReturnPlantToGarden`.
- `Mouse` (`Il2Cpp/Mouse.cs`): cursor-held plant, preview ghost (`Mouse.CreatePlantOnMouse` calls `SortingGroupRebuilder.Rebuild`), `Mouse.Update` (key input, calls `UIMgr.EnterPauseMenu`), `Mouse.LeftClickWithNothing` (line 1308).
- `CursorChange.SetDefaultCursor()` (`Il2Cpp/CursorChange.cs`, **114 call sites**) and `SetClickCursor()` (22). Both call `Cursor.SetCursor` after `Resources.Load`. Pure hover feedback.
- `GameConfig.shootingWithoutGlove` (`GameConfig.cs:273`) and `InGameUI.OnChangeGloveButtonClick`: glove mode, per client.

**Why it can differ:** the cursor, ghost preview and glove are per client by nature. The shovel result is the only part that matters, and it is gameplay.

**Proposed sync:** shovel result (plant removal, sun payback) is synced already; replay the shovel sound on joiners from the host event. Cursor, ghost preview and glove: cosmetic-ok locally, never sent.

**Priority: LOW.** (The shovel sound is MEDIUM if the joiner can shovel.)

## 10. Pause menu

- `UIMgr.EnterPauseMenu()` (`Il2Cpp/UIMgr.cs:276`, static, **5 call sites**: `InGameUI.PauseGame` (`InGameUI.cs:1777`), `InGameUI.LookTalent`, `Mouse.Update`, `IZBottomMenu.Update`, `IZBottomMenu.PauseGame`). Calls `GameAPP.PlaySound`, **`Time.set_timeScale(0)`**, and `UIResourcesLoader.Push`.
- `InGameUI.PauseGame()` (`InGameUI.cs:1777`, 4 callers, calls `UIMgr.EnterPauseMenu`). `InGameUI.CheckPauseInput` (key).
- `PauseMenu` (`Il2Cpp/PauseMenu.cs`): `Awake`, `Update`, `SwitchJigs` (calls `JigsawManager.SwitchJigs`), `LookBuff`, `LookTreasure`.
- `PauseMenu_Btn.Restart` calls `UIMgr.EnterGame` (restart).

**Why it can differ:** `Time.timeScale = 0` is global. A joiner who presses pause freezes its own simulation and visuals while the host keeps running. Joiner and host then show different positions. This is the same issue as speed (`timeScale` is already listed as synced).

**Proposed sync:** the mod should own `Time.timeScale` (notes say `OnLateUpdate` already forces it). The joiner's pause shows a pause UI only (no `timeScale` write). Pause on the host should not freeze joiners (or it should, by design; decide). Pause UI itself is cosmetic-ok locally.

**Priority: HIGH** (a single joiner key press can freeze the joiner's view).

## 11. Tutorials and tips

- `TutorManager` (`Il2Cpp/TutorManager.cs`). `Update()` (line 190, Unity) calls only `TutorUpdate30`. Other steps are `TutorUpdate1` to `TutorUpdate42` (`TutorUpdate4`, `7`, `8`, `10`, `13`, `15`, `22`, `24`, `30`, `35`, `42`), which are dispatched by state.
- `TutorManager.TutorUpdate13()` (line 267): calls `TutorManager.ClearPlant`, `Resources.Load`, **`CreatePlant.SetPlant`** and `GameAPP.PlaySound`. **A tutorial step creates a plant.** Gameplay on the local client.
- `TutorManager.TutorOver`, `SetMissionCard`, `TowerUpdate`, `ClearPlant`, `Awake`.
- `GameConfig.disablelevelTutor` (`GameConfig.cs:286`): per client.
- `ShootingAlmanacSelectionHint.Create` (1 caller, `InitBoard` intro).
- `WarningMenu` (`Il2Cpp/WarningMenu.cs`): `Start`, `Cancel`, `EnableChallengeMode`.
- `MultipleChoiceMenu` and `MultipleChoiceMenu3`: choice dialogs (travel and other modes; not co-op, check if any co-op level uses them).

**Why it can differ:** tutorial steps read the local board, and `TutorUpdate13` creates plants. A joiner that runs `TutorManager` may place a plant the host does not.

**Proposed sync:** disable `TutorManager` on joiners (`Behaviour.enabled = false`), and send `TutorStep(id)` from the host for any dialogue or highlight to show.

**Priority: MEDIUM** (only tutorial levels). Raise to **HIGH** if a co-op tutorial level exists.

## 12. Level progress bar, flags and wave UI

- `LevelProgress` (`Il2Cpp/LevelProgress.cs`): `Update()` (line 329, Unity), `Start`, `Awake`, `RebuildFlags(int)` (line 306, 2 callers: `Start`, `Update`), `FlagUpdate()` (line 318, 1 caller `Update`), `WaveFlagCount()` (line 294), `GetBoss()` (line 340). Fields: `Board board`, `Zombie zombie`, `Slider slider`, `flags` list, `head` image, `value` (`Func<float>`), `configuredFlagCount`, `flagCount`, `hasHead`, `useValue`.
- The `value` source is not resolved. `board.md` section 5 has the detail ("verify"). If it reads zombie health, it follows. If it reads wave, it follows the wave sync.
- `UIProgress2` (`Il2Cpp/UIProgress2.cs`): timer text, `Update` (calls `String.Format`, uses `Time.deltaTime`).
- `InGameUI.UpdateNextWaveButtons()` (`InGameUI.cs`, 2 callers: `InGameUI.Update`, `OnAutoNextWaveButtonClick`): reads `Board.CanStartNextWave`, `Board.AutoNextWaveForced`, `Board.AutoNextWaveEnabled`, and sets `UIButton.Interactable`. The button state is derived per client.
- `InGameUI.OnNextWaveButtonClick` → `Board.StartNextWave()` → `Board.NewZombieUpdate()` (the wave starts on the host only if the joiner's click is routed to the host).
- `InGameUI.UpdateTowerDefenseTimer()` (`InGameUI.cs`, 1 caller `Update`): timer text, uses `Time.deltaTime`.
- `InGameUI.UpdateZombieCount` (0 callers). `InGameUI.SetLevelName`, `SetUniqueText` (for the level name HUD).
- `WaveManager` (`Il2Cpp/WaveManager.cs`): `GetMaxWave`, `InitAdvWave`, `InitChallengeWave`, `InitSurvivalWave`, `GetNewAdvantureMaxWave`. Wave count setup.
- `LevelResultMenu.ShowWaveInfo(int currentWave, int maxWave)` (`Il2Cpp/LevelResultMenu.cs:541`): result screen.

### 12.1 Huge wave and final wave cues

- `Board.HugeWaveEvent(int currentWave)` (`Il2Cpp/Board.cs:5485`, private, **0 callers in the cache**; calls `SnowMap.BigSnow`). The cache may miss the caller, which is probably a coroutine or a folded state machine. **Verify** the caller at runtime.
- `Board.hugeWaveCountDown` (`Board.cs:4051`, float), `Board.isHugeWave` (`Board.cs:4064`, bool).
- `Board.NewZombieUpdate()` (`Board.cs:5142`): calls `SnowMap.BigSnow` (huge-wave snow) and `GameAPP.PlaySound` on wave start. **This is the wave-start cue.**
- `SnowMap.BigSnow` callers: `Board.HugeWaveEvent`, `Board.NewZombieUpdate`, `LostPenguin.OnTriggerStay2D`.
- "Final wave" text: not found by name in `Board`, `InGameUI`, `LevelProgress` or `WaveManager` (search for `final` and `Final`). **Unresolved.** Search the UI text keys in `Il2Cpp/UIResourcesLoader.cs` or the localization tables before implementing.

**Proposed sync:** event `WaveStart(wave, isHuge, isFinal)` from the host. The joiner calls `SnowMap.BigSnow` and plays the wave cue; `LevelProgress.RebuildFlags` and the next-wave button update from the synced wave number. The next-wave click goes to the host.

**Priority: HIGH** for the huge-wave cue (`WaveStart` event, and the next-wave routing). **MEDIUM** for the flags (derived from the synced wave count). **LOW** for `UIProgress2` timer text.

## 13. Win, lose, trophy and result screens

- Win: `BoardVictory.OnUpdate(Board)` (`Il2CppGameLevel/BoardVictory.cs:176`, called from `Board.Update`) calls `Lawnf.SetAward` (trophy spawn), `LevelManager.TryGetLevelData` and `BoardStatistics.GameOver`.
- Trophy click: `PrizeMgr.Clicked()` (`Il2Cpp/PrizeMgr.cs:747`, **2 callers**: `PrizeMgr.Click`, `TreasureManager.TaskUpdate`). Calls `HoverGardenManager.CollectVictoryTrophy`, `PrizeMgr.AdvantureSettings`, `AdvantureManager.LevelComplete` (**advances the save**), `Lawnf.IsTravelLevel`, `GameAPP.PlaySound`, `TreasureData` and `StartCoroutine`.
- Lose: `UIMgr.EnterLoseMenu(string reason = "")` (`Il2Cpp/UIMgr.cs:307`, static, **24 call sites**). Calls `BoardStatistics.GameOver`, `UIResourcesLoader.Push`/`Pop`, `Time.set_timeScale`, `GameAPP.PlaySound`, `Object.Destroy`.
- `LoseMenu` (`Il2Cpp/LoseMenu.cs`): `Start`, `Update`, `RefreshGodCoins`. `LoseMenuBtn` (cursor and click).
- `PrizeMgr.EnterNextMenu` (2 callers): routes to the next menu (`UIMgr.EnterGame`, `EnterMainMenu`, `EnterTravelAdv` and others). `PrizeMgr.GoBack`, `RestartBoss2`.
- Result screen: `LevelResultMenu` (`Il2Cpp/LevelResultMenu.cs`): `ShowResult(BoardStatistics)`, `ShowGameResult(GameResult)`, `ShowDuration(float duration, long realDuration)` (line ~), `ShowWaveInfo` (541), `ShowCombatStats` (554), `ShowPlantStats`, `ShowResourceStats`, `ShowPenaltyStats`, `ShowOther`. Numbers come from `BoardStatistics` (`Il2Cpp/BoardStatistics.cs`, `GameOver` at line 527). `realDuration` is wall-clock time, so it differs per client.
- `AdvantureAward`, `AdvantureAwardButton`, `QuestAward`: progress rewards (LOW).
- `GameConfig.disableBoardStatistics` (`GameConfig.cs:403`): per client.

**Why it can differ:** the stats on the result screen are accumulated locally from events each client sees. A joiner that missed hits shows different damage, kill and sun totals. `realDuration` differs by definition. The trophy click advances the save on whichever client clicks.

**Proposed sync:** host sends the final `BoardStatistics` snapshot at `GameOver` (already listed in `board.md` section 18). Joiner `LevelResultMenu` shows the host's numbers. Route the trophy click to the host; the save advance happens once, on the host. `ShowDuration` uses the host's `realDuration`.

**Priority: HIGH** for the trophy click (it writes progress). **MEDIUM** for the result screen values (visible at level end, no gameplay effect).

## 14. Sorting order and spawn order

- `BoardLayer` (`Il2Cpp/BoardLayer.cs`), with nested `Layer<T>` (`BoardLayer+Layer`1`): fields `zombieTypeCounter` (`Dictionary<T,int>`), `typeOffset` (`Dictionary<T,int>`), `interval`, `typeCount`. Method `GetNextSortingOrder(T type)`.
- `BoardLayer.GetZombieLayer(ZombieType)` (`BoardLayer.cs:223`, 1 caller `CreateZombie.SetLayer`). `BoardLayer.GetBulletLayer(BulletType)`. `BoardLayer` fields: `zombieLayer` and `bulletLayer` (`Layer<ZombieType>`, `Layer<BulletType>`).
- `CreateZombie.SetLayer(int theRow, Zombie zombie)` (`Il2Cpp/CreateZombie.cs:263`, 2 callers `SetZombie`, `SetZombieWithMindControl`). Calls `SortingGroup.set_sortingOrder` and `set_sortingLayerName`, `BoardLayer.GetZombieLayer`, and `TypeMgr.IsBossZombie`.
- `CreateItem.SetLayer(GameObject coin)` (`Il2Cpp/CreateItem.cs:113`, 1 caller `CreateItem.SetCoin`). Reads `Renderer.sortingOrder` of the coin's children and sets it again.
- `CreatePlant.SetLayer(Plant, int theColumn, int theRow)` (`Il2Cpp/CreatePlant.cs:831`, 1 caller `Plant.MovePosition`). Row-based, deterministic.
- `CreatePlant.SetPuffLayer` (line 882), `CreatePlant.GetMixLayerPriority(Plant)` (line 788, 0 callers).
- `Zombie.SetMaskLayer()` (`Il2Cpp/Zombie.cs:4741`, 6 callers, `Start` of several zombie types): mask child layer.
- `SortingGroupRebuilder.Rebuild` (`Il2CppCore/SortingGroupRebuilder.cs`, **503 callers**): collects all sprite renderers, sorts them, and rewrites `Renderer.sortingOrder`. Any divergence in the input order propagates.
- Sorting group fields: `Plant.sortingGroup` (`Il2Cpp/Plant.cs:1900`), `Zombie.sortingGroup` (`Il2Cpp/Zombie.cs:2350`), `Bullet.sortingGroup` (`Il2Cpp/Bullet.cs:356`).
- `Board.SetRedLine(int)` (`Board.cs:5497`, 8 callers): red line sorting order.

**Why it can differ:** `BoardLayer.Layer<T>.GetNextSortingOrder` is a per-type counter. The sort order of each zombie depends on how many zombies of its type were created before it, on that client. The host creates zombies in one order and the joiner creates them in another (or the joiner never creates some). Two overlapping zombies of the same type then draw in opposite orders.

**Proposed sync:** do not use the counter. Derive `sortingOrder` from `(row, column, type)` (deterministic), or send the creation serial with the zombie spawn event and use it as the counter input. Plants and mowers are already row-based and deterministic.

**Priority: MEDIUM** (draw order between overlapping zombies; the wrong order looks wrong but does not change gameplay).

## 15. Random in visual code

From the reverse lookup of `UnityEngine.Random.Range` and `RandomRangeInt` (`scratchpad\rev_rand.txt`, 938 + 763 callers). Visual-related callers only:

| Caller | What it does with the random value | Priority |
|---|---|---|
| `NumberPopManager.SetPopUp` (`NumberPopManager.cs:448`) | position jitter of damage number | LOW |
| `SoundManager.GetSoundPitch` (`SoundManager.cs:390`) | sound pitch | LOW |
| `PlantFireEffect.OnUpdate` (`PlantFireEffect.cs`) | fire burst targets and offsets; also damages (gameplay) | HIGH (cross-check `plants.md`) |
| `AnimRandomSpeed.Awake`, `AnimRandomSpeed.OnEnable` (`AnimRandomSpeed.cs`) | random animator speed per object; phases differ per client | MEDIUM |
| `LightCloud.SetCloud` (`LightCloud.cs`) | cloud placement | LOW |
| `UltimateWinterCloud.Update` | cloud motion | LOW |
| `DrawCardManager.Pull`, `UltiPull`, `PerformSinglePull`, `Update` | card draw animation (random card) | MEDIUM (cards are gameplay; cross-check section 8) |
| `Zombie.OnTakeDamage` (`Zombie.cs:4056`) | sun drop spread via `CreateItem.SetCoin` (gameplay drop) | see `board.md` (sun synced) |
| `Board.LevelUpdate` | random presents and sun timing | see `board.md` |
| Many `*.AnimShoot` and `*.AnimFirePea` methods (e.g. `PeaMelon.AnimFirePea`, `Kirov_b.AnimShoot`, `GatlingPaperZombie_a.AnimShoot`, `UltimateHorse.AnimShoot`) | shot spread and start offset | MEDIUM (if the offset decides hits, it is gameplay; cross-check `plants.md`) |
| `UltimateFootballDrownBoss.AnimCallLightning` | lightning strike positions | cross-check (may deal damage) |
| `Bullet.PlaySound` | sound pitch or choice | LOW |

**Proposed sync:** any random value that changes what a player sees and is not gameplay: cosmetic-ok locally. Any random value that changes a hit or a drop: host-only, sent in the event (`seed` or the final position).

**Priority:** `AnimRandomSpeed` **MEDIUM** (visible animation phase mismatch on many objects). Others as listed.

## 16. Per-client options that change what is shown

Read from `Il2Cpp/GameConfig.cs` (type and line). Effect on visuals: "reader unverified" means the getter has no xref callers (section 0).

| Option | Line | Effect | Priority |
|---|---|---|---|
| `cameraSize` (float) | 130 | visible area | LOW |
| `canvasMatch` (float) | 143 | UI scale | LOW |
| `snapassqutch` (float) | 156 | unknown name, reader unverified | LOW |
| `gameMusicVolume` (float) | 169 | music volume | LOW |
| `gameSoundVolume` (float) | 182 | sound volume | LOW |
| `enableBossHealthSlider` (bool) | 234 | boss health bar | LOW |
| `disablelevelTutor` (bool) | 286 | tutorial on or off | MEDIUM (section 11) |
| `shootingWithoutGlove` (bool) | 273 | glove mode | LOW |
| `wheatColor` (bool) | 299 | wheat look | LOW |
| `disablePreSelectInAdv` (bool) | 312 | pre-select cards in adventure | MEDIUM (section 8) |
| `distablexplodeFlash` (bool) | 325 | explosion flash | LOW |
| `disableSolarStarEffect` (bool) | 338 | solar star effect | LOW |
| `disableMenuAnim` (bool) | 364 | menu animation | LOW |
| `ra2Sound` (bool) | 377 | name suggests a sound set; reader unverified | MEDIUM |
| `disableBoardStatistics` (bool) | 403 | result screen stats | MEDIUM (section 13) |
| `disableHealthToData` (bool) | 416 | health to data | LOW |
| `showBulletDamage` (bool) | 429 | bullet damage label | MEDIUM (section 5.2) |
| `disableScreenShake` (bool) | 442 | shake | MEDIUM (section 2) |
| `damagePop` (bool) | 455 | damage numbers | HIGH (section 5.1) |
| `difficulty` (int) | 104 | difficulty (gameplay) | see `board.md` |
| `gameSpeed` (float) | 117 | game speed (synced) | see `board.md` |

Rule: each option changes only how an event is shown on this client. None may change game state. Send events from the host; honor options on each client.

## 17. Priority summary

**HIGH**

1. Damage numbers have no source on joiners (`DamageReporter.Report`, `NumberPopManager.SetPopUp`, section 5.1). Send a `DamagePop` event.
2. Hit bursts and hit sounds and flashes from bullet and zombie hit code (`ParticleManager.SetParticle` 437 sites, `CreateParticle.SetParticle` 239, `GameAPP.PlaySound` 1153, `Plant.FlashOnce` 107). Replay from a host `Fx` / `Sfx` event (sections 1.4, 3.2, 6.4).
3. Card cooldown and availability (`CardUI.CD`, `fullCD`, `isAvailable`, `disabled`, `usedTimes`, `Durability`). Send `CardUsed` (section 8.4).
4. Card bank ownership (shared or per player; `InGameUI.AddCardToBank` / `RemoveCardFromBank`). Decide (section 8.3).
5. Wave-start cue and huge-wave cue (`Board.NewZombieUpdate` → `SnowMap.BigSnow` and `GameAPP.PlaySound`; `Board.HugeWaveEvent`). Send `WaveStart` (section 12.1). Next-wave click routed to host.
6. Pause on a joiner writes `Time.timeScale = 0` (`UIMgr.EnterPauseMenu`, `UIMgr.cs:276`). Stop it (section 10).
7. Ready Set Plant intro runs on every client (`InitBoard.StartInit`, `InitBoard.cs:2239`, including `WaitPlayerSelect`). Joiner should skip or follow a host `LevelStart` (section 7).
8. Trophy click advances the save (`PrizeMgr.Clicked`, `PrizeMgr.cs:747`, calls `AdvantureManager.LevelComplete`). Route to host (section 13).

**MEDIUM**

9. Screen shake events (`ScreenShake.TriggerShake`, 64 sites). Send `Shake` (section 2.2).
10. Sort order counters (`BoardLayer.Layer<T>.GetNextSortingOrder`, `CreateZombie.SetLayer` at `CreateZombie.cs:263`). Derive order from row and type, or send a serial (section 14).
11. Result screen numbers (`LevelResultMenu`, `BoardStatistics.GameOver` at `BoardStatistics.cs:527`). Send final snapshot (section 13).
12. Tutorial steps run on joiners and create plants (`TutorManager.TutorUpdate13`, `TutorManager.cs:267`). Disable on joiners and send `TutorStep` (section 11).
13. Status tints and jump shadows follow status and jump state (sections 3.2 and 4.2).
14. `AnimRandomSpeed` random animation phase (section 15).

Also MEDIUM: `DamageHUD` bullet label (5.2), `ra2Sound` (16), `disableScreenShake` (16).

**LOW**: sun display, health text, cursor, shovel cosmetics, music day and night (6.5), camera and intro pan, shadows of bullets and entities, grid flashes, `UIProgress2`, ambient particles and clouds.

## 18. Open questions (need runtime checks)

1. Does the joiner run host-only hit code (`Bullet_*.HitZombie`, `Zombie.TakeDamage`)? If yes, effects double. Check with a Harmony postfix on `ParticleManager.SetParticle` and `GameAPP.PlaySound` on both host and joiner.
2. Caller of `Board.HugeWaveEvent` (0 callers in cache). Probably in `NewZombieUpdate` or a coroutine. Postfix it.
3. "Final wave" text: which UI key or localization entry? Search `UIResourcesLoader` and the text tables.
4. `LevelProgress.value` source (`board.md` section 5 has the same question).
5. Read the per-client option getters at runtime (section 16): the xref cache has no callers for them.
6. Does `InitBoard.WaitPlayerSelect` run on a joiner, and does it block?
7. Is `TutorManager` active in any co-op level?
8. Which card bank model is intended (shared or per player)?
9. `ra2Sound` meaning.
10. `AnimRandomSpeed` callers: which objects? Are they plant or zombie visuals (sync phase) or decoration?

## 19. Tooling note

`scratchpad\tools\xref.py` resolves caller and callee lists from the MelonLoader cache. Two cases to remember:

- `--rev` mode takes the form `python -I xref.py methods.tsv <asm dir> --rev Name ...`. Without `--rev`, the target names are `Type.Method` (short type name).
- Property getters and trivial methods often have no entry (no xref ranges), so the tool reports "not found". Use the field's setter or the owning method instead, or check at runtime.
