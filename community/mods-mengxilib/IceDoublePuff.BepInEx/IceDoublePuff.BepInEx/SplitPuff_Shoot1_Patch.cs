using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace IceDoublePuff.BepInEx;

[HarmonyPatch(typeof(SplitPuff), "Shoot1")]
public static class SplitPuff_Shoot1_Patch
{
	[HarmonyPrefix]
	public static bool Prefix(SplitPuff __instance, ref Bullet __result)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)__instance == null)
		{
			return true;
		}
		try
		{
			if ((int)((Plant)__instance).thePlantType != IceSplitPuff.PlantID)
			{
				return true;
			}
			if (((Plant)__instance).shoot != null && (UnityEngine.Object)(object)CreateBullet.Instance != null)
			{
				__result = CreateBullet.Instance.SetBullet(((Plant)__instance).shoot.position.x, ((Plant)__instance).shoot.position.y, ((Plant)__instance).thePlantRow, (BulletType)18, (BulletMoveWay)0, false);
				if ((UnityEngine.Object)(object)__result != null)
				{
					__result.Damage = ((Plant)__instance).attackDamage;
					__result.fromType = ((Plant)__instance).thePlantType;
				}
				return false;
			}
		}
		catch (Exception ex)
		{
			Core instance = Core.Instance;
			if (instance != null)
			{
				ManualLogSource log = instance.Log;
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(40, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[IceDoublePuff] SplitPuff.Shoot1补丁执行失败: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
		return true;
	}
}
