using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace MowerPumpkin.BepInEx;

[HarmonyPatch(typeof(Plant), "TakeDamage")]
internal static class SameCellCrashDamageTransferPatch
{
	private const int CrashDamageType = 20;

	private static bool _transferring;

	[HarmonyPrefix]
	public static void Prefix(Plant __instance, ref int damage, DamageType damageType)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and I4
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Invalid comparison between Unknown and I4
		try
		{
			if (_transferring || (UnityEngine.Object)(object)__instance == null || damage <= 0 || (int)damageType != 20 || (int)__instance.thePlantType == 8001)
			{
				return;
			}
			Plant val = MowerPumpkinUtil.FindProtectorAt(__instance.thePlantColumn, __instance.thePlantRow);
			if ((UnityEngine.Object)(object)val == null || val.isCrashed || val.thePlantHealth <= 0)
			{
				return;
			}
			int num = damage;
			if (num > 50)
			{
				num = 50;
			}
			if (num > 0)
			{
				_transferring = true;
				try
				{
					MowerPumpkinUtil.DamageStructure(val, num);
				}
				finally
				{
					_transferring = false;
				}
				damage = 0;
			}
		}
		catch (Exception ex)
		{
			_transferring = false;
			ManualLogSource pluginLog = Core.PluginLog;
			if (pluginLog != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(18, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[小推车保护壳] 碾压伤害转移异常：");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLog.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}
}
