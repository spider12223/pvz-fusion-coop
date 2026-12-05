using Il2Cpp;
using MelonLoader;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using BepInEx;
using BepInEx.Unity.IL2CPP;
using CustomizeLib.MelonLoader;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace DoroCatBepInEx;

[BepInPlugin("salmon.dorocat", "DoroCat", "1.0")]
public class Core : BasePlugin
{
	public static bool[] whiteList = new bool[2048];

	public static bool isInit = false;

	public override void Load()
	{
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "dorocat");
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly(), (string)null);
		ClassInjector.RegisterTypeInIl2Cpp<DoroCat>();
		ClassInjector.RegisterTypeInIl2Cpp<Bullet_doroCat>();
		CustomCore.RegisterCustomPlant<CattailPlant, DoroCat>(DoroCat.PlantID, Extensions.GetAsset<GameObject>(assetBundle, "DoroCatPrefab"), Extensions.GetAsset<GameObject>(assetBundle, "DoroCatPreview"), new List<(int, int)>(), 1.5f, 0f, 150, 300, 30f, 325);
		CustomCore.RegisterCustomBullet<Bullet_cactus, Bullet_doroCat>((BulletType)Bullet_doroCat.BulletID, Extensions.GetAsset<GameObject>(assetBundle, "DoroCatBullet"));
		CustomCore.AddPlantAlmanacStrings(DoroCat.PlantID, $"Doro({DoroCat.PlantID})", "来自异界的奇妙植物，能发射让僵尸回头的子弹。\n\n<color=#3D1400>贴图作者：@林秋-AutumnLin</color>\n<color=#3D1400>伤害：</color><color=red>150x2/1.5秒</color>\n<color=#3D1400>特点：</color><color=red>子弹有概率触发驱逐，使僵尸往回走，对于无法驱逐的僵尸造成8倍伤害。</color>\n\n<color=#3D1400>哦润吉汁水丰富，气味芬香，便宜，也十分好保存。Doro曾想把哦润吉</color>\n花费：<color=red>325</color>\n冷却时间：<color=red>30秒</color>\n<color=#3D1400>分享给僵尸们，最终都以僵尸快速远离而收尾。或许那群食脑者都不明白哦润吉的美味？</color>\n\n\n\n\n\n\n\n\n花费：<color=red>325</color>\n冷却时间：<color=red>30秒</color>");
		CustomCore.RegisterCustomCardToColorfulCards((PlantType)DoroCat.PlantID, 1);
		CreateWhiteListZombieFile();
	}

	public static void CreateWhiteListZombieFile()
	{
		string path = Path.Combine(Directory.GetCurrentDirectory(), "SalmonPlantsConfig");
		string path2 = Path.Combine(Directory.GetCurrentDirectory(), "SalmonPlantsConfig", "DoroCatWhiteList.txt");
		if (!Directory.Exists(path))
		{
			Directory.CreateDirectory(path);
		}
		if (!File.Exists(path2))
		{
			File.Create(path2).Dispose();
			using StreamWriter streamWriter = new StreamWriter(path2);
			streamWriter.WriteLine("0,2,3,4,5,7,8,9,10,11,12,13,15,17,19,21,22,23,24,25,27,28,29,30,35,36,37,40,43,45,47,48,53,55,58,59,103,105,106,107,109,110,111,204,207,208,210,213,215,227");
		}
	}

	public static bool ReadWhiteList(Zombie zombie)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected I4, but got Unknown
		int num = (int)zombie.theZombieType;
		bool result = false;
		string path = Path.Combine(Directory.GetCurrentDirectory(), "SalmonPlantsConfig", "DoroCatWhiteList.txt");
		if (!isInit)
		{
			if (File.Exists(path))
			{
				using StreamReader streamReader = new StreamReader(path);
				string text = streamReader.ReadToEnd();
				if (text == "")
				{
					for (int i = 0; i < whiteList.Length; i++)
					{
						whiteList[i] = true;
					}
					isInit = true;
					return true;
				}
				string[] array = text.Split(',');
				for (int j = 0; j < array.Length; j++)
				{
					int num2 = int.Parse(array[j]);
					whiteList[num2] = true;
				}
				if (whiteList[num])
				{
					result = true;
				}
				isInit = true;
			}
		}
		else if (whiteList[num])
		{
			result = true;
		}
		return result;
	}
}
