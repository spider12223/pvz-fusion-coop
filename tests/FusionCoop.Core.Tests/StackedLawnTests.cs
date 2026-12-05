using FusionCoop.Core.Protocol;
using FusionCoop.Core.Sync;
using Xunit;

namespace FusionCoop.Core.Tests;

/// <summary>Pool and roof levels stack plants in one cell (lily pad, pot, pumpkin). The game may list them in any order.</summary>
public class StackedLawnTests
{
    sealed class GridOnly : IGameBridge
    {
        public (int col, int row, int plantType)[] Grid = Array.Empty<(int, int, int)>();
        public IEnumerable<(int col, int row, int plantType)> PlantGrid() => Grid;
        public int Sun { get; set; } = 50;
        public int ZombieCount => 0;
        public string GameVersion => "4.2";
        public LevelInfo? CurrentLevel => null;
        public bool IsCoopSupported(in LevelInfo level) => true;
        public void EnterLevel(in LevelInfo level) { }
        public int CardCost(int cardId) => 0;
        public bool CanPlace(int cardId, int col, int row) => false;
        public int Place(int cardId, int col, int row) => -1;
        public bool Shovel(int col, int row) => false;
        public int CollectSun(int handle) => -1;
        public int SpawnZombie(int zombieType, int row, float x) => -1;
        public int SpawnSun(in SunInfo s) => -1;
        public void Kill(EntityKind kind, int handle, int how) { }
        public int HowDied(int handle) => 0;
        public bool TryDescribeSun(int handle, out SunInfo s) { s = default; return false; }
        public bool RunAction(int handle, int actionId) => false;
        public void SetSpeed(float speed) { }
        public bool TryReadAnim(int handle, out AnimInfo anim) { anim = default; return false; }
        public void ApplyAnim(int handle, in AnimInfo anim) { }
        public bool TryReadArmor(int handle, out int first, out int second) { first = second = 0; return false; }
        public void ApplyArmor(int handle, int first, int second) { }
        public bool StartMower(int row) => false;
        public void ApplyEffect(int handle, int effectType, bool added, float duration, float value) { }
        public bool TryReadPlantState(int handle, out int level, out int shield) { level = shield = 0; return false; }
        public void ApplyPlantState(int handle, int level, int shield) { }
        public void Flash(int handle, float flash) { }
        public bool RunZombieCall(int handle, byte call, int arg, byte flags) => false;
        public void ShowNumberPop(float x, float y, string text, uint color, byte moveType) { }
        public void ApplyWave(int wave, bool huge, byte flags, ushort[] sounds, string banner) { }
        public void ReadEntities(List<(int handle, EntityKind kind, float x, float y, long hp)> into) => into.Clear();
        public void ApplyCorrection(int handle, float x, float y, long hp) { }
        public int SpawnPlant(int plantType, int col, int row) => -1;
        public int SpawnBullet(in BulletInfo b) => -1;
        public bool TryDescribeBullet(int handle, out BulletInfo info) { info = default; return false; }
        public (int type, int col, int row) Describe(int handle) => (-1, -1, -1);
        public void EndLevel(bool won) { }
        public void ReturnToMenu() { }
    }

    [Fact]
    public void Fingerprint_ignores_order_within_a_cell()
    {
        var a = new GridOnly { Grid = new[] { (2, 2, 16), (2, 2, 1), (0, 0, 3) } }; // lily pad listed first
        var b = new GridOnly { Grid = new[] { (0, 0, 3), (2, 2, 1), (2, 2, 16) } }; // plant listed first
        Assert.Equal(LawnFingerprint.Of(a), LawnFingerprint.Of(b));
    }
}
