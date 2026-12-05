using Il2Cpp;
using MelonLoader;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace GalaxyUltimateSunflower.BepInEx;

[HarmonyPatch(typeof(UltimateSunflower), "SuperSkill")]
public static class UltimateSunflower_SuperSkill_Patch
{
	private static Dictionary<UltimateSunflower, bool> previousBlinkStates = new Dictionary<UltimateSunflower, bool>();

	[HarmonyPrefix]
	public static bool Prefix(UltimateSunflower __instance, ref bool __result)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if ((int)((Plant)__instance).thePlantType == Core.PlantID)
		{
			if (((Entity)__instance).axis == null)
			{
				((Entity)__instance).axis = PatchHelpers.FindTransformRecursive(((Component)(object)__instance).transform, "Axis");
				if (((Entity)__instance).axis == null)
				{
					((Entity)__instance).axis = PatchHelpers.FindTransformRecursive(((Component)(object)__instance).transform, "axis");
				}
				if (((Entity)__instance).axis == null)
				{
					((Entity)__instance).axis = ((Component)(object)__instance).transform;
				}
			}
			if (__instance.blink == null)
			{
				Transform transform = PatchHelpers.FindTransformRecursive(((Component)(object)__instance).transform, "Blink");
				if (transform == null)
				{
					transform = PatchHelpers.FindTransformRecursive(((Component)(object)__instance).transform, "blink");
				}
				if (transform != null)
				{
					__instance.blink = transform.gameObject;
				}
			}
		}
		return true;
	}

	[HarmonyPostfix]
	public static void Postfix(UltimateSunflower __instance, ref bool __result)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if ((int)((Plant)__instance).thePlantType != Core.PlantID)
		{
			return;
		}
		if (__instance.blink != null)
		{
			bool activeSelf = __instance.blink.activeSelf;
			bool flag = false;
			if (previousBlinkStates.TryGetValue(__instance, out var value))
			{
				flag = value;
			}
			if ((!flag & activeSelf) && ((Plant)__instance).attributeCount > ((Plant)__instance).attackDamage)
			{
				int attributeCount = ((Plant)__instance).attributeCount;
				((Plant)__instance).attributeCount = 0;
				__instance.Shoot(attributeCount);
				((Plant)__instance).UpdateText();
			}
			previousBlinkStates[__instance] = activeSelf;
		}
		if (!__result)
		{
			Core.Instance.Log.LogWarning("GalaxyUltimateSunflower: SuperSkill返回false，强制设置为true");
			__result = true;
		}
	}
}
