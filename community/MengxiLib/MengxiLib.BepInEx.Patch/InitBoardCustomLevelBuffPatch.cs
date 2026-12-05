using Il2Cpp;
using MelonLoader;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace MengxiLib.MelonLoader.Patch;

[HarmonyPatch]
[HarmonyPriority(800)]
internal static class InitBoardCustomLevelBuffPatch
{
	private static readonly bool UseAwakeHook = Application.platform == RuntimePlatform.Android;

	private static MethodBase TargetMethod()
	{
		if (UseAwakeHook)
		{
			MethodInfo methodInfo = AccessTools.Method(typeof(InitBoard), "Awake");
			if (methodInfo != null)
			{
				return methodInfo;
			}
			CustomCore.CLogger.LogWarning("[前置库] 安卓模式下未能解析 InitBoard.Awake，已回退到 RightMoveCamera —— 可能重现 UniTask 封送异常。");
		}
		return AccessTools.Method(typeof(InitBoard), "RightMoveCamera");
	}

	[HarmonyPostfix]
	private static void Postfix()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)GameAPP.theBoardType == 66 && !ApplyCustomLevelBuffs() && UseAwakeHook)
		{
			GameAPP instance = GameAPP.Instance;
			if ((Object)(object)instance != null)
			{
				((MonoBehaviour)(object)instance).StartCoroutine(DeferredApplyCustomLevelBuffs());
			}
		}
	}

	private static bool ApplyCustomLevelBuffs()
	{
		List<CustomLevelData> customLevels = CustomCore.CustomLevels;
		int theBoardLevel = GameAPP.theBoardLevel;
		if (customLevels == null || theBoardLevel < 0 || theBoardLevel >= customLevels.Count)
		{
			return true;
		}
		CustomLevelData customLevelData = customLevels[theBoardLevel];
		GameAPP instance = GameAPP.Instance;
		if ((Object)(object)instance == null)
		{
			return false;
		}
		TravelMgr? orAddComponent = ((Component)(object)instance).GetOrAddComponent<TravelMgr>();
		TravelData val = ((orAddComponent != null) ? orAddComponent.data : null);
		if (val == null)
		{
			return false;
		}
		foreach (int item in customLevelData.AdvBuffs())
		{
			if (item >= 0)
			{
				val.advBuffs.Add((AdvBuff)item);
			}
		}
		foreach (var item2 in customLevelData.UltiBuffs())
		{
			if (item2.Item1 >= 0 && item2.Item2 >= 0)
			{
				val.ultiBuffs.Add((UltiBuff)item2.Item1);
				if (item2.Item2 > 1)
				{
					val.ultiBuffs_lv2.Add((UltiBuff)item2.Item1);
				}
			}
		}
		foreach (int item3 in customLevelData.Debuffs())
		{
			if (item3 >= 0)
			{
				val.travelDebuffs.Add((TravelDebuff)item3);
			}
		}
		return true;
	}

	private static IEnumerator DeferredApplyCustomLevelBuffs()
	{
		for (int i = 0; i < 120; i++)
		{
			if ((int)GameAPP.theBoardType != 66 || ApplyCustomLevelBuffs())
			{
				yield break;
			}
			yield return null;
		}
		CustomCore.CLogger.LogWarning("[前置库] 自定义关卡（LevelType 66）的词条注入未在 2 秒内完成，已放弃：TravelMgr.data 始终为空。");
	}
}
