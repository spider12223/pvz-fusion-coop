using Il2Cpp;
using MelonLoader;
using System.Collections.Generic;
using System.Reflection;
using BepInEx;
using BepInEx.Unity.IL2CPP;
using CustomizeLib.MelonLoader;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace CrazySqualourBepInEx;

[BepInPlugin("salmon.crazysqualour", "CrazySqualour", "1.0")]
public class Core : BasePlugin
{
	public static int levelID = -1;

	public static List<ZombieType> zombieList = new List<ZombieType>
	{
		(ZombieType)0,
		(ZombieType)2,
		(ZombieType)4,
		(ZombieType)115,
		(ZombieType)15,
		(ZombieType)109,
		(ZombieType)30,
		(ZombieType)16,
		(ZombieType)18,
		(ZombieType)35,
		(ZombieType)36
	};

	public static CustomLevelData data = default;

	public override void Load()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly(), (string)null);
		ClassInjector.RegisterTypeInIl2Cpp<EndoFlameSaver>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "icon");
		CustomLevelData val = new CustomLevelData();
		val.Name = () => "Serious Squash 3";
		val.BoardTag = new Board.BoardTag
		{
			isConvey = true
		};
		val.SceneType = (SceneType)6;
		val.RowCount = 6;
		val.WaveCount = () => 30;
		val.BgmType = (MusicType)3;
		val.Logo = Extensions.GetAsset<Sprite>(assetBundle, "icon");
		val.ZombieList = () => new List<ZombieType>
		{
			(ZombieType)2,
			(ZombieType)0,
			(ZombieType)4,
			(ZombieType)115,
			(ZombieType)15,
			(ZombieType)109,
			(ZombieType)30,
			(ZombieType)16,
			(ZombieType)18,
			(ZombieType)35,
			(ZombieType)36
		};
		val.ConveyBeltPlantTypes = () => new List<PlantType>
		{
			(PlantType)248,
			(PlantType)254,
			(PlantType)1054,
			(PlantType)13,
			(PlantType)1057,
			(PlantType)1228,
			(PlantType)1229,
			(PlantType)1202,
			(PlantType)10,
			(PlantType)16
		};
		val.NeedSelectCard = false;
		int oringinalDIff = 0;
		val.PreInitBoard = () =>
		{
			oringinalDIff = GameAPP.config.difficulty;
		};
		val.PostInitBoard = (InitBoard board) =>
		{
			GameAPP.config.difficulty = oringinalDIff;
			ShowTextPatch.showed = false;
		};
		CustomLevelData val2 = val;
		levelID = CustomCore.RegisterCustomLevel(val2);
		data = val2;
	}

	static Core()
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
	}
}
