using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using Il2CppInterop.Runtime;
using UnityEngine;

namespace UltimateCannonStar.BepInEx;

internal static class UltimateCannonStarPatches
{
	[HarmonyPatch(typeof(UltimateStar), "PlantShootUpdate")]
	internal static class UltimateStar_PlantShootUpdate_Patch
	{
		[HarmonyPrefix]
		private static bool Prefix(UltimateStar __instance)
		{
			return !IsOurPlant((Plant)(object)__instance);
		}
	}

	[HarmonyPatch(typeof(UltimateStar), "SetBullet")]
	internal static class UltimateStar_SetBullet_Patch
	{
		[HarmonyPrefix]
		private static bool Prefix(UltimateStar __instance, Transform _transform, BulletMoveWay theMovingWay)
		{
			return !IsOurPlant((Plant)(object)__instance);
		}
	}

	[HarmonyPatch(typeof(UltimateStar), "GetBulletType")]
	internal static class UltimateStar_GetBulletType_Patch
	{
		[HarmonyPrefix]
		private static bool Prefix(UltimateStar __instance, ref BulletType __result)
		{
			if (!IsOurPlant((Plant)(object)__instance))
			{
				return true;
			}
			__result = (BulletType)51601;
			return false;
		}
	}

	[HarmonyPatch(typeof(Bullet_ultimateStar), "HitZombie")]
	internal static class Bullet_ultimateStar_HitZombie_Patch
	{
		[HarmonyPrefix]
		private static bool Prefix(Bullet_ultimateStar __instance, Zombie zombie)
		{
			if (!IsOurBullet((Bullet)(object)__instance))
			{
				return true;
			}
			UltimateCannonStarCombat.ApplyBulletHit((Bullet)(object)__instance, zombie);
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
			UltimateCannonStarCombat.ApplyBulletHit(__instance, zombie);
			return false;
		}
	}

	[HarmonyPatch(typeof(CreateBullet), "SetBullet", new Type[]
	{
		typeof(float),
		typeof(float),
		typeof(int),
		typeof(BulletType),
		typeof(BulletMoveWay),
		typeof(bool)
	})]
	internal static class CreateBullet_SetBullet_Patch
	{
		[HarmonyPostfix]
		private static void Postfix(BulletType theBulletType, ref Bullet __result)
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Invalid comparison between Unknown and I4
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Invalid comparison between Unknown and I4
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Invalid comparison between Unknown and I4
			if ((UnityEngine.Object)(object)__result == null || (int)theBulletType != 51601 || ((int)__result.fromType != 5160 && (int)__result.fromType != -1))
			{
				return;
			}
			try
			{
				__result.hitCount = 0;
				__result.maxHitCount = int.MaxValue;
				SafeInitBullet(__result);
			}
			catch
			{
			}
		}
	}

	[HarmonyPatch(typeof(Plant), "Die")]
	internal static class Plant_Die_Patch
	{
		[HarmonyPrefix]
		private static void Prefix(Plant __instance, Plant.DieReason reason)
		{
			if (!IsOurPlant(__instance))
			{
				return;
			}
			try
			{
				UltimateCannonStarComponent component = ((Component)(object)__instance).GetComponent<UltimateCannonStarComponent>();
				if (!(component == null))
				{
					component.OnPlantDeath();
				}
			}
			catch
			{
			}
		}
	}

	[HarmonyPatch(typeof(Board), "Update")]
	internal static class Board_Update_Buff2Meteor_Patch
	{
		[HarmonyPostfix]
		private static void Postfix()
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			if ((UnityEngine.Object)(object)Board.Instance == null || (int)GameAPP.theGameStatus != 0 || Core.BuffEzBlessingId < 0 || !Lawnf.TravelAdvanced((AdvBuff)Core.BuffEzBlessingId))
			{
				return;
			}
			Core.Buff2MeteorCooldown -= Time.deltaTime;
			if (Core.Buff2MeteorCooldown > 0f)
			{
				return;
			}
			Core.Buff2MeteorCooldown = 3f;
			try
			{
				int plantCount = Lawnf.GetPlantCount((PlantType)5160, Board.Instance);
				UltimateCannonStarCombat.SpawnMeteors(1 + Mathf.Max(0, plantCount));
			}
			catch (Exception ex)
			{
				Core instance = Core.Instance;
				if (instance != null)
				{
					ManualLogSource log = instance.Log;
					bool isEnabled = true;
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(29, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[UltimateCannonStar] 词条坠星失败: ");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
			}
		}
	}

	[HarmonyPatch(typeof(Plant), "Start")]
	internal static class Plant_Start_AttachComponent_Patch
	{
		[HarmonyPostfix]
		private static void Postfix(Plant __instance)
		{
			if (!IsOurPlant(__instance))
			{
				return;
			}
			try
			{
				if (((Component)(object)__instance).GetComponent<UltimateCannonStarComponent>() == null)
				{
					((Component)(object)__instance).gameObject.AddComponent<UltimateCannonStarComponent>();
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
			return (int)plant.thePlantType == 5160;
		}
		catch
		{
			return false;
		}
	}

	private static bool IsOurBullet(Bullet bullet)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)bullet == null)
		{
			return false;
		}
		try
		{
			return (int)bullet.theBulletType == 51601;
		}
		catch
		{
			return false;
		}
	}

	public static void SafeInitBullet(Bullet bullet)
	{
		if ((UnityEngine.Object)(object)bullet == null)
		{
			return;
		}
		try
		{
			if ((UnityEngine.Object)(object)bullet.board == null && (UnityEngine.Object)(object)Board.Instance != null)
			{
				bullet.board = Board.Instance;
			}
		}
		catch
		{
		}
		try
		{
			Component component = ((Component)(object)bullet).gameObject.GetComponent(Il2CppType.Of<Rigidbody2D>());
			Rigidbody2D rigidbody2D = ((component != null) ? component.TryCast<Rigidbody2D>() : null);
			if (rigidbody2D == null)
			{
				Component component2 = ((Component)(object)bullet).gameObject.AddComponent(Il2CppType.Of<Rigidbody2D>());
				rigidbody2D = ((component2 != null) ? component2.TryCast<Rigidbody2D>() : null);
				if (rigidbody2D != null)
				{
					rigidbody2D.gravityScale = 0f;
					rigidbody2D.drag = 0f;
					rigidbody2D.angularDrag = 0f;
					rigidbody2D.constraints = RigidbodyConstraints2D.FreezeRotation;
					rigidbody2D.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
					rigidbody2D.interpolation = RigidbodyInterpolation2D.Interpolate;
					rigidbody2D.isKinematic = true;
				}
			}
			Component component3 = ((Component)(object)bullet).gameObject.GetComponent(Il2CppType.Of<Collider2D>());
			Collider2D collider2D = ((component3 != null) ? component3.TryCast<Collider2D>() : null);
			if (collider2D != null && !collider2D.isTrigger)
			{
				collider2D.isTrigger = true;
			}
		}
		catch
		{
		}
	}
}
