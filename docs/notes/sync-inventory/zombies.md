# Zombie sync inventory (PvZ Fusion 4.1)

Date: 2026-12-05. Read-only survey.

Sources:
- Decompiled proxy tree: `C:\Users\admin\AppData\Local\Temp\claude\s\671517941305\scratchpad\survey\src41\`. Paths below are relative to it (e.g. `Il2Cpp/Zombie.cs`). Line numbers are the declaration lines in those files.
- Native call data: MelonLoader xref cache, queried with `scratchpad\tools\xref.py` (`--rev` gives callers). Callee lists are a lower bound: virtual calls, delegates and anything after an early return are invisible.
- Subclass census: 227 classes derive from `Zombie` (walked the full tree; list in `scratchpad\zsubs.txt`). Override and field counts come from grepping those 227 files.

Limits: method bodies are stubs in the proxy sources. "What a method does" comes from its name, its fields and its callee list, not from reading code. Treat every HIGH item as a hypothesis to confirm with a runtime postfix or a decompile before coding against it.

Priority:
- HIGH: changes what a player sees or how the fight goes (status, speed, targets, mind control, effects, bosses, spawns, runtime type change, scripted level events).
- MEDIUM: visible but small or rare, or derivable from state that is already synced.
- LOW: cosmetic, or host-only math that the synced health already covers.

Already synced (skipped): existence, type, row, x/y, body HP, armor HP, death and death reason, animator state (clip/frame/speed), explosions.

---

## 0. Cross-cutting findings

**A1 (assumption to confirm first).** Joiners still run zombie `Update`, `FixedUpdate`, animation events and trigger callbacks, because Unity runs them unless the mod stops them. Every item below that says "local timer", "local random" or "local collision" diverges only if the joiner runs that code. Confirm how the mod currently treats joiner zombies before designing anything.

**A2. Randomness is everywhere and is not seeded.** `UnityEngine.Random` has no game seed (4.1-survey.md). In the zombie code, about 150 classes call `Random.Range` and about 120 call `Random.RandomRangeInt` (xref `--rev`). Many of those calls sit in animation-event methods that fire locally on every client: `AnimShoot`, `AnimThrow`, `AnimCatch`, `AnimCrash`, `AnimCallLightning`, `AnimThrowTrident`, `NextRushSegment`. Any such call on a joiner gives a different result. Rule: a random outcome must be decided on the host, and the joiner gets the outcome.

**A3. One effect dispatch point.** Every zombie status effect goes through `EffectManager.SetEffect(this Zombie, EffectType, float duration = 1f, float value = 1f)` at `Il2Cpp/EffectManager.cs:72`. The plant overload is at line 31 of the same file. Effects are stored in `Entity.effects` (`Il2Cpp/Entity.cs:126`). Speed, tint, butter overlay and the freeze/cold/butter timers all derive from that dictionary. Syncing effects once covers most of section 1.

**A4. Static state shared by all zombies in one process.** `Zombie.butterLayer` (`Il2Cpp/Zombie.cs:2657`), `kelpLayer` (2671), `iceLayer` (2685) are static ints, and `ColorDictionary` (3010) is static. They count how many zombies are in each layer for draw order, so each client has its own count. Recount from synced state; do not sync them directly. Priority: LOW-MEDIUM.

**A5. Virtual methods with many overrides.** Hooking the base misses overrides that run their own code before calling `base`. Counts are override declarations in the 227 subclass files.

| Method (base line) | Zombie overrides | Note |
|---|---|---|
| `DieEvent(int)` (3936) | 58 | Folded stub (COMDAT). Never patch. |
| `Awake` (3530) | 97 | Overrides `Entity.Awake`. |
| `Start` (3541) | 71 | |
| `BodyTakeDamage(int)` (3948) | 62 | Limb loss is triggered from here. |
| `AttributeEvent()` (3780) | 60 | Per-type special behaviour. See 1.10. |
| `ChangeArmSpirte(GameObject)` (4137) | 58 | Cosmetic. |
| `SetFreeze(float,int)` (4567) | 55 | |
| `FirstArmorBroken()` (4764) | 51 | |
| `CanAttack(IDamageable)` (4205) | 47 | Target choice. |
| `KnockBack(float,KnockBackReason)` (4950) | 39 | |
| `Buttered(float,bool)` (4641) | 38 | |
| `SetMindControl(int)` (3865) | 36 | |
| `Die(int)` (3877) | 35 | All overrides call base. |
| `SetCold(float,int,bool)` (4603) | 34 | |
| `GetDamage(long,...)` (4027) | 32 | Calls Random. |
| `Charred(...)` (3816) | 31 | |
| `TakeDamage(...)` (3973) | 19 | Overrides `Entity.TakeDamage`. |
| `SetPoison(float)` (4580) | 11 | |
| `AddPoisonLevel()` (4592) | 10 | |
| `FirstArmorFall()` (4775) / `SecondArmorFall()` (4078) | 10 / 10 | |
| `DestoryZombie()` (4312) | 10 | |
| `SetJalaed()` (4533) / `EatGarlic` (4676) / `KillByCaltrop` (4999) | 9 each | |
| `Garliced` (4705) | 8 | |
| `ZombieUpdate()` (3637) | 7 | |
| `OnTriggerEnter2D` (4218) | 7 | |
| `DropArmor()` (4752) | 6 | |
| `ChangeRow(int,bool)` (3803) | 6 | |
| `MoveUpdate()` (3659) / `BeSmall(float)` (4915) / `AttackEffect` (4890) / `Instead(int)` (3960) | 5 each | |
| `OverRangeDie()` (3648) | 4 | Removal path that skips `Die`. |
| `PlayEatSound()` (4266) / `AttackUpdate()` (4194) | 4 each | |
| `CrashEntity` (4837) / `OnTriggerExit2D` (4230) / `CancelAttack` (4255) / `SetEmbered` (4555) / `UpdateColor` (4425) | 3 each | |

Also: `Update` 25 (3552), `PositionUpdate` 12 (3758), `OnFixedUpdate` 11 (3747), `OnAnimatorMove` 14 (3692).

---

## 1. Status effects (freeze, cold, butter, poison, and the rest)

### 1.1 Effect store and dispatch (HIGH)
- `EffectManager.SetEffect(this Zombie, EffectType, float duration, float value)`: `Il2Cpp/EffectManager.cs:72`.
- `Entity.effects`: `Dictionary<EffectType, BaseEffect>`, `Il2Cpp/Entity.cs:126`. Methods: `TryGetEffect<T>` (313), `HasBuff` (345), `RemoveBuff` (358).
- `BaseEffect` (`Il2Cpp/BaseEffect.cs`): `first` (64), `totalDuration` (77), `Value` (104, virtual), `OnStart` (150), `OnUpdate` (161), `OnFixedUpdate` (172), `OnRemove` (183), `OnCover` (194). Timers tick locally each frame.
- `ZombieEffect` (`Il2Cpp/ZombieEffect.cs`): `SoftControl` (99), `HardControl` (113), `OnStart` (147), `OnUpdate` (158), `OnRemove` (180). `ZombieCurseEffect` (`Il2Cpp/ZombieCurseEffect.cs`): `OnStart` (57), `OnRemove` (68).
- `EffectType` (`Il2Cpp/EffectType.cs`): Cold 0, Jala 1, Freeze 2, Ember 3, Poison 4, Portal 5, Butter 6, Kelp 7, Immune 8, Fragile 9, IceDoomFreeze 10, Love 11, Launch 12, ZombieCurse 13, Imitate 100, Fragile_plant 101, PortalBalloon 102, Curse 103, Recover 104, FireCover 105, CherryFastShoot 106, LotusFastShoot 107, Wet 108.

Why it differs: each client counts durations from its own frames. An apply or remove that one side misses, or a late joiner, leaves remaining times and stacks different.

Proposed: host sends `EffectAdd(zombieId, EffectType, duration, value)` and `EffectRemove(zombieId, EffectType)`. Joiner calls the same `SetEffect`, so derived speed, tint and overlays follow. Periodic snapshot: list of (type, remaining, value) per zombie. Plant overload is separate (EffectManager.cs:31).

### 1.2 Freeze (HIGH)
- `SetFreeze(float time, int theFreezeLevel = 0)`: `Il2Cpp/Zombie.cs:4567`, virtual, 55 overrides. Callees: `EffectManager.SetEffect`, `Lawnf.GetCertainZombies` (`Il2Cpp/Lawnf.cs:1929`, so freeze can spread to other zombies), `Lawnf.TravelAdvanced`, `AdvantureData.GetResult`.
- `AddfreezeLevel(int level, int force = 0)`: 4497, non-virtual, 49 call sites, pure field logic. Fields: `freezeLevel` (1744), `freezeMaxLevel` (1718), `freezeSpeed` (1913).
- `Unfreezing()`: 4486, virtual, 1 override (`JackboxZombie`), calls `Entity.RemoveBuff`.
- `KillDebuff()`: 4475, removes debuffs.

Why it differs: the stack level comes from local bullet collisions and timers. The spread via `GetCertainZombies` is positional.

Proposed: effect events (1.1), plus `freezeLevel` in the snapshot. Joiner should not run `SetFreeze` spread logic on its own.

### 1.3 Cold (HIGH)
- `SetCold(float time, int coldLevel = 0, bool fromFreeze = false)`: 4603, virtual, 34 overrides. Callees: `Object.Destroy`, `Entity.HasBuff`, `EffectManager.SetEffect`, `Lawnf.GetCertainZombies`. Field `coldSpeed` (1926).
- `Warm()`: 4630, non-virtual, 10 call sites, removes freeze, cold and butter through `Entity.RemoveBuff`.

Proposed: effect events. Warm is a removal, so send `EffectRemove` for each.

### 1.4 Butter (HIGH)
- `Buttered(float time = 4f, bool sprite = true)`: 4641, virtual, 38 overrides. `CheckButtered()` (4653, private bool). `UnButtered()` (4665, virtual, 1 override).
- Fields: `butterSpeed` (1939), `butterLayer` (static int, 2657, see A4), overlay GameObject `butterHead` (2926), `headOriginalSprite` (2896).

Proposed: effect events. The overlay and sprite swap are derived locally, so they are cosmetic once the effect is synced.

### 1.5 Kelp / tangle (HIGH)
- `SetKelped(float time, bool land = false)`: 4617, virtual, 2 overrides (CherrySubmarine). Callees: `TypeMgr.IsBossZombie`, `EffectManager.SetEffect`, `Zombie.get_Column`, **`CreatePlant.SetPlant`** (this spawns a plant, so the plant domain must agree).
- Fields: `kelpSpeed` (1952), `kelpLayer` (static int, 2671, see A4), `kelpTimes` (int, 1796).

Proposed: effect events. The plant spawn must go through the host's plant path.

### 1.6 Poison (HIGH)
- `SetPoison(float time = 10f)`: 4580, virtual, 11 overrides. Callees: `EffectManager.SetEffect`, `Lawnf.TravelUltimateLevel`.
- `AddPoisonLevel()`: 4592, virtual, 10 overrides. Callees: `Lawnf.TravelUltimate`, `EffectManager.SetEffect`.
- `DamagedByPoison(float damageMultiplier = 1f)`: 3791, public, 3 overrides (callee `AdvantureData.GetResult`). This is the damage tick.
- Fields: `poisonLevel` (int, 1757). Tint: `ZombieColor.Poison` (5), `Poison_with_cold` (6).

Why it differs: the poison tick runs on a local timer. Health is synced, so the drift is corrected, but the tick timing and visual differ.

Proposed: host decides ticks (or ticks run on host only). Joiner gets effect events and the health snapshot.

### 1.7 Jala, ember, doom (MEDIUM)
- `SetJalaed()`: 4533, virtual, 9 overrides. Callees: `EffectManager.SetEffect`, `Entity.RemoveBuff`. Death explosion `JalaedExplode(bool jala = true, int damage = 100, bool ob = false)`: 3911 (death path, host). Tints: `ZombieColor.Jalaed` (3), `Jala_with_ember` (8).
- `SetEmbered(bool ulti = false)`: 4555, virtual, 3 overrides. `ultiEmbered` (2121). Death explosion `EmberExplode()`: 3900, private. Tint: `ZombieColor.Ember` (7).
- Doom: `isDoom` (2134), `garlicDoom` (2147), `doomWithPit` (2173). `Zombie.Die` calls `BoardAction.SetDoom`. Tint: `ZombieColor.Doom` (4).

Proposed: send the flags in the snapshot. Explosions are already host-announced.

### 1.8 Portal, curse, gold, launch, scared, fragile (MEDIUM unless noted)
- `SetPortaled(float timer = 1.5f)`: 4510, virtual, 2 overrides. Callees: `TypeMgr.IsBossZombie`, `EffectManager.SetEffect`. Related: `PortalBalloonZombie.fake` / `fakeTarget` (fields in `Il2Cpp/PortalBalloonZombie.cs`), `PortalBalloonZombie.Fall` (172, override).
- `SetCursed()`: 4544, non-virtual. `EffectType.ZombieCurse` (13), `Curse` (103). Tint `ZombieColor.Curse` (11). `ArmorBonus.Curse` in `armorBonus` (2560).
- `SetGold()`: 4522, non-virtual, 6 call sites. `isGold` (2212). Tint `ZombieColor.Gold` (9). Reward is host-only.
- `Launch()`: 4939, public, 3 call sites. Callees: `Rigidbody2D.set_velocity`, `EffectManager.SetEffect` (`EffectType.Launch`, 12). Velocity is not synced (see 2.2).
- `Scared(float speeder = 2f)`: 4463, public, 3 call sites (Bullet_helmetPea, Bullet_helmetPea_black, GarlicSquash.AnimMove). Callees: `Transform.set_rotation`. `CanAttack` (4205) checks `ThreeScaredy.get_IsScared`.
- Fragile: `fragile` (2251), `fragileValue` (1835), `fragiles` (`Dictionary<ZombieFragile,float>`, 2590), `ModifyFragile(ZombieFragile, float)` (3589). Enum `ZombieFragile { None, ExtremePea }`. Priority LOW (damage math is host-side; health covers it).

Proposed: effect events for the effect-backed ones. Gold and portal flags in the snapshot. Scared is a rotation, so send it as an event.

### 1.9 Garlic (HIGH)
- `EatGarlic(Plant plant, float time = 1f, bool withSound = true)`: 4676, virtual, 9 overrides. Callees: `Random.RandomRangeInt`, `Plant.FlashOnce`, `DeLayGarliced`, `GameAPP.PlaySound`, `Plant.get_PotType`.
- `Garliced(bool playSound = false, bool certainRow = false)`: 4705, virtual, 8 overrides. Callees: `Random.RandomRangeInt`, `GetCertainRow` (4865), `GetAvaliableRow` (4852), `MonoBehaviour.Invoke`.
- `DeLayGarliced(float during, bool playSound, bool certainRow)`: 4690, private IEnumerator (timed return).
- `RecoverGarliced()`: 4718. Fields: `eatGarlic` (2857), `garlicSpeed` (1965), `headGarlic` (2380), `jawGarlic` (2395).

Why it differs: the destination row is chosen with Random, and the trigger is a collision.

Proposed: host picks the row and sends `GarlicStart(zombieId, row, time)` and `GarlicEnd`. Joiner must not re-run the choice. Row change itself is already covered by row sync.

### 1.10 Attribute timers (HIGH)
- `attributeCount` (int, 1770), `attributeCountDown` (float, 2030), `AttributeUpdate()` (3769, private; callee `Time.get_deltaTime`), `AttributeEvent()` (3780, virtual, 60 overrides). This is the per-type special ability, driven by timers on each client.
- Related timers: `dogeTime` (2017), `existTime` (2043), `ladderTime` (2056).

Proposed: run `AttributeEvent` on host only and send its outcome. Classifying all 60 overrides is not done here; that is the next step.

### 1.11 Generic timers and heals (LOW)
- `timers` `Dictionary<ZombieTimer,float>` (2545). `ZombieTimer` enum has one value, `SuperSeashroom`. `AddTimer` (5022, 1 caller), `GetTimer` (5035).
- `Recover(float value)`: 5010, public, 9 call sites. Heal, covered by HP sync.
- `eveBuffs` `HashSet<EveZombieBuff>` (2530). The `EveZombieBuff` enum dump has 10 unnamed entries, so values are unknown.
- `used` `HashSet<string>` (2575), purpose unknown.

---

## 2. Speed and movement

### 2.1 Speed (HIGH)
- `theSpeed` (float, 1887). `theOriginSpeed` (1900). Multipliers: `freezeSpeed` (1913), `coldSpeed` (1926), `butterSpeed` (1939), `kelpSpeed` (1952), `garlicSpeed` (1965), `uniqueSpeed` (1978), `holeSpeed` (1991), `maLiangSpeed` (2004).
- `UpdateSpeed()`: 3670, private. Callees: `Entity.HasBuff`, `Rigidbody2D.set_velocity`, `Animator.SetFloat`. This is where effects become speed.
- Animator caches: `lastSpeedParam` (2883), `hasIsAttackingParam` (2870).
- `AnimationSpeed` (property, virtual, 3242).

Why it differs: speed is derived from effects and `Time.deltaTime` per client. The animator speed is already synced, but `theSpeed` is not.

Proposed: after applying synced effects, call `UpdateSpeed` on the joiner. Do not sync speed as a number. Sync effects (1.1).

### 2.2 Position, velocity and root motion (MEDIUM)
- `MoveUpdate()` (3659, virtual, 5), `MoveXUpdate()` (3714, virtual, 1), `MoveYUpdate()` (3725), `OnFixedUpdate()` (3747, virtual, 11), `PositionUpdate()` (3758, virtual, 12).
- `vx` (2699), `vy` (2712), `dy` (2777), `Velocity` (property, 3197), `rb` (`Rigidbody2D`, 2320), `deadLeft` (2764), `deadRight` (2751).
- Root motion: `_accumulatedRootMotionDelta` (3038), `ClearLaunchRootMotion()` (3681), `OnAnimatorMove()` (3692, virtual, 14 overrides).

Why it differs: position is corrected at 20/s (already synced), but velocity is not, so between corrections the joiner keeps its own velocity. Root motion amount follows animation speed.

Proposed: position stays as is. Optionally send velocity with the position correction. Root motion is covered by the animator sync.

### 2.3 Knockback and launch (MEDIUM)
- `KnockBack(float x, KnockBackReason reason = ByUmbrella)`: 4950, virtual, 39 overrides. `RealKnockBack(float x)`: 4927, virtual, 2 overrides. Callees: `Transform.set_position`, so it teleports.
- `KnockBackReason` (`Il2Cpp/Zombie.cs:19`): ByUmbrella, Normal, ByJalapeno, ByTangleKelp.

Proposed: send a `Knock(zombieId, x, reason)` event so the joiner jumps the same way. Position correction finishes the rest.

### 2.4 Row changes and facing (MEDIUM)
- `ChangeRow(int theTargetRow, bool force = false)`: 3803, virtual, 6 overrides, callee `SortingGroup.set_sortingLayerName`.
- `isChangingRow` (2095). `theZombieRow` (1731) is already synced. `Row` (property override, 3064).
- `towards` (`Towards` enum: Left, Right, Up, Down; field 1511). Facing flip is visible.

Proposed: row is synced; send `isChangingRow` and facing changes as events.

### 2.5 Size (MEDIUM)
- `BeSmall(float scale = 0.7f)`: 4915, virtual, 5 overrides. Callees: `Lawnf.SetZombieHealth`, `Transform.set_localScale`, `Zombie.AdjustPosition`.
- `isSmall` (2160).

Proposed: `isSmall` in the snapshot, plus a `BeSmall` event.

### 2.6 Water (MEDIUM)
- `inWater` (2069), `waterSpray` (2365). `NormalZombie.EnterWater()` (`Il2Cpp/NormalZombie.cs:147`), `ExitWater()` (158), `MoveWaterUpdate()` (114). Statuses: `Snokle_inWater`, `Dolphinrider_fast`, `Drown_withDrown`.

Proposed: `inWater` in the snapshot; `EnterWater` and `ExitWater` as events.

### 2.7 Jumps (HIGH for jump-or-fail, MEDIUM otherwise)
- Pole vault: `PolevaulterZombie.StartJump()` (148), `PolUpdate()` (137, virtual), `AddCoachPush(float)` (103), `coachPush` (67).
- Dolphin rider: `DolphinriderZ.JumpOver()` (144, virtual), `JumpFail()` (178, virtual). Fields: `willJumpFail`, `failPos`, `range`, `jumpPos2`. Whether a jump fails is a host decision.
- Jackbox: `Jackbox_b.jumpX` (69), `jumped` (43), `loseJumper` (56), `waitTime` (30). `Jackbox_a.startJump` (96), `wait` (109), `pause` (83).

Proposed: host decides jump-or-fail. Send a `JumpStart` event and a `JumpResult` event.

---

## 3. Status enum (theStatus) (HIGH)

- `theStatus` (`ZombieStatus`, 1498). `ChangeStatus(ZombieStatus targetStatus)`: 4335, public, 53 call sites, no native callees (a pure field write). This is the one write point.
- Enum values (`Il2Cpp/ZombieStatus.cs`): Default, Dying, Pol_run, Pol_jump, Paper_lookPaper, Paper_losePaper, Paper_angry, Snokle_inWater, Dolphinrider_fast, Dolphinrider_jump, Flying, Jackbox_surprise, Miner_digging, Miner_rising, Polo_jump, Gargantuar_withImp, Imp_fly, Imp_Land, WithLadder, Polo_waiting, Polo_bigJump, Boss, Bungi_wating, Bungi_down, Bungi_up, Spider_raising, WithSnowShield, Legion_fall, Legion_summon, Legion_bigSummon, Drown_withDrown, SnowMonster_jump, Jackson_moonWalk, Eternal_moving, Football_beforeRoll, Rider_waiting, Horse_run, Horse_hit, HorseBoss_enter, HorseBoss_charge, HorseBoss_jump, HorseBoss_summon, HorseBoss_flag3, Raised, Bungi_awake, SwordZombie_hammer, SwordZombie_glove, SwordZombie_shovel, SwordZombie_dragon.

Why it differs: transitions are decided by local per-frame code and animation events, in dozens of classes (e.g. `BungiZombie.AnimCatch` 681, `BungiZombie.PositionUpdate` 647, `DrownZombie.AnimThrow`, `FootballBoss.OnFixedUpdate`, `ImpZombie.Land` 588, `HorseBoss.StartSkill` 620, `MinerZombie.ChangeStatus` 196, `JackboxZombie.Pop` 167, `LegionZombie.Die`).

Proposed: host sends `(zombieId, status)` from inside `ChangeStatus`. Joiner applies the value and does not run the transition logic that follows it. Include `theStatus` in the snapshot.

---

## 4. Mind control and hypno (HIGH)

- `isMindControlled` (2082). `controlledLevel` (`Il2CppStructArray<bool>`, 2290).
- `SetMindControl(int controlLevel = 0)`: 3865, virtual, 36 overrides. Callees: `Entity.HasBuff`, `Entity.RemoveBuff`, **`Zombie.DropItem`** (loot drops on switch), `AdjustPosition` (4413), `Transform.Translate`, `Animator.SetBoolString`, `GameAPP.PlaySound`, `AdvantureMission.TryAddCount`, `ZombieDataManager.GetZombieData`.
- Target choice: `AttackBrain(Brain)` (4277), `AttackZombie(Zombie)` (4289), `CanAttack` (4205).
- Hypno variants: `HypnoJalapenoZombie.Awake` (27), `HypnoJalapenoPickaxeZombie.hypnoZombies` (`List<ZombieType>`, `Il2Cpp/HypnoJalapenoPickaxeZombie.cs:26`), `PeaShooterZ.hypnoHead` / `hypnoPea` / `normalHead`.
- Tint: `ZombieColor.MindConrolled` (2, sic). Lookups: `Lawnf.GetAllZombies(bool isMindControlled)`.

Why it differs: which side the zombie is on decides who it attacks and who it is attacked by. A missed switch on the joiner keeps the zombie hostile on one screen and friendly on the other.

Proposed: host sends `SetMindControl(zombieId, controlLevel)`. Snapshot carries `isMindControlled` and `controlledLevel`. Joiner must not run `DropItem` (host only).

---

## 5. Eating, targets and bite timing (HIGH)

- `theAttackTarget` (`IDamageable`, 2305). It is an object reference, so sync the target's plant ID or zombie ID.
- `isAttacking` (2108). `CancelAttack()` (4255, virtual, 3). `AttackUpdate()` (4194, virtual, 4 overrides; callee `Animator.SetBoolString`).
- `CanAttack(IDamageable target)`: 4205, virtual, 47 overrides. Callees: `Lawnf.Get3x3Plants`, `Plant.get_BoxType`, `ThreeScaredy.get_IsScared`. Target choice lives here.
- `OnTriggerEnter2D` (4218, virtual, 7), `OnTriggerExit2D` (4230, virtual, 3), `contacts` (`List<IDamageable>`, 2803; probably the contact set filled by those callbacks). Physics contact order differs per client, so the chosen target can differ.
- `AttackPlant(Plant)`: 4878, virtual, 1 override. Callees: `Random.RandomRangeInt`, `EatEffect`, `GameAPP.PlaySound`, `Object.Instantiate`.
- `AttackEffect(Plant)`: 4890, virtual, 5 overrides. `EatEffect(Plant)`: 4902, private bool.
- `PlayEatSound()` (4266, virtual, 4), `PlayEatSound2()` (4183, virtual, 6).
- `theAttackDamage` (int, 1692).
- `GetLadder(Plant)`: 4242, virtual, 1 override. `ladderTarget` (`Il2Cpp/LadderZombie.cs:34`).

Why it differs: the bite is an animation event, so timing follows the animation. Who is bitten follows the local contact set, and the damage runs wherever the event fires.

Proposed: host decides `(zombieId, plantId)` for each bite and sends a `Bite` event; joiner plays the animation and nothing more. Target sync is HIGH.

### 5.1 Crush (HIGH, host-only)
- `CrashEntity(Collider2D, bool inWater = false, float knockBack = 1f)`: 4837, virtual, 3 overrides. Callees: `Random.RandomRangeInt`, `TravelDebuff`, `TypeMgr.UncrashablePlant`, `Transform.Translate`.
- `Gargantuar.CrashPlant(Plant plant, bool crash)` (`Il2Cpp/Gargantuar.cs:275`, virtual). `Gargantuar.Crashable(Plant)` (249). `SnowMonsterRider.CrashEntity` and `CrashPlant`.

Proposed: host-only. Send `Crash(zombieId, plantId)`.

### 5.2 Targeting by class (HIGH)
- `DrownZombie.GetHealthTarget(List<Plant>, bool highest)` (`Il2Cpp/DrownZombie.cs:267`, static). Picks the highest or lowest HP plant, so plant HP drift changes the result. `DrownZombie.Shoot(int mindistance)` (255). Random in `Start`, `Shoot`, `AnimThrow`.
- `BungiZombie`: `targetColumn` (225), `target` (238), `bungeeTarget` (195), `boss` (210), `SetTarget()` (590, Random), `GetZombiePlace()` (529, Random), `Stealable(Plant)` (623), `AnimCatch()` (681, Random). Bungi steals plants, so the choice is HIGH.
- `CatapultZombie`: `_target` (`Plant`, `Il2Cpp/CatapultZombie.cs:55`), `SearchPlantUpdate()` (220).
- `EternalZombie_c`: `targetPosition` (75), `_targets`, `plantsToMoveBetween`, `moveTimer` (127), `moveDuration` (114), `isMovingBetweenPlants` (88), `alternateDirection` (153), `SetNextTargetPosition()` (224), `EnterMoving()` (213).
- `Zombie.GetAvaliableRow` (4852) and `GetCertainRow` (4865) choose rows with random.

Proposed: host decides the target and sends it. Bungi and Drown are HIGH.

---

## 6. Items carried, dropped and falling

### 6.1 Armor (MEDIUM)
- Types: `theFirstArmorType` (1459; `FirstArmorType`: Nothing, Cone, Bucket, Doll, FootballHelmet, WallNut, TallNut, TallNutFootball, BucketNut, Balloon, IronBalloon). `theSecondArmorType` (1472; Nothing, Door, Paper, Ladder, SnowShield, Protal, RedLadder). `theUniqueItemType` (1485; Nothing, Jackbox, Jumper, Pickaxe, IronHead, RedIronHead).
- Objects: `theFirstArmor` (1524), `theSecondArmor` (1539), `theUniqueItems` (1554).
- Counters: `theFirstArmorBroken` (2605, int), `theSecondArmorBroken` (2618, int).
- Methods: `FirstArmorBroken()` (4764, 51 overrides), `FirstArmorFall()` (4775, 10 overrides; callees include `TaskAwaiters.ForceAsync`), `FirstArmorTakeDamage(int)` (4800, 20 overrides), `SecondArmorBroken()` (4813, 17), `SecondArmorFall()` (4078, 10), `SecondArmorTakeDamage(int)` (4824, 1), `SetEventArmorHealth(bool second, int health)` (4786), `DropArmor()` (4752, virtual, returns the falling GameObject, 6 overrides).

Why it differs: armor HP is already synced. The break and fall happen locally on the transition, and the falling piece uses Random in `RandomZombie.FirstArmorFall` and `RandomGargantuar.FirstArmorFall`.

Proposed: when synced armor HP hits 0, call the break locally. The fall visual is cosmetic and local.

### 6.2 Limbs, head, ladder (MEDIUM)
- `loseHand` (bool, 2790). `FindAndDestoryZombieHand(GameObject)` (4089, private). `FindAndDestoryZombieHead(GameObject)` (4101, protected). `LoseHeadEvent()` (4067, virtual, 17). `BodyTakeDamage` calls these. `AnimLoseActive(Transform)` (4113). `FindAndReplaceArmUpperSprite` (4125). `ChangeArmSpirte(GameObject)` (4137, 58 overrides, cosmetic). `FindJaw()` (4149). `zombieJaw` (2941), `headOriginalSprite` (2896), `changeSprites` (1569), `changeSprites2` (1584).
- `DoorZombie.GetHand()` (`Il2Cpp/DoorZombie.cs:103`), `DestoryHand()` (136). Fields `hand1`, `hand2`, `hand3`.
- Ladder: `LadderZombie.AnimSetLadder()` (148), `LoseLadder()` (159). `lastLadder` (2969), `ladderTime` (2056). `SuperLadderZombie` has `ladder` / `redLadder`.

Proposed: derive limb and sprite loss from body HP, and send an event at the limb-loss moment. Ladder loss is an event.

### 6.3 Unique items (HIGH for Jackbox)
- Jackbox: `JackboxZombie.popCountDown` (80), `originalCountDown` (93), `PopUpdate()` (156, virtual, uses Random), `Pop()` (167). Surprise state is `Jackbox_surprise`. A pop is a gameplay threat, so its timing matters.
- Pickaxe: `PickaxeZombie.pickaxe`, `pickaxeType`, `digSpeed`, `progress`, `progressText`, `textGroup`. `MinerZombie.Surprised()` (174), `MinerUpdate()` (151).
- IronHead: `IronGargantuar.LoseIronHead` (see the class file).

Proposed: host decides pop timing and sends `Pop(zombieId)`. Pickaxe progress is derived, so sync the progress number in the snapshot.

### 6.4 Drops (host-only)
- `DropItem()` (4347, protected, 2 call sites). Callees: `DropWheat`, `DropCard`, `Random.RandomRangeInt`, `TreasureData.DropCard`, `CreateItem.SetCoin`, `DropKilledAward`, `ShootingDropSun`, `Lawnf.TravelUltimate`, `Lawnf.TravelCurse`, `CreatePlant.SetPlant`, `PlayerShootingManager.Evolution`.
- `DropKilledAward()` (4358, private; `droppedSun` (2844), `awardLevel` (1783), `Lawnf.SetDroppedCard`). `ShootingDropSun()` (4369, private). `DropWheat()` (4380, private, Random). `DropCard()` (4402, private, Random, `Lawnf.GetAllPlantTypes`). `DropCardInRandomTravel()` (4391, private).

Proposed: host-only at death or mind control. Products (suns, cards, items) flow through the existing item and sun sync. The drop visuals are LOW.

---

## 7. Summoning, throwing and spawning (HIGH)

- `ImpZombie`: `Thrown()` (622), `Land()` (588, virtual), `StartLand()` (565), `fromRow` (410), `Vx` (451), `realShadow` (436, Transform), `coroutine` (464). Imps are thrown by gargantuans: `SuperGargantuar.SetImps()` (101, virtual), `UltimateGargantuar.SetImps`, `ImpKing.Land`.
- `Gargantuar`: `SetWeapon()` (181, virtual, Random), `CrashPlant` (275), `Crashable` (249). `AnimThrow` and `AnimCrash` call Random. `ArmedGargantuar.SetEyeType()` (351, Random). `DrownGargantuar.ThrowHealthThreshold` (field, 2 classes).
- `ZombieJackson`: `dancer` (`Il2CppReferenceArray<GameObject>`, 62), `moonWalkTime` (49), `isMoonWalkFinish` (77), `AnimSummon()` (183). `Jackson_a.CheckSummon(float x, int row, int index)` (162), `Jackson_a.CheckLose()` (91, virtual), `JacksonDriver.setDancer` (22). Status `Jackson_moonWalk`.
- `LegionZombie`: `CheckAllLegionFall()` (432), `DelayExplode()` (547, IEnumerator), `startColumn`, `endColumn`, `teammate`. Statuses `Legion_fall`, `Legion_summon`, `Legion_bigSummon`.
- `DollZombie.SummonZombie()` (`Il2Cpp/DollZombie.cs:50`).
- `RandomZombie` (runtime type change): `SetRandomZombie(Vector3 pos)` (`Il2Cpp/RandomZombie.cs:227`, virtual) picks a type with Random and changes the zombie's kind after spawn. `GetEveZombie(Vector3)` (240), `RandomEvent(Zombie)` (253, virtual), `buff` (bool, 162). `DiamondRandomZombie.SetRandomZombie` (`Il2Cpp/DiamondRandomZombie.cs:162`) and `RandomEvent` (175), with a `leader` field.
- `KirovAirship`: `BombUpdate()` (265, virtual, Random), `CreateBomb()` (276, virtual), `ReplaceBomb`, `CurrentCount` (95, virtual float), `existBomb` (54).
- `CatapultZombie`: `basketballNum` (`Il2Cpp/CatapultZombie.cs:70`), `shooting`, `DieAndExplde`, `CataUpdate` (3 overrides), `SearchPlantUpdate()` (220).
- `SunNutZombie.timer` (`Il2Cpp/SunNutZombie.cs:22`, float). Sun drops by timer are host-only and belong to the sun sync.
- `FootballBoss`: `roll`, `flag1`, `flag2`, `flag3`, `zombies` (list), `AnimJump()` (Random), `FlagUpdate()`, `AnimFlagLand()`, `AnimCloud()`.

Proposed: host decides every summon, throw and landing row, and sends them as events. Joiner plays the animation.

### 7.1 Bosses (HIGH)
- `ZombieBoss` (`Il2Cpp/ZombieBoss.cs`): `BossStatus` enum (17), `bossStatus` (694), `targetRow` (502), `ballType` (528), `summonCount` (541), `spawnCount` (554), `summonBallCount` (567), `ballCountDown` (593, float), `ballPosition`, `spawnPosition`. `Start()` (885, override). Skill timers are local.
- `HorseBoss` (`Il2Cpp/HorseBoss.cs`): `Skill` enum (16), `skillQueue` (`List<Skill>`, 436), `currentSkillIndex` (423), `restSummonCount` (354), `spawnCountPerRow` (481), `jumping` (395), `onSpawn` (408). Methods: `StartSkill()` (620), `DefaultStatus()` (598), `SetJumpTargets()` (708, Random).
- `UltimateFootballDrownBoss` (`Il2Cpp/UltimateFootballDrownBoss.cs`): `SkillState` enum (813), `skillState` (1893), `skillReady` (2235), `summonInterval` (1520, float), `lightningInterval` (1546, float), `lightningRushCount` (1585), `summonTime` (1919). Trident: `tridentPosition`, `tridentRow`, `tridentLanded` (2127), `throwRecovered` (2114), `tridentStayTime`, `tridentFlightSpeed`, `tridentArcHeight`. Storm: `stormWeather` (1702). Methods: `AnimCallLightning()` (2826, Random), `NextRushSegment()` (2859, Random), `AnimThrowTrident` (Random), `PlayStormThunder` (Random).

Proposed: host runs the boss state machine. Send skill selection, phase changes, lightning and trident target positions, and summons as events. Snapshot carries `skillState`, `currentSkillIndex`, `bossStatus`.

---

## 8. Scripted level events that mutate zombies (HIGH, check per level)

Event-graph nodes in `Il2CppGameLevel.EventNodes/` act on zombies directly:
- Create/destroy: `CreateZombieNode.cs`, `CreateZombieExplodeNode.cs`, `DeleteZombieCardsNode.cs`.
- State: `SetZombieStatsNode.cs`, `SetZombieStatusNode.cs`, `SetZombieMindControlledNode.cs`, `ModifyZombieHealthNode.cs`, `DamageZombieNode.cs`, `MoveZombieNode.cs`, `ZombieSplitNode.cs` (split uses `isSplited`, 2199), `PlayZombieAnimNode.cs`, `SetZombieHouseRuleNode.cs`, `SetZombieCardCooldownNode.cs`.
- Reads and triggers: `OnZombieDieNode.cs`, `OnZombieHealthBelowNode.cs`, `OnZombieClickNode.cs`, `OnZombieSpawnNode.cs`, `ForEachZombieNode.cs`, `ForEachAllZombiesNode.cs`, `GetNearestZombieNode.cs`, `GetZombieStatusNode.cs`, `GetAllZombiesNode.cs`.

Also `Il2CppGameLevel.Abyss/ZombieBuff.cs` (a per-level zombie buff; members not read).

Proposed: run event graphs on host only and sync their resulting zombie state (HP, status, mind control, position, existence). If a joiner can run a graph, every node above diverges.

---

## 9. Damage bookkeeping (LOW for sync, host-only math)

- `takeDmgMultiplier` (1822), `theArmor` (1809), `DamageMultiplier` (property, 3138), `lastMaxDamage` (2644), `takeDamageTimes` (2631), `lastTakeDamageDuring` (2738), `damageCalculator` (`Entity.cs:182`).
- `TakeDamage(int, IDamageMaker, DamageType, PlantType, bool)` (3973, 19 overrides). `GetDamage(long, DamageType, bool, PlantType)` (4027, 32 overrides; callees `Random.RandomRangeInt`, `EventManager.TriggerEvent`). `Instead(int)` (3960, 5 overrides). `OnDodge()` (4016, virtual, 1 override).
- `ModifyArmor(ArmorBonus, float, bool, float)` (3574), `armorBonus` (2560, `Dictionary<ArmorBonus,float>`; enum includes `Curse`, `Self`, `HypnoPot`, `MachineLevatation`, `BucketPaper`).
- `UpdateShooting(ref float lastDamage, PlantType)` (4043, private; callees `Lawnf.TravelDebuff`, `Time.get_time`, `Lawnf.GetAllPlants`). Time-based shooting: HIGH if it damages plants, so check it.
- `OnTakeDamage()` (4056, private; callees `Random.RandomRangeInt`, `Plant.RealTakeDamage`, `Lawnf.GetPlantsByRow`, `CreateItem.SetCoin`). A zombie hit can damage plants, so keep it host-only. Priority HIGH for that reason.

Proposed: damage is host-only. The joiner gets the health snapshot. Do not run damage math on the joiner.

---

## 10. Cosmetic items (LOW unless noted)

- Tint: `currentColor` (2956), `colorsBuffers` (2982, `List<Color>`), `ColorDictionary` (static, 3010), `UpdateColor(ZombieColor)` (4425, virtual, 3 overrides), `GetMixColor` (4437, private), `GetColor` (4450, private). Derived from effects, mind control and gold, so cosmetic once those are synced. Call `UpdateColor` after applying synced state. MEDIUM because the tint is visible.
- Flash on hit: `flashTime` (2725), `FlashUpdate()` (4160, protected; `Time.deltaTime`), `SetBrightness(float)` (4171, 5 call sites). LOW.
- Health text: `healthText` (`TextMeshPro`, 2410), `InitHealth()` (4963), `GetHealth(string, int)` (4974, private), `UpdateHealthText()` (4988, virtual, 2 overrides). Text reads synced HP. A per-player display setting could make it differ; LOW.
- Shadows: `ImpZombie.realShadow` (`Il2Cpp/ImpZombie.cs:436`), `UltimateFootballDrownBoss.shadowSprites` (`Il2Cpp/UltimateFootballDrownBoss.cs:2293`). Derived from Y. LOW.
- Particles: `particle` (`EternalZombie_b`), `particleGroup` (`Jackson_b`), `attrackParticle` (`SuperLevatation`), `waterSpray` (2365), `timeBomb` (2425), `tentacle` (2440), `fireFly` (2911), `FireFlyed(int)` (5048, Resources.Load and Instantiate), `fireFlyedCount` (2831). LOW.
- Sounds: `GameAPP.PlaySound` is called from `Die`, `DropKilledAward`, `BodyTakeDamage`, `SetMindControl`, `EatGarlic`, `Garliced`, `AttackPlant`. `PlayEatSound` (4266), `PlayEatSound2` (4183), `PlayFallSound()` (4301), `PaperZombie.AngrySound()` (`Il2Cpp/PaperZombie.cs:85`). Sound choice can use Random (`SnowFootballDrown.PlayEatSound2`). LOW.
- Death visuals: `FadeDeath()` (5060), `DecreaseTransparent()` (4323), `DestoryZombie()` (4312, virtual, 10 overrides). LOW; the death itself is host-side.
- `OverRangeDie()` (3648, virtual, 4 overrides): removal when a zombie leaves the board, which skips `Die`. Check whether it can trigger a lose on a joiner. MEDIUM.

---

## 11. Travel, rogue and advantage counters (MEDIUM-LOW)

Many zombie methods call `AdvantureData.GetResult`, `AdvantureMission.TryAddCount`, `TravelMgr`, `Lawnf.TravelAdvanced`, `TravelDebuff`, `TravelUltimate`, `TravelUltimateLevel`, `TravelCurse`, `TravelRogueManager.RegisterKill` (in `Die`). `travelHealthApplied` (2277). These are per-player progression counters, so they can diverge if the two players' run states differ. Only relevant in travel and rogue modes.

---

## 12. Random use summary (for the Random rule)

Zombie base methods that call `Random` (xref):
- `Die` (3877), `DropItem` (4347), `DropWheat` (4380), `DropCard` (4402), `DropCardInRandomTravel` (4391)
- `GetDamage` (4027), `OnTakeDamage` (4056), `CrashEntity` (4837), `AttackPlant` (4878), `AttackBrain` (4277), `AttackZombie` (4289), `EatEffect` (4902), `PlayEatSound` (4266), `EatGarlic` (4676), `Garliced` (4705), `GetAvaliableRow` (4852)

Subclass methods with Random (representative): `BungiZombie` (Awake, Start, GetZombiePlace 529, SetTarget 590, AnimCatch 681); `DrownZombie` (Start, Shoot 255, GetHealthTarget 267, AnimThrow); `JackboxZombie` (Awake, Pop 167, PopUpdate 156); `BlackJackbox.PopUpdate`; `HorseBoss.SetJumpTargets` (708); `RandomZombie` (SetRandomZombie 227, RandomEvent 253, GetEveZombie 240, FirstArmorFall); `DiamondRandomZombie` (SetRandomZombie 162, RandomEvent 175); `UltimateFootballDrownBoss` (AnimCallLightning 2826, AnimThrowTrident, NextRushSegment 2859, PlayStormThunder); `KirovAirship.BombUpdate` (265); `MachineNutZombie` (InitType 99, OnTriggerStay2D); `MiniSandMonster` (OnTriggerStay2D, TakeDamage); `PeaShooterZ` (Awake 90, AnimShoot); `Gargantuar` (AnimCrash, AnimThrow, SetWeapon 181, CrashPlant 275); `ArmedGargantuar` (SetEyeType 351, CrashPlant); `SuperGargantuar` (SetImps 101, AnimCrash); `EternalZombie_b` / `EternalZombie_c` (Awake, AttributeEvent); `PaperCherryZ` (AngrySound, AnimShoot); `GatlingPaperZombie_a/b/c` (AnimShoot, Angry); `BalloonZombie.Update`; `SnowShieldZombie.AnimRebound` (224); `LegionZombie.Start`; `PogoZombie.Start`; `Jackbox_a/b/c.Start`; `LostMachine.Start`; `HypnoJalapenoPickaxeZombie` (ZombieUpdate, RiseUpdate); `IronGargantuar.OnTriggerEnter2D`; `UltimateEndoflameZombie` (AnimOpenFire2, OnTriggerEnter2D); `UltimateDolphin.AttributeEvent`; `UltimateHorse.AttributeEvent`; `ProtalZombie` (Awake, AnimShoot, AttributeEvent); `QingZombie` (Awake, AttributeEvent); `PortalBalloonZombie` (Fall 172, Start).

Read-off: about 150 zombie classes and 122 RandomRangeInt callers. Full list: `scratchpad\tools\rev_rand.txt`.

---

## 13. Priority list (summary)

HIGH:
1. Effect store and dispatch (`EffectManager.cs:72`, `Entity.cs:126`): sync add/remove with remaining time (1.1).
2. Freeze, cold, butter, poison timers and stacking (`SetFreeze` 4567, `SetCold` 4603, `Buttered` 4641, `SetPoison` 4580) (1.2 to 1.6).
3. Speed (`theSpeed` 1887, `UpdateSpeed` 3670): recompute from synced effects (2.1).
4. Mind control (`SetMindControl` 3865, `isMindControlled` 2082, `controlledLevel` 2290) (4).
5. Eat target and bite (`theAttackTarget` 2305, `CanAttack` 4205, `contacts` 2803, `AttackPlant` 4878) (5).
6. Garlic row choice (`Garliced` 4705, `EatGarlic` 4676) (1.9).
7. Attribute timers and per-type events (`AttributeEvent` 3780, 60 overrides) (1.10).
8. Status enum (`ChangeStatus` 4335, `theStatus` 1498) (3).
9. Bosses and summons (`UltimateFootballDrownBoss`, `HorseBoss`, `ZombieBoss`, `Legion`, `Jackson`, `Kirov`) (7 and 7.1).
10. Runtime type change (`RandomZombie.SetRandomZombie` 227, `DiamondRandomZombie.SetRandomZombie` 162) and damage on plants (`OnTakeDamage` 4056). Also Bungi target (`SetTarget` 590) and Jackbox pop (`PopUpdate` 156).

---

## 14. Open questions

- A1: whether joiner zombies run their own logic in the mod today.
- `EveZombieBuff` enum values (dump shows 10 unnamed entries).
- Meaning of `level` (1705), `read` (1848), `winterMelon_ulti` (1874), `subed` (3051), `used` (2575), `changeRow` (`Zombie9527`).
- Whether `AnimShoot` projectiles damage plants directly, or whether plant collisions decide it (that is the plant domain).
- Whether `Gargantuar` crush and `CatapultZombie` shots run on joiners at all.
- Which level files use the event-graph nodes in section 8.
- `AttributeEvent` (60 overrides) needs classifying per class, which was not done here.
