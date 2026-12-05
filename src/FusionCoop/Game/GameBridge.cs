using System;
using System.Collections.Generic;
using FusionCoop.Core.Protocol;
using FusionCoop.Core.Sync;
using Il2Cpp;
using UnityEngine;

namespace FusionCoop.Game;

/// <summary>
/// IGameBridge over PvZ Fusion's classes. Task 9 ships only what the menu needs (version, sun);
/// the in-level members are Task 10 and throw until then.
/// </summary>
internal sealed class GameBridge : IGameBridge
{
    public string GameVersion => Application.version;
    public LevelInfo? CurrentLevel => null;

    public int Sun
    {
        get => Board.Instance != null ? Board.Instance.theSun : 0;
        set { if (Board.Instance != null) Board.Instance.theSun = value; }
    }

    /// <summary>Plants the host has unlocked, sent to joiners for their card pick. Task 10.</summary>
    public int[] UnlockedPlants() => Array.Empty<int>();

    public bool IsCoopSupported(in LevelInfo level) => throw Todo();
    public void EnterLevel(in LevelInfo level) => throw Todo();
    public int CardCost(int cardId) => throw Todo();
    public bool CanPlace(int cardId, int col, int row) => throw Todo();
    public int Place(int cardId, int col, int row) => throw Todo();
    public bool Shovel(int col, int row) => throw Todo();
    public int CollectSun(int handle) => throw Todo();
    public int SpawnZombie(int zombieType, int row, float x) => throw Todo();
    public int SpawnSun(float x, float y, int value) => throw Todo();
    public int SpawnPlant(int plantType, int col, int row) => throw Todo();
    public void Kill(EntityKind kind, int handle) => throw Todo();
    public void ReadEntities(List<(int handle, EntityKind kind, float x, float y, long hp)> into) => throw Todo();
    public void ApplyCorrection(int handle, float x, float y, long hp) => throw Todo();
    public IEnumerable<(int col, int row, int plantType)> PlantGrid() => throw Todo();
    public int ZombieCount => throw Todo();
    public (int type, int col, int row) Describe(int handle) => throw Todo();
    public void EndLevel(bool won) => throw Todo();
    public void ReturnToMenu() => throw Todo();

    static NotImplementedException Todo() => new("in-level co-op arrives in the next step (Task 10)");
}
