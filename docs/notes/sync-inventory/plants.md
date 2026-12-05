# Plant state sync inventory (PvZ Fusion 4.1)

Scope: every plant field or behaviour that can differ between players, beyond the items already synced
(existence, type, column/row, position, health number, death reason, animator state, explosions, bullets fired).

## How to read this

- `SRC` = `C:\Users\admin\AppData\Local\Temp\claude\s\671517941305\scratchpad\survey\src41\`. Paths below are relative to `SRC`.
- Line numbers are from the Il2Cpp proxy sources. Method bodies there are stubs, so behaviour is inferred from
  names, fields, and the MelonLoader xref cache (direct native callers and callees only).
- Evidence tags:
  - `[X]` confirmed by xref callee/caller data (`tools\xref.py`, cache under `C:\Games\PvZF41\MelonLoader\Il2CppAssemblies`).
  - `[N]` inferred from names and fields only.
  - `[?]` unverified. Needs a runtime probe.
- Sync shapes: **host event** = one-shot message at the moment it happens. **periodic** = host snapshot at a fixed rate
  or on change. **local-ok** = cosmetic, may run on each client if it is derived from synced state.
- Caveat on xref: virtual and COMDAT-folded methods (`Die`, `Recover`, `ModifyHealth`, `FlashOnce`, `AddSpeed`) show
  huge, unreliable caller lists. Only small caller lists are trusted here.
- Caveat on writes: property setters have no xref data, so "who writes this field" is not answerable from the cache.
  Use a postfix log to confirm writers.
- The pattern that matters most: plant code runs per client (MonoBehaviour `Update`/`FixedUpdate`), and it uses
  three things that differ per machine: **global `UnityEngine.Random`**, **local timers/`Time.deltaTime`**, and
  **physics triggers / overlap queries**. Any of the three will diverge unless the host decides the result.

---

## Top 10 by priority

1. **Sun and coin production rolls and timers** in about 35 producer classes (section B1). HIGH.
2. **Per-plant random roll in `Plant.Awake`** and random arming delay in `PotatoMine.Awake` (A1, C1). HIGH.
3. **Potato mine arming** (`PotatoMine.isAready`, `AttributeCountdown`, nearest-zombie search) (C1). HIGH.
4. **Plant buffs and temp damage**: `damageAdder`, `healthAdder`, `speedAdder`, `tempDamageExpirations`, per-frame `ModifySpeed` (D1, D2). HIGH.
5. **Entity effects and `eveBuffs`** (timers in `BaseEffect`, applied by `EffectManager.SetEffect`) (D3). HIGH.
6. **Shield HP** (`theShieldHealth`) and the shield-absorb paths (`GetShield`, `DecreateShield`, `Instead`) (E1). HIGH.
7. **Random redirect in `InsteadRecover` / `Instead`** (damage or heal moved to a random neighbour) (E2). HIGH.
8. **Star level and upgrades** (`theLevel`, `Upgrade`, `StarUp`, `OnStarUp`, `UpgradeEvent`) (F1). HIGH.
9. **Attack and produce countdowns, and target choice** (`thePlantAttackCountDown`, `SearchZombie`, `Shootable`) (B2, G1). HIGH.
10. **Chomper chew and swallow** (`swallowMaxCountDown`, `canToChew`, `ChomperSearchZombie`) (C4). HIGH.

---

## A. Global: randomness and per-client timing

### A1. Random roll inside the base plant Awake  [X]
- `Plant.Awake` (`Il2Cpp/Plant.cs:3818`, override calls native base). Xref callees of `Plant.Awake` include `Random.Range`
  (138 call sites, plant base).
- Other plants also roll in Awake: `PotatoMine.Awake` (`PotatoMine.cs:144`), `IFVIronPuff.Awake`, `IceMine.Awake`,
  `SeaMine.Awake`, `PotatoPuff.Awake`, `UltimateHypnoPumpkin.Awake`, `DoomPumpkin.Awake`, `Tower_sunmine.Awake`.
- Likely use: `skinType` (`Plant.cs:2140`, sprite variant) or an animation start offset. `[?]` Confirm with a log of `skinType` and the
  Animator normalized time right after spawn on two clients.
- Why it differs: every client rolls its own value.
- Proposed sync: host event at plant creation carrying the rolled values (`skinType`, a seed, and the arm delay). Local-ok only if
  it is purely a visual variant and the seed is sent.
- Priority: **HIGH** until the roll's purpose is confirmed. Otherwise the variant and arming time differ.

### A2. Random callers across plant code (321 methods)  [X]
- The full list is in the scratch file `rev_random.txt` / `random_plant_callers.txt` (not durable).
- Grouped by method name (count of plant-class methods calling `Random.Range` or `RandomRangeInt`):
  - Shooting and targeting: `Shoot1` (88), `PlantShootUpdate` (29), `Shoot2` (24), `AnimShoot` (23), `AttackZombie` (16), `AnimExplode` (5), `GetRandomTarget`, `GetIronTarget`, `GetProjectileTarget`.
  - Production: `ProduceSun` (15), `ProducerUpdate` (6), `Produce` (3), `MarigoldUpdate` (3), `PeaSunProduceUpdate`.
  - Life-cycle: `Awake` (9), `Start` (2), `Update` (5), `FixedUpdate` (3), `OnFixedUpdate` (2), `AttributeEvent` (10).
  - Random events and rewards: `RandomPlant`, `SuperRandomPlant`, `HappyRandomPlant`, `Present.Start`, `DropCard`, `KillPlant(s)`, `Block`, `OnTriggerEnter2D`, `WheatUpdate`, `InsteadRecover`, `GetDamage`.
- Why it differs: global `UnityEngine.Random`, not seeded, and not coordinated. Nothing in gameplay seeds it (notes section 1).
- Proposed sync: the host decides every random result. Joiners get the result (event), never roll.
- Priority: HIGH for the gameplay-affecting groups below. Shooting `Shoot1` and `Shoot2` spread is LOW if bullets are host-synced.

### A3. Per-plant timers driven by `Time.deltaTime` in each client  [X]
- `Plant.PlantUpdate` (`Plant.cs:4306`) calls `Plant.WheatUpdate`, `SetAttributeCountdownValue`, `MovePosition`, and
  `Time.get_deltaTime`. It runs in `Plant.Update` (`Plant.cs:3850`) on every client that runs plant code.
- Timers: see section H (appendix), the Plant countdowns (B), and subclass timers.
- Why it differs: frame-rate and time-scale differences. Speed changes are already host-synced (`Time.timeScale`), but per-frame countdowns still drift and firing decisions made from them diverge.
- Proposed sync: host event on each countdown reset, plus a periodic remaining-time snapshot (about 1 Hz) for long timers (effects, arming, sleep).
- Priority: HIGH for timers that gate gameplay (arming, sun, chew, effects). LOW for pure animation timers.

### A4. Physics triggers and overlap queries decide plant actions locally  [N]
- Plant code calls `Physics2D.OverlapBoxAll` / `TryGetComponent` / `OnTriggerEnter2D` / `OnTriggerStay2D` / `OnTriggerExit2D`
  (`ScaredyShroom.GetNearZombies`, `ChomperSearchZombie`, `PotatoMine.OnTriggerStay2D` at `PotatoMine.cs:199`,
  `DisablePlant.OnTriggerStay2D` at `DisablePlant.cs:144`, umbrella and torch triggers in 31 plant files).
- Why it differs: zombie positions differ slightly between clients, so trigger enter and exit timing differs.
- Proposed sync: the host decides "this plant is triggered by this zombie now" and sends it. Joiners never run the trigger logic for gameplay.
- Priority: HIGH for chomp, potato, and sleep triggers. MEDIUM for umbrellas and torches.

---

## B. Attack, produce, and sun timers

### B1. Sun and coin production (rolls and timers)  [X]
- Producers call `Random.RandomRangeInt` for the sun amount or position, then `CreateItem.SetCoin` (sun drop). Examples:
  - `SunShroom.ProduceSun` (`SunShroom.cs:115`).
  - `Producer.ProduceSun` (`Producer.cs:250`) and `Producer.ProducerUpdate` (`Producer.cs:227`, uses `Random.Range`,
    `StartCoroutine`, `Invoke`).
  - `Hamburger.ProducerUpdate` (`Hamburger.cs:382`), `Hamburger.ProduceSun` (`Hamburger.cs:405`).
  - `Marigold.Produce` (`Marigold.cs:250`), `Marigold.MarigoldUpdate` (`Marigold.cs:227`); `MoneyPot.Produce`, `SolarPot.MarigoldUpdate`.
  - `SunMine.ProducerUpdate` and `SunMine.ProduceSun`; `SunPumpkin.ProducerUpdate` and `SunPumpkin.ProduceSun`;
    `SunPot.Produce`; `SunSeaShroom.ProduceSun`; `SunIceShroom.ProducerUpdate`; `SolarPad.ProducerUpdate`;
    `ScaredySun.ProducerUpdate` (`ScaredySun.cs:52`); `UltimateSunflower.ProduceSun`; `DoomSunflower.ProduceSun`;
    `PeaSunFlower.ProduceSun`; `TwinFlower.ProduceSun`; `TorchSunflower.ProduceSun`; `FireSunshroom.ProduceSun`;
    `Tower_sunShroom.ProduceSun`; `Tower_BigSunShroom.ProduceSun`; `BigSunShroom.ProduceSun`; `SunMagnetShroom.AnimProduce`.
- Why it differs: the sun amount, the sun position, and the production timer are all local rolls.
- Proposed sync: host event per produced sun (position, value, and the id of the spawned coin), so joiners show the same suns. The production
  timer itself only needs to be host-driven. Joiners should never call `CreateItem.SetCoin` from their own producer code.
- Priority: **HIGH**. Sun drops are a visible and economic difference. Notes do not say whether `CreateItem.SetCoin` is already synced, so that needs checking first.

### B2. Attack and produce countdowns and intervals  [X]
- Base fields: `thePlantAttackCountDown` (`Plant.cs:2768`), `thePlantProduceCountDown` (`Plant.cs:2781`),
  `thePlantAttackInterval` (`Plant.cs:2439`), `thePlantProduceInterval` (`Plant.cs:2452`).
- Base methods: `UpdateAttackCountDown` (`Plant.cs:4469`, `WorkSpeed`-scaled, 5 overrides: `BigSpikeRock.cs:398`,
  `DoomSniper.cs:79`, `SniperPuff.cs:92`, `SuperGatlingBlover.cs:152`, `UltimateJalaGatling.cs:313`), `PlantShootUpdate`
  (`Plant.cs:4458`, 40 overrides, e.g. `ThreeMine.cs:236`, `LaserUmbrella.cs:652`, `UltimateBigSniper.cs:743`), `ProducerUpdate` (`Plant.cs:4272`, 7 overrides).
- Scaling: `WorkSpeed` (`Plant.cs:3293`) and `thePlantSpeed` (`Plant.cs:2465`) scale the countdown. A speed buff changes the countdown rate, so the buff must match on every client.
- Why it differs: the countdown is a local float decremented in `Update`. Any mismatch in `WorkSpeed` makes the next shot or sun happen at a different time.
- Proposed sync: host sends the countdown when it changes (buff, upgrade, shot), and a periodic snapshot of the remaining time.
- Priority: HIGH. A joiner can fire or produce at the wrong moment.

### B3. Sun and produce "countdown" on animation events  [N]
- `thePlantProduceCountDown` also drives `SunBright`-style coroutines (`Producer.SunBright`, `Marigold.SunBright`, `Hamburger.SunBright`).
- Proposed sync: cosmetic-ok if the sun event itself (B1) is sent.
- Priority: LOW.

---

## C. Special mechanics: sleep, arming, charge, chew, stacked

### C1. Potato mine arming  [X]
- Fields: `PotatoMine.isAready` (`PotatoMine.cs:50`, the armed flag), `nearestZombie` (`:63`), `flashInterval` (`:78`), `flashTime` (`:91`),
  `exploded` (`:104`).
- Methods: `PotatoMine.Awake` (`:144`, calls `Random.Range` and `Plant.set_AttributeCountdown`), `Update` (`:166`), `PotatoUpdate` (`:177`,
  `Time.deltaTime`, sets `AttributeCountdown`, `SetFlash`, Animator trigger), `OnFlash` (`:188`), `OnTriggerStay2D` (`:199`),
  `PotatoSearchZombie` (`:210`), `AnimStartRise(float timer)` (`:223`), `AnimRiseOver` (`:234`), `Explode` (`:245`), `OnCrash` (`:154`),
  `GetNearestZombie` (`:278`).
- Statuses (`PlantStatus`): `Potato_waiting`, `Potato_rising`, `Potato_raised`.
- Why it differs: the arm delay is random (`Awake`), the countdown ticks locally, and "zombie nearby" is a local trigger.
  Also `Potathisom.PotatoUpdate` (`Potathisom.cs:157`) and `SeaMine.PotatoUpdate` (`SeaMine.cs:458`) share this shape.
- Proposed sync: host event when it arms (`isAready` true) with the armed time; host sends the arm delay at creation (A1).
  Explosion is already synced.
- Priority: **HIGH**.

### C2. Sleeping plants (disable and wake)  [X]
- Base: `Plant.TryBeDisable(float timer, bool force)` (`Plant.cs:3918`, async state machine `_TryBeDisable_d__115` with `timer` at `Plant.cs:1332`,
  `force` at `:1345`), `TryBeActive(bool force)` (`:3943`), `CheckOrActive` (`:3955`), `FindPineFunrce` (`:3931`), field `disableCount` (`:2270`).
- Overrides: `Pot.TryBeDisable` (`Pot.cs:94`).
- Trigger zone: `DisablePlant` (`DisablePlant.cs`). Field `disabledPlants` is a local `HashSet<Plant>` (`:76`). `OnTriggerStay2D` (`:144`) calls
  `Plant.TryBeActive`, and `OnTriggerExit2D` (`:156`) too. The zone is physics-driven.
- Wake: `Bullet_iceBlock_recover.HitLand` calls `Plant.TryBeActive` on the 3x3 cells (`[X]`, callees list). Coffee bean code is only stubs
  in `CoffeeBean.cs` (`Awake` `:174`, `AttributeEvent` `:185` calls `Animator.Play`, `AnimDie` `:196`). `[?]` The coffee bean's
  wake path is not visible. Confirm via its `AttributeEvent` body.
- Why it differs: the zone and the disabled set come from local trigger timing, so one client may wake a plant that the host keeps asleep.
- Proposed sync: host event on `TryBeDisable` and `TryBeActive` (plant id, on or off, timer). The `disabledPlants` set is host-only.
- Priority: **HIGH** (a sleeping plant shooting on one client but not on another is a visible desync).

### C3. Charging plants  [X]
- Base `Plant.Charge()` (`Plant.cs:3907`, virtual). Xref: one direct caller, `Bullet_shulkLeaf_ultimate.HitZombie`. Overrides (8):
  `DoomTorch.cs:68`, `IceLotus.cs:61`, `LotusBamboo.cs:271`, `LotusSpruce.cs:105`, `UltimateBamboo.cs:152`, `WaterLichen.cs:121`,
  `WaterShieldshroom.cs:122`, `WaterSwordshroom.cs:122`.
- `MelonScaredy` charge state: `FullChargeTime` (`MelonScaredy.cs:93`), `MaxChargeDamage` (`:106`), `chargedShotPending` (`:132`),
  `releasingCharge` (`:145`), `chargeTime` (`:158`), `ChargeTime` (`:185`), `HasChargedShot` (`:199`).
- `LanternPea._ChargePlant` (`LanternPea.cs:423`): `_attackTimer_5__2` (`:481`), `_max_5__4` (`:509`), `_chao_5__5` (`:522`), `targets` (`:696`).
- `LotusSpruce.recoverTimer` (`LotusSpruce.cs:30`), `Umbrellaleaf.blocking` (`Umbrellaleaf.cs:228`).
- Why it differs: charge builds on a local timer. A joiner's charge level or release can differ.
- Proposed sync: host event on charge start, release, and any charged-shot damage (`MaxChargeDamage` value). Charge level needs a periodic snapshot.
- Priority: HIGH for `MelonScaredy` (charged shot damage), MEDIUM for the rest.

### C4. Chomper chew and swallow  [X]
- Fields: `Chomper.swallowMaxCountDown` (`Chomper.cs:45`), `canToChew` (`:58`), `ChompRange` (`:84`).
- Methods: `Start` (`:133`), `UpgradeEvent` (`:143`), `AttributeEvent` (`:155`), `Swallow` (`:166`), `ChomperSearchZombie` (`:177`,
  `TryGetComponent` on a physics hit), `CheckZombie` (`:189`), `FixedUpdate` (`:202`), `BiteEvent` (`:213`), `Chomp(Zombie)` (`:224`,
  `[X]` calls `Plant.set_AttributeCountdown` and `GameAPP.PlaySound`), `ChompBack` (`:236`), `ToChew` (`:247`).
- `AttributeCountdown` (`Plant.cs:2794`) is the chew cooldown (see G2).
- Statuses: `Chomper_bite`, `Chomper_chew`.
- Why it differs: the bite decision is local (`ChomperSearchZombie`), and the chew time is local.
- Proposed sync: host event on `Chomp(zombie id)`. The chew timer is a periodic snapshot. Joiners must not start a bite on their own.
- Priority: **HIGH**.

### C5. Stacked plants (lily, pot, pumpkin, puff)  [X]
- Links (from notes section 13, verified in `Plant.cs`): `isLily` (`:2911`), `theLilyType` (`:2634`), `Pumpkin` / `PumpkinType` / `PotType` / `WithGoldPot` / `BlockedByPumpkin`
  (properties `:3525`-`:3540`), `SameUpper/SameLower/SameLeft/SameRight` (`:3435`-`:3480`), `puffPlace` (`:2335`), `baseLayer` (`:2348`).
- Placement rules: `PlaceManager.CanPlace` and the 20 `IPlantPlaceRule` classes (notes section 3).
- `LilyPad.ChangeSprite(PlantType)` (`LilyPad.cs:416`), `LilyPad.AllowChange` (`:428`), `LilyPad.MixUpdate` (`:378`), `LilyPad.SummonUpdate` (`:367`, calls `CreatePlant.SetPlant`).
- Why it differs: `MixUpdate` and `SummonUpdate` decide local changes.
- Proposed sync: host event on any change of lily or pot type (`ChangeSprite`, `SetPlant` from `SummonUpdate`). The links are already implied by plant placement.
- Priority: MEDIUM.

### C6. Plant that moves or tracks a target  [X]
- Fields: `cannonTarget` (`Plant.cs:2582`), `startPos` (`:2569`), `moveSpeed` (`:2426`), `moveTime` (`:2491`), `rb` (`:2095`), `freeMoving` (`:3132`).
- Methods: `MovePosition` (`:4339`), `PositionUpdate` (`:4328`), `AdjustPosition` (`:4222`), `AdjustPositionY` (`:4248`), `AdjustY` (`:4260`),
  `Near` (`:4351`), `MoveBox` (`:4365`).
- Scaling: `ModifyScaleAsync(target, timer)` (`Plant.cs:4234`, async; caller `SeaChomper.UpdateScale` `[X]`). Scale changes collision size.
- Why it differs: movement is interpolated locally by `Time.deltaTime`.
- Proposed sync: position already synced. Send the scale target and timer when `ModifyScaleAsync` runs (MEDIUM, because it changes hitboxes).
- Priority: MEDIUM.

---

## D. Buffs, debuffs, and per-frame state

### D1. Damage, health, and speed adders  [X]
- Fields: `damageAdder` (`Plant.cs:3158`, `Dictionary<PlantDamageAdder,float>`), `healthAdder` (`:3173`, `Dictionary<PlantHealthAdder,float>`),
  `speedAdder` (`:3188`, `Dictionary<PlantSpeedAdder,float>`), `tempDamageExpirations` (`:3203`, `Dictionary<PlantDamageAdder,float>`).
- Enum sizes: `PlantDamageAdder` has about 60 values (for example `Connect`, `Level`, `Shooting`, `Curse`, `Jigsaw`, `TravelNormalBuff`);
  `PlantHealthAdder` has about 21 (`Level`, `Shooting`, `MaLiang`, `TravelRogue`, `HoverGarden`); `PlantSpeedAdder` has 8 (`Jigsaw_Speed`,
  `LotusFastShoot`, `CherryFastShoot`, `Shooting`, `Self`, `MaLiang`, `Drown`, `TravelRogue`).
- Writers: `ModifyDamage(PlantDamageAdder, float, bool add, Nullable<float> max)` (`Plant.cs:4690`) `[X]` callees show the lookup; `ModifyHealth` (`:4744`, virtual);
  `AddSpeed(PlantSpeedAdder, float, Nullable max)` (`:4730`); `AddSpeed(float)` (`:4705`); `ModifySpeed` (`:4717`); `AdjustDamage` (`:4758`);
  `UpdateStarIcon` (`:4769`). Callers of `AddSpeed` include about 35 buff and strategy classes (`ReinforcePlant` overrides, `OnSelect`, `WetEffect.Slow`).
  `[X]` `ScaredyShroom.ReinforcePlant`, `PotatoMine.ReinforcePlant`, `Peashooter.ReinforcePlant`, `DragonPot._AddSpeed_d__19`.
- Why it differs: each buff is applied locally, from strategy or effect code that runs on each client. Any client that misses a buff has different damage and speed.
- Proposed sync: host event on every adder change (adder kind, value, max), and a full periodic snapshot of all three dictionaries at about 1 Hz.
- Priority: **HIGH**.

### D2. Per-frame speed and temp damage  [X]
- `ModifySpeed` is called every frame from `OnFixedUpdate` / `FixedUpdate` in `MelonScaredy.cs:241`, `ThreeScaredy.cs:220`,
  `CaltropKelp_land.cs:27`, `UltimatePresentKelp.cs:54`, `KelpMine_land.FixedUpdate` (`[X]`).
- `ModifyTempDamage(PlantDamageAdder, float value, float during, bool stack)` (`Plant.cs:4661`, async `_ModifyTempDamage_d__177` at `:926`
  with `during` and `timer`) and `RefreshTempDamage` (`:4676`, async `_RefreshTempDamage_d__178` at `:1107`). Callers: `BloverPot._Start_d__0`, `Bullet_butter_jala.HitLand`
  `[X]`.
- Why it differs: the expiry is computed from a local async timer.
- Proposed sync: host event on temp damage add and refresh (value, duration). Joiners get the expiry time, not a countdown.
- Priority: HIGH (temp damage changes kill speed).

### D3. Entity effects (BaseEffect) and eveBuffs  [X]
- `Entity.effects` (`Entity.cs:126`, `Dictionary<EffectType, BaseEffect>`), `TryGetEffect<T>` (`Entity.cs:313`), `HasBuff` (`:345`), `RemoveBuff` (`:358`).
- Applied by `EffectManager.SetEffect(this Plant, EffectType, duration, value)` (`EffectManager.cs:31`) and `ApplyPlantEffect` (`:59`).
  The zombie overload is at `:72`. `SetFixedCurse` is at `:46`.
- Each effect runs locally: `BaseEffect.OnStart` (`BaseEffect.cs:150`), `OnUpdate` (`:161`), `OnFixedUpdate` (`:172`), `OnRemove` (`:183`),
  `OnCover` (`:194`). Fields: `first` (`:64`), `totalDuration` (`:77`), `Value` (`:104`).
- `EffectType` values: `Cold`, `Jala`, `Freeze`, `Ember`, `Poison`, `Portal`, `Butter`, `Kelp`, `Immune`, `Fragile`, `IceDoomFreeze`, `Love`,
  `Launch`, `ZombieCurse`, `Imitate`, `Fragile_plant`, `PortalBalloon`, `Curse`, `Recover`, `FireCover`, `CherryFastShoot`, `LotusFastShoot`, `Wet`.
- Plant-side state: `eveBuffs` (`Plant.cs:2673`, `HashSet<EveBuff>`), `freezeLevel` (`:2400`), `butterP` (`:2374`), `defence` (`:2413`),
  `invincible` (`:2937`), `undead` (`:3106`), `garlic` (`:3119`), `imitatless` (`:2924`), `melonSputter` (`:3002`), `isShort` (`:2950`).
- Why it differs: each effect's timer is local, so the ending of Freeze, Butter, Curse, Wet, and so on is not the same on every client.
- Proposed sync: host event on `SetEffect` and `RemoveBuff` (type, value, remaining time). Joiners get the end time.
- Priority: **HIGH**.

### D4. Max health and "lim" health  [X]
- `thePlantMaxHealth` (`Plant.cs:2153`) changes through `LimHealth()` (`:4038` base, overrides: `MachineNut.cs:106`, `SuperChomper.cs:166`,
  `SuperJalaNut.cs:76`, `SuperMachineNut.cs:108`, `UltimateChomper.cs:645`, `UltimateMachineNut.cs:102`) and `ModifyHealth` (`:4744`).
- Why it differs: a max-health change moves the health bar and the "dead" threshold. The health number is synced, but the max is not.
- Proposed sync: host event on max-health change. Max health is part of the existing health sync if the health message carries it.
- Priority: HIGH (health bar and death threshold).

---

## E. Shields and damage redirection

### E1. Shields  [X]
- Field: `theShieldHealth` (`Plant.cs:2179`). `GetShield(float)` (`Plant.cs:4015`) overrides: `SuperFurnace.cs:171`, `UltimateBamboo.cs:101`,
  `ZombieEndoFlame.cs:110`. `DecreateShield(int)` (`Plant.cs:4110`) override: `UltimatePortalNut.cs:573`. `TakeDamage` (`Plant.cs:4094`) overrides: 54 (shield absorbs first).
- The HP bar shows the shield through `HealthSlider.ShieldValue` (`UpdateText` `Plant.cs:3989`, `[X]` callees).
- Travel-rogue state: `travelRogueShieldHealth` (`SavePlantData`) and `TravelRogueManager.InvestmentShieldMultiplier` (`[X]`, `GetShield` callees).
- Why it differs: the health number is synced, but the shield is not in the skip list. A joiner's shield can be wrong.
- Proposed sync: host event on every shield change, or include shield in the health message.
- Priority: **HIGH**.

### E2. Redirected damage and heal (random neighbour)  [X]
- `Plant.InsteadRecover()` (`Plant.cs:4027`): callees `Lawnf.Get3x3Plants` and `Random.RandomRangeInt` `[X]`. Called from `Plant.Recover` (`:4000`).
- `Plant.Instead(int theDamage)` (`Plant.cs:4147`, virtual): callees include `RealTakeDamage`, `Lawnf.Get3x3Plants`, `Lawnf.Get1x1Plants`,
  `TravelRoguePlant.HasEnergyShield`, `Lawnf.GetCrackStatus` `[X]`. Overrides (13): `Apple.cs:91`, `Bamboo.cs:103`, `BigWallNut.cs:220`,
  `HypnoPumpkin.cs:145`, `MachineNut.cs:93`, `NutBlover.cs:60`, `ObsidianJalapeno.cs:69`, `PuffPumpkin.cs:110`, `SuperMachineNut.cs:72`,
  `UltimateBigSniper.cs:1008`, `UltimateMachineNut.cs:54`, `UltimateSeaShroom.cs:233`, `UltimateTallNut.cs:261`.
- `Recover(float health, DamageType, bool particle, bool continuous)` (`Plant.cs:4000`, 6 overrides: `LotusSpruce.cs:116`, `SuperJalaNut.cs:87`,
  `ThreeNut.cs:89`, `UltimateBamboo.cs:86`, `UltimateChomper.cs:630`, `ZombieEndoFlame.cs:95`).
- Why it differs: the random neighbour is picked on whichever client runs the hit, so one client may hurt a different plant.
- Proposed sync: host decides the target plant and sends the redirect as an event (source id, target id, amount).
- Priority: **HIGH**.

### E3. Damage rolls  [X]
- `Plant.GetDamage(int)` (`Plant.cs:4134`, virtual) callees: `Random.Range`, `TravelMgr.get_LuckyStrike`, `Lawnf.TravelInvest`, `Lawnf.TravelAdvanced` `[X]`.
  Overrides (10): `CaltropNut.cs:110`, `EmeraldUmbrella.cs:135`, `LanternUmbrella.cs:189`, `MelonNut.cs:516`, `ObsidianWallNut.cs:158`,
  `PuffPumpkin.cs:123`, `UltimateBigSniper.cs:813`, `UltimatePortalNut.cs:585`, `UltimateSeaShroom.cs:246`, `WaterShieldshroom.cs:133`.
- Why it differs: a lucky-strike roll changes damage. The result is health, which is synced, so only the host should ever call this.
- Proposed sync: host-only. Joiners must never call `GetDamage` or `TakeDamage`.
- Priority: MEDIUM (HIGH if any joiner path calls `TakeDamage` locally).

---

## F. Star level and upgrades

### F1. Star level (`theLevel`) and upgrade paths  [X]
- Fields: `theLevel` (`Plant.cs:2244`), `starUp` (`:3145`), `shootingLevel` (`:2296`), `shootingCurse` (`:2309`), `killCount` (`:2322`).
- Methods: `Upgrade(int targetLevel, bool free, bool abyss)` (`Plant.cs:4780`, callees `Board.UseSun`, `Lawnf.GetPlantUpgradeCost`,
  `PlantDataManager.GetPlantData`, `GameAPP.PlaySound`, `CreateParticle.SetParticle`) `[X]`. `StarUp()` (`:4795`, calls `UpdateStarIcon`) `[X]`.
  `OnStarUp()` (`:4806` virtual, overrides: `EndoFlame.cs:147`, `Imitater.cs:142`, `UltimateChomper.cs:694`, `UltimateFume.cs:508`,
  `UltimateGatling.cs:247`, `UltimateGloom.cs:413`, `UltimateMelon.cs:69`, `UltimateStar.cs:171`). `UpgradeEvent(int)` (`:4818`, override `Chomper.cs:143`).
  `UpdateStarIcon()` (`:4769`, creates the star icon via `Resources.Load` and `Instantiate` `[X]`).
- Callers `[X]`: `Upgrade` from `Mouse.TryToSetPlantByCard`, `SavePlantData.LoadData` (on load), strategy `OnBoardStart`, `EveManager.OnGameStart`, `BejeweledManager.MatchPlantUpdate`.
  `StarUp` from `UltimateStarStrategy` etc. (`OnBoardStart`), `SavePlantData.LoadData`, `UpgradeEventPlantNode.Execute`.
- Why it differs: `Upgrade` charges `Board.UseSun`. If a joiner runs it, the sun is charged twice. Star level changes damage and HP through `Level` adders (D1).
- Proposed sync: host event `PlantUpgraded(id, newLevel)` after `Upgrade` or `StarUp`. The joiner calls nothing, it only updates the icon. The sun charge stays on the host.
- Priority: **HIGH** (damage). The star icon itself is LOW.

### F2. Plant type changes on upgrade and self-replacement  [X]
- Already covered in notes section 14 (SunShroom, Wheat, EndPumpiner, AllPeater). Here: `AllPeater.ChangeType()` is a click action (see G3).
- Priority: MEDIUM.

---

## G. Targeting, clicks, and player input

### G1. Target fields and target search  [X]
- Fields: `targetPlant` (`Plant.cs:1960`), `targetZombie` (`:1990`), `followed` (`:1975`, `SuperGatlingBlover`), `shoot` (`:2005`), `shoot2` (`:2020`),
  `connectPlant` (`:2110`), `jalapuff` (`:2125`), `next` / `pre` (`:2035`, `:2050`), `snakeNext` / `snakePre` (`:2065`, `:2080`), `zombieList` (`:1885`).
- Search methods (all decide targets locally): `SearchZombie()` (`Plant.cs:4446`, 46 overrides), `SearchUniqueZombie(Zombie)` (`:4516`, 9 overrides),
  `SearchBoss()` (`:4411`, `GloomShroom.cs:185`), `SearchGoldMagnet()` (`:4504`), `Shootable()` (`:4480`, 16 overrides, includes `ScaredyShroom.cs:82`,
  `TowerPlant.cs:338`, `Tower_sunmine.cs:188`), `AttackLandZombie` (`:4529`), `CanHoverGardenShoot` (`:4492`).
- Connections: `Connected(Plant)` (`:4542`, `LaserUmbrella.cs:770`), `DisConnected` (`:4554`, `LaserUmbrella.cs:782`).
- Why it differs: each client picks its own nearest or unique zombie. The aim (and what gets hit) diverges, which is why the design syncs bullets. Bullets are synced, but the choice of which plant fires and at what can still diverge when the plant decides locally.
- Proposed sync: the host sends the target id (`targetZombie`) with each shot, and a periodic snapshot. Joiners must not re-run the search.
- Priority: **HIGH** for `Shootable` and `SearchZombie` (decides firing). MEDIUM for aim-only fields.

### G2. Attribute countdown (generic plant timer)  [X]
- Fields: `attributeCountdown` (`Plant.cs:2794`), `eventAttributeCountdownMaximum` (`:2807`), `lastEventAttributeCountdown` (`:2820`),
  `attributeCountdownCompletionPending` (`:2833`), `attributeCountdownRevision` (`:2846`), `attributeCount` (`:2283`),
  `AttributeCountdownMaximum` (`:3336`), `AttributeCountdown` (`:3351`), `attributeSpeed` (`:2517`), `attributeFloat` (`:2530`).
- Methods: `AttributeEvent()` (`:4378`, 106 overrides), `UpdateAttributeCountdown(float elapsed)` (`:4958`, caller `BigWallNut.Update` `[X]`),
  `SetAttributeCountdown(float remaining, float maximum)` (`:4970`, caller `SetPlantAttributeCountdownNode.Execute` `[X]`),
  `SetAttributeCountdownValue(float)` (`:4983`, called from `PlantUpdate`, `[X]`).
- Why it differs: this is the generic per-plant timer used by arming, chew, sun-shroom growth, and more. It ticks locally.
  `attributeCountdownRevision` suggests a 4.1 re-arm counter. The revision can differ between clients.
- Proposed sync: host event on `SetAttributeCountdown` and on each `AttributeEvent` fire (carry remaining time and revision). Periodic snapshot for long countdowns.
- Priority: **HIGH**.

### G3. Click abilities (player input, not plant-owned)  [X]
- `Mouse.LeftClickWithNothing` (`[X]` callees) directly calls plant behaviour: `AllPeater.ChangeType` (player click), `SunStar.Shoot`, `DoomFume.Shoot`,
  `DeathChomper.Bite`, `UltimateWinterMelon.TrySummon`, `CreatePlant.SetPlant`, `PinkOnion.SetMain`, `ScaryPot.Hitted`, `GoldScaryPot.Hit`, `Mouse.TryToPickPlant`.
- Plant overrides of `OnClicked(Mouse)` (`Plant.cs:4895`, 18 overrides, verified by file scan): `AncientSunNut.cs:102`, `CactusFume.cs:85`,
  `CornFume.cs:35`, `FireSniper.cs:119`, `HypnoCattailGirl.cs:564`, `IcePumpkin.cs:152`, `JalaPumpkin.cs:165`, `LanternPea.cs:887`,
  `Paintingflower.cs:293`, `Pumpiner.cs:209`, `UltimateBigSniper.cs:1021`, `UltimateCornFume.cs:427`, `UltimateJalaGatling.cs:370`,
  `UltimateJalaPuff.cs:405`, `UltimateLanternSplit.cs:415`, `UltimatePortalNut.cs:610`, `UltimateSpring.cs:101`, `VectorPlant.cs:249`.
- `SetTargetByMouse(Mouse)` (`Plant.cs:4933`, 8 overrides: `FireSniper.cs:144`, `HypnoCattailGirl.cs:577`, `Paintingflower.cs:306`,
  `UltimateBigSniper.cs:1034`, `UltimateJalaPuff.cs:429`, `UltimateLanternSplit.cs:428`, `UltimateSpring.cs:77`, `VectorPlant.cs:262`).
- `CreateCannonTarget(Mouse)` (`Plant.cs:4921`, callers `FireSniper.OnClicked`, `HypnoCattailGirl.OnClicked` `[X]`) creates a target object.
- `OnEat(Zombie)` (`Plant.cs:4945`, overrides: `GarlicBlover.cs:37`, `GarlicStar.cs:40`, `HypnoTorch.cs:31`, `IcePumpkin.cs:115`,
  `JalaPumpkin.cs:117`, `MoneyHypnoShroom.cs:123`, `ObsidianWallNut.cs:187`, `StarHypno.cs:182`).
- `UseItem(BucketType, Bucket)` (`Plant.cs:4881`, overrides: `CherryMagnet.cs:372`, `HypnoMagnet.cs:58`, `MagnetBox.cs:174`, `MagnetInterface.cs:313`,
  `SunMagnetShroom.cs:55`, `SuperMachineNut.cs:119`, `UltimateHypno.cs:155`). `TryUseCard` (`Plant.cs:4863`, overrides `UltimateIceDoom.cs:438`, `UltimateSeaShroom.cs:295`).
- Why it differs: a player clicks on their own screen. Joiner input is not synced unless it is forwarded. Also `Mouse.TryToSetPlantByCard` `[X]` calls `Board.UseSun`, `Plant.Upgrade`, and `TryHamburgerPlant`, `TryRepairPlant`, `TrySubmarinePlant`, `TryChomperPlant`, `TryEatSeashroom`.
- Proposed sync: forward the click as an intent (plant id, click kind, target) to the host. The host runs the ability and syncs the result (existing bullet and death events cover most). Do not run these on joiners.
- Priority: **HIGH** (input routing), not a state sync.

### G4. Plant targets that depend on the cursor  [X]
- `SetTargetByMouse` and `CreateCannonTarget` store the aim in `cannonTarget` (`Plant.cs:2582`). Joiner cursor position is local.
- Priority: HIGH as input (forward to host), MEDIUM as state.

---

## H. Appearance, visual-only, and health text

### H1. Sprite by health (ReplaceSprite and Broken)  [X]
- `ReplaceSprite()` (`Plant.cs:4049`, virtual, 32 overrides: `AncientSunNut.cs:64`, `Bamboo.cs:67`, `BedRockTallNut.cs:27`, `BucketPlant.cs:43`,
  `CactusNut.cs:51`, `DiamondPotatoNut.cs:44`, `FrozenPear.cs:84`, `HypnoPumpkin.cs:158`, `IcePumpkin.cs:104`, `JalaPumpkin.cs:106`,
  `KelpNut.cs:102`, `MagnetSquashNut.cs:1232`, `NutBlover.cs:33`, `NutChomper.cs:249`, `NutFume.cs:172`, `NutShooter.cs:43`, `NutUmbrella.cs:58`,
  `PotatoNut.cs:111`, `PotatoPumpkin.cs:30`, `PuffPumpkin.cs:136`, `ScaredyNut.cs:118`, `SeaNut.cs:76`, `SunNut.cs:96`, `SuperChomper.cs:199`,
  `SuperGatlingPumpkin.cs:61`, `SuperNutShooter.cs:70`, `ThreeNut.cs:78`, `TowerNut.cs:65`, `UltimateHugeNut.cs:575`, `UltimateHypnoPumpkin.cs:277`,
  `UltimateSniperGatling.cs:419`, `WallNut.cs:50`).
- `Broken()` (`Plant.cs:4059`) and `Lawnf.GetCrackStatus` `[X]` (seen in `Instead` callees).
- `skinType` (`Plant.cs:2140`) is the sprite variant (see A1).
- Why it differs: crack thresholds are computed from health. Health is synced, so these should match if the sprite is recomputed after the synced health arrives.
- Proposed sync: local-ok if derived from synced health and skin type. Send `skinType` (A1).
- Priority: MEDIUM.

### H2. Health text, health bar, and shield bar  [X]
- `InitText()` (`Plant.cs:3967`, `Resources.Load`, `Instantiate`, `HealthSlider.Show`), `OnAfterInitText()` (`:3978`, 40 overrides),
  `UpdateText()` (`:3989`, 4 overrides: `SuperSpruce.cs:59`, `WaterBamboo.cs:80`, `WaterShulk.cs:80`, `WaterSpruce.cs:93`).
- Fields: `healthSlider` (`Plant.cs:1915`).
- Priority: LOW (local-ok, derived from synced health and shield).

### H3. Colour, tint, and brightness  [X]
- `SetColor(Color)` (`Plant.cs:3883`, overrides `HolographicPlant.cs:161`, `UmbrellaSquash.cs:1856`), `SetBrightness(float)` (`Plant.cs:4283`, override `HypnoCattailGirl.cs:472`).
- Fields: `brightness` (`Plant.cs:2478`), `currentLightLevel` (`:2361`), `alwaysLightUp` (`:2976`), `lightCountDown` (`:2859`), `flashCountDown` (`:2872`), `isFlashing` (`:3093`).
- `FlashOnce()` (`Plant.cs:4160`, about 91 callers, mostly on damage), `FlashUpdate()` (`:4295`, uses `Time.fixedDeltaTime`).
- `LunarCabbage.lightLevel` (`LunarCabbage.cs:30`, `int`): a light-level value. `[?]` Check whether it changes gameplay (it may affect shooting or range).
- Priority: LOW (cosmetic), except `LunarCabbage.lightLevel` (MEDIUM until checked).

### H4. Visual child objects and effects  [X]
- Plant fields: `sortingGroup` (`Plant.cs:1900`), `maliangRenderer` (`:3218`), `levelIcon` (`:1930`), `cheatIcon` (`:1945`), `cols` (`:3233`),
  `hoverGardenPlant` (`:3263`), `onDestroy` (`:3248`).
- Subclass child objects (examples): `KelpNut.arm1` / `arm2` (`KelpNut.cs:41`, `:56`), `Hamburger.r1` / `r2` / `r3` (`Hamburger.cs:221`-`251`),
  `LanternNut.lanternLight` (`LanternNut.cs:30`), `Plantern.lanternLight` (`Plantern.cs:30`), `IceLaserUmbrella.lanternLight` (`IceLaserUmbrella.cs:295`),
  `LanternCactus.lightShine` / `LanternFume.lightShine` / `LanternMagnet.lightShine` / `LanternStarFruit.lightShine` (ParticleSystem fields, `:28`, `:24`, `:24`, `:26`),
  `UltimateWinterMelon.stage2` / `stage3_1` / `stage3_2` (`:132`, `:147`, `:162`).
- Shadows: no plant-owned shadow object was found in `Plant.cs` or `Entity.cs`. Shadow code is in `LightShadowManager.cs` (not plant-specific). `[N]`.
- Particles: no particle field in `Plant.cs`. Particles are spawned through `ParticleManager.SetParticle` and `CreateParticle.SetParticle` (callees of `PlantUpdate`, `Recover`, `Instead`, `Die`, `Upgrade`).
- Priority: LOW (cosmetic-ok). Any child whose presence affects gameplay (for example `Hamburger.r1`-`r3` if they gate shots) is MEDIUM. Not verified.

---

## I. Hover Garden, Travel Rogue, Abyss, Auto Chess, and other mode state

These modes add plant state that lives in mode objects, not in `Plant`. The co-op design should only sync them if those modes are in scope.

- `Plant.hoverGardenPlant` (`Plant.cs:3263`, `HoverGardenPlant`), `SavePlantData.hoverGardenPlant` (`HoverGardenPlantData`).
- `Plant.CanHoverGardenShoot` (`Plant.cs:4492`) and `Random.InitState` (`Hover Garden`, notes section 1).
- Travel Rogue: `SavePlantData.travelRoguePlant` (`TravelRoguePlantData`), `travelRogueShieldHealth` (`SavePlantData`), `travelRogueEquipmentAura`, and calls to `TravelRoguePlant.HasEnergyShield`, `TravelRogueManager.InvestmentShieldMultiplier`, `TravelRogueEquipmentRuntime.HealingMultiplier`, `TravelMgr.get_LuckyStrike` (random).
- Abyss: `AbyssData.AddPlants`, `AbyssManager.ApplyBuffEffect`, `AbyssLevelData.OnBoardStart`. `Plant.AttributeEvent` callers in these files.
- Auto Chess: `AutoChessSaveSystem.CreatePlantFromSaveData`, `AutoChessLevel.ReinforcePlant`.
- Bejeweled: `BejeweledManager.MatchPlantUpdate` (`Plant.Upgrade` caller), `BejeweledManager.MoveRestPlantsInBejaw` (`Plant.MoveBox` caller).
- Priority: MEDIUM to LOW, depending on whether those modes are supported. The mode-specific random calls (`LuckyStrike`, `HappyRandomPlant`) are HIGH if the mode is supported.

---

## J. Special and rarely used state  [X unless marked]

- **Present and gift plants.** `Present.Start`, `Present.RandomPlant`, `Present.HappyRandomPlant`, `Present.SuperRandomPlant`, `PresentZombie.Start`, `UltimatePresentKelp.OnZombieDeath`. The random plant type is rolled locally. Priority HIGH (the spawned plant identity differs).
- **Treasure mine.** `TreasureMine.DropCard` and `TreasureMine.AnimGive` (random), fields `timer` (`TreasureMine.cs:116`), `flashTimer` (`:129`), `restPlant` (`:142`). Priority MEDIUM.
- **Deathchomper.** `DeathChomper.KillPlant` and `DeathChomper.KillPlants` roll random victims. Priority HIGH (decides which plants die, must be host-only; death events already synced).
- **Wheat.** `Plant.WheatUpdate` (`Plant.cs:4389`, `Random.RandomRangeInt` and `CreatePlant.SetPlant` `[X]`), `wheatType` (`Plant.cs:2257`), `wheatTime` (`:2885`), `SetWheat` (`:4400`), `Wheat.recover` (`Wheat.cs:16`), `ImitateWheat`. Priority HIGH (decides what the wheat becomes).
- **Umbrella blocks.** `BloverUmbrella.Block`, `UmbrellaSquash.Block`, `Umbrellaleaf._DelayBlock_d__7` (`blocking` at `Umbrellaleaf.cs:228`), `CabbageUmbrella.OnTriggerEnter2D`, `EmeraldUmbrella.OnTriggerEnter2D` (all random). Priority MEDIUM (bullet hits are host-synced, but the block roll itself must be host-only).
- **Laser umbrella.** `LaserUmbrella` `Connected` / `DisConnected` and `Channel` timers: `explodeTimer` (`LaserUmbrella.cs:501`), `healTimer` (`:514`). Priority MEDIUM.
- **Magnet family.** `MagnetBox.UpdateMagnetCount` (`MagnetBox.cs:201`), `magnetCount` (`Plant.cs:2231`), `CherryMagnet.UseItem` (random). Priority MEDIUM.
- **Tower plants.** `TowerPlant.attackTimer` (`TowerPlant.cs:195`), `attackInterval` (`:208`), `basicDamage` (`:169`), `TowerPlant.SetTowards` (called from the card path). Priority MEDIUM (tower mode only).
- **Pot cooldowns.** `IcePot.coolTimer` (`IcePot.cs:16`), `ScaredyPot.timer` (`ScaredyPot.cs:72`), `ThreePot.timer` (`ThreePot.cs:44`), `JalaPot._AddSpeed_d__19` `jalaCD` (`JalaPot.cs:193`). Priority MEDIUM.
- **Sea and lotus recovery.** `LotusSpruce.recoverTimer` (`LotusSpruce.cs:30`), `PortalNut.snapshotInterval` / `lastSnapshotTime` / `restored` / `invincibleTimer` (`PortalNut.cs:37`, `:50`, `:78`, `:91`). The portal nut restores a saved state (snapshot). Priority HIGH for `PortalNut` if the snapshot is host-only; otherwise MEDIUM.
- **Death and die-event lists.** `DieEvent`, `DieEventMustExecute`, `OnDestroy` (`Plant.cs:4588`, `:4600`, `:4611`) are folded COMDAT methods. Do not hook them directly (notes section 0).

---

## K. Save and load paths that carry plant state  [X]

- `Plant.BeforeSerialized(SavePlantData)` (`Plant.cs:4995`) and `AfterDeserialized(SavePlantData)` (`:5007`) are virtual and show a large caller set (folded). The fields the game actually saves (`SavePlantData.cs`) are:
  `thePlantColumn`, `thePlantRow`, `thePlantType`, `thePlantHealth`, `theLilyType`, `thePlantStage`, `theAttributeCount`, `theLevel`,
  `imitatless`, `diemeanlose`, `uncrashable`, `starUp`, `towards`, `upgradeType`, `objects`, `attachedFlyJson`, `travelRoguePlant`, `hoverGardenPlant`,
  `travelRogueShieldHealth`, `travelRogueEquipmentAura`.
- This list is a good checklist: anything the game saves is state a joiner needs at join time.
- Note: `SavePlantData` does not contain `thePlantMaxHealth`, `theShieldHealth`, `damageAdder`, `healthAdder`, `speedAdder`, `eveBuffs`, or the countdowns. Those are not saved by the game, so a late joiner will not get them from the save format.
- Priority: HIGH for the join snapshot. The join snapshot must include everything in D, E, and G2 that is active.

---

## L. Appendix: subclass timers, flags, and counters (from the subclass scan)

Selected from the full scan (`subclass_state.txt`, about 1145 entries, not durable). Format: `Class.field (file:line)`.
Flags that gate behaviour are included. Animation-only timers are omitted.

Gameplay timers and flags:
- `Chomper.swallowMaxCountDown` (Chomper.cs:45), `Chomper.canToChew` (Chomper.cs:58)
- `Tower_cherryChomper.swallowMaxCountDown` (Tower_cherryChomper.cs:66), `canToChew` (:79)
- `ChomperPumpkin.supplyTimer` (ChomperPumpkin.cs:176)
- `SuperChomper.timer` (SuperChomper.cs:71), `UltimateChomper._Shooting_d__14.undeadTimer` (UltimateChomper.cs:549), `undeadCD` (:562)
- `PotatoMine.isAready` (PotatoMine.cs:50), `flashInterval` (:78), `flashTime` (:91), `nearestZombie` (:63), `exploded` (:104)
- `PotatoNut.flashInterval` (PotatoNut.cs:56), `flashTime` (:69); `PotatoFume.flashTimer` (PotatoFume.cs:25)
- `CoffeeBean` (no timer exposed, only stubs CoffeeBean.cs:174-216)
- `SunShroom.isGrowen` (SunShroom.cs:28), `timer` (:41)
- `Producer`, `Hamburger`, `Marigold`: timers exposed through base `thePlantProduceCountDown` (Plant.cs:2781)
- `TreasureMine.timer` (TreasureMine.cs:116), `flashTimer` (:129), `restPlant` (:142)
- `ThreeMine.shootingTimer` (ThreeMine.cs:141), `shootingCD` (:154); `Tower_threeMine` same at (:143), (:156)
- `MelonScaredy.FullChargeTime` (MelonScaredy.cs:93), `MaxChargeDamage` (:106), `chargedShotPending` (:132), `releasingCharge` (:145), `chargeTime` (:158), `HasChargedShot` (:199)
- `ScaredyNut.timer` (ScaredyNut.cs:47), `timer2` (:60); `ScaredyPot.timer` (ScaredyPot.cs:72)
- `ThreeScaredy.BurstInterval` (ThreeScaredy.cs:88), `burstTimer` (:142)
- `Shooter.dreamTime` (Shooter.cs:41), `onShootTimes` (:54), `fastShootTimer` (:67)
- `GatlingDoomScaredy.timer` (GatlingDoomScaredy.cs:32), `doomTimes` (:19); `DoomGatling.doomTimes` (DoomGatling.cs:17)
- `DoomSniper.crazeTimer` (DoomSniper.cs:39); `SuperGatlingBlover.searchCountdown` (SuperGatlingBlover.cs:34)
- `SuperTorch.fireCountDown` (SuperTorch.cs:23); `SquashTorch.fireTimes` (SquashTorch.cs:19); `TorchPumpkin.fireTimes` (TorchPumpkin.cs:21)
- `MelonFume.timer` (MelonFume.cs:36); `PuffSquash.timer` (PuffSquash.cs:82); `ThreePot.timer` (ThreePot.cs:44)
- `SuperFurnace.timer` (SuperFurnace.cs:115); `SuperSnowGatling.timer` (:37); `SuperThreeGatling.timer` (:31); `SuperCaltropPot.timer` (SuperCaltropPot.cs:216), `butterTime` (:137)
- `IcePot.coolTimer` (IcePot.cs:16); `JalaPot._AddSpeed_d__19.jalaCD` (JalaPot.cs:193); `DragonPot._PierdUpdate_d__14.jalaCD` (DragonPot.cs:507), `cherryCD` (:520)
- `LaserUmbrella.Channel.explodeTimer` (LaserUmbrella.cs:501), `healTimer` (:514)
- `LanternUmbrella.recoverEnergyTimer` (LanternUmbrella.cs:48)
- `LanternPea._ChargePlant.plant` (LanternPea.cs:466), `_attackTimer_5__2` (:481), `targets` (:696)
- `LotusSpruce.recoverTimer` (LotusSpruce.cs:30)
- `PortalNut.snapshotInterval` (PortalNut.cs:37), `lastSnapshotTime` (:50), `restored` (:78), `invincibleTimer` (:91)
- `UltimatePortalNut._OpenBlackHole_d__14.blackHoleCD` (UltimatePortalNut.cs:430), `RecordTimesPerSecond` (:388)
- `UltimateHugeNut._GetMultiplier_d__5.cd` (UltimateHugeNut.cs:317)
- `UltimateJalaNut.coolTime` (UltimateJalaNut.cs:26)
- `UltimateHypnoPumpkin.__c__DisplayClass8_1.hypnoTimer` (UltimateHypnoPumpkin.cs:197)
- `UltimateMagnet.AttrackedBucket.existTimer` (UltimateMagnet.cs:122)
- `UltimateStarBlover.accTimer` (UltimateStarBlover.cs:28), `AccelerateTime` (:56, override)
- `StarBlover.AccelerateTime` (StarBlover.cs:169, virtual)
- `ThreeSpike.shootTime` (ThreeSpike.cs:32), `shootMaxTime` (:45)
- `FireSniper.restPointCount` (FireSniper.cs:46); `TowerPlant.attackTimer` (TowerPlant.cs:195), `attackInterval` (:208), `basicDamage` (:169)
- `Tower_iceGloom.slowTimer` (Tower_iceGloom.cs:28)
- `Tower_sunmine.nearestZombie` (Tower_sunmine.cs:67), `flashInterval` (:82), `flashTime` (:95)
- `Thrower.flightTime` (Thrower.cs:52); `WaterBallista.FillingTimer` (WaterBallista.cs:36)
- `SeaMagnet.attractTime` (SeaMagnet.cs:20), `isGrown` (:33); `SeaLantern.isGrowen` (SeaLantern.cs:26)
- `SeaCactus.growLevel` (SeaCactus.cs:32); `SunSeaShroom.growLevel` (SunSeaShroom.cs:22); `SeaStarfruit.growLevel` (SeaStarfruit.cs:23)
- `SwordShieldshroom.time` (SwordShieldshroom.cs:18)
- `LunarCabbage.lightLevel` (LunarCabbage.cs:30, int)
- `KelpMine_water._FlashLight_d__7.flashTimer` (KelpMine_water.cs:221)
- `IceMine._OnFlash_d__8` (flash coroutine, IceMine.cs:283)
- `UltimateFurnace._EssenceUpdate_d__8._timer_5__2` (UltimateFurnace.cs:74, int)
- `DoomBlover.timer` (DoomBlover.cs:26)
- `HypnoEmperor.restHealth` (HypnoEmperor.cs:33); `UltimateFireSeaShroom.rest` (UltimateFireSeaShroom.cs:55, int)
- `CursePumpkin.curseCountdown` (CursePumpkin.cs:156), `CurseInterval` (:128)
- `IFVIronPuff._PierceZombieRecursive_d__11.sniperTimer` (IFVIronPuff.cs:543), `pultTimer` (:556)
- `BigSpikeRock.SpikeState.recoverCountdown` (BigSpikeRock.cs:110), `spikeRecoverTime` (:270), `spikeHitTime` (:284)
- `CattailLour._FlyUpdate_d__7._timer_5__3` (CattailLour.cs:149)
- `Lichen._SummonWeapon_d__3._timer_5__3` (Lichen.cs:108); `ShieldLichen._AnimShoot_d__4._timer_5__3` (ShieldLichen.cs:224)
- `Umbrellaleaf._DelayBlock_d__7.blocking` (Umbrellaleaf.cs:228)
- `HypnoCattailGirl._SpineShoot_d__11.idleTimer` (HypnoCattailGirl.cs:405)
- `PinkOnion._Attacking_d__7._holdTimer_5__2` (PinkOnion.cs:140)
- `MixedPlant._FusionAnimation_d__4._elapsedTime_5__3` (MixedPlant.cs:182)
- `UltimateBigSniper._KillLine_d__29._timer_5__3` (UltimateBigSniper.cs:110)
- `Squash._MoveToZombie_d__17` (`_moveTime_5__3`, `startTime`, `endTime`) (Squash.cs:128-339); `GoldSquash._MoveToZombie_d__14` (GoldSquash.cs:141)
- `MagnetSquash._StrikeIron_d__16` (`riseTime` :1016, `moveIronTime` :1029, `fallTime` :1042, `impactTime` :1094, `hoverTime` :1107) (MagnetSquash.cs)
- `UmbrellaSquash._StrikeProjectile_d__55` (`projectileMoveTime` :1290, `fallTime` :1303, `impactTime` :1355, `hoverTime` :1368, `squashStartTime` :1637) (UmbrellaSquash.cs)

---

## M. Probes to confirm the open items

1. Log `skinType`, the Animator normalized time, and `AttributeCountdown` right after spawn on host and one joiner (A1, C1).
2. Log `CreateItem.SetCoin` calls from producers on a joiner, to see whether joiners ever produce suns locally (B1).
3. Log `DisablePlant.disabledPlants` and `Plant.TryBeActive` on both clients during a sleep event (C2).
4. Check `LunarCabbage.lightLevel` against shooting behaviour (H3).
5. Check that `Plant.Upgrade` is never called on a joiner, since it charges `Board.UseSun` (F1, G3).
6. Confirm whether `TakeDamage` or `GetDamage` run on joiners at all (E3).
7. Confirm the coffee bean wake path by reading `CoffeeBean.AttributeEvent` (C2).

## Open questions for the lead

- Are joiners running plant `Update`/`FixedUpdate` at all? If the mod disables plant logic on joiners, most of A3, A4, and C4 drop to LOW. The design doc should say which.
- Is `CreateItem.SetCoin` already synced? If not, B1 is the largest gap.
- Is the shield (E1) already included in the health message? The skip list says health number only.
