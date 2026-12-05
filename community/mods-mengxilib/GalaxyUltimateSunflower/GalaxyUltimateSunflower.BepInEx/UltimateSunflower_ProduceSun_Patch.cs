using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace GalaxyUltimateSunflower.BepInEx;

[HarmonyPatch(typeof(UltimateSunflower), "ProduceSun")]
public static class UltimateSunflower_ProduceSun_Patch
{
	[HarmonyPrefix]
	public static bool Prefix(UltimateSunflower __instance)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if ((int)((Plant)__instance).thePlantType == Core.PlantID && ((Plant)__instance).shoot == null)
		{
			((Plant)(object)__instance).FindShoot(((Component)(object)__instance).transform);
			if (((Plant)__instance).shoot == null)
			{
				((Plant)__instance).shoot = PatchHelpers.FindTransformRecursive(((Component)(object)__instance).transform, "Shoot");
				if (((Plant)__instance).shoot == null)
				{
					((Plant)__instance).shoot = PatchHelpers.FindTransformRecursive(((Component)(object)__instance).transform, "Shoot1");
				}
				if (((Plant)__instance).shoot == null)
				{
					((Plant)__instance).shoot = PatchHelpers.FindTransformRecursive(((Component)(object)__instance).transform, "shoot");
				}
				if (((Plant)__instance).shoot == null)
				{
					((Plant)__instance).shoot = PatchHelpers.FindTransformRecursive(((Component)(object)__instance).transform, "shoot1");
				}
			}
			if (((Plant)__instance).shoot == null)
			{
				Core.Instance.Log.LogWarning("GalaxyUltimateSunflower: 无法找到shoot Transform，跳过ProduceSun");
				return false;
			}
		}
		return true;
	}

	[HarmonyPostfix]
	public static void Postfix(UltimateSunflower __instance)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		_ = ((Plant)__instance).thePlantType;
		_ = Core.PlantID;
	}
}
