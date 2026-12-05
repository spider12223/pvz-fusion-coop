using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace MikamiTeru.BepInEx;

[HarmonyPatch(typeof(Mouse), "LeftClickWithNothing")]
public static class MouseLeftClickWithNothingPatch_Mikami
{
	[HarmonyPostfix]
	[HarmonyPriority(-1000)]
	public static void Postfix(Mouse __instance)
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)__instance.cannonPlant != null || __instance.theItemOnMouse != null || Camera.main == null)
			{
				return;
			}
			Vector3 vector = Camera.main.ScreenToWorldPoint(Input.mousePosition);
			vector.z = 0f;
			foreach (RaycastHit2D item in Physics2D.RaycastAll(vector, Vector2.zero))
			{
				if (item.collider == null)
				{
					continue;
				}
				Plant component = item.collider.gameObject.GetComponent<Plant>();
				if ((UnityEngine.Object)(object)component != null && (int)component.thePlantType == 5101)
				{
					MikamiTeruComponent component2 = ((Component)(object)component).GetComponent<MikamiTeruComponent>();
					if (component2 != null && component2.OnClick(__instance))
					{
						break;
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
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(40, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[MikamiTeru] LeftClickWithNothing 补丁失败: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				logger.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}
}
