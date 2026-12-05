# PvZ Fusion Co-op (FusionCoop)

Online co-op for **Plants vs. Zombies Fusion 4.2** (English): up to 6 players on one lawn over Radmin VPN.
The host's game runs the battle and every friend's screen follows it, so lawns stay the same.

Comes with **[PvZ Fusion+](https://github.com/Hubtech280/PlantsPlus)** (extra plants and fusions), which works in co-op too,
and a **community plant pack**: 228 fan-made plant mods, ported to 4.2 and translated to English
(911 plant types and 819 fusions in all, against 583 fusions in the plain game).

## Install (players)

1. Download **`PvZ-Fusion-Coop-Installer.exe`** from the [latest release](../../releases/latest).
2. Run it. Windows may warn about an unknown app: click *More info*, then *Run anyway*.
3. Press **Install**. It downloads the game and the mods from GitHub releases (about 1.2 GB)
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
| Community plant pack | 228 plant mods by their authors in the PvZ Fusion modding community (from the 4.0.5 "Mods Only" pack), MengxiLib (by Mengxi), ported to MelonLoader 4.2 here |
| FusionCoop, CommunityCompat, the English stand-in for Fusion+, the installer | this repo |

The installer downloads the first four from their own releases (pinned versions and checksums in
[packaging/upstream.json](packaging/upstream.json)); the rest come from this repo's releases.

### Community plant pack

The plant mods were written for game 4.0.5 on BepInEx. Each was decompiled, rebuilt against MelonLoader,
CustomizeLib.MelonLoader and a port of MengxiLib, and adjusted for 4.2 where the game changed. Not included:
mods that need game systems 4.2 removed, obfuscated mods, and mods that need a native patcher.
`CommunityCompat` (in `src/`) shows their names and almanac text in English (`packaging/community/community-english.json`),
skips patches whose 4.2 target no longer exists, and contains errors from a few game methods some of these plants break.
The pack also turns off .NET tiered compilation in MelonLoader's runtime config: with this many Harmony patches the
runtime otherwise crashes at random during load or on the main menu.

### Start-up time

- Releases ship MelonLoader's generated interop assemblies (`interop-assemblies.zip`), so a player's first start skips the
  download-and-generate step (about a minute).
- The mods' asset bundles (PvZ Fusion+ and the community plants) are LZMA-compressed, and Unity unpacks each one whole into
  memory, about 4.7 GB in all. After the first start reaches the main menu, CommunityCompat converts them in the background
  (about a minute, once) to LZ4 files in `UserData\BundleCache` (about 1.2 GB) and loads those from then on, so Unity reads
  only the assets in use. With every mod installed, a start went from 86 s to 54 s and from 3.0 GB to 2.0 GB of memory in use.

Known issue: in a stress test that cycles all 332 custom plants through one level at 3x speed, the game can still crash
after several minutes.

## Build

Working on the project? Start with [docs/HANDOFF.md](docs/HANDOFF.md): dev setup, building the community pack,
testing, releases, the porting pipeline and the known pitfalls.

- `src/FusionCoop.Core`: networking, protocol and sync (no game references), tested by `tests/` (`dotnet test`).
- `src/FusionCoop`: the MelonLoader mod. Set `GamePath` in `Directory.Build.props` to a 4.2 install with MelonLoader.
- `src/LanguageShim`: tells Fusion+ to use English on the already-English 4.2 build.
- `src/CommunityCompat`: support melon for the community plant pack.
- `installer/`: the installer (.NET Framework 4.8). `packaging/make-release.ps1 -Version x.y.z [-CommunityMods <folder>]`
  builds a release and its `manifest.json`; with `-CommunityMods` (the ported mod DLLs) it adds `community-pack.zip`.

Not affiliated with EA, PopCap or the PvZ Fusion developers. The Multiplayer sign and cursor look follow FusionMP,
the co-op mod for 4.0.5.
