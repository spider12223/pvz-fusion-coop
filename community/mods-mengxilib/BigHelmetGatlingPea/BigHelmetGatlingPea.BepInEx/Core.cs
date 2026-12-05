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

namespace BigHelmetGatlingPea.BepInEx;

[BepInPlugin("inf75.bighelmetgatlingpea", "BigHelmetGatlingPea", "1.0.0")]
public class Core : BasePlugin
{
	public const int PLANT_ID = 5080;

	public override void Load()
	{
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<BigHelmetGatlingPeaComponent>();
		AssetBundle assetBundle = null;
		try
		{
			assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "bighelmetgatlingpea" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		}
		catch (Exception ex)
		{
			Console.WriteLine("[BigHelmetGatlingPea] 加载 AssetBundle 失败: " + ex.Message);
			Console.WriteLine("[BigHelmetGatlingPea] 堆栈跟踪: " + ex.StackTrace);
			return;
		}
		if (assetBundle == null)
		{
			Console.WriteLine("[BigHelmetGatlingPea] AssetBundle 加载失败，资源包为 null");
			return;
		}
		GameObject gameObject = null;
		GameObject gameObject2 = null;
		try
		{
			gameObject = assetBundle.GetAsset<GameObject>("BigHelmetGatlingPeaPrefab");
			gameObject2 = assetBundle.GetAsset<GameObject>("BigHelmetGatlingPeaPreview");
		}
		catch (Exception ex2)
		{
			Console.WriteLine("[BigHelmetGatlingPea] 从 AssetBundle 读取预制体失败: " + ex2.Message);
			Console.WriteLine("[BigHelmetGatlingPea] 堆栈跟踪: " + ex2.StackTrace);
			return;
		}
		if (gameObject == null || gameObject2 == null)
		{
			Console.WriteLine("[BigHelmetGatlingPea] 预制体 BigHelmetGatlingPeaPrefab / BigHelmetGatlingPeaPreview 加载失败");
			return;
		}
		try
		{
			List<(int, int)> fusions = new List<(int, int)>
			{
				(1161, 225),
				(225, 1161)
			};
			CustomCore.RegisterCustomPlant<BigGatling, BigHelmetGatlingPeaComponent>(5080, gameObject, gameObject2, fusions, 0.1f, 0f, 60, 12000, 15f, 1000);
			CustomCore.AddPlantAlmanacStrings(5080, "橄榄机枪炮台", "<color=#3D1400>健硕的橄榄队员</color>\n\n<color=#3D1400>作者：</color><color=red>梧萱梦汐X、一只读报帝果</color>\n<color=#3D1400>韧性：</color><color=red>12000</color>\n<color=#3D1400>特点：</color><color=red>攻击同机枪豌豆炮台，发射铁豌豆，发射的铁豌豆有1/3的概率为橄榄豌豆</color>\n\n<color=#3D1400>这是一位笨拙的橄榄队队员，虽然行动缓慢，但是却能赢下场场比赛，因为他庞大的体型，完全把球门堵住了</color>");
		}
		catch (Exception ex3)
		{
			Console.WriteLine("[BigHelmetGatlingPea] 注册植物失败: " + ex3.Message);
			Console.WriteLine("[BigHelmetGatlingPea] 堆栈跟踪: " + ex3.StackTrace);
		}
	}
}
