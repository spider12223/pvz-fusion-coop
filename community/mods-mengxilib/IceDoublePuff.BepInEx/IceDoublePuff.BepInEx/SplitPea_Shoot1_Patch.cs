using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace IceDoublePuff.BepInEx;

[HarmonyPatch(typeof(SplitPea), "Shoot1")]
public static class SplitPea_Shoot1_Patch
{
	[HarmonyPostfix]
	public static void Postfix(SplitPea __instance, ref Bullet __result)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)__instance == null || (UnityEngine.Object)(object)__result == null)
		{
			return;
		}
		try
		{
			if ((int)((Plant)__instance).thePlantType == IceSplitPuff.PlantID)
			{
				__result.theBulletType = (BulletType)18;
			}
		}
		catch (Exception ex)
		{
			Core instance = Core.Instance;
			if (instance != null)
			{
				ManualLogSource log = instance.Log;
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(39, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[IceDoublePuff] SplitPea.Shoot1补丁执行失败: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}
}
