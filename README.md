# PvZ Fusion Co-op (FusionCoop)

Online co-op for **Plants vs. Zombies Fusion 4.2** (English): up to 6 players on one lawn over Radmin VPN.
The host's game runs the battle and every friend's screen follows it, so lawns stay the same.

Comes with **[PvZ Fusion+](https://github.com/Hubtech280/PlantsPlus)** (extra plants and fusions), which works in co-op too.

## Install (players)

1. Download **`PvZ-Fusion-Coop-Installer.exe`** from the [latest release](../../releases/latest).
2. Run it. Windows may warn about an unknown app: click *More info*, then *Run anyway*.
3. Press **Install**. It downloads the game and the mods from their official GitHub releases (about 750 MB)
   and checks every file's SHA-256 before using it.
4. Start the game with the **PvZ Fusion Co-op** desktop shortcut. The first start takes a few minutes.

To update, run the installer again and press **Update**: only what changed is downloaded. Saves are kept.
How to host and join: [PLAY-TOGETHER.txt](packaging/PLAY-TOGETHER.txt).

## What is synced

The host decides everything; friends replay it:

- plants, zombies, suns and bullets appearing, moving and dying (deaths are announced as they start,
  so death animations play together); explosions; damage and armor stages; status effects
  (slow, freeze, burn...); mind control, garlic lanes, lane changes; lawn mowers
- wave announcements (huge wave banner, sirens), hit flashes, damage numbers, animations
- game speed and pause; level start (everyone presses Let's Rock), win, loss and quit
- a lawn fingerprint every 2 seconds: a friend whose lawn drifts gets the host's lawn again
- everyone's mouse cursor, with their name and what they hold

## What's in a release

| Piece | Source |
|---|---|
| PvZ Fusion 4.2, English | [Pvz-Fusion-Translation-Lite](https://github.com/Tproplay/Pvz-Fusion-Translation-Lite) (community translation of LanPiaoPiao's game) |
| MelonLoader 0.7.3 | [LavaGang/MelonLoader](https://github.com/LavaGang/MelonLoader) |
| CustomizeLib 4.2.0-ml.1 | [Hubtech280/CustomizeLib.Melonloader](https://github.com/Hubtech280/CustomizeLib.Melonloader) (original by Infinite75) |
| PvZ Fusion+ 1.5.1 | [Hubtech280/PlantsPlus](https://github.com/Hubtech280/PlantsPlus) (by Auro; art by Red Reel, Retrosphere, Aris and Roshade) |
| FusionCoop, the English stand-in for Fusion+, the installer | this repo |

The installer downloads the first four from their own releases (pinned versions and checksums in
[packaging/upstream.json](packaging/upstream.json)); this repo only hosts its own files.

## Build

- `src/FusionCoop.Core`: networking, protocol and sync (no game references), tested by `tests/` (`dotnet test`).
- `src/FusionCoop`: the MelonLoader mod. Set `GamePath` in `Directory.Build.props` to a 4.2 install with MelonLoader.
- `src/LanguageShim`: tells Fusion+ to use English on the already-English 4.2 build.
- `installer/`: the installer (.NET Framework 4.8). `packaging/make-release.ps1 -Version x.y.z` builds a release and its `manifest.json`.

Not affiliated with EA, PopCap or the PvZ Fusion developers. The Multiplayer sign and cursor look follow FusionMP,
the co-op mod for 4.0.5.
