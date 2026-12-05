using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace UltimatePortalSunNut.BepInEx;

[HarmonyPatch(typeof(Plant), "TakeDamage", new Type[]
{
	typeof(int),
	typeof(IDamageMaker),
	typeof(DamageType),
	typeof(PlantType),
	typeof(bool)
})]
public static class UltimatePortalNutTakeDamagePatch
{
	private static readonly Dictionary<int, float> LastSunDropTime = new Dictionary<int, float>();

	[HarmonyPrefix]
	public static bool Prefix(Plant __instance, ref int damage, IDamageMaker damageFrom, DamageType damageType, PlantType reportType, bool fix)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		try
		{
			UltimatePortalNut val = (UltimatePortalNut)(object)((__instance is UltimatePortalNut) ? __instance : null);
			if ((UnityEngine.Object)(object)val == null || (int)((Plant)val).thePlantType != 5087)
			{
				return true;
			}
			if (damage > 0)
			{
				try
				{
					int instanceID = ((UnityEngine.Object)(object)val).GetInstanceID();
					float time = Time.time;
					if (!LastSunDropTime.TryGetValue(instanceID, out var value) || time - value >= 1f)
					{
						LastSunDropTime[instanceID] = time;
						CreateItem instance = CreateItem.Instance;
						if ((UnityEngine.Object)(object)instance != null)
						{
							instance.SetCoin(((Plant)val).thePlantColumn, ((Plant)val).thePlantRow, 1, 0, (((Entity)val).axis != null) ? ((Entity)val).axis.position : Vector3.zero, false);
						}
					}
				}
				catch
				{
				}
			}
			UltimatePortalSunNutComponent state = UltimatePortalSunNutComponent.GetState(val);
			if (UnityEngine.Random.Range(0, 3) == 0)
			{
				if (state != null)
				{
					state.recoverTimer = 0f;
				}
				return false;
			}
			if (damage > 1000)
			{
				damage = 1000;
			}
			if (state != null)
			{
				state.recoverTimer = 0f;
			}
			return true;
		}
		catch (Exception ex)
		{
			Core instance2 = Core.Instance;
			if (instance2 != null)
			{
				ManualLogSource log = instance2.Log;
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(59, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[UltimatePortalSunNut] UltimatePortalNutTakeDamagePatch错误: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
			return true;
		}
	}
}
