using FusionCoop.Core.Protocol;
using FusionCoop.Core.Sync;
using Xunit;

namespace FusionCoop.Core.Tests;

public class SessionTests
{
    static LoopbackHarness InLevel(int joiners = 2, double delayMs = 0, double jitterMs = 0, int seed = 1)
    {
        var h = new LoopbackHarness(joiners, delayMs, jitterMs, seed);
        h.RunUntil(() => h.Lobby.Players.Count == joiners + 1, 3, "everyone in the lobby");
        h.StartLevel();
        h.RunUntil(() => h.JoinGames.All(g => g.CurrentLevel != null), 3, "joiners in the level");
        return h;
    }

    [Fact]
    public void Joiners_get_ids_colors_and_host_plants()
    {
        var h = new LoopbackHarness(2);
        h.RunUntil(() => h.Joiners.All(j => j.PlayerId != 255), 2, "welcome");
        Assert.Equal(new byte[] { 1, 2 }, h.Joiners.Select(j => j.PlayerId));
        Assert.Equal(new[] { 1, 2, 3 }, h.Joiners[0].HostPlants);
        h.RunUntil(() => h.Joiners.All(j => j.Players.Length == 3), 2, "lobby state");
    }

    [Fact]
    public void Wrong_mod_version_is_kicked_with_reason()
    {
        var h = new LoopbackHarness(0);
        h.AddJoiner("Old", modHash: "000000000000");
        h.Run(0.5);
        Assert.Contains("Version mismatch: host has mod abcdef123456 on game 4.2, you have mod 000000000000 on game 4.2.", h.JoinNotices[0]);
        Assert.Single(h.Lobby.Players);
    }

    [Fact]
    public void Three_players_plant_and_lawns_match()
    {
        var h = InLevel();
        h.HostGame.Sun = 2000; // 15 plants x 100 sun
        h.Run(0.1);
        for (int i = 0; i < 5; i++)
        {
            Assert.True(h.Host.OnLocalPlace(1, i, 0));
            Assert.True(h.Joiners[0].OnLocalPlace(1, i, 1));
            Assert.True(h.Joiners[1].OnLocalPlace(1, i, 2));
        }
        h.Run(1);
        Assert.True(h.AllMatch(), string.Join(", ", h.Fingerprints().Select(f => f.ToString("X"))));
        Assert.Equal(15, h.HostGame.PlantGrid().Count());
        Assert.Equal(2000 - 15 * 100, h.JoinGames[1].Sun);
    }

    [Fact]
    public void Joiner_spawns_only_on_host_command()
    {
        var h = InLevel();
        var j = h.Joiners[0];
        Assert.False(j.AllowLocalSpawn);
        Assert.Equal(-1, h.JoinGames[0].SpawnZombie(5, 2, 9)); // the joiner's own game tries: blocked

        h.HostGame.SpawnZombie(5, 2, 9); // the host's game spawns
        h.Run(0.2);
        Assert.Equal(1, h.JoinGames[0].ZombieCount);
        Assert.Equal(1, h.JoinGames[1].ZombieCount);
        Assert.Equal(5, h.JoinGames[0].Entities.Values.Single(e => e.Kind == EntityKind.Zombie).Type);
    }

    [Fact]
    public void Host_deaths_and_sun_reach_joiners()
    {
        var h = InLevel();
        int z = h.HostGame.SpawnZombie(5, 1, 9);
        int sun = h.HostGame.SpawnSun(3, 3, 25);
        h.Run(0.2);
        Assert.Equal(1, h.JoinGames[0].Entities.Values.Count(e => e.Kind == EntityKind.Sun));

        h.HostGame.Kill(EntityKind.Zombie, z);
        Assert.True(h.Joiners[0].OnLocalCollectSun(h.JoinGames[0].Entities.Single(e => e.Value.Kind == EntityKind.Sun).Key));
        h.Run(0.3);
        Assert.Equal(0, h.JoinGames[1].ZombieCount);
        Assert.Equal(1025, h.HostGame.Sun);
        Assert.Equal(1025, h.JoinGames[1].Sun);
        Assert.Equal(0, h.JoinGames[1].Entities.Values.Count(e => e.Kind == EntityKind.Sun));
        Assert.True(h.AllMatch());
        _ = sun;
    }

    public static IEnumerable<object[]> Seeds() => Enumerable.Range(1, 40).Select(s => new object[] { s });

    [Theory, MemberData(nameof(Seeds))]
    public void Lawns_converge_with_200ms_latency(int seed)
    {
        var h = InLevel(delayMs: 200, jitterMs: 50, seed: seed);
        foreach (var g in h.JoinGames.Append(h.HostGame)) { g.Fusions[(1, 2)] = 12; g.Fusions[(2, 1)] = 21; g.Sun = 5000; }
        var rng = new Random(seed);
        bool everOut = false;
        for (int a = 0; a < 30; a++)
        {
            int who = rng.Next(3), col = rng.Next(4), row = rng.Next(3); // small area: conflicts happen
            int card = rng.Next(1, 3);
            if (who == 0) h.Host.OnLocalPlace(card, col, row);
            else h.Joiners[who - 1].OnLocalPlace(card, col, row);
            if (a % 7 == 0) h.HostGame.SpawnZombie(3, row, 9);
            if (a % 5 == 0) h.Host.OnLocalShovel(col, row);
            for (int s = 0; s < 6; s++) { h.Step(); everOut |= h.Joiners.Any(j => j.OutOfSync); }
        }
        for (int s = 0; s < 120; s++) { h.Step(); everOut |= h.Joiners.Any(j => j.OutOfSync); } // 2 s
        Assert.True(h.AllMatch(), string.Join(", ", h.Fingerprints().Select(f => f.ToString("X"))));
        Assert.False(everOut, "a joiner went out of sync");
    }

    [Fact]
    public void Joiner_drop_keeps_level_running_for_others()
    {
        var h = InLevel();
        h.DropJoiner(1);
        h.Run(0.2);
        Assert.Equal(2, h.Lobby.Players.Count);
        Assert.Contains(h.HostNotices, n => n.Contains("J2") && n.Contains("left"));
        Assert.True(h.Host.InLevel);
        h.Joiners[0].OnLocalPlace(1, 3, 3);
        h.Host.OnLocalPlace(1, 4, 4);
        h.Run(0.5);
        Assert.Equal(LawnFingerprint.Of(h.HostGame), LawnFingerprint.Of(h.JoinGames[0]));
    }

    [Fact]
    public void Host_drop_sends_joiners_to_menu_with_notice()
    {
        var h = InLevel();
        h.DropHost();
        h.Run(0.2);
        foreach (var (j, i) in h.Joiners.Select((j, i) => (j, i)))
        {
            Assert.False(j.InLevel);
            Assert.Contains("The host left. Back to the menu.", h.JoinNotices[i]);
            Assert.True(h.JoinGames[i].BackToMenu);
        }
    }

    [Fact]
    public void Tampered_joiner_lawn_triggers_resync_and_recovers()
    {
        var h = InLevel();
        h.Host.OnLocalPlace(1, 0, 0);
        h.HostGame.SpawnZombie(4, 2, 7);
        h.Run(0.5);
        Assert.True(h.AllMatch());

        h.JoinGames[0].Place(2, 5, 5);           // a plant only joiner 1 has
        h.JoinGames[0].Sun += 75;                 // and sun only they have
        bool sawOut = false;
        h.RunUntil(() => { sawOut |= h.Joiners[0].OutOfSync; return sawOut && !h.Joiners[0].OutOfSync && h.AllMatch(); }, 6, "resync");
        Assert.Equal(-1, h.JoinGames[0].CellType(5, 5));
        Assert.Equal(1, h.JoinGames[0].ZombieCount);
    }

    [Fact]
    public void Plants_made_by_the_hosts_game_appear_for_everyone()
    {
        var h = InLevel();
        h.HostGame.Place(7, 4, 1);                 // e.g. a Sun-shroom growing up, or the host's own click
        h.Run(0.2);
        Assert.All(h.JoinGames, g => Assert.Equal(7, g.CellType(4, 1)));
        Assert.True(h.AllMatch());
        Assert.Equal(-1, h.JoinGames[0].SpawnPlant(7, 6, 1)); // a joiner's game can't make plants by itself
    }

    [Fact]
    public void Fusion_result_comes_from_the_host()
    {
        var h = InLevel();
        h.HostGame.Fusions[(1, 2)] = 12;
        foreach (var g in h.JoinGames) g.Fusions[(1, 2)] = 99; // a random fusion would roll differently on each PC
        h.Host.OnLocalPlace(1, 0, 0);
        h.Run(0.2);
        h.Joiners[0].OnLocalPlace(2, 0, 0);
        h.Run(0.3);
        Assert.All(h.JoinGames, g => Assert.Equal(12, g.CellType(0, 0)));
        Assert.True(h.AllMatch());
    }

    [Fact]
    public void Host_ordered_death_does_not_let_the_joiners_game_spawn_extras()
    {
        var h = InLevel();
        foreach (var g in h.JoinGames.Append(h.HostGame)) g.DropSunOnZombieDeath = true;
        int z = h.HostGame.SpawnZombie(3, 1, 8);
        h.Run(0.2);
        h.HostGame.Kill(EntityKind.Zombie, z);     // the host's zombie dies and drops one sun there
        h.Run(0.3);
        int hostSuns = h.HostGame.Entities.Values.Count(e => e.Kind == EntityKind.Sun);
        Assert.Equal(1, hostSuns);
        Assert.All(h.JoinGames, g => Assert.Equal(hostSuns, g.Entities.Values.Count(e => e.Kind == EntityKind.Sun)));
    }

    [Fact]
    public void Host_bullets_reach_every_joiner_with_their_flight_data()
    {
        var h = InLevel();
        int z = h.HostGame.SpawnZombie(3, 2, 8);
        h.Run(0.2);
        h.HostGame.FireBullet(new BulletInfo(Type: 5, Row: 2, MoveWay: 3, X: 1.5f, Y: 2f, MoveSpeed: 6f, NormalSpeed: 6f, TrackSpeed: 4f, Damage: 40, TargetHandle: z, FromZombie: false));
        h.Run(0.2);
        foreach (var g in h.JoinGames)
        {
            var b = g.Entities.Values.Single(e => e.Kind == EntityKind.Bullet).Bullet;
            Assert.Equal((5, 2, 3, 6f, 4f, 40), (b.Type, b.Row, b.MoveWay, b.MoveSpeed, b.TrackSpeed, b.Damage));
            Assert.Equal(1.5f, b.X, 2);
            int target = g.Entities.Single(e => e.Value.Kind == EntityKind.Zombie).Key;
            Assert.Equal(target, b.TargetHandle); // the homing target is the joiner's copy of the host's zombie
        }
    }

    [Fact]
    public void Joiners_cannot_fire_bullets_themselves()
    {
        var h = InLevel();
        Assert.Equal(-1, h.JoinGames[0].FireBullet(new BulletInfo(1, 0, 0, 1, 1, 5, 5, 0, 20, -1, false)));
    }

    [Fact]
    public void Sync_stats_measure_how_far_each_kind_is_from_the_host()
    {
        var h = InLevel();
        h.Host.IncludeBulletsInSnapshots = true;
        int z = h.HostGame.SpawnZombie(3, 1, 8);
        int bullet = h.HostGame.FireBullet(new BulletInfo(1, 1, 0, 2f, 1f, 5, 5, 0, 20, -1, false));
        h.Run(0.3);
        var jg = h.JoinGames[0];
        int jz = jg.Entities.Single(e => e.Value.Kind == EntityKind.Zombie).Key;
        jg.ApplyCorrection(jz, 7.6f, 1f, 270);              // the joiner's zombie is 0.4 behind
        h.HostGame.ApplyCorrection(z, 8f, 1f, 200);          // host's zombie took damage
        h.HostGame.ApplyCorrection(bullet, 2.5f, 1f, 20);    // host's bullet flew on
        h.Joiners[0].ResetStats();
        h.Run(0.15);
        var s = h.Joiners[0].Stats[EntityKind.Zombie];
        Assert.True(s.Samples >= 1);
        Assert.Equal(0.4f, s.MaxError, 2);
        Assert.True(s.HpMismatches >= 1);
        Assert.True(h.Joiners[0].Stats[EntityKind.Bullet].Samples >= 1);
    }

    [Fact]
    public void Joiners_replay_the_hosts_death_reason()
    {
        var h = InLevel();
        int z = h.HostGame.SpawnZombie(3, 1, 8);
        int p = h.HostGame.Place(1, 0, 1);
        h.Run(0.2);
        h.HostGame.DeathReasons[z] = 2;   // e.g. burned to ash
        h.HostGame.DeathReasons[p] = 13;  // e.g. crushed
        h.HostGame.Kill(EntityKind.Zombie, z);
        h.HostGame.Kill(EntityKind.Plant, p);
        h.Run(0.2);
        foreach (var g in h.JoinGames)
        {
            Assert.Contains(g.Kills, k => k.how == 2);
            Assert.Contains(g.Kills, k => k.how == 13);
            Assert.Equal(0, g.ZombieCount);
        }
    }

    [Fact]
    public void Host_action_runs_on_every_joiners_copy()
    {
        var h = InLevel();
        int doom = h.HostGame.Place(11, 4, 2);
        h.Run(0.2);
        h.Host.OnAction(doom, 3);          // the host's Doom-shroom reached its explode frame
        h.Run(0.2);
        foreach (var g in h.JoinGames)
        {
            int copy = g.CellHandle(4, 2);
            Assert.Equal(new[] { (copy, 3) }, g.Actions);
            Assert.False(g.TryLocalAction(copy, 3)); // the joiner's own animation can't trigger it
        }
    }

    [Fact]
    public void Suns_spawn_with_the_hosts_setcoin_arguments()
    {
        var h = InLevel();
        h.HostGame.SpawnSun(new SunInfo(X: 3.5f, Y: 4f, Value: 50, Col: 2, Row: 3, ItemType: 1, MoveType: 2, FreeSet: true,
            VelX: 1.25f, VelY: -3.5f, StartX: 3.4f, StartY: 4.2f, IsLand: false));
        h.Run(0.2);
        foreach (var g in h.JoinGames)
        {
            var s = g.Entities.Values.Single(e => e.Kind == EntityKind.Sun).Sun;
            Assert.Equal((2, 3, 1, 2, true, 50), (s.Col, s.Row, s.ItemType, s.MoveType, s.FreeSet, s.Value));
            Assert.Equal(3.5f, s.X, 2);
            Assert.Equal((1.25f, -3.5f), (s.VelX, s.VelY)); // the random arc the sunflower picked on the host
            Assert.Equal(3.4f, s.StartX, 2);
            Assert.Equal(4.2f, s.StartY, 2);
        }
    }

    [Fact]
    public void Host_speed_change_reaches_every_joiner()
    {
        var h = InLevel();
        h.Host.OnSpeedChanged(3f);   // the host pressed the speed button
        h.Run(0.1);
        Assert.All(h.JoinGames, g => Assert.Equal(3f, g.Speed));
        h.Host.OnSpeedChanged(1f);
        h.Run(0.1);
        Assert.All(h.JoinGames, g => Assert.Equal(1f, g.Speed));
    }

    [Fact]
    public void Animation_check_compares_clip_phase_and_speed_with_the_host()
    {
        var h = InLevel();
        int z1 = h.HostGame.SpawnZombie(3, 1, 8), z2 = h.HostGame.SpawnZombie(3, 2, 8);
        h.Run(0.2);
        var jg = h.JoinGames[0];
        var copies = jg.Entities.Where(e => e.Value.Kind == EntityKind.Zombie).OrderBy(e => e.Value.Row).Select(e => e.Key).ToArray();
        h.HostGame.Anims[z1] = new AnimInfo(StateHash: 11, NormalizedTime: 2.25f, Speed: 1f);
        h.HostGame.Anims[z2] = new AnimInfo(11, 0.5f, 1f);
        jg.Anims[copies[0]] = new AnimInfo(11, 3.30f, 1f);   // same clip, 0.05 of a cycle ahead
        jg.Anims[copies[1]] = new AnimInfo(22, 0.5f, 1.5f);  // another clip, and faster
        h.Joiners[0].ResetStats();
        var a = h.Joiners[0].AnimStats[EntityKind.Zombie];
        h.RunUntil(() => a.Samples >= 2, 1, "one animation comparison"); // measured before the joiner corrects itself
        Assert.Equal(2, a.Samples);
        Assert.Equal(0.5f, a.SameClipShare, 2);
        Assert.Equal(0.05f, a.MeanPhaseDiff, 2);
        Assert.Equal(0.5f, a.SpeedMismatchShare, 2);
    }

    [Fact]
    public void Joiner_animations_take_the_hosts_clip_frame_and_speed()
    {
        var h = InLevel();
        int z1 = h.HostGame.SpawnZombie(3, 1, 8), z2 = h.HostGame.SpawnZombie(3, 2, 8), z3 = h.HostGame.SpawnZombie(3, 3, 8);
        h.Run(0.2);
        var jg = h.JoinGames[0];
        var copies = jg.Entities.Where(e => e.Value.Kind == EntityKind.Zombie).OrderBy(e => e.Value.Row).Select(e => e.Key).ToArray();
        h.HostGame.Anims[z1] = new AnimInfo(11, 0.25f, 1f);
        h.HostGame.Anims[z2] = new AnimInfo(11, 0.60f, 1f);
        h.HostGame.Anims[z3] = new AnimInfo(11, 0.40f, 1f);
        jg.Anims[copies[0]] = new AnimInfo(11, 0.255f, 1f);  // within 0.02 of a cycle: leave it alone (no visible pop)
        jg.Anims[copies[1]] = new AnimInfo(11, 0.10f, 1f);   // the screenshots: same walk, different pose
        jg.Anims[copies[2]] = new AnimInfo(22, 0.40f, 0.5f); // another clip, slower
        h.Run(0.3);
        Assert.Equal(0.255f, jg.Anims[copies[0]].NormalizedTime, 3);
        Assert.Equal((11, 1f), (jg.Anims[copies[1]].StateHash, jg.Anims[copies[1]].Speed));
        Assert.Equal(0.60f, jg.Anims[copies[1]].NormalizedTime, 2);
        Assert.Equal((11, 1f), (jg.Anims[copies[2]].StateHash, jg.Anims[copies[2]].Speed));
        Assert.Equal(0.40f, jg.Anims[copies[2]].NormalizedTime, 2);
    }

    [Fact]
    public void Zombie_armor_follows_the_host_and_only_changes_are_sent()
    {
        var h = InLevel();
        int door = h.HostGame.SpawnZombie(8, 1, 8);
        h.HostGame.Armor[door] = (0, 1100);                 // a Screen Door Zombie's door
        h.Run(0.2);
        var jg = h.JoinGames[0];
        int copy = jg.Entities.Single(e => e.Value.Kind == EntityKind.Zombie).Key;
        Assert.Equal((0, 1100), jg.Armor[copy]);
        int sentBefore = jg.ArmorApplied.Count;
        h.Run(0.3);
        Assert.Equal(sentBefore, jg.ArmorApplied.Count);     // nothing changed: nothing resent
        h.HostGame.Armor[door] = (0, 640);                   // peas weakened the door on the host
        h.Run(0.2);
        Assert.All(h.JoinGames, g => Assert.Equal((0, 640), g.Armor[g.Entities.Single(e => e.Value.Kind == EntityKind.Zombie).Key]));
    }

    [Fact]
    public void Host_mower_start_starts_the_same_lane_mower_for_everyone()
    {
        var h = InLevel();
        h.Host.OnMowerStarted(3);   // a zombie reached the host's house in lane 3
        h.Run(0.1);
        Assert.All(h.JoinGames, g => Assert.Equal(new[] { 3 }, g.MowersStarted));
    }

    [Fact]
    public void Host_effects_are_added_and_removed_on_every_joiner()
    {
        var h = InLevel();
        int z = h.HostGame.SpawnZombie(3, 1, 8);
        h.Run(0.2);
        h.Host.OnEffect(z, effectType: 2, added: true, duration: 4.5f, value: 1f);   // frozen on the host
        h.Run(0.1);
        foreach (var g in h.JoinGames)
        {
            int copy = g.Entities.Single(e => e.Value.Kind == EntityKind.Zombie).Key;
            Assert.Equal((4.5f, 1f), g.Effects[copy][2]);
            Assert.False(g.TryLocalEffect(copy, 0, 3f));   // a joiner's own snow pea hit can't slow it
        }
        h.Host.OnEffect(z, 2, added: false, 0, 0);                                    // thawed on the host
        h.Run(0.1);
        Assert.All(h.JoinGames, g => Assert.False(g.Effects[g.Entities.Single(e => e.Value.Kind == EntityKind.Zombie).Key].ContainsKey(2)));
    }

    [Fact]
    public void Hit_flashes_and_damage_numbers_show_on_every_screen()
    {
        var h = InLevel();
        int z = h.HostGame.SpawnZombie(3, 1, 8);
        int pea = h.HostGame.Place(1, 2, 2);
        h.Run(0.2);
        h.Host.OnHit(z, 0.1f);
        h.Host.OnHit(z, 0.1f);                              // two hits in one batch: one flash
        h.Host.OnHit(pea, 0);
        h.Host.OnNumberPop(5.5f, 1.25f, "120", 0xFF0000FF, 1);
        h.Run(0.1);
        foreach (var g in h.JoinGames)
        {
            int copy = g.Entities.Single(e => e.Value.Kind == EntityKind.Zombie).Key;
            Assert.Equal(new[] { (copy, 0.1f) }, g.Flashes.Where(f => f.handle == copy));
            Assert.Contains(g.Flashes, f => f.handle == g.CellHandle(2, 2));
            var pop = Assert.Single(g.Pops);
            Assert.Equal(("120", 0xFF0000FFu, (byte)1), (pop.text, pop.color, pop.moveType));
            Assert.Equal(5.5f, pop.x, 2);
            Assert.Equal(1.25f, pop.y, 2);
            Assert.False(g.TryLocalFlash(copy));            // a joiner's own hit code doesn't flash or pop numbers
        }
    }

    [Fact]
    public void Mind_control_and_garlic_lane_follow_the_host()
    {
        var h = InLevel();
        int z = h.HostGame.SpawnZombie(3, 1, 8);
        h.Run(0.2);
        h.Host.OnZombieCall(z, ZombieCalls.MindControl, 0, 0);       // ate a Hypno-shroom on the host
        h.Host.OnZombieCall(z, ZombieCalls.Garliced, 2, 1);           // ate garlic and turned to lane 2
        h.Run(0.1);
        foreach (var g in h.JoinGames)
        {
            int copy = g.Entities.Single(e => e.Value.Kind == EntityKind.Zombie).Key;
            Assert.Equal(new[] { (copy, ZombieCalls.MindControl, 0, (byte)0), (copy, ZombieCalls.Garliced, 2, (byte)1) }, g.ZombieCalls);
            Assert.False(g.TryLocalAction(copy, 1));                  // a joiner's own garlic bite picks no lane
        }
    }

    [Fact]
    public void Cursors_reach_everyone_else_with_what_they_hold()
    {
        var h = InLevel();
        var (a, b) = (h.Joiners[0], h.Joiners[1]);
        a.SendCursor(h.Now, 3.5f, 1.25f, CursorHeld.Plant, 1034);   // holding a Snow Pea card
        h.Host.SendCursor(h.Now, -2f, 0.5f, CursorHeld.Shovel, 0);
        h.Run(0.1);
        var seenByHost = h.Host.Cursors.All[a.PlayerId];
        Assert.Equal((CursorHeld.Plant, 1034), (seenByHost.Held, seenByHost.HeldType));
        Assert.Equal(3.5f, seenByHost.X, 2);
        Assert.Equal(1.25f, b.Cursors.All[a.PlayerId].Y, 2);           // relayed to the other friend
        Assert.Equal(CursorHeld.Shovel, a.Cursors.All[0].Held);         // the host's cursor (player 0)
        Assert.False(a.Cursors.All.ContainsKey(a.PlayerId));            // nobody sees their own twice
        Assert.False(h.Host.Cursors.All.ContainsKey(0));
    }

    [Fact]
    public void Cursor_goes_out_when_it_moves_at_most_15_times_a_second_and_once_a_second_anyway()
    {
        var c = new CursorBoard();
        Assert.NotNull(c.Next(0, 1, 1f, 1f, 0, 0));
        Assert.Null(c.Next(0.01, 1, 2f, 1f, 0, 0));       // too soon
        Assert.NotNull(c.Next(0.07, 1, 2f, 1f, 0, 0));    // moved
        Assert.Null(c.Next(0.5, 1, 2f, 1f, 0, 0));        // still
        Assert.NotNull(c.Next(1.1, 1, 2f, 1f, 0, 0));     // still there
    }

    [Fact]
    public void Cursors_of_players_who_go_quiet_or_leave_disappear()
    {
        var h = InLevel();
        var (a, b) = (h.Joiners[0], h.Joiners[1]);
        a.SendCursor(h.Now, 1, 1, 0, 0);
        b.SendCursor(h.Now, 2, 2, 0, 0);
        h.Run(0.2);
        Assert.True(b.Cursors.All.ContainsKey(a.PlayerId));
        h.DropJoiner(1);                                   // b leaves: gone for the host and for a
        h.Run(0.2);
        Assert.False(h.Host.Cursors.All.ContainsKey(b.PlayerId));
        Assert.False(a.Cursors.All.ContainsKey(b.PlayerId));
        h.Run(CursorBoard.StaleAfter + 0.5);              // a's window lost the mouse: no more cursors from it
        Assert.False(h.Host.Cursors.All.ContainsKey(a.PlayerId));
    }

    [Fact]
    public void Wave_cues_play_on_every_screen()
    {
        var h = InLevel();
        h.Host.OnWave(9, huge: true, 0, new ushort[] { 32 }, "HugeWavePrefab");          // "a huge wave is approaching"
        h.Host.OnWave(10, huge: false, WaveFlags.WaveAdded, new ushort[] { 35 }, "");     // the siren as it arrives
        h.Run(0.1);
        foreach (var g in h.JoinGames)
        {
            Assert.Equal(2, g.Waves.Count);
            Assert.Equal((9, true, (byte)0, "HugeWavePrefab"), (g.Waves[0].wave, g.Waves[0].huge, g.Waves[0].flags, g.Waves[0].banner));
            Assert.Equal(new ushort[] { 32 }, g.Waves[0].sounds);
            Assert.Equal((10, WaveFlags.WaveAdded), (g.Waves[1].wave, g.Waves[1].flags));
            Assert.Equal(new ushort[] { 35 }, g.Waves[1].sounds);
        }
    }

    [Fact]
    public void Plant_star_level_and_shield_follow_the_host()
    {
        var h = InLevel();
        int pea = h.HostGame.Place(1, 2, 2);
        h.Run(0.2);
        h.HostGame.PlantStates[pea] = (2, 300);    // the host upgraded it to 2 stars; it has a 300 shield
        h.Run(0.2);
        Assert.All(h.JoinGames, g => Assert.Equal((2, 300), g.PlantStates[g.CellHandle(2, 2)]));
    }

    [Fact]
    public void Smoother_reports_how_fast_it_moves_things()
    {
        var g = new FakeGameBridge();
        int z = g.SpawnZombie(1, 0, 1f);
        var sm = new Smoother();
        sm.Target(z, 1.2f, 0);
        sm.Tick(0.05f, g);
        sm.Tick(0.05f, g);
        Assert.Equal(0.2f, sm.MovedTotal, 3); // 0.2 world units of nudging in 0.1 s
    }

    [Fact]
    public void Refused_request_changes_nothing()
    {
        var h = InLevel(delayMs: 100);
        h.Host.OnLocalPlace(1, 2, 2);            // host takes the cell first
        h.Joiners[0].OnLocalPlace(1, 2, 2);      // the joiner asks for the same cell before seeing the host's plant
        h.Run(0.5);
        Assert.True(h.AllMatch());
        Assert.Equal(900, h.JoinGames[0].Sun);
    }

    [Fact]
    public void Shovel_racing_my_fusion_keeps_lawns_in_sync()
    {
        var h = InLevel(delayMs: 100);
        foreach (var g in h.JoinGames.Append(h.HostGame)) g.Fusions[(1, 2)] = 12;
        h.Host.OnLocalPlace(1, 0, 0);
        h.Run(0.5);
        h.Joiners[0].OnLocalPlace(2, 0, 0);   // joiner fuses onto the plant...
        h.Host.OnLocalShovel(0, 0);           // ...while the host shovels it
        bool everOut = false;
        for (int s = 0; s < 240; s++) { h.Step(); everOut |= h.Joiners.Any(j => j.OutOfSync); }
        Assert.True(h.AllMatch());
        Assert.False(everOut, "a joiner went out of sync");
        Assert.Equal(2, h.JoinGames[0].CellType(0, 0)); // host placed the card plain on the emptied cell
    }

    [Fact]
    public void Battle_starts_when_all_ready()
    {
        var h = InLevel();
        int started = 0;
        foreach (var j in h.Joiners) j.BattleStarted += () => started++;
        Assert.False(h.Host.TryStartBattle(force: false));
        h.Host.SetLocalReady(true);
        h.Joiners[0].SetReady(true);
        h.Joiners[1].SetReady(true);
        h.Run(0.2);
        Assert.True(h.Host.TryStartBattle(force: false));
        h.Run(0.2);
        Assert.Equal(2, started);
    }

    [Fact]
    public void Unsupported_level_is_refused_with_message()
    {
        var h = new LoopbackHarness(1);
        h.Run(0.2);
        Assert.False(h.Host.StartLevel(new LevelInfo(5, 1, 1, 1, Array.Empty<byte>())));
        Assert.Contains(HostSession.UnsupportedLevel, h.HostNotices);
    }

    [Fact]
    public void Host_level_end_ends_it_for_joiners()
    {
        var h = InLevel();
        h.Host.OnLevelEnd(won: true);
        h.Run(0.2);
        Assert.All(h.JoinGames, g => Assert.True(g.Ended && g.Won));
        Assert.All(h.Joiners, j => Assert.False(j.InLevel));
    }

    [Fact]
    public void Host_quitting_the_level_sends_friends_back_to_the_menu_not_to_the_lose_screen()
    {
        var h = InLevel();
        h.Host.OnLevelEnd(won: false, quit: true);
        h.Run(0.2);
        Assert.All(h.JoinGames, g => Assert.True(g.BackToMenu && !g.Ended));
        Assert.All(h.JoinNotices, n => Assert.Contains("The host left the level.", n));
    }

    [Fact]
    public void Host_pause_pauses_friends_and_resuming_resumes_them()
    {
        var h = InLevel();
        h.Host.OnSpeedChanged(3f);
        h.Host.OnSpeedChanged(0f);                 // the host opened the pause menu
        h.Run(0.1);
        Assert.All(h.JoinGames, g => Assert.Equal(0f, g.Speed));
        Assert.All(h.JoinNotices, n => Assert.Contains("The host paused the game.", n));
        h.Host.OnSpeedChanged(3f);                 // and closed it
        h.Run(0.1);
        Assert.All(h.JoinGames, g => Assert.Equal(3f, g.Speed));
        Assert.All(h.JoinNotices, n => Assert.Contains("The host is playing again.", n));
    }

    [Fact]
    public void Joiner_dropped_before_welcome_is_told()
    {
        var h = new LoopbackHarness(0);
        h.AddJoiner("Early");
        h.DropJoiner(0); // the link dies before the host ever answers
        h.Run(0.2);
        Assert.Contains("Could not join: the host did not answer.", h.JoinNotices[0]);
    }

    [Fact]
    public void Joiner_death_gate_lets_host_commands_through()
    {
        // The joiner's game blocks deaths it decides itself; removals the host orders must still happen.
        var h = InLevel(delayMs: 100);
        foreach (var g in h.JoinGames.Append(h.HostGame)) g.Fusions[(1, 2)] = 12;
        h.HostGame.Sun = 100;
        h.Run(0.3);
        h.Host.OnLocalPlace(1, 0, 0);          // host spends all the sun...
        h.Joiners[0].OnLocalPlace(1, 3, 3);    // ...while the joiner still sees 100 and previews: refused
        h.Run(0.5);
        Assert.Equal(-1, h.JoinGames[0].CellType(3, 3));
        h.HostGame.Sun = 500;
        h.Run(0.2);
        h.Joiners[1].OnLocalPlace(2, 0, 0);    // a fusion the host applies: the old plant is replaced
        h.Run(0.5);
        Assert.Equal(12, h.JoinGames[0].CellType(0, 0));
        h.Host.OnLocalShovel(0, 0);
        h.Run(0.5);
        Assert.Equal(-1, h.JoinGames[1].CellType(0, 0));
        Assert.True(h.AllMatch());
        Assert.All(h.Joiners, j => Assert.False(j.OutOfSync));
    }

    [Fact]
    public void Join_during_level_is_refused()
    {
        var h = InLevel(joiners: 1);
        h.AddJoiner("Late");
        h.Run(0.3);
        Assert.Contains("A level is in progress. Join when the host is back in the menu.", h.JoinNotices[1]);
    }
}
