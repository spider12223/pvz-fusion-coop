using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace UltimateWaterBallista;

[HarmonyPatch(typeof(Bullet_shulkLeaf_ultimate), "HitZombie")]
public static class Bullet_shulkLeaf_ultimate_WaterBallistaPatch
{
	public static bool Prefix(Bullet_shulkLeaf_ultimate __instance, ref Zombie zombie)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)__instance == null)
		{
			return true;
		}
		bool flag = false;
		if ((UnityEngine.Object)(object)((Bullet)__instance).from != null && (int)((Bullet)__instance).from.thePlantType == 5201)
		{
			flag = true;
		}
		if (!flag)
		{
			return true;
		}
		if ((UnityEngine.Object)(object)zombie == null || zombie.isMindControlled)
		{
			return false;
		}
		int hitCount = ((Bullet)__instance).hitCount;
		((Bullet)__instance).hitCount = hitCount + 1;
		zombie.BodyTakeDamage(((Bullet)__instance).Damage);
		if ((UnityEngine.Object)(object)zombie != null)
		{
			((Bullet)__instance).PlaySound(zombie);
		}
		try
		{
			zombie.SetCold(1f, 1, false);
			zombie.AddfreezeLevel(2, 0);
		}
		catch
		{
		}
		try
		{
			if ((UnityEngine.Object)(object)((Bullet)__instance).from != null)
			{
				Plant val = ((Bullet)__instance).from;
				UltimateSpruce val2 = (UltimateSpruce)(object)((val is UltimateSpruce) ? val : null);
				if ((UnityEngine.Object)(object)val2 != null)
				{
					UltimateWaterBallistaComponent component = ((Component)(object)val2).gameObject.GetComponent<UltimateWaterBallistaComponent>();
					if (component != null)
					{
						component.AddEnergy(2);
					}
				}
			}
		}
		catch (Exception ex)
		{
			ManualLogSource logger = Core.Logger;
			if (logger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(21, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[终极云杉弩炮] 追踪子弹能量叠加异常: ");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				logger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
		return false;
	}
}
