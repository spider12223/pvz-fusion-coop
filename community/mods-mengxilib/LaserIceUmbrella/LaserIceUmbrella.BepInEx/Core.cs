using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace LaserIceUmbrella.BepInEx;

[BepInPlugin("inf75.lasericeumbrella", "LaserIceUmbrella", "1.0")]
public class Core : BasePlugin
{
	public static GameObject LightBallPrefab;

	public static GameObject TheLightPrefab;

	public override void Load()
	{
		try
		{
			try
			{
				HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
			}
			catch (Exception t)
			{
				ManualLogSource log = Log;
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(35, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("LaserIceUmbrella: 应用 Harmony 补丁失败: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(t);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
			ClassInjector.RegisterTypeInIl2Cpp<LaserIceUmbrella>();
			AssetBundle assetBundle = null;
			try
			{
				assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "lasericeumbrella" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
				if (assetBundle == null)
				{
					Log.LogError("LaserIceUmbrella: 无法从嵌入资源加载 AssetBundle（返回 null）");
					return;
				}
				try
				{
					Log.LogInfo("LaserIceUmbrella: AssetBundle 资源列表：");
					foreach (UnityEngine.Object allAsset in assetBundle.LoadAllAssetsAsync().allAssets)
					{
						if (allAsset != null)
						{
							ManualLogSource log2 = Log;
							bool isEnabled2 = true;
							BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(12, 2, ref isEnabled2);
							if (isEnabled2)
							{
								bepInExInfoLogInterpolatedStringHandler.AppendLiteral("  资源: ");
								bepInExInfoLogInterpolatedStringHandler.AppendFormatted(allAsset.name);
								bepInExInfoLogInterpolatedStringHandler.AppendLiteral(", 类型: ");
								bepInExInfoLogInterpolatedStringHandler.AppendFormatted(allAsset.GetType().Name);
							}
							log2.LogInfo(bepInExInfoLogInterpolatedStringHandler);
						}
					}
					Log.LogInfo("LaserIceUmbrella: 资源列表结束。");
				}
				catch (Exception t2)
				{
					ManualLogSource log3 = Log;
					bool isEnabled3 = true;
					BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler2 = new BepInExErrorLogInterpolatedStringHandler(27, 1, ref isEnabled3);
					if (isEnabled3)
					{
						bepInExErrorLogInterpolatedStringHandler2.AppendLiteral("LaserIceUmbrella: 列出资源时出错: ");
						bepInExErrorLogInterpolatedStringHandler2.AppendFormatted(t2);
					}
					log3.LogError(bepInExErrorLogInterpolatedStringHandler2);
				}
			}
			catch (Exception t3)
			{
				ManualLogSource log4 = Log;
				bool isEnabled4 = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler3 = new BepInExErrorLogInterpolatedStringHandler(37, 1, ref isEnabled4);
				if (isEnabled4)
				{
					bepInExErrorLogInterpolatedStringHandler3.AppendLiteral("LaserIceUmbrella: 加载 AssetBundle 异常: ");
					bepInExErrorLogInterpolatedStringHandler3.AppendFormatted(t3);
				}
				log4.LogError(bepInExErrorLogInterpolatedStringHandler3);
				return;
			}
			if (assetBundle == null)
			{
				Log.LogError("LaserIceUmbrella: AssetBundle 为 null，终止加载。");
				return;
			}
			GameObject gameObject = null;
			GameObject gameObject2 = null;
			try
			{
				foreach (UnityEngine.Object allAsset2 in assetBundle.LoadAllAssetsAsync().allAssets)
				{
					GameObject gameObject3 = allAsset2.TryCast<GameObject>();
					if (!(gameObject3 == null))
					{
						string text = gameObject3.name.ToLowerInvariant();
						if (gameObject == null && text.Contains("prefab") && !text.Contains("preview"))
						{
							gameObject = gameObject3.Cast<GameObject>();
						}
						else if (gameObject2 == null && text.Contains("preview"))
						{
							gameObject2 = gameObject3.Cast<GameObject>();
						}
						else if (LightBallPrefab == null && (text.Contains("lightball") || text.Contains("ball")))
						{
							LightBallPrefab = gameObject3.Cast<GameObject>();
						}
						else if (TheLightPrefab == null && (text.Contains("light") || text.Contains("lamp")))
						{
							TheLightPrefab = gameObject3.Cast<GameObject>();
						}
					}
				}
			}
			catch (Exception t4)
			{
				ManualLogSource log5 = Log;
				bool isEnabled5 = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler4 = new BepInExErrorLogInterpolatedStringHandler(40, 1, ref isEnabled5);
				if (isEnabled5)
				{
					bepInExErrorLogInterpolatedStringHandler4.AppendLiteral("LaserIceUmbrella: 解析 AssetBundle 内资源失败: ");
					bepInExErrorLogInterpolatedStringHandler4.AppendFormatted(t4);
				}
				log5.LogError(bepInExErrorLogInterpolatedStringHandler4);
				return;
			}
			if (gameObject == null || gameObject2 == null)
			{
				Log.LogError("LaserIceUmbrella: 未能从 AssetBundle 中找到植物 Prefab 或 Preview，请检查资源命名。");
				return;
			}
			gameObject.tag = "Plant";
			gameObject2.tag = "Preview";
			try
			{
				CustomCore.RegisterCustomPlant<LaserUmbrella, LaserIceUmbrella>(816, gameObject, gameObject2, new List<(int, int)>
				{
					(937, 957),
					(957, 937)
				}, 3f, 0f, 20, 4000, 7.5f, 300);
				CustomCore.TypeMgrExtra.UmbrellaPlants.Add((PlantType)816);
				CustomCore.TypeMgrExtra.IsFirePlant.Add((PlantType)816);
				CustomCore.AddPlantAlmanacStrings(816, "雪霰伞(816)", "<color=#00BFFF>全场回复与控制型伞类植物</color>\n\n<color=#3D1400>作者：</color><color=red>梧萱梦汐X</color>\n\n<color=#3D1400>融合配方：</color><color=#00BFFF>流光仙萤伞 + 究极冰神西瓜</color>\n\n<color=#3D1400>特性：</color>\n<color=#00BFFF>免疫僵尸的普通啃咬和子弹等一系列的普通伤害。</color>\n<color=#00BFFF>每秒为场上随机 5 株植物各回复 1200 点生命（无论是否残血）。</color>\n\n<color=#3D1400>治疗植物后，将激活以下效果：</color>\n<color=#00BFFF>随机一个雪霰伞将连携场上全部雪霰伞，作为主输出伞，其他雪霰伞将不会进行输出（类似光棱塔）</color>\n\n<color=#3D1400>主输出伞有以下效果：</color>\n<color=#00BFFF>①对场上最靠左的 10 只僵尸赋予传送状态并追加 100 点寒冷值，同时额外造成（300*连携雪霰伞数量）伤害，并在僵尸位置天降冰神瓜打击。</color>\n<color=#00BFFF>②伞对空中僵尸的伤害翻3倍（900*连携雪霰伞数量）</color>\n<color=#00BFFF>③每十五秒自动召唤一次星云</color>\n\n<color=#00BFFF>享受究极冰神瓜词条</color>");
				Log.LogInfo("LaserIceUmbrella: 植物注册完成（ID 816）。");
			}
			catch (Exception t5)
			{
				ManualLogSource log6 = Log;
				bool isEnabled6 = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler5 = new BepInExErrorLogInterpolatedStringHandler(26, 1, ref isEnabled6);
				if (isEnabled6)
				{
					bepInExErrorLogInterpolatedStringHandler5.AppendLiteral("LaserIceUmbrella: 注册植物失败: ");
					bepInExErrorLogInterpolatedStringHandler5.AppendFormatted(t5);
				}
				log6.LogError(bepInExErrorLogInterpolatedStringHandler5);
			}
		}
		catch (Exception t6)
		{
			ManualLogSource log7 = Log;
			bool isEnabled7 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler6 = new BepInExErrorLogInterpolatedStringHandler(26, 1, ref isEnabled7);
			if (isEnabled7)
			{
				bepInExErrorLogInterpolatedStringHandler6.AppendLiteral("LaserIceUmbrella: 插件加载失败: ");
				bepInExErrorLogInterpolatedStringHandler6.AppendFormatted(t6);
			}
			log7.LogError(bepInExErrorLogInterpolatedStringHandler6);
		}
	}
}
