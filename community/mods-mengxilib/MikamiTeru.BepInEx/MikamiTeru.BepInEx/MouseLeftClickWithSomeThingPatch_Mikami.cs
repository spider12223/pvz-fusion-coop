using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace MikamiTeru.BepInEx;

[HarmonyPatch(typeof(Mouse), "LeftClickWithSomeThing")]
public static class MouseLeftClickWithSomeThingPatch_Mikami
{
	[HarmonyPrefix]
	[HarmonyPriority(1000)]
	public static bool Prefix(Mouse __instance)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Invalid comparison between Unknown and I4
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Invalid comparison between Unknown and I4
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)__instance.cannonPlant != null)
			{
				Plant component = ((Component)(object)__instance.cannonPlant).GetComponent<Plant>();
				if ((UnityEngine.Object)(object)component != null && (int)component.thePlantType == 5101)
				{
					MikamiTeruComponent component2 = ((Component)(object)component).GetComponent<MikamiTeruComponent>();
					if (component2 != null)
					{
						component2.ReleaseClick(__instance);
						__instance.cannonPlant = null;
						if (__instance.theItemOnMouse != null && __instance.theItemOnMouse.name == "MikamiTeruTargetFire")
						{
							UnityEngine.Object.Destroy(__instance.theItemOnMouse);
							__instance.theItemOnMouse = null;
						}
						return false;
					}
				}
			}
			if (__instance.theItemOnMouse != null && __instance.theItemOnMouse.name == "MikamiTeruTargetFire")
			{
				return true;
			}
			if ((UnityEngine.Object)(object)__instance.theCardOnMouse != null)
			{
				return true;
			}
			if (__instance.theItemOnMouse != null)
			{
				return true;
			}
			if ((int)__instance.thePlantTypeOnMouse >= 0)
			{
				return true;
			}
			if (Camera.main == null)
			{
				return true;
			}
			Vector3 vector = Camera.main.ScreenToWorldPoint(Input.mousePosition);
			vector.z = 0f;
			foreach (RaycastHit2D item in Physics2D.RaycastAll(vector, Vector2.zero))
			{
				if (item.collider == null)
				{
					continue;
				}
				Plant component3 = item.collider.gameObject.GetComponent<Plant>();
				if ((UnityEngine.Object)(object)component3 != null && (int)component3.thePlantType == 5101)
				{
					MikamiTeruComponent component4 = ((Component)(object)component3).GetComponent<MikamiTeruComponent>();
					if (component4 != null && component4.OnClick(__instance))
					{
						return false;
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
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(42, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[MikamiTeru] LeftClickWithSomeThing 补丁失败: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				logger.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
		return true;
	}
}
