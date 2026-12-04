# PvZ Fusion 4.2 Co-op (English): Design

Date: 2026-12-04. Status: approved by the user on 2026-12-04 ("Start"), with Goal 6 added at their request.

## Intent

Play the newest PvZ Fusion (4.2, out late Nov 2026, Chinese-only from the developers) in English, online with 3 or more friends, using a co-op mod we write ourselves.

A friend's co-op mod (FusionMP) already exists, but it is built for 4.0.5.2, two updates behind. The user said to ignore it, so we don't use, read or decompile it. The official English release is also 4.0.5.2, so we can't use that either.

## Goals

1. Runs on the official Chinese PC build of PvZ Fusion 4.2. The game files are not edited: everything loads through MelonLoader.
2. **English.** We use the community translator mod (`PvZ_Fusion_Translator`, open source: github.com/Teyliu/PVZFusionTranslation) with its existing English files. We add English text ourselves for anything new in 4.2 that isn't translated yet. All of our own mod's text is in English.
3. **Co-op for 3 to 6 players online.** Everyone plays on one shared lawn: anyone can plant, fuse, shovel and collect sun. The sun total is shared. The host picks the level and everyone else's game follows. We test with 3 players; the maximum is 6.
4. **First playable mode:** normal Adventure levels (day, night, pool, fog, roof), meaning the ones where you pick cards and the sun comes from the sky and from sunflowers.
   - Not in v1: conveyor-belt levels, Wall-nut Bowling, Whack-a-Zombie, the Zomboss level and Fusion's special levels. While in a session, the mod blocks these with a "not in co-op yet" message.
   - The only tool in v1 is the shovel: no glove, mallet or items.
   - Other modes come later, one at a time. (Claude's call.)
5. **Survives game updates.** Every place the mod hooks into the game is listed in one file. On startup, the mod checks that each of those game methods still exists. If any are missing, it refuses to host or join and says in English which ones broke. That way updating to 4.3 is a focused fix, not a hunt.
6. **Smooth on any PC that runs Fusion, over Radmin VPN.** (The user asked for this on 2026-12-04.) Targets:
   - Radmin VPN is the main way to connect. Assume 30 to 200 ms of lag between players. The lobby shows the host's Radmin IP (26.x.x.x) for easy sharing.
   - Planting feels instant: the plant appears right away as a preview, then the host confirms it. If the host rejects it, it's removed and the sun is refunded.
   - Host corrections are smoothed out over a few frames. Only big errors jump straight into place.
   - Network: under about 20 KB/s per joiner. Snapshots send only what changed, with positions packed into 16 bits. Every 0.1 s by default, and less often when the lawn is crowded.
   - CPU: the mod adds under 1 ms per frame, even for a host with 6 players. Networking runs on a background thread; the game thread only applies messages already received. Hot code paths reuse buffers so memory cleanup doesn't cause stutters.
   - Every message type has a known maximum size, and the test suite checks it.

## Non-goals (v1)

- Versus or player-vs-player modes
- Android
- Playing across different game or mod versions (everyone must match exactly)
- Matchmaking or a relay server (players connect by IP over a VPN or LAN)
- Every special mode: challenges, puzzles, Survival, Vasebreaker, The Gods: Evolved and the level editor all come after Adventure works
- Syncing coins, the Zen Garden or achievements
- Anti-cheat
- Rejoining a level that's already running: a player who drops waits and comes back at the next level. (Claude's call; it can be added later.)

## Anti-goals (a failure even if it "works")

- Corrupting or overwriting anyone's save
- Silent desync: players' lawns drift apart and nobody is told
- Only working on the author's PC

## Constraints

- **The game:** Fusion is a Unity game compiled with IL2CPP. There is no source code. Mods are C# (net6.0) loaded by MelonLoader 0.7.x and use HarmonyX patches on the game's own classes (`Il2Cpp.Board`, `Plant`, `Zombie`, `UIMgr`, ...). Method bodies are native code; names and signatures are visible.
- **Updates:** a new version arrives roughly every 4 weeks. Every player needs exactly the same game build and mod build.
- **Network:** players are on different home networks, and we can't assume port forwarding. Players connect over Radmin VPN or Tailscale (free) or a LAN. The host listens on one TCP port (default 7777).
- **Saves:** every Fusion version on a PC shares one save folder: `%USERPROFILE%\AppData\LocalLow\LanPiaoPiao\PlantsVsZombiesRH`. 4.2 may convert old saves to a new format that the friend's 4.0.5.2 copies can't read. Back up this folder by hand before 4.2's first run. The mod also backs it up at every session start and keeps the last 10.
- **Dev machine:** Windows 11, .NET SDK 8 and 10 installed (they can build net6.0).

## Approaches considered (how players' games stay in sync)

| | Approach | Trade-off | Verdict |
|---|---|---|---|
| A | **Lockstep:** everyone runs the same simulation from the same random seed; only player actions are sent. | Minimal network traffic. But Fusion wasn't built to be deterministic (frame-time timers, Unity physics, random calls outside gameplay), so lawns drift apart and the cause is very hard to find. | Rejected |
| B | **Full host replication:** only the host simulates; everyone else's game is a puppet showing the host's plants, zombies and projectiles. | Very robust. But it means switching off joiners' simulation for hundreds of Fusion plant and zombie types, each with custom behavior. That's a huge number of hooks, and they break every update. | Rejected |
| C | **Hybrid (picked):** everyone runs the normal game for the same level with the same seed and wave list. Player actions go to the host, which applies them in order and broadcasts them. The host is the authority for the outcomes that matter: zombie spawns, deaths, sun drops, win or lose. It also sends regular corrections so small drift gets pulled back. | Few hooks (player actions plus a handful of outcomes), and it tolerates the game not being deterministic. Some drift between corrections is possible but small. | **Picked** (Claude's call; the user handed over the how) |

## Design

One MelonLoader mod, `FusionCoop.dll`, in the game's `Mods` folder next to the translator mod.

1. **Connection.** The host runs a TCP server (`System.Net.Sockets`; no extra libraries). Joiners connect by IP, port and an optional password. Messages are length-prefixed binary.
   - Handshake: mod build hash, game version and player name. A mismatch is refused with an English message saying who has which version.
   - Heartbeat every second.
   - If a joiner drops, the game continues for everyone else. If the host drops, joiners return to the menu with a message.
2. **Lobby.** A simple panel on the main menu (Unity IMGUI), shown or hidden with a hotkey: Host, Join, player list, ready state. Each player gets a name and a cursor color.
3. **Starting a level.**
   - The host picks a level. The mod sends `LevelEnter` (level type, number, seed, wave list), and joiners' games open the same level automatically.
   - At card selection, each player picks their own cards from the host's unlocked plants. The battle starts when everyone is ready; the host can force a start.
4. **Player actions** (joiner → host → everyone, applied in the host's order): place plant (including fusing onto an existing plant), shovel, collect sun. Each player has their own card cooldowns.
   - If two players plant on the same square at once, the host keeps the first and refunds the second.
5. **Shared sun.** The host owns the sun total and broadcasts every change.
6. **Host-decided outcomes.** Joiners' games skip their own zombie spawns and sun drops and make them only when the host says so. The host sends these events: zombie spawned, zombie died, plant died, sun dropped, level won or lost. The host assigns each object a network ID so every game refers to the same zombie or plant.
7. **Corrections.** The host sends compact snapshots of what changed: zombie position and health, plant health. Joiners smooth toward them. Rates and sizes follow Goal 6.
8. **Desync warning.** Every few seconds, each game compares a fingerprint of its lawn (sun, which plants are where, zombie count) with the host's. On a mismatch it logs the difference and shows "out of sync" on screen. The host can then send a full resync. (This is the guard against the silent-desync anti-goal.)
9. **Other players' cursors** are shown in each player's color.
10. **Hook list.** All Harmony patches are declared in `Hooks/` and verified at startup (Goal 5).
11. **Saves.**
    - Back up at every session start.
    - Only the host's save moves forward when a level is won. Joiners play with the host's plants, and their own saves are never written during a session.
    - When testing several game copies on one PC, this also stops the copies fighting over the shared save folder. (Claude's call.)
12. **English text.** There are two community repos:
    - `Teyliu/PVZFusionTranslation` holds the translator mod's C# source.
    - `Teyliu/PVZF-Translation` holds the translation files, a built DLL and the releases. Its `4.2` branch has 4.2's extracted text, from 2 Dec 2026.

    The plan:
    - Install the translator DLL plus the `Localization` files from the `4.2` branch.
    - If the DLL doesn't load on 4.2, fork the open-source translator, fix it, and send the fix back to its authors.
    - Anything still in Chinese gets English from us, in the translator's own file format.
    - Must be in English: everything needed to play (menus, card selection, plant and zombie names, level messages, our panel). Almanac descriptions are best effort.
    - Machine translation is fine as a first pass; the user said to translate as we go.
    - Our English can go back to the translation team as a pull request.
13. **Logs:** one log per session in `UserData/FusionCoop/logs/`, with a level setting in MelonPreferences.

## Testing

- **Unit tests** (a plain .NET test project, no game needed): every message type encodes and decodes the same, and a handshake with mismatched versions is refused.
- **On one PC:** three game copies, with the host on 127.0.0.1 and two joiners.
- **Real test:** three players on different networks over Radmin VPN, playing Adventure.

## First step for the builder: survey 4.2

Install MelonLoader on 4.2 and let it generate the `Il2CppAssemblies`. Then list the classes and methods for:

- entering a level and its random seed
- creating zombies and the wave list
- placing plants, fusing and shoveling
- dropping and collecting sun
- the sun total
- card selection and "Let's Rock"
- winning and losing a level

Write the findings into `docs/notes/4.2-survey.md`. Everything in the Design section that hooks the game depends on this survey.

## Biggest risk

In approach C, joiners' games must not decide deaths themselves; only the host does. If Fusion's hundreds of plant and zombie types each handle their own death, one hook on the shared `Plant.Die` / `Zombie.Die` won't catch them all, and we're back to the flood of hooks that ruled out approach B.

The survey has to check this first. If it can't be done with a few hooks, the fallback is to let joiners' games kill things themselves and rely on corrections: the host's snapshot brings back anything that died early and removes anything that should be dead.

## Left to the builder

Exact methods to hook, message layout, snapshot rate and smoothing, how to make joiners skip their own spawns for each spawn method, lobby panel look, folder layout.
