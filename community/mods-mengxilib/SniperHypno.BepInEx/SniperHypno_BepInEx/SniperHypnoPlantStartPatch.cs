using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace SniperHypno_BepInEx;

[HarmonyPatch(typeof(Plant), "Start")]
internal static class SniperHypnoPlantStartPatch
{
	[HarmonyPostfix]
	private static void Postfix(Plant __instance)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)__instance == null || (int)__instance.thePlantType != 1720)
			{
				return;
			}
			SniperPea component = ((Component)(object)__instance).GetComponent<SniperPea>();
			if ((UnityEngine.Object)(object)component == null || !(((Plant)component).shoot == null))
			{
				return;
			}
			Transform transform = FindShootTransform(((Component)(object)component).transform);
			if (transform != null)
			{
				((Plant)component).shoot = transform;
				Core instance = Core.Instance;
				if (instance != null)
				{
					ManualLogSource log = instance.Log;
					bool isEnabled = true;
					BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(50, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExInfoLogInterpolatedStringHandler.AppendLiteral("SniperHypno_BepInEx: 运行时为 SniperHypno 补齐 shoot 位置：");
						bepInExInfoLogInterpolatedStringHandler.AppendFormatted(transform.name);
					}
					log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
				}
			}
			else
			{
				Core.Instance?.Log.LogWarning("SniperHypno_BepInEx: 未能找到 shoot 位置，可能仍无法攻击僵尸");
			}
		}
		catch (Exception ex)
		{
			Core instance2 = Core.Instance;
			if (instance2 != null)
			{
				ManualLogSource log2 = instance2.Log;
				bool isEnabled2 = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(52, 1, ref isEnabled2);
				if (isEnabled2)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("SniperHypno_BepInEx: SniperHypnoPlantStartPatch 失败: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log2.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	private static Transform FindShootTransform(Transform root)
	{
		foreach (Transform componentsInChild in root.GetComponentsInChildren<Transform>(includeInactive: true))
		{
			if (!(componentsInChild == null))
			{
				string text = componentsInChild.name?.ToLowerInvariant() ?? string.Empty;
				if (text.Contains("shoot") || text.Contains("muzzle") || text.Contains("fire"))
				{
					return componentsInChild;
				}
			}
		}
		if (root.childCount > 0)
		{
			Transform child = root.GetChild(0);
			if (child != null)
			{
				return child;
			}
			if (root.GetChild(0).childCount > 0)
			{
				return root.GetChild(0).GetChild(0);
			}
		}
		return null;
	}
}
