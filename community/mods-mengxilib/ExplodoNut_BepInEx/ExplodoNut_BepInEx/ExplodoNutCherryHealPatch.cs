using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace ExplodoNut_BepInEx;

[HarmonyPatch(typeof(BombCherry), "PlantTakeDamage")]
public static class ExplodoNutCherryHealPatch
{
	[HarmonyPrefix]
	public static bool Prefix(ref Plant plant)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)plant == null || (int)plant.thePlantType != 808)
			{
				return true;
			}
			int thePlantMaxHealth = plant.thePlantMaxHealth;
			int num = Mathf.Max(1, thePlantMaxHealth / 10);
			plant.thePlantHealth = Mathf.Min(thePlantMaxHealth, plant.thePlantHealth + num);
			return false;
		}
		catch (Exception ex)
		{
			Core instance = Core.Instance;
			if (instance != null)
			{
				ManualLogSource log = instance.Log;
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(52, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("ExplodoNut_BepInEx: ExplodoNutCherryHealPatch 执行失败: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
			return true;
		}
	}
}
