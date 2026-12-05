using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace HammerShroom.BepInEx;

internal static class SkinSelfRegister
{
	[HarmonyPatch(typeof(GameAPP))]
	internal static class LoadResourcesPatch
	{
		[HarmonyPatch("LoadResources")]
		[HarmonyPostfix]
		internal static void Postfix()
		{
			try
			{
				EnsureRegistered();
			}
			catch (Exception ex)
			{
				Core.Log?.LogWarning("[重槌菇] 皮肤自持注册异常：" + ex.Message);
			}
		}
	}

	[HarmonyPatch(typeof(AlmanacPlantWindow))]
	internal static class SkinButtonPatch
	{
		[HarmonyPatch("SkinSetting")]
		[HarmonyPostfix]
		internal static void Postfix(AlmanacPlantWindow __instance, PlantType thePlantType)
		{
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				if ((UnityEngine.Object)(object)__instance == null || __instance.skinButton == null)
				{
					return;
				}
				PlantType ourType = OurType;
				if (thePlantType != ourType && __instance.currentPlantType != ourType)
				{
					return;
				}
				ResourcesManager resourcesManager = GameAPP.resourcesManager;
				if (resourcesManager != null && resourcesManager._plantPrefabs != null && resourcesManager._plantPrefabs.ContainsKey(ourType))
				{
					int num = resourcesManager._plantPrefabs[ourType]?.Count ?? 0;
					bool flag = num > 1;
					__instance.skinButton.SetActive(flag);
					string text = $"[重槌菇] 图鉴皮肤按钮 {(flag ? "显示" : "隐藏")}（皮肤套数 {num}；{DescribeBoard()}；{DescribeStatus()}）";
					if (!string.Equals(text, _lastButtonLog, StringComparison.Ordinal))
					{
						_lastButtonLog = text;
						Core.Log?.LogInfo(text);
					}
				}
			}
			catch (Exception ex)
			{
				Core.Log?.LogWarning("[重槌菇] 图鉴皮肤按钮补丁出错：" + ex.Message);
			}
		}
	}

	private static GameObject _basePrefab;

	private static GameObject _basePreview;

	private static GameObject _skinPrefab;

	private static GameObject _skinPreview;

	private static string _lastButtonLog;

	private static PlantType OurType => (PlantType)8002;

	internal static void Remember(GameObject basePrefab, GameObject basePreview, GameObject skinPrefab, GameObject skinPreview)
	{
		_basePrefab = basePrefab;
		_basePreview = basePreview;
		_skinPrefab = skinPrefab;
		_skinPreview = skinPreview;
	}

	private static string DescribeBoard()
	{
		try
		{
			Board instance = Board.Instance;
			if ((UnityEngine.Object)(object)instance == null)
			{
				return "Board=无";
			}
			try
			{
				GameObject gameObject = ((Component)(object)instance).gameObject;
				if (gameObject == null)
				{
					return "Board=有但已销毁";
				}
				return $"Board=有（{gameObject.name}，活跃={gameObject.activeInHierarchy}）";
			}
			catch (Exception ex)
			{
				return "Board=有（读 gameObject 抛 " + ex.GetType().Name + "）";
			}
		}
		catch (Exception ex2)
		{
			return "Board=读取抛 " + ex2.GetType().Name;
		}
	}

	private static string DescribeStatus()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected I4, but got Unknown
		try
		{
			GameStatus theGameStatus = GameAPP.theGameStatus;
			return $"游戏状态={(int)theGameStatus}";
		}
		catch (Exception ex)
		{
			return "游戏状态=读取抛 " + ex.GetType().Name;
		}
	}

	private static void EnsureRegistered()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		if (_skinPrefab == null || _skinPreview == null)
		{
			Core.Log?.LogWarning("[重槌菇] 皮肤自持注册跳过：皮肤预制体未取到（基础植物不受影响）");
			return;
		}
		ResourcesManager resourcesManager = GameAPP.resourcesManager;
		if (resourcesManager == null)
		{
			Core.Log?.LogWarning("[重槌菇] 皮肤自持注册跳过：resourcesManager 为空");
			return;
		}
		PlantType ourType = OurType;
		if (_basePrefab != null && !resourcesManager.plantPrefabs.ContainsKey(ourType))
		{
			resourcesManager.plantPrefabs[ourType] = _basePrefab;
		}
		if (_basePreview != null && !resourcesManager.plantPreviews.ContainsKey(ourType))
		{
			resourcesManager.plantPreviews[ourType] = _basePreview;
		}
		Repair(resourcesManager._plantPrefabs, resourcesManager.plantPrefabs, ourType, _basePrefab, _skinPrefab);
		Repair(resourcesManager._plantPreviews, resourcesManager.plantPreviews, ourType, _basePreview, _skinPreview);
		if (!resourcesManager.plantSkinDic.ContainsKey(ourType))
		{
			resourcesManager.plantSkinDic.Add(ourType, 0);
		}
		int t = CountOf(resourcesManager._plantPrefabs, ourType);
		int t2 = CountOf(resourcesManager._plantPreviews, ourType);
		int t3 = (resourcesManager.plantSkinDic.ContainsKey(ourType) ? resourcesManager.plantSkinDic[ourType] : (-1));
		ManualLogSource log = Core.Log;
		if (log != null)
		{
			bool isEnabled = true;
			BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(75, 3, ref isEnabled);
			if (isEnabled)
			{
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[重槌菇] 皮肤登记完成：_plantPrefabs=");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(t);
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral(" _plantPreviews=");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(t2);
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral(" ");
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("plantSkinDic=");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(t3);
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("（索引 0 = 基础，1 = 皮肤）");
			}
			log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
		}
	}

	private static void Repair(Dictionary<PlantType, List<GameObject>> dict, Dictionary<PlantType, GameObject> main, PlantType t, GameObject baseAsset, GameObject skinAsset)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		if (dict == null)
		{
			return;
		}
		if (!dict.ContainsKey(t))
		{
			dict.Add(t, new List<GameObject>());
		}
		List<GameObject> list = dict[t];
		if (list == null)
		{
			dict[t] = new List<GameObject>();
			list = dict[t];
		}
		if (list.Count == 0)
		{
			GameObject gameObject = null;
			if (main != null && main.ContainsKey(t))
			{
				gameObject = main[t];
			}
			if (gameObject == null)
			{
				gameObject = baseAsset;
			}
			if (gameObject != null)
			{
				list.Add(gameObject);
			}
		}
		if (skinAsset != null && list.IndexOf(skinAsset) < 0)
		{
			list.Add(skinAsset);
		}
	}

	private static int CountOf(Dictionary<PlantType, List<GameObject>> dict, PlantType t)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (dict == null || !dict.ContainsKey(t))
		{
			return -1;
		}
		return dict[t]?.Count ?? (-1);
	}
}
