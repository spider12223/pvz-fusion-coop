using Il2Cpp;
using MelonLoader;
using CustomizeLib.MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace UltimateHypnoMagnet.BepInEx;

[HarmonyPatch(typeof(UltimateMagnet))]
public class UltimateMagnet_Shoot
{
	[HarmonyPatch("Shoot")]
	[HarmonyPrefix]
	public static bool Prefix(UltimateMagnet __instance, ref UltimateMagnet.AttrackedBucket bucket)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)__instance != (Object)null && ((Plant)__instance).thePlantType == ((ID)(UltimateHypnoMagnet.PlantID)))
		{
			UltimateHypnoMagnet component = ((Component)__instance).GetComponent<UltimateHypnoMagnet>();
			component.SpawnZombie(bucket.bucket.theBucketType, bucket);
			return false;
		}
		return true;
	}
}
