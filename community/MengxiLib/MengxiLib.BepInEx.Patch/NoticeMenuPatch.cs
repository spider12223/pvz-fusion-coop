using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace MengxiLib.MelonLoader.Patch;

[HarmonyPriority(0)]
[HarmonyPatch(typeof(UIMgr), "EnterMainMenu")]
public static class NoticeMenuPatch
{
	[HarmonyPostfix]
	public static void Postfix()
	{
		try
		{
			if (PatchMgr.Load)
			{
				return;
			}
			GameObject gameObject = new GameObject("CustomCore Behaviour");
			gameObject.AddComponent<PositionRecorder>();
			gameObject.transform.SetParent(null);
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
			SyncRedPlants();
			SyncUncrashablePlants();
			PatchMgr.Load = true;
			foreach (Action item in CorePlugin.OnGameInitAction)
			{
				item();
			}
		}
		catch (Exception ex)
		{
			CustomCore.CLogger?.LogWarning("[共存保护] 主菜单初始化异常：" + ex.Message);
		}
		finally
		{
			PatchMgr.Load = true;
		}
	}

	private static void SyncRedPlants()
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Invalid comparison between Unknown and I4
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			PropertyInfo property = typeof(TypeMgr).GetProperty("RedPlant", BindingFlags.Static | BindingFlags.Public);
			if ((object)property == null)
			{
				CustomCore.CLogger?.LogWarning("[共存保护] 未找到 TypeMgr.RedPlant，已跳过红卡注册（游戏版本可能已改名）。");
				return;
			}
			if (!(property.GetValue(null) is Il2CppSystem.Collections.Generic.HashSet<PlantType> hashSet))
			{
				CustomCore.CLogger?.LogWarning("[共存保护] TypeMgr.RedPlant 取到的类型与预期不符，已跳过红卡注册。");
				return;
			}
			foreach (var (item, val3) in CustomCore.TypeMgrExtra.LevelPlants)
			{
				if ((int)val3 == 5)
				{
					hashSet.Add(item);
				}
			}
		}
		catch (Exception ex)
		{
			CustomCore.CLogger?.LogWarning("[共存保护] 红卡注册失败：" + ex.Message);
		}
	}

	private static void SyncUncrashablePlants()
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			PropertyInfo property = typeof(TypeMgr).GetProperty("UncrashablePlants", BindingFlags.Static | BindingFlags.Public);
			if ((object)property == null)
			{
				CustomCore.CLogger?.LogWarning("[共存保护] 未找到 TypeMgr.UncrashablePlants，已跳过防碾压注册（游戏版本可能已改名）。");
				return;
			}
			if (!(property.GetValue(null) is Il2CppSystem.Collections.Generic.HashSet<PlantType> hashSet))
			{
				CustomCore.CLogger?.LogWarning("[共存保护] TypeMgr.UncrashablePlants 取到的类型与预期不符，已跳过防碾压注册。");
				return;
			}
			foreach (PlantType uncrashablePlant in CustomCore.TypeMgrExtra.UncrashablePlants)
			{
				hashSet.Add(uncrashablePlant);
			}
		}
		catch (Exception ex)
		{
			CustomCore.CLogger?.LogWarning("[共存保护] 防碾压注册失败：" + ex.Message);
		}
	}
}
