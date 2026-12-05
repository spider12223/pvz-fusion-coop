using LevelData = Il2CppGameLevel.LevelData;
using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppGameLevel;
using UnityEngine;

namespace MengxiLib.MelonLoader;

public struct CustomLevelData
{
	public Func<List<int>> AdvBuffs { get; set; } = () => new List<int>();

	public MusicType BgmType
	{
		[CompilerGenerated]
		readonly get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public Board.BoardTag BoardTag
	{
		[CompilerGenerated]
		readonly get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public Func<List<PlantType>> ConveyBeltPlantTypes { get; set; }

	public Func<List<int>> Debuffs { get; set; }

	public int ID { get; set; } = 0;

	public Sprite Logo { get; set; }

	public Func<string> Name { get; set; }

	public bool NeedSelectCard { get; set; }

	public Action<Board> PostBoard { get; set; }

	public Action<InitBoard> PostInitBoard { get; set; }

	public Action PreInitBoard { get; set; }

	public Func<List<(int, int, PlantType)>> PrePlants { get; set; }

	public Func<List<PlantType>> PreSelectCards { get; set; }

	public bool RealBoss2 { get; set; }

	public int RowCount { get; set; }

	public int ColumnCount { get; set; }

	public SceneType SceneType
	{
		[CompilerGenerated]
		readonly get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public Func<List<PlantType>> SeedRainPlantTypes { get; set; }

	public Func<int> Sun { get; set; }

	public Func<List<(int, int)>> UltiBuffs { get; set; }

	public Func<int> WaveCount { get; set; }

	public Func<int> ZombieHealthRate { get; set; }

	public Func<List<ZombieType>> ZombieList { get; set; }

	public LevelData? LevelData { get; set; }

	public CustomLevelData()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		BgmType = (MusicType)2;
		BoardTag = default;
		ConveyBeltPlantTypes = () => new List<PlantType>();
		Debuffs = () => new List<int>();
		Logo = new Sprite();
		Name = () => "";
		NeedSelectCard = true;
		PostBoard = (Board _) =>
		{
		};
		PostInitBoard = (InitBoard _) =>
		{
		};
		PreInitBoard = () =>
		{
		};
		PrePlants = () => new List<(int, int, PlantType)>();
		PreSelectCards = () => new List<PlantType>();
		RealBoss2 = false;
		RowCount = 5;
		ColumnCount = 10;
		SceneType = (SceneType)0;
		SeedRainPlantTypes = () => new List<PlantType>();
		Sun = () => 500;
		UltiBuffs = () => new List<(int, int)>();
		WaveCount = () => 10;
		ZombieHealthRate = () => 1;
		ZombieList = () => new List<ZombieType>();
		LevelData = null;
	}
}
