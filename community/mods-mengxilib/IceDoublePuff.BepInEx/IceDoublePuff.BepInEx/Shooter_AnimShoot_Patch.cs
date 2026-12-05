using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace IceDoublePuff.BepInEx;

[HarmonyPatch(typeof(Shooter), "AnimShoot")]
public static class Shooter_AnimShoot_Patch
{
	[HarmonyPostfix]
	public static void Postfix(Shooter __instance, Bullet __result)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between Unknown and I4
		if (!((Object)(object)__instance == null) && !((Object)(object)__result == null) && (int)((Plant)__instance).thePlantType == IceSplitPuff.PlantID)
		{
			__result.theBulletType = (BulletType)18;
		}
	}
}
