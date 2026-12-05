using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace BigDoomGatling.BepInEx;

[BepInPlugin("inf75.bigdoomgatling", "BigDoomGatling", "1.0")]
public class Core : BasePlugin
{
	public override void Load()
	{
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<BigDoomGatling>();
		AssetBundle assetBundle = null;
		try
		{
			assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "bigDoomgatling" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		}
		catch (Exception ex)
		{
			Console.WriteLine("[BigDoomGatling] 加载 AssetBundle 失败: " + ex.Message);
			Console.WriteLine("[BigDoomGatling] 堆栈跟踪: " + ex.StackTrace);
			return;
		}
		if (assetBundle == null)
		{
			Console.WriteLine("[BigDoomGatling] AssetBundle 加载失败，资源包为 null");
			return;
		}
		try
		{
			CustomCore.RegisterCustomPlant<BigGatling, BigDoomGatling>(5131, assetBundle.GetAsset<GameObject>("BigDoomGatlingPrefab"), assetBundle.GetAsset<GameObject>("BigDoomGatlingPreview"), new List<(int, int)>(2)
			{
				(1194, 1161),
				(1161, 1194)
			}, 0.1f, 0f, 80, 1000, 15f, 1000);
			CustomCore.AddPlantAlmanacStrings(5131, "Big Doom Gatling", "融合配方：毁灭豌豆射手+机枪炮台\n<color=#3D1400>作者：梧萱梦汐X（复刻）</color>\n<color=#3D1400>血量：1000\n伤害：1000\n攻击方式：三连发子弹\n特殊能力：高伤害输出");
		}
		catch (Exception ex2)
		{
			Console.WriteLine("[BigDoomGatling] 注册植物失败: " + ex2.Message);
			Console.WriteLine("[BigDoomGatling] 堆栈跟踪: " + ex2.StackTrace);
		}
	}
}
