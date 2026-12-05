using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace GoldShowPeaShooter.BepInEx;

internal static class GoldShowPeaShooterPatches
{
	[HarmonyPatch(typeof(CreatePlant), "SetPlant")]
	internal static class CreatePlant_SetPlant_Patch
	{
		[HarmonyPrefix]
		private static bool Prefix(int newColumn, int newRow, PlantType theSeedType, Plant targetPlant, Vector2 puffV, bool isFreeSet, bool withEffect, Plant hidplant, ref Plant __result)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Invalid comparison between Unknown and I4
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Invalid comparison between Unknown and I4
			try
			{
				if ((int)theSeedType != 5159 || (Object)(object)targetPlant != null)
				{
					return true;
				}
				List<Plant> allPlants = Lawnf.GetAllPlants();
				if (allPlants == null)
				{
					return true;
				}
				int num = 0;
				for (int i = 0; i < allPlants.Count; i++)
				{
					Plant val = allPlants[i];
					if (!((Object)(object)val == null) && !val.isCrashed && !val.hid && val.thePlantHealth > 0 && (int)val.thePlantType == 5159)
					{
						num++;
					}
				}
				if (num < 1)
				{
					return true;
				}
				__result = null;
				return false;
			}
			catch
			{
				return true;
			}
		}
	}

	[HarmonyPatch(typeof(Plant), "PlantShootUpdate")]
	internal static class Plant_PlantShootUpdate_Patch
	{
		[HarmonyPrefix]
		private static bool Prefix(Plant __instance)
		{
			return !IsOurPlant(__instance);
		}
	}

	[HarmonyPatch(typeof(SnowPeaShooter), "GetBulletType")]
	internal static class SnowPeaShooter_GetBulletType_Patch
	{
		[HarmonyPrefix]
		private static bool Prefix(SnowPeaShooter __instance, ref BulletType __result)
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected I4, but got Unknown
			if (!IsOurPlant((Plant)(object)__instance))
			{
				return true;
			}
			__result = (BulletType)(int)Core.BulletTypeId;
			return false;
		}
	}

	[HarmonyPatch(typeof(Shooter), "AnimShoot")]
	internal static class Shooter_AnimShoot_Patch
	{
		[HarmonyPrefix]
		private static bool Prefix(Shooter __instance, ref Bullet __result)
		{
			SnowPeaShooter val = (SnowPeaShooter)(object)((__instance is SnowPeaShooter) ? __instance : null);
			if ((Object)(object)val == null || !IsOurPlant((Plant)(object)val))
			{
				return true;
			}
			__result = GoldShowPeaShooterCombat.FireGodSnowBullet(val);
			return false;
		}
	}

	[HarmonyPatch(typeof(SnowPeaShooter), "Shoot1")]
	internal static class SnowPeaShooter_Shoot1_Patch
	{
		[HarmonyPrefix]
		private static bool Prefix(SnowPeaShooter __instance, ref Bullet __result)
		{
			if (!IsOurPlant((Plant)(object)__instance))
			{
				return true;
			}
			__result = GoldShowPeaShooterCombat.FireGodSnowBullet(__instance);
			return false;
		}
	}

	[HarmonyPatch(typeof(Bullet_snowPea), "HitZombie")]
	internal static class Bullet_snowPea_HitZombie_Patch
	{
		[HarmonyPrefix]
		private static bool Prefix(Bullet_snowPea __instance, Zombie zombie)
		{
			if (!IsOurBullet((Bullet)(object)__instance))
			{
				return true;
			}
			GoldShowPeaShooterCombat.ApplyGodBulletHit((Bullet)(object)__instance, zombie);
			return false;
		}
	}

	[HarmonyPatch(typeof(Bullet_pea), "HitZombie")]
	internal static class Bullet_pea_HitZombie_Patch
	{
		[HarmonyPrefix]
		private static bool Prefix(Bullet_pea __instance, Zombie zombie)
		{
			if (!IsOurBullet((Bullet)(object)__instance))
			{
				return true;
			}
			GoldShowPeaShooterCombat.ApplyGodBulletHit((Bullet)(object)__instance, zombie);
			return false;
		}
	}

	[HarmonyPatch(typeof(Bullet), "HitZombie")]
	internal static class Bullet_HitZombie_Patch
	{
		[HarmonyPrefix]
		private static bool Prefix(Bullet __instance, Zombie zombie)
		{
			if (!IsOurBullet(__instance))
			{
				return true;
			}
			GoldShowPeaShooterCombat.ApplyGodBulletHit(__instance, zombie);
			return false;
		}
	}

	[HarmonyPatch(typeof(Plant), "Start")]
	internal static class Plant_Start_Patch
	{
		[HarmonyPostfix]
		private static void Postfix(Plant __instance)
		{
			try
			{
				SnowPeaShooter val = (SnowPeaShooter)(object)((__instance is SnowPeaShooter) ? __instance : null);
				if ((Object)(object)val != null && IsOurPlant((Plant)(object)val))
				{
					GoldShowPeaShooterStarVisual.TryRollStarGlimmerOnPlant(__instance);
					GoldShowPeaShooterBehaviour component = ((Component)(object)__instance).GetComponent<GoldShowPeaShooterBehaviour>();
					if (component != null)
					{
						component.InitCombatState(val);
					}
				}
			}
			catch
			{
			}
		}
	}

	private static bool IsOurPlant(Plant plant)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		if ((Object)(object)plant == null)
		{
			return false;
		}
		try
		{
			return (int)plant.thePlantType == 5159;
		}
		catch
		{
			return false;
		}
	}

	private static bool IsOurBullet(Bullet bullet)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)bullet == null)
		{
			return false;
		}
		try
		{
			return bullet.theBulletType == Core.BulletTypeId;
		}
		catch
		{
			return false;
		}
	}
}
