using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace UltimatePortalTallNut.BepInEx;

[HarmonyPatch(typeof(Bucket), "Die")]
internal static class BucketDieHealPatch
{
	private static readonly Dictionary<int, float> LastTriggerTimeByBucket = new Dictionary<int, float>();

	private const float DuplicateWindow = 0.05f;

	[HarmonyPrefix]
	private static void Prefix(Bucket __instance)
	{
		try
		{
			if ((UnityEngine.Object)(object)__instance != null)
			{
				int instanceID = ((UnityEngine.Object)(object)__instance).GetInstanceID();
				float time = Time.time;
				if (LastTriggerTimeByBucket.TryGetValue(instanceID, out var value) && time - value < 0.05f)
				{
					return;
				}
				LastTriggerTimeByBucket[instanceID] = time;
			}
			BucketHealHelper.ApplyHealToAllUltimatePortalTallNut();
		}
		catch (Exception ex)
		{
			Core instance = Core.Instance;
			if (instance != null)
			{
				ManualLogSource log = instance.Log;
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(34, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[UltimatePortalTallNut] 铁器消失回血失败: ");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}
}
