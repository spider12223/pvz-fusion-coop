using Il2Cpp;
using MelonLoader;
using CustomizeLib.MelonLoader;
using CustomizeLib.MelonLoader.ExtensionData.Unity;
using HarmonyLib;
using UnityEngine;

namespace FireSuperGatling_BepInEx;

[HarmonyPatch(typeof(Bullet_firePea_super))]
public static class Bullet_firePea_superPatch
{
	[HarmonyPatch("HitZombie")]
	[HarmonyPrefix]
	public static void PreTakeDamage(Bullet_firePea_super __instance)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if ((int)((Bullet)__instance).fromType == FireSuperGatling.PlantID && Lawnf.TravelAdvanced(((BuffID)(ExtensionDataUnity.GetData<BuffID>((Component)(object)GameAPP.Instance, "MegaSuperGatling_BuffID").val))))
		{
			((Bullet)__instance).Damage = ((Bullet)__instance).Damage * 2;
		}
	}

	[HarmonyPatch("HitZombie")]
	[HarmonyPostfix]
	public static void PostTakeDamage(Bullet_firePea_super __instance)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if ((int)((Bullet)__instance).fromType == FireSuperGatling.PlantID && Lawnf.TravelAdvanced(((BuffID)(ExtensionDataUnity.GetData<BuffID>((Component)(object)GameAPP.Instance, "MegaSuperGatling_BuffID").val))))
		{
			((Bullet)__instance).Damage = ((Bullet)__instance).Damage / 2;
		}
	}
}
