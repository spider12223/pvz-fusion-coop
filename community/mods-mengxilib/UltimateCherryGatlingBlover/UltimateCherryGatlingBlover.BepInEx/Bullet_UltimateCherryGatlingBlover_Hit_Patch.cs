using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace UltimateCherryGatlingBlover.BepInEx;

public static class Bullet_UltimateCherryGatlingBlover_Hit_Patch
{
	[HarmonyPatch(typeof(Bullet_superCherry), "HitZombie")]
	public static class Bullet_superCherry_HitZombie_Patch
	{
		[HarmonyPostfix]
		public static void Postfix(Bullet_superCherry __instance, Zombie zombie)
		{
			if (IsOurBullet(__instance))
			{
				GameAPP.PlaySound(40, 0.2f, 1f);
				CreateExplodeParticle(__instance);
			}
		}
	}

	[HarmonyPatch(typeof(Bullet_superCherry), "HitPlant")]
	public static class Bullet_superCherry_HitPlant_Patch
	{
		[HarmonyPostfix]
		public static void Postfix(Bullet_superCherry __instance, Plant plant)
		{
			if (IsOurBullet(__instance))
			{
				GameAPP.PlaySound(40, 0.2f, 1f);
				CreateExplodeParticle(__instance);
			}
		}
	}

	[HarmonyPatch(typeof(Bullet_superCherry), "HitLand")]
	public static class Bullet_superCherry_HitLand_Patch
	{
		[HarmonyPostfix]
		public static void Postfix(Bullet_superCherry __instance)
		{
			if (IsOurBullet(__instance))
			{
				GameAPP.PlaySound(40, 0.2f, 1f);
				CreateExplodeParticle(__instance);
			}
		}
	}

	public static GameObject ExplodeBombParticlePrefab;

	private static bool IsOurBullet(Bullet_superCherry bullet)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Invalid comparison between Unknown and I4
		if (!((Object)(object)bullet == null))
		{
			if (((Bullet)bullet).theBulletType != Bullet_UltimateCherryGatlingBlover.BulletID)
			{
				if ((Object)(object)((Bullet)bullet).from != null)
				{
					return (int)((Bullet)bullet).from.thePlantType == 1722;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	private static void CreateExplodeParticle(Bullet_superCherry bullet)
	{
		if ((Object)(object)bullet == null || ((Component)(object)bullet).gameObject == null)
		{
			return;
		}
		if (ExplodeBombParticlePrefab == null)
		{
			Vector3 position = ((Component)(object)bullet).transform.position;
			Vector3 vector = new Vector3(position.x, position.y, position.z);
			global::MengxiLib.MelonLoader.ParticleBridge.SpawnLegacy(10, vector, ((Bullet)bullet).theBulletRow, true);
			return;
		}
		Vector3 position2 = ((Component)(object)bullet).transform.position;
		GameObject gameObject = Object.Instantiate(ExplodeBombParticlePrefab, position2, Quaternion.identity);
		if (gameObject != null)
		{
			gameObject.transform.position = position2;
			if ((Object)(object)Board.Instance != null && ((Component)(object)Board.Instance).transform != null)
			{
				gameObject.transform.SetParent(((Component)(object)Board.Instance).transform);
			}
			Object.Destroy(gameObject, 5f);
		}
	}
}
