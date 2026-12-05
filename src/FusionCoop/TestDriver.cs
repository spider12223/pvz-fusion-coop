using System;
using System.Linq;
using FusionCoop.Core.Protocol;
using FusionCoop.Core.Sync;
using FusionCoop.Game;
using FusionCoop.Hooks;
using Il2Cpp;
using UnityEngine;

namespace FusionCoop;

/// <summary>
/// Test-only script, enabled by the hidden AutoTest preference ("host" or "join"). Plays Adventure level 8
/// with two copies on one PC and logs both lawns so they can be compared. Does nothing for players.
/// </summary>
internal static class TestDriver
{
    static int _step, _placed, _bombs, _mowerTests;
    static double _at, _lastLog, _nextBomb, _nextMower, _battleAt, _resumeAt;

    public static void Tick()
    {
        string role = Prefs.AutoTest.Value;
        if (role != "host" && role != "join") return;
        double now = Time.realtimeSinceStartupAsDouble;
        try
        {
            if (GameAPP.config is { damagePop: false } cfg) cfg.damagePop = true; // tests check damage numbers too
            if (role == "host") Host(now); else Join(now);
            if (Party.InLevel && now - _lastLog >= 5)
            {
                _lastLog = now;
                var b = Mod.Bridge;
                Log.Info($"[test] {role} t={now:F0} plants={Count(b.PlantGrid())} zombies={b.ZombieCount} sun={b.Sun} fp={LawnFingerprint.Of(b):X16} outOfSync={Mod.Join?.OutOfSync} speed={Time.timeScale} wave={Board.Instance?.theWave} hits={GameBridge.Hits} pops={GameBridge.Pops} flash={GameBridge.LastFlash:F2} cursors={(Mod.Host?.Cursors ?? Mod.Join?.Cursors)?.All.Count}");
                Log.Info($"[test] {role} zombies: {b.DumpZombies()}");
                var custom = b.PlantGrid().Where(p => p.plantType >= 6000).Select(p => $"{p.plantType}@{p.col},{p.row}");
                Log.Info($"[test] {role} custom plants: {string.Join(" ", custom)}");
            }
        }
        catch (Exception e) { Log.Error($"[test] {e}"); _step = 99; }
    }

    static void Host(double now)
    {
        var h = Mod.Host;
        switch (_step)
        {
            case 0 when h != null && h.Lobby.Players.Count >= Prefs.TestPlayers.Value: _at = now + 2; _step = 1; break;
            case 1 when now >= _at: Log.Info("[test] host enters 0-8"); UIMgr.EnterGame(LevelType.Advanture, 8, -1, null); _at = now + 6; _step = 2; break;
            case 2 when now >= _at && h is { InLevel: true }:
                Log.Info("[test] host starts the battle");
                h.TryStartBattle(force: true);
                Mod.Instance?.PressLetsRock();
                _at = now + 2; _step = 3; break;
            case 3 when now >= _at && Board.Instance != null:
                Board.Instance.theSun = 5000;
                Time.timeScale = GameBridge.MaxGear(); // tests run at the top speed: faster, and harder on sync
                Log.Info($"[test] host speed {Time.timeScale}");
                _battleAt = now;
                _at = now + 3; _step = 4; break;
            case 4 when now >= _at && _placed < 5:
                // lane 2 gets a Snow Pea so slowing effects are exercised; the rest plain Peashooters
                CreatePlant.Instance.SetPlant(1, _placed, _placed == 2 ? PlantType.SnowPeaShooter : PlantType.Peashooter, null, default, true, true, null, null);
                Log.Info($"[test] host planted at 1,{_placed}");
                if (_placed == 4)
                {
                    // a Garlic (lane changes are random) and a Hypno-shroom (mind control) for zombies to bite
                    CreatePlant.Instance.SetPlant(5, 1, PlantType.Garlic, null, default, true, true, null, null);
                    CreatePlant.Instance.SetPlant(5, 3, PlantType.HypnoShroom, null, default, true, true, null, null);
                    Log.Info("[test] host planted a garlic at 5,1 and a hypno-shroom at 5,3");
                    // PvZ Fusion+ plants (custom ids from CustomizeLib), when that mod is installed
                    foreach (var (id, row) in new[] { (6018, 0), (6010, 2), (6003, 4) })
                    {
                        var p = CreatePlant.Instance.SetPlant(2, row, (PlantType)id, null, default, true, true, null, null);
                        Log.Info($"[test] host custom plant {id} at 2,{row}: {(p != null ? p.thePlantType.ToString() : "not available")}");
                    }
                }
                _placed++; _at = now + 3; _nextBomb = now + 20; _nextMower = now + 30; break;
            case 4 when _battleAt > 0 && now >= _battleAt + 60 && _resumeAt == 0:
                // the host pauses for 3 s: friends must pause too
                Time.timeScale = 0;
                _resumeAt = now + 3;
                Log.Info("[test] host pauses");
                break;
            case 4 when _resumeAt > 0 && now >= _resumeAt && Time.timeScale == 0:
                Time.timeScale = GameBridge.MaxGear();
                Log.Info("[test] host resumes");
                break;
            case 4 when _battleAt > 0 && now >= _battleAt + 80:
                // the host quits to the menu: friends go back to the menu too (not to the lose screen)
                Log.Info("[test] host quits the level");
                Mod.Bridge.ReturnToMenu();
                _step = 5;
                break;
            case 4 when _placed >= 5 && now >= _nextMower && _mowerTests < 2 && Board.Instance != null:
                // a zombie right at the house: the host's mower in that lane must start on every screen.
                // Only lanes that still have their mower, or the level is lost.
                int lane = Enumerable.Range(0, 5).FirstOrDefault(l => !Mod.MowerGone(l), -1);
                if (lane < 0) { _mowerTests = 2; break; }
                CreateZombie.Instance.SetZombie(lane, ZombieType.NormalZombie, GameAPP.mower_x + 0.4f, false, false);
                Log.Info($"[test] host zombie at the house in lane {lane}");
                _mowerTests++; _nextMower = now + 25; break;
            case 4 when _placed >= 5 && now >= _nextBomb && _bombs < 6 && Board.Instance != null:
                // a Cherry Bomb right where a zombie is: the explosion must show on every screen
                foreach (var z in Board.Instance.zombieArray)
                {
                    if (z == null || z.isPreview) continue;
                    int col = Math.Clamp(Lawnf.GetColumnFromX(z.transform.position.x), 2, 8);
                    if (CreatePlant.Instance.SetPlant(col, z.theZombieRow, PlantType.CherryBomb, null, default, true, true, null, null) != null)
                    {
                        Log.Info($"[test] host cherry bomb at {col},{z.theZombieRow}");
                        _bombs++;
                        break;
                    }
                }
                _nextBomb = now + 15; break;
        }
    }

    static void Join(double now)
    {
        var j = Mod.Join;
        switch (_step)
        {
            case 0 when j is { InLevel: true }: _at = now + 12; _step = 1; break;
            case 1 when now >= _at && _placed < 5:
                int col = 2 + j!.PlayerId; // each joiner plants its own column
                // the first request is a PvZ Fusion+ plant when that mod is installed (refused otherwise)
                int card = _placed == 0 && PlantDataManager.GetPlantData((PlantType)6018) != null ? 6018 : (int)PlantType.Peashooter;
                j.OnLocalPlace(card, col, _placed);
                Log.Info($"[test] joiner asked for plant {card} at {col},{_placed}");
                _placed++; _at = now + 4; _nextBomb = now + 25 + 7 * j.PlayerId; break;
            case 1 when _placed >= 5 && now >= _nextBomb && _bombs < 4:
                int lane = (_bombs + j!.PlayerId) % 5; // a Jalapeno burns a whole lane
                j.OnLocalPlace((int)PlantType.Jalapeno, 7, lane);
                Log.Info($"[test] joiner asked for a jalapeno at 7,{lane}");
                _bombs++; _nextBomb = now + 20; break;
        }
    }

    /// <summary>Tests have no mouse: each player's cursor circles the lawn holding something different.</summary>
    internal static bool ScriptedCursor(double now, out float x, out float y, out byte held, out int heldType)
    {
        x = y = 0; held = CursorHeld.None; heldType = 0;
        string role = Prefs.AutoTest.Value;
        if (role != "host" && role != "join") return false;
        int me = role == "host" ? 0 : Mod.Join?.PlayerId ?? 1;
        double a = now * 0.8 + me * 2.1;
        x = (float)(1.5 + 2.5 * Math.Cos(a));
        y = (float)(0.3 + 1.6 * Math.Sin(a));
        (held, heldType) = me switch
        {
            0 => (CursorHeld.Hammer, 0),
            1 => (CursorHeld.Plant, (int)PlantType.SnowPeaShooter),
            _ => (CursorHeld.Shovel, 0),
        };
        return true;
    }

    static int Count<T>(System.Collections.Generic.IEnumerable<T> e) { int n = 0; foreach (var _ in e) n++; return n; }
}
