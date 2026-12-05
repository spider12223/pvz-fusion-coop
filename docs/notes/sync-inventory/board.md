# Board-level sync inventory (not plants, not zombies)

Source: decompiled proxies at `C:\Users\admin\AppData\Local\Temp\claude\s\671517941305\scratchpad\survey\src41\`.
Paths below are relative to that root (`Il2Cpp/...` unless stated). Line numbers are from the proxy files.

How to read the evidence:
- Method bodies are stubs. Findings come from field and property names, method signatures, enum values and class names.
- `cc=N` is the `[CallerCount]` attribute: static call sites found in the xref cache. `cc=0` means none were found, which usually means Unity messages, coroutines or virtual dispatch.
- Anything marked **verify** needs a runtime log (Harmony postfix on both host and joiner) before it is trusted.

Already synced and skipped: plant and zombie existence, type, position, health; zombie death reason; animator state; bullets; suns (spawn and motion); explosions; level start and end; game speed; shared sun total.

---

## 1. Lawn mowers (the known bug), in detail

### 1.1 What exists

- `MowerType` enum (`Il2Cpp/MowerType.cs:161-169`): `LawnMower=0, PoolMower=1, Cleaner=2, SolarMower=4, LunarMower=5`.
- Class chain: `Mower` (`Il2Cpp/Mower.cs:10`, MonoBehaviour), `SolarMower` (`SolarMower.cs:225`, extends Mower), `LunarMower` (`LunarMower.cs:177`, extends SolarMower). Also `EntityType.Mower` (`Il2Cpp/EntityType.cs:11`).
- `Mower` fields: `theMowerRow` int (50), `theMowerType` (63), `axis` Transform (76), `started` bool (91), `board` (104), `speed` float (119), `rb` Rigidbody2D (132), `anim` Animator (147), `zombieLayer` LayerMask (162). Getter `Column` (175) calls native code.
- `Mower` methods:
  - `Awake` (217, virtual), `Update` (228, virtual)
  - `MoveWaterUpdate` (239, public, cc=2): pool-level movement
  - `FixedUpdate` (250, private)
  - `OnTriggerStay2D(Collider2D)` (261, cc=0): Unity physics callback. This is where zombie contact starts a mower.
  - `AttackZombie(Zombie)` (273, virtual, cc=0)
  - `StartMove()` (285, cc=1)
  - `Die()` (296, cc=3)
- `SolarMower`: `timer` (237), `maxTimer` (250), `Update` (276), `AnimShoot` (287, virtual). `LunarMower.AnimShoot` override at `LunarMower.cs:193`.
- `CreateMower` (`Il2Cpp/CreateMower.cs:12`), static singleton:
  - `_instance` (30), `Instance` (60)
  - `PathDic` Dictionary<MowerType,string> (45): prefab path per mower type
  - `SetMowers(BoxType[] roadtype)` (90, cc=2): creates the row mowers
  - `SetMowerOnRoad(BoxType, int row)` (102, private, cc=0)
  - `SetMower(MowerType, float x, int row)` (115, returns Mower, cc=5)
  - `SetTransform(Mower, int row)` (130, private, cc=0)
- `Board.mowerArray`: `List<Mower>` (`Il2Cpp/Board.cs:2702`).
- `Board.disableMower`: a field of the `BoardTag` struct (`Board.cs:478`; struct starts at line 24). This is per-level config.
- `InitBoard.InitMower()` (`Il2Cpp/InitBoard.cs:2340`, cc=2). It runs in the `InitBoard` state machine, after `WaitPlayerSelect`.
- `InitBoard.MoveMowers(GameObject)` (`InitBoard.cs:2351`, IEnumerator, state class `_MoveMowers_d__24` at line 830): the intro slide-in, one coroutine per mower.
- `BoardSpawner` (`Il2Cpp/BoardSpawner.cs`):
  - `mowerSpawns` Dictionary<int,int> (295)
  - `rowsSpawns` Dictionary<int,int> (280)
  - `MowerStart(int row, int wave)` (504, cc=1)
  - `ResetMowerProtection()` (517, cc=1)
  - `IsRowProtected(int row)` (528, cc=4)
  - `GetUnprotectedRows()` (541, cc=0)
  - `GetRandomRow()` (553, cc=5), `GetRandomLandRow()` (565), `GetRandomWaterRow()` (577)
  - `SummonZombies(int wave)` (361, cc=2)
- Stats and UI that depend on mower count:
  - `BoardStatistics.mowerUsedCount` (`Il2Cpp/BoardStatistics.cs:424`)
  - `Lawnf.GetMowerCount(Board)` static (`Il2Cpp/Lawnf.cs:1613`, cc=0)
  - `LevelResultMenu.mowerUsedText` (`LevelResultMenu.cs:433`)
  - `SettlementData.restMower` (`SettlementData.cs:32`, ctor at 70)
- `RoofEntity.mower` (`Il2Cpp/RoofEntity.cs:88`): roof-level mower reference.
- `GameAPP.mower_x` (`Il2Cpp/GameAPP.cs:1129`): static float constant.
- Settings: `CustomMenu_page2.disableMower` Toggle (`CustomMenu_page2.cs:179`). This is a custom-level editor control. **Verify** whether it writes `BoardTag.disableMower` at play time or only at level-authoring time.
- Out of scope for the first playable: Hover Garden (`HoverGardenConfig.enableMowers` 297, `HoverGardenRunData.usedMowers` 325). Travel-rogue (`TravelRogueManager.ResetMowers` 13017, `RefillRewardMowers` 13028, `CheckMowerLoss` 13039; `TravelRogueRunData.lostMowerThisRound` 1928, `roundMowerCount` 1941, `mowerUsedAtRoundStart` 1954).

### 1.2 Lifecycle (inferred from names and caller counts)

1. **Creation (level init).** `InitMower` reads the per-row `BoxType` list (`Board.GetBoxType`, cc=39). It then calls `CreateMower.SetMowers`, which calls `SetMowerOnRoad` per row and `SetMower` for special rows. The result goes into `Board.mowerArray`. Creation is local, and deterministic only if the box types and `disableMower` are the same on every machine.
2. **Intro.** `MoveMowers` runs per mower. Visual only.
3. **Activation.** `Mower.OnTriggerStay2D` runs on every machine's physics. When a local zombie overlaps the mower trigger, the mower calls `AttackZombie` and `StartMove` (cc=1). `BoardSpawner.MowerStart(row, wave)` (cc=1) records the row in `mowerSpawns`. **Verify** that this is the only writer.
4. **Row protection.** `IsRowProtected` (cc=4) and `GetRandomRow` (cc=5) read `mowerSpawns`. Protected rows are excluded from zombie spawns. `ResetMowerProtection` (cc=1) clears it.
5. **Removal.** `Mower.Die` (cc=3) takes the mower out of play. `mowerUsedCount` counts it.
6. **Level end.** `GetMowerCount`, `restMower` and `mowerUsedText` are computed from the local state for the settlement screen.

### 1.3 Why players end up with different numbers of mowers

- **Activation is driven by local physics contact.** `OnTriggerStay2D` runs against each machine's own zombie colliders. Zombie positions are synced, but collision timing is not. On a joiner, a zombie can touch the trigger later, earlier, or never, so a mower can start on one machine and not on another. This is the most likely cause of the known bug.
- **Mower state is not synced.** Only zombie death reasons are synced. A zombie killed by a mower is synced as a zombie death, but the mower's own `started` and `Die` state never reaches the joiner.
- **Row protection changes zombie rows.** `GetRandomRow` picks from `GetUnprotectedRows`. If each machine runs its own spawner, `mowerSpawns` differs, so the zombie spawn rows can differ too.
- **The starting set depends on local box types.** `GetBoxType` and `UpdateBox` (cc=1) decide which rows get a mower type. If box types are computed locally, the set differs from the start.
- **End-of-level numbers are derived.** `restMower` and `mowerUsedCount` come from the local mower list, so they differ once the mowers differ.

### 1.4 Proposed sync for mowers (HIGH)

- **At level start:** host sends a `MowerInit` list of `(row, MowerType, x)` for the initial mowers. Joiners use that list instead of computing it. Alternatively, sync `BoxType` per row and `disableMower`, and prove that the result is identical.
- **Events from host:** `MowerStart(mowerIndex, row, wave)` and `MowerDie(mowerIndex)`. Include the start position so the x-position matches.
- **On joiners:** prefix `Mower.OnTriggerStay2D` and `Mower.AttackZombie` so they do nothing locally (return false). Call `StartMove` and `Die` only from the host events.
- **Spawner:** joiners do not call `BoardSpawner.MowerStart` or `ResetMowerProtection`. The host sends a `ResetMowerProtection` event and the protected-row set. Zombie spawns are already host-driven.
- **Level end:** host sends final `mowerUsedCount` and the remaining mower count. Joiners display these instead of computing them.
- **Harmony caution:** `Mower.Awake`, `Mower.Update` and `Mower.AttackZombie` are virtual. The survey notes that empty virtual methods can share one native body (COMDAT folding), so check the caller count before patching. `Mower.OnTriggerStay2D` has its own cache range and is probably concrete, but confirm before patching.
- **Runtime test:** in one level with mowers, postfix `Mower.StartMove`, `Mower.Die` and `Mower.OnTriggerStay2D` on host and joiner. Compare the counts and the timestamps.

### 1.5 Secondary mower items

- **Mower position and speed (MEDIUM).** Movement after `StartMove` uses `rb` in `FixedUpdate` and `speed`. Neither is synced. Fix by sending the start position in the `MowerStart` event.
- **Pool mower bobbing (LOW, cosmetic; verify).** `MoveWaterUpdate` (cc=2) probably uses `BoardGrid.waterBoxY` and `waterBoxYDeviation`. If the deviation is random per client, the visible offset differs. Leave local, or send the deviation with the box data.
- **Solar and Lunar mowers (MEDIUM).** `SolarMower.timer` and `maxTimer` drive timed `AnimShoot` shots. The bullets themselves are already synced, but the timer start and the shot schedule must come from the host.
- **disableMower (MEDIUM, verify).** `BoardTag.disableMower` is per-level. Check whether any player-side setting can change it at play time. If one can, joiners must use the host's value.

---

## 2. Money and coins (not sun)

- **`Board.theMoney`** (`Il2Cpp/Board.cs:3006`), `maxMoney` (2941), `moneyEfficiency` (2967). Methods: `SetMoney` (4698), `UseMoney` (4710), `GetMoney(float count)` (4722).
  - Changes: pickup, spend (`UseMoney`), cap at `maxMoney`.
  - Differs: each player's coin pickup is a player action. If the total is local, it differs.
  - Sync: treat exactly like the shared sun. Host owns the total and sends `MoneySet(value)` on change. Joiners' pickups are sent to the host as requests. **Priority: HIGH.** The shared sun total is already synced and money is not, so this is a gap. Confirm it is shared before relying on this.
- **`CoinMoney`** (`Il2Cpp/CoinMoney.cs`): fields `moneyPrice`, `theCoinType`, `theMoveType`, `target`, `isLand`, plus physics (`gravity`, `horizontalSpeed`, `verticalSpeed`). Methods `Start`, `Update`, `MoveToPosition`, `Die`.
  - Created by `CreateItem.SetCoin(col, row, theItemType, theMoveType, pos, freeSet)` (`Il2Cpp/CreateItem.cs:83`). This is the same creator as sun.
  - Sync: send the spawn with type, position and value, as is done for suns. The pickup should be a host decision. **Priority: HIGH** (same as money total).
- **`CoinSun`**: already synced (spawn and motion). Leave alone.
- **`MoneyPot`, `MoneyCabbage`, `MoneyCorn`, `MoneyMelon`, `MoneyZombie`, `MoneyUmbrella`, `MoneyHypnoShroom`**: money-producing plants. Their output is a `CoinMoney` spawn, so sync through the same spawn event. Plant-side logic is out of scope.
- **`CoinShroom`** (`CoinShroom.cs`, overrides `ProduceSun`): an item producer, covered by the sun sync.
- **`Board.theTotalNumOfCoin`** (3045): statistic. **LOW.** Derive it, or sync the end value.

## 3. Presents, happy random cards, seed rain (random pick-ups)

- **`Board.CreateRandomPresent()`** (`Board.cs:5055`, cc=2), `SinglePresentUpdate()` (5044, cc=0), `randomPresentTime` (3565). The present content comes from `Present.RandomPlant()` (`Il2Cpp/Present.cs:374`), `SuperRandomPlant(bool free)` (414) and `HappyRandomPlant()` (386). The `Present` class also has `GetPlants`, `SetLevelPlant` and `buff/ulti/minCost`.
  - Differs: the content is random, and the timer is local.
  - Sync: host picks the content and the spawn time, then sends a `PresentSpawn(col, row, PlantType, free)` event. Joiners must not run `Present.RandomPlant`. **Priority: HIGH.**
- **Happy random cards**: `RefreshHappyRandomCards()` (`Board.cs:5022`, cc=3), `GetHappyRandomCard()` (5033, cc=2), `happyRandomCard` (3734), `happyRandomCardTimer` (3409), `happyRecoverTimer` (3422). These offer random card choices and a recover timer.
  - Sync: host sends the card list and its refresh events. **Priority: HIGH.**
- **Seed rain**: `SeedRainUpdate()` (`Board.cs:5088`, cc=0), `InitSeedPool()` (5099, cc=1), `seedPool` List<PlantType> (2807). The random pool is built at level start, and the rain drops seeds from it on a timer.
  - Sync: host sends the pool once at level start and the rain events. **Priority: HIGH** if the pool or the rain is local.
- **`PresentCard`** and **`PresentZombie`**: card-type present items; `PresentZombie.AnimEvent`. Covered by the present sync. **LOW** on their own.
- **`RandomPlaceCard`** (`RandomPlaceCard.cs`): a player card click, a player action. Not a board state.

## 4. Random data and board timers

- **`UpdateRandomData(bool showText)`** (`Board.cs:5473`, cc=3). Driven by `randomDataUpdateTimer` (4155), with `lastRandomBuffTime` (3552) as the last roll. `BoardConfig.applyRandomData` (`Il2CppGameLevel/BoardConfig.cs`, field around line 333) switches it on.
  - Differs: this is a periodic re-roll, so it is random on every tick.
  - Sync: host rolls, then sends `RandomDataSet(values)`. Joiners apply it. **Priority: HIGH.**
- **`BoardConfig` ranges** (`Il2CppGameLevel/BoardConfig.cs`): `zombieSpeedMin/Max/Avg`, `zombieScaleMin/Max/Avg`, `zombieModifyMin/Max/Avg`, `zombieHealthMultiplier`, `plantSpeedMin/Max/Avg`, `plantModifyMin/Max`, `zombieCountMultiplier`, `zombieDamageMultiplier`, `zombieStartAmmor`, `gloveSpeed`, `conveyInterval` (line 241), `izDropCount` (85). These look like ranges that are rolled when the level starts.
  - Differs: if the rolls run locally, each machine gets different zombie speed, scale and modifiers.
  - Sync: send the rolled values in the `LevelEnter` payload (as the plan already does for waves). Joiners must not roll. **Priority: HIGH**, verify that the rolls happen before the payload is built.
- **Wave timers**: `timeUntilNextWave` (3383), `eventWaveCountdownPaused` (3396, set by the `SetWaveCountdownPausedNode` event), `nextWaveButtonWave` (4077), `nextWaveRequested` (4090), `autoNextWaveEnabled` (4103), `autoNextWaveForced` (4116). Methods: `ToggleAutoNextWave` (5110), `StartNextWave` (5121, cc=1), `RequestNextWave` (5131, cc=0), `NewZombieUpdate` (5142, cc=2).
  - Differs: the countdown is local. The next-wave button is a player action (probably clicked by one player).
  - Sync: host owns the countdown, sends `WaveStart(wave)` and `NextWaveRequested`. Joiners must not run `NewZombieUpdate` or `StartNextWave` on their own timers. **Priority: HIGH.**
- **Huge wave**: `hugeWaveCountDown` (4051), `isHugeWave` (4064), `HugeWaveEvent(int currentWave)` (`Board.cs:5485`, cc=0). **Priority: HIGH**, same host event as the wave start.
- **Falling sun timer**: `theFallingSunCountDown` (4038) and `fallSun` (3721). The sun spawns themselves are already synced. **Priority: MEDIUM.** Confirm the timer is off on joiners, or the sun will double-spawn.
- **Other board timers**: `solarCountDown` (3461), `bigStarPassiveCountDown` (3448), `bigStarActiveCountDown` (3500), `ultimateStarCountDown` (3526), `punishTime` (3435), `lastRandomBuffTime` (3552). These drive meteorites, big stars and punishments (`CreateSolar`, `CreateLunar`, `PassiveCreateMeteorite`, `ActiveCreateMeteorite`, `CreateUltimateMateorite`). **Priority: MEDIUM**, each needs a host event if it creates a visible object.
- **Eve (board-wide buffs)**: `EveManager` (`Il2Cpp/EveManager.cs`) runs `GameUpdate` with `CyclicTimer` objects and `SceneOrder`. Board fields `eveCountDown` (4129), `eveCurrentTime` (4142), `isEveStart`/`isEveStarted`/`isAutoEve` (3578/3591/3604), `evebalance` (3617), `eveZombieBuffs` HashSet (4181), `zombieDefenseMultiplier` (4168). Method `EveUpdate` (4949, cc=1).
  - Buff choice: `EveBuffMenu` (`Il2Cpp/EveBuffMenu.cs`) with `InitWindows` (286), `PerformAISelection(int row)` (308), `PerformSelectionsAfterPlayer` (297), `points`. `EveOptionWindow.SelectedByRow(int row)` (120). Some picks are made by an AI, so the choice is partly random.
  - Sync: host runs the menu and sends the chosen buff list. Joiners see the same options and the same result. **Priority: HIGH.** These are board-wide multipliers.
- **`BoardTag` flags** (`Board.cs` 24-500): `lessSun` (262), `zombieDropSun` (270), `disableNormalSun` (274), `isSuperRandom` (314), `isNormalRandom` (318), `isElementRandom` (322), `isUltimateSuperRandom` (330), `randomTravel` (358), `isConvey` (390), `isScaryPot` (442), `isRandomMix` (466), `isRandomMix2` (470), `disableMower` (478), `isHappyRandom` (482), `pvpScaryPot` (490), `pvpRandom` (494), `waveLeaders` (218), `allScaryPotShow` (234), `isFlagGame` (574). These are fixed per level, so they are deterministic given the level number. **Priority: LOW**, provided the level number and the level-editor data match on every machine. Include them in the `LevelEnter` payload to be safe.

## 5. Waves and flags (progress bar)

- **Wave state**: `Board.theWave` (3110), `theMaxWave` (3123), `theSurvivalMaxRound` (3136), `theCurrentSurvivalRound` (3149). Max wave comes from `WaveManager.InitAdvWave` (`Il2Cpp/WaveManager.cs:58`, static), `GetMaxWave` and `GetNewAdvantureMaxWave`. Zombie list comes from `InitZombieList.InitZombie` (`InitZombieList.cs:399`).
  - **Priority: HIGH.** Wave number and max wave belong in the `LevelEnter` payload, and each wave change needs a host event.
- **Flag progress bar**: `LevelProgress` (`Il2Cpp/LevelProgress.cs`). Fields: `flags` list, `slider`, `configuredFlagCount`, `flagCount`, `head`, `value` (Func<float>). Methods: `WaveFlagCount()` (294), `FlagUpdate()` (318), `RebuildFlags(int)` (306), `GetBoss()`.
  - The `value` func source is unknown. It may use `Board.zombieTotalHealth` (3279) or `zombieCurrentWaveHealth` (3292). **Verify.** If it does, the bar depends on zombie health, which is synced, so it stays in step. Otherwise it follows the wave number.
  - **Priority: MEDIUM** (derived, but clearly visible).
- **`UIProgress2`** (`Il2Cpp/UIProgress2.cs`): a timer-text UI tied to `Board`. **LOW**, cosmetic, follows the wave timer.
- **`Board.boss2`** (3747), `goldFlagSerial` (3786), `goldLeaderSeenSerial` (3799), `goldNormalTarget` (3812), `goldSpTarget` (3825), `goldNormalConsumedSerial` (3838), `goldSpConsumedSerial` (3851), `QueueGoldCurse` (4750), `OnNaturalGoldLeader` (4763), `ApplyGoldCurseReward` (4775). These are gold-curse counters that decide rewards. **Priority: MEDIUM**: a host-owned counter, sent with each gold event.
- **Flag mini-games**: `FlagGameManager` (flags list at 40, `Update` 93), `ContestedFlag` (`levelUpTimer` 308, team, zombies, `summonTimer`), `FlagZombie`, `FlagFootball`, `BlackFlagFootball`. Only used when `isFlagGame`. **LOW** for the first playable.

## 6. Graves and Gravebusters

- **Grave** (`Il2Cpp/Grave.cs`): `graveType` (GraveType: Default, Sunflower, Sunshroom; `GraveType.cs`), `health` (378), `ability` IEffect (391). Methods:
  - `TakeDamage(int)` (449)
  - `Die()` (461, override)
  - `SetZombie()` (483, cc=2): picks the zombie type for the grave
  - `MoveAndSummonZombie()` (494, IEnumerator): the summon coroutine (timed rise)
  - `OnTriggerEnter2D`, `FixedUpdate`
  - `DieEvent`
- **Creation**: `GridItem.SetGridItem(col, row, GridItemType.Grave=7, GraveType)` (`GridItem.cs:286`). Also `Board.SetGrave()` (`Board.cs:4927`, cc=1, at `Board.Start`), `CreateGraveNode` (event node: `Il2CppGameLevel.EventNodes/CreateGraveNode.cs`), and `GraveChallengeStrategy.SetupBoard` (`GraveChallengeStrategy.cs`).
- **Supply**: `Board.SupplyGrave()` (`Board.cs:5153`, cc=2) is called from `NewZombieUpdate`. Graves supply zombies on a timer.
- **Removal**: `Gravebuster` (`Il2Cpp/Gravebuster.cs`) busts graves: `Busting()` coroutine (275), `OnMove` (299), `AnimBustUp`, `bust`, `GridItem_` reference. Also `GridItem.Die` (264, virtual, cc=1).
- **Grave type**: `GridItem.graveType` (23). Sunflower and Sunshroom graves likely produce sun through `CreateItem.SetCoin`. The sun spawns are already synced.
- **Why it differs**: the summon timer and the chosen zombie type are local. Removal (Gravebuster bust, grave `Die` from damage) is local. A grave that is busted on one machine but not on another gives a different board.
- **Proposed sync**: host sends `GraveSpawn(col, row, type)` at creation and `GraveRemove(col, row)` on removal, including damage-driven death. Host sends each `SetZombie` choice with its summon event. **Priority: HIGH.**
- **Gravebuster movement**: `OnMove` (299) follows the plant move. Covered by the plant sync, but the removal result must be sent. **MEDIUM.**

## 7. Craters and pits

- **Crater** (`Il2Cpp/Crater.cs`): `existTime` (200), `recoverTimer` (256), `maxTimer`, `embered` (`Embered` 269), `crater`/`crater_fading` sprites, `zombieLayer`. `CraterUpdate()` (351) uses `Func<Plant,bool>` and `Func<Plant,int>` predicates, so it acts on plants in the cell. `Awake`, `Update`, `FixedUpdate`, `DieEvent`.
  - Differs: the lifetime and the `Embered` state are timers. The effect on plants and zombies is local.
  - Sync: host sends `CraterSpawn(col, row)` and `CraterEmber(col, row)`, and removal on expiry. **Priority: HIGH.** Craters change the cell and can kill plants.
- **Pit creation**: `BoardAction.SetPit(int col, int row)` (`Il2Cpp/BoardAction.cs:574`, cc=3) returns a Crater. `BoardGrid.pitNum` (176) counts them. Pits are craters placed on the board, probably by explosions or zombies. Sync with the crater event.
- **`CreateCraterNode`** (event node): scripted craters. Sync with the same event.
- **Fire lines**: `BoardAction.CreateFireLine` (510) and `CreateFireLineVision` (cc=3): row fire damage. Damage is covered by the damage sync. The fire-line creation should be a host event. **MEDIUM.**

## 8. Ice

- **Ice roads** (`Il2Cpp/IceRoad.cs`): `theRow` (int), `x`, `roadStartX` (71), `fadeTimer` (84), `active`, `r` LineRenderer, `PositionUpdate()` (138), `Update`. `Board.iceRoads` List<IceRoad> (`Board.cs:2747`). Created by `DriverZombie.CreateIceRoad()` (`Il2Cpp/DriverZombie.cs:180`, cc=0, so it runs from zombie logic).
  - Differs: created by a zombie action, and the fade is a local timer. If the joiner's zombie does not reach the same point, the road is missing or in the wrong place.
  - Sync: host sends `IceRoadSpawn(row, startX)` and `IceRoadEnd(row)`. The fade runs locally from the event time. **Priority: HIGH** if ice roads slow or freeze units (verify).
- **Ice blocks**: `GridItemType.IceBlock = 8`, `CreateIceBlockNode` (event: col, row, plantType), `Ice.cs` (`Start`, `Update`, 63 lines). Also `IceShroomEffect`/`CreateIceShroomEffectNode`. Events are host-driven, so sync creation and removal. **Priority: MEDIUM.**
- **Ice-related plants and bullets** are out of scope (plant side).

## 9. Ladders placed on plants

- **`GridLadder`** (`Il2Cpp/GridLadder.cs`, extends GridItem): `red` bool (property). Placed by `SuperLadderZombie` (`SuperLadderZombie.cs:35`, `ladder` GridLadder) and by `CreateLadderNode` (event: col, row). `GridItemType.Ladder = 3`.
  - Differs: a zombie places the ladder at a moment decided by its own contact. If the joiner's zombie places it later or not at all, the cell state differs.
  - Sync: host sends `LadderPlace(col, row, red)` and `LadderRemove(col, row)`. Joiners do not run the zombie's placement logic. **Priority: HIGH.** A ladder on a plant changes what the cell does.

## 10. Lava

- **`LavaEnvironment`** (`Il2Cpp/LavaEnvironment.cs`): `lavaGrid` List<BoardGrid> (287), `lavaRows`, `lavaTimer` (246), `explodeTimer` (259), `normalDamage`, `explodeDamage`, `explodeGrid`, `LavaExplode()` IEnumerator (447). Methods: `OnUpdate`, `OnFire`, `OnFreeze`, `CheckPlant`, `CheckZombie`, `DamageUpdate`, `ExplodeUpdate`.
- **`Lava`** (`Il2Cpp/Lava.cs`): per-cell `theColumn`, `theRow`, `timer` (184), `Update` with predicates `Func<Plant,bool>`.
- **`BoardGrid.lavaWater`** (228): cell flag.
- **Differs**: explosion and damage timers are local. A lava explosion that hits one machine but not another is a board-level difference.
- **Sync**: host sends `LavaExplode(cells)` and `LavaCellState(col, row, on)`. Timers run only on the host. **Priority: HIGH.** Only if the lava environment is used in the level.

## 11. Scary pots

- **`ScaryPot`** (`Il2Cpp/ScaryPot.cs`): `thePlantType` (337), `theZombieType` (350), `iconSprite`, `hit`, `back`, `anim`. Methods: `Hitted` (`OnHitted`, `_OnHitted_b__8_*`), `SetSprite`, `SetTheSprite`, `AllHit`.
- **Creation**: `ScaryPotManager.CreateScaryPot(PlantType, col, row)` (`Il2Cpp/ScaryPotManager.cs:217`) and `CreateScaryPot(ZombieType, col, row)` (230). `SetPots(ChallengeLevel)` (161) and `SetPVPPots()` (196) fill the board. `GetRandomZombieType()` (206, static) picks the content by random.
  - Differs: the content (plant or zombie) is chosen by random at creation, and the outcome of a hit decides what the player sees.
  - Sync: host sends `ScaryPotSpawn(col, row, kind, type)` at creation and `ScaryPotHit(col, row)` on hit, with the reveal. Joiners must not call `GetRandomZombieType` or `SetPots`. **Priority: HIGH.**
- **`GoldScaryPot`** (`Il2Cpp/GoldScaryPot.cs`): `storedPlants` List<PlantType> (283), `TryEatPlant(PlantType)` (340), `OnCrash`, `OnAfterInitText`, `Hit` (with 7 predicates). Sync the stored list and the eat result. **Priority: MEDIUM.**
- **Pot counter**: `BoardGrid.potNum` (137). **LOW**, derived.

## 12. Fog and light

- **Fog**: `FogMgr` (`Il2Cpp/FogMgr.cs`), a static singleton `Instance`. Fields: `fogList` List<FogBlock> (359), `appearSpeed`, `moveSpeed`, `fadeSpeed`, `appearTime`, `coroutine1..3`. Methods: `Blown()` (571, cc=8), `InTorchRange(Plant, FogBlock)` (507, cc=1), `InLanternRange` (cc=1), `GetFog` (cc=2), `Light` (cc=1), `EaseInOut` coroutine, `FixedUpdate`, `Update`.
  - `FogBlock` (`Il2Cpp/FogBlock.cs`): `fogColumn`, `fogRow`, `isOver` (68), `fading`, `currentA`, `lerpT`, `lerpTime`, `color1`, `color2`. `Board.fog` GameObject (`Board.cs:2732`).
  - Differs: `Blown` moves the fog on a coroutine, `isOver` and `fading` are local, and torch and lantern clearing depends on plant positions (synced) but runs per frame. Fog hides zombies, so this is visible.
  - Sync: host sends `FogBlow(dir, strength)` on each `Blown`, and `FogBlockState(col, row, isOver)` on clear. Torch and lantern clearing can stay local, since plant positions are synced. **Priority: HIGH** (fog decides what a player can see).
- **Light level**: `BoardGrid.lightLevel` (111), `Board.AddLightLevel(int level = 4)` (5311, cc=1), `TempAddLightLevel(float time)` (5299, cc=1), `GridItem.lightCountDown` (176). Visual only, but it changes the board look. Sync the level and the temporary timer: `LightLevel(col, row, value, duration)`. **Priority: MEDIUM.**

## 13. Terrain, box types, water

- **`BoardGrid.boxType`** (241): `BoxType` per cell. `Board.GetBoxType(col, row)` (5509, cc=39). `Board.UpdateBox(col, row)` (5523, cc=1) with predicates `_UpdateBox_b__223_0..2` over `Plant`. `BoardAction.SetPit` (574) also changes terrain.
  - Differs: the box type is recalculated from plant state. If the plant state is synced, the result matches, but a race in the recalculation can leave a different type.
  - Sync: host sends `BoxTypeChanged(col, row, type)` on each change. **Priority: MEDIUM.** It feeds into mower placement (1.3).
- **`BoardGrid.waterLevel`** (124), **`WaterLevel`** property, **`waterBoxY`** (189), **`waterBoxYDeviation`** (202, float). Pool-level water. Sync `waterLevel` on change. **MEDIUM.** `waterBoxYDeviation` is most likely a random visual ripple offset: **LOW**, cosmetic, leave local (verify).
- **`Board.plane`** (3864) and **`planeRoof`** (3879), `background` (3954): background planes. Cosmetic. **LOW.**

## 14. Black holes, mini pet, controlled plant

- **`BlackHole`** (`Il2Cpp/BlackHole.cs`): `existTime` (307), `dying`, `anim`, `timer`, `totalTime`, `maxTime`, `damageMultiplier`, `OnTriggerStay2D` (pulls zombies), `Die`, `AnimDesotry`. `Board.blackHoles` List<BlackHole> (2762). Created by plant and bullet code (`BlackHoleTorch`, `BlackHole_split`, `Bullet_shadow_poison`, `UltimatePortalNut`).
  - Differs: pull and lifetime are local. The zombies it pulls are synced, but the pull and the expiry are not.
  - Sync: host sends `BlackHoleSpawn(col, row, id)` and `BlackHoleEnd(id)`. **Priority: MEDIUM.**
- **`MiniPet`** (`Il2Cpp/MiniPet.cs`): board pet with `thePetColumn`, `thePetRow`, `holdOn` (512), `moving`, `player` flag, `attackTimer`, `attackInterval`, `level`, `damage`. `Board.pet` (2777). Player-controlled, so its moves are player actions. The attacks are local timers. **Priority: MEDIUM.** Send position and attacks from the host.
- **`Board.controledPlant`** (3939), `MoveControlPlant(int index)` (4802, cc=1), `ControledPlantUpdate` (4814, cc=1). A player controls one plant. **Priority: MEDIUM**: the controlled plant's position is plant data, but the choice of which plant is controlled is a board state.
- **`Board.maxShieldPlant`** (3924): the plant with the most shield. Derived. **LOW**.

## 15. Map and scene change, red line, conveyor, misc

- **Map change**: `Board.SmoothlyChangeMap(SceneType)` (4847, cc=3), `ChangeMap(GameObject)` (4860, cc=8), `eventLastMapChangeTime` (4278). Triggered by `ChangeEventMapNode` (event: `SceneType scene`) and `EventMapOperations.TryChange` (`EventMapOperations.cs`), and by `EveManager.GetNext` (scene order). Changes the background, the sprites and the terrain.
  - Sync: host sends `MapChange(SceneType)`. **Priority: HIGH** (rare, but changes the whole screen).
- **Red line**: `Board.SetRedLine(int theColumn)` (5497, cc=8), `BoardConfig.redLineColumn`. The 8 callers are not decoded. **Verify.** If it is called when a mower is used, it depends on mower state (1.4). Otherwise sync the column. **Priority: MEDIUM.**
- **Conveyor**: `Board.isConvey` (390), `BoardConfig.conveyInterval` (241), `izDropCount` (85). The conveyor belt delivers cards on a timer. The card choices are player-side, but which card appears is a board state. **Priority: MEDIUM** (cards on the belt). `InGameUI` also refers to the conveyor.
- **Board.insteadMachineNut** (4250): a zombie replacement. Zombie-side. Out of scope.
- **Board.bigDrownCount** (4265): a drown counter. **LOW**, derived.
- **`Board.lockedDifficulty`** (4222), `maxMatchCount` (4196), `matchCount` (4209): difficulty lock and a match counter. Level-config or derived. **LOW.**

## 16. Jigsaw and treasure on the grid

- **`BoardGrid.jigsaws`** (254): List<JigsawType> per cell. `BoardGrid.existTreasure` (215). `Board.jigSawDatas` List<JigSawData> (2913). `JigsawManager` (`Il2Cpp/JigsawManager.cs`): `GetRandomJigsawType()`, `GetRandomShape()`, `SwitchJigs`, `QuitJigStatus`, `jigsawClips`, `showJig`.
  - Differs: the jigsaw type is random (`GetRandomJigsawType`), and the piece belongs to whoever collects it.
  - Sync: host sends the jigsaw layout at level start and each collect event. **Priority: MEDIUM**, if jigsaw or treasure is in the level. Verify.
- **`TreasureMine`, `TreasureCard`, `TreasureManager`**: a travel or treasure mode. **Out of scope.**

## 17. Level-start randomness (must run once, on the host)

Each of these runs when the level starts. If a joiner runs it, the joiner gets a different result. These are covered by the `LevelEnter` payload (seed and wave list) in the plan, but the other pieces must be checked:

- `InitZombieList.GetRandomZombiesFromLandHard` (614), `GetRandomZombiesFromLandNormal`, `GetRandomZombiesFromPoolHard` (636), `GetRandomZombiesFromPoolNormal`: random zombie picks. Their output becomes the wave list (`InitZombieList.zombieList`). Build the list on the host and send the blob. **HIGH.**
- `ScaryPotManager.SetPots` (161), `SetPVPPots` (196): pot placement. Host-only.
- `Board.SetGrave` (4927), `GraveChallengeStrategy.SetupBoard`: grave placement. Host sends positions.
- `Board.SetPrePlants` (4905), `SetFreezedPlant` (4916): pre-placed plants. Plant side, but the random part must be on the host.
- `InitMower` (2340): mower set (see section 1).
- `BoardConfig` ranges (section 4): rolled once and sent.
- `UnityEngine.Random` is global. The survey shows `Random.Range` has 938 callers. Seeding the stream at level start is not enough, because any extra call (cosmetic code included) shifts the stream on one machine. Prefer host-authoritative events over shared seeds for anything that matters.

## 18. Stats and settlement (derived at level end)

- `BoardStatistics` (`Il2Cpp/BoardStatistics.cs`): `mowerUsedCount` (424), `zombiesKilled`, `zombiesKilledByType`, `plantsPlanted`, `plantsDeath`, `plantsShoveled`, `sunProduced`, `sunConsumed`, `moneyEarned`, `moneyConsumed`, `currentWave`, `maxWave`, `gameDuration`, `totalZombieDamage`, `finalSun`, `finalMoney`, `GameOver` (`GameResult`), `Repair`, `Reset`.
- `SettlementData.restMower` (32). `LevelResultMenu.mowerUsedText` (433).
- **Proposed**: host sends the final statistics block at level end. Joiners show the host's values. **Priority: LOW to MEDIUM** (visible on the result screen, no gameplay effect).

## 19. Out of scope for the first playable

- Travel-rogue mowers and rewards (`TravelRogueManager` 13017-13039, `TravelRogueRunData`).
- Hover Garden (`HoverGardenManager`, `HoverGardenConfig`).
- Flag mini-games (section 5).
- `BrickManager.SetGraves` (`Il2Cpp/BrickManager.cs:186`): a brick mode.
- Bowling `zombieBalls` (`Board.cs:2672`, `Obstacle`).

---

## 20. Priority summary

HIGH:
1. Mower lifecycle and mower-driven row protection (section 1).
2. Money total and coin pickups, like sun (section 2).
3. Presents, happy random cards and seed rain (section 3).
4. Random data re-roll and `BoardConfig` ranges (section 4).
5. Wave timers, next-wave button and huge wave (sections 4 and 5).
6. Eve buffs (section 4).
7. Graves and busting (section 6).
8. Craters and pits (section 7).
9. Ladders placed by zombies (section 9).
10. Scary pot contents (section 11).

Also HIGH: ice roads (8), fog (12), lava (10), map change (15), level-start randomness (17).

MEDIUM: falling sun timer, other meteor and star timers, gold-curse counters, flag progress bar, light levels, box types, water level, black holes, mini pet, controlled plant, red line, conveyor, ice blocks, gravebuster moves, jigsaw, stats.

LOW: `BoardTag` flags (verify the level matches), background planes, `waterBoxYDeviation`, pot counter, `UIProgress2`, stats and settlement.

## 21. Cross-cutting warnings

- **Timers must be host-only.** Every `*CountDown`, `*Timer` and `*Time` field above runs on every machine. On a joiner, a local timer fires the same event as the host, which duplicates it. Either disable the timer on joiners (prefix its update) or make the event handler idempotent.
- **Harmony caution.** Several targets are virtual or empty and may share a native body (COMDAT folding). Check the caller count before patching: a `cc` of 14910 means a folded stub.
- **Caller counts are static only.** `cc=0` does not mean unused: coroutines and Unity messages are not in the count.
- **Runtime checks still needed**: the `Mower.StartMove`/`Die`/`OnTriggerStay2D` log, the `InitZombieList` call site (the survey's open question 1), the `Lawnf.GetMowerCount` call site, the `SetRedLine` callers, the `FogMgr.Blown` callers, the `Crater` predicates, and what `LevelProgress.value` reads.
