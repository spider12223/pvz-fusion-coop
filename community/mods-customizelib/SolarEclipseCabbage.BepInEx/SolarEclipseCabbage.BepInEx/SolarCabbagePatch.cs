using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace SolarEclipseCabbage.BepInEx;

[HarmonyPatch(typeof(SolarCabbage))]
public static class SolarCabbagePatch
{
	[HarmonyPatch("GetBulletType")]
	[HarmonyPrefix]
	public static bool GetBulletType(SolarCabbage __instance, ref BulletType __result)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected I4, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected I4, but got Unknown
		if (((Plant)__instance).thePlantType == SolarEclipseCabbage.PlantID)
		{
			if (((Object)((Component)__instance).gameObject).name.ToLower().Contains("skin"))
			{
				__result = (BulletType)(int)SolarEclipseCabbage.BulletSkinID;
			}
			else
			{
				__result = (BulletType)(int)SolarEclipseCabbage.BulletID;
			}
			return false;
		}
		return true;
	}

	[HarmonyPatch("SuperStart")]
	[HarmonyPrefix]
	public static bool SuperStart(SolarCabbage __instance)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		if (((Plant)__instance).thePlantType == SolarEclipseCabbage.PlantID)
		{
			SolarEclipseCabbage solarEclipseCabbage = default;
			if (((Component)__instance).TryGetComponent<SolarEclipseCabbage>(out solarEclipseCabbage) && (Object)(object)solarEclipseCabbage != (Object)null)
			{
				solarEclipseCabbage.SolarEclipseCabbage_SuperSkill();
			}
			return false;
		}
		return true;
	}

	[HarmonyPatch("SuperEnd")]
	[HarmonyPrefix]
	public static bool SuperEnd(SolarCabbage __instance)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		if (((Plant)__instance).thePlantType == SolarEclipseCabbage.PlantID)
		{
			return false;
		}
		return true;
	}
}
