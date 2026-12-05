using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using UnityEngine;

namespace GoldMagnetPea.BepInEx;

internal static class GoldMagnetPeaPatches
{
	[HarmonyPatch(typeof(Shooter), "AnimShoot")]
	internal static class Shooter_AnimShoot_Patch
	{
		[HarmonyPrefix]
		private static bool Prefix(Shooter __instance, ref Bullet __result)
		{
			if ((UnityEngine.Object)(object)__instance == null)
			{
				return true;
			}
			PeaShooter val = (PeaShooter)(object)((__instance is PeaShooter) ? __instance : null);
			if ((UnityEngine.Object)(object)val == null || !IsOurPlant((Plant)(object)val))
			{
				return true;
			}
			__result = GoldMagnetPeaCombat.FireTripleGoldCoin(val);
			return false;
		}
	}

	[HarmonyPatch(typeof(PeaShooter), "Shoot1")]
	internal static class PeaShooter_Shoot1_Patch
	{
		[HarmonyPrefix]
		private static bool Prefix(PeaShooter __instance, ref Bullet __result)
		{
			if ((UnityEngine.Object)(object)__instance == null)
			{
				return true;
			}
			if (!IsOurPlant((Plant)(object)__instance))
			{
				return true;
			}
			__result = GoldMagnetPeaCombat.FireTripleGoldCoin(__instance);
			return false;
		}
	}

	[HarmonyPatch(typeof(Shooter), "Shoot2")]
	internal static class Shooter_Shoot2_BlockExtra_Patch
	{
		[HarmonyPrefix]
		private static bool Prefix(Shooter __instance, ref Bullet __result)
		{
			if ((UnityEngine.Object)(object)__instance == null)
			{
				return true;
			}
			PeaShooter val = (PeaShooter)(object)((__instance is PeaShooter) ? __instance : null);
			if ((UnityEngine.Object)(object)val == null || !IsOurPlant((Plant)(object)val))
			{
				return true;
			}
			__result = null;
			return false;
		}
	}

	[HarmonyPatch(typeof(Bullet_silverCoin), "HitZombie", new Type[] { typeof(Zombie) })]
	internal static class Bullet_silverCoin_HitZombie_Patch
	{
		[HarmonyPrefix]
		private static void Prefix(Bullet_silverCoin __instance, Zombie zombie)
		{
			if (IsOurBullet((Bullet)(object)__instance))
			{
				int bulletBaseDamage = GoldMagnetPeaCombat.GetBulletBaseDamage((Bullet)(object)__instance);
				((Bullet)__instance).Damage = GoldMagnetPeaCombat.ComputeHitDamage(bulletBaseDamage, zombie);
			}
		}
	}

	[HarmonyPatch(typeof(Bullet), "HitZombie", new Type[] { typeof(Zombie) })]
	internal static class Bullet_HitZombie_Fallback_Patch
	{
		[HarmonyPrefix]
		private static void Prefix(Bullet __instance, Zombie zombie)
		{
			if (!(__instance is Bullet_silverCoin) && IsOurBullet(__instance))
			{
				int bulletBaseDamage = GoldMagnetPeaCombat.GetBulletBaseDamage(__instance);
				__instance.Damage = GoldMagnetPeaCombat.ComputeHitDamage(bulletBaseDamage, zombie);
			}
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
				PeaShooter val = (PeaShooter)(object)((__instance is PeaShooter) ? __instance : null);
				if ((UnityEngine.Object)(object)val != null && IsOurPlant((Plant)(object)val))
				{
					GoldMagnetPeaBehaviour component = ((Component)(object)__instance).GetComponent<GoldMagnetPeaBehaviour>();
					if (component != null)
					{
						component.InitPlantState(val);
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
		if ((UnityEngine.Object)(object)plant == null)
		{
			return false;
		}
		try
		{
			return (int)plant.thePlantType == 5167;
		}
		catch
		{
			return false;
		}
	}

	private static bool IsOurBullet(Bullet bullet)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Invalid comparison between Unknown and I4
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)bullet == null)
		{
			return false;
		}
		try
		{
			if (((Component)(object)bullet).gameObject.GetComponent<GoldMagnetPeaBulletTag>() != null)
			{
				return true;
			}
			if (bullet.theBulletType != Core.BulletTypeId)
			{
				return false;
			}
			if ((UnityEngine.Object)(object)bullet.from != null && (int)bullet.from.thePlantType == 5167)
			{
				return true;
			}
			return (int)bullet.fromType == 5167;
		}
		catch
		{
			return false;
		}
	}
}
