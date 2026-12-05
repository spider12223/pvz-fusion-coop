using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace SolarHypno.BepInEx;

[HarmonyPatch(typeof(SolarCabbage))]
public static class SolarCabbage_Patch
{
	[HarmonyPatch("GetBulletType")]
	[HarmonyPostfix]
	public static void Postfix(SolarCabbage __instance, ref BulletType __result)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected I4, but got Unknown
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected I4, but got Unknown
		if (((Plant)__instance).thePlantType == SolarHypno.PlantID)
		{
			if (((Object)__instance).name.Contains("Skin"))
			{
				__result = (BulletType)(int)SolarHypno.BulletSkinID;
			}
			else
			{
				__result = (BulletType)(int)SolarHypno.BulletID;
			}
		}
	}
}
