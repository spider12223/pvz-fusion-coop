using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace MagmaShroom.BepInEx;

internal static class MagmaShroomPatches
{
	[HarmonyPatch(typeof(Shooter), "AnimShoot")]
	internal static class Shooter_AnimShoot_MagmaShroomPatch
	{
		[HarmonyPrefix]
		private static bool Prefix(Shooter __instance, ref Bullet __result)
		{
			if (!IsMagmaShroom((Plant)(object)__instance))
			{
				return true;
			}
			try
			{
				MagmaShroomCustom component = ((Component)(object)__instance).GetComponent<MagmaShroomCustom>();
				if (component != null)
				{
					component.AnimShoot();
				}
			}
			catch
			{
			}
			__result = null;
			return false;
		}
	}

	[HarmonyPatch(typeof(Shooter), "Shoot1")]
	internal static class Shooter_Shoot1_MagmaShroomBlockPatch
	{
		[HarmonyPrefix]
		private static bool Prefix(Shooter __instance, ref Bullet __result)
		{
			if (!IsMagmaShroom((Plant)(object)__instance))
			{
				return true;
			}
			__result = null;
			return false;
		}
	}

	[HarmonyPatch(typeof(Shooter), "Shoot2")]
	internal static class Shooter_Shoot2_MagmaShroomBlockPatch
	{
		[HarmonyPrefix]
		private static bool Prefix(Shooter __instance, ref Bullet __result)
		{
			if (!IsMagmaShroom((Plant)(object)__instance))
			{
				return true;
			}
			__result = null;
			return false;
		}
	}

	internal const int PlantId = 817;

	internal const int BulletTypeId = 110;

	internal const int BulletDamage = 60;

	internal static bool IsMagmaShroom(Plant plant)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if ((Object)(object)plant != null)
		{
			return (int)plant.thePlantType == 817;
		}
		return false;
	}
}
