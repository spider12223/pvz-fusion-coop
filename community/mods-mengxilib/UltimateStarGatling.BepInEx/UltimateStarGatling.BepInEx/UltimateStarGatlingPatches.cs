using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace UltimateStarGatling.BepInEx;

internal static class UltimateStarGatlingPatches
{
	[HarmonyPatch(typeof(CreateBullet), "SetBullet")]
	internal static class CreateBullet_SetBullet_SanitizeUltimateStar
	{
		[HarmonyPostfix]
		private static void Postfix(Bullet __result, BulletType theBulletType)
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Invalid comparison between Unknown and I4
			if (!((UnityEngine.Object)(object)__result == null) && (int)theBulletType == 49 && UltimateStarGatlingCombat.IsAnyGatlingOnBoard() && GetTorchMark(__result) == UltimateStarGatlingTorch.EnhanceKind.None)
			{
				UltimateStarGatlingCombat.ResetBulletTorchState(__result);
			}
		}
	}

	[HarmonyPatch(typeof(Bullet_ultimateStar), "InitData")]
	internal static class Bullet_ultimateStar_InitData_SanitizeTorch
	{
		[HarmonyPostfix]
		private static void Postfix(Bullet_ultimateStar __instance)
		{
			if (!((UnityEngine.Object)(object)__instance == null) && UltimateStarGatlingCombat.IsAnyGatlingOnBoard() && GetTorchMark((Bullet)(object)__instance) == UltimateStarGatlingTorch.EnhanceKind.None)
			{
				UltimateStarGatlingCombat.ResetBulletTorchState((Bullet)(object)__instance);
			}
		}
	}

	[HarmonyPatch(typeof(TorchWood), "CheckFire")]
	internal static class TorchWood_CheckFire_UltimateStarGate
	{
		[HarmonyPrefix]
		private static bool Prefix(Bullet bullet, ref bool __result)
		{
			if (!UltimateStarGatlingTorch.ShouldHandleUltimateStarTorch(bullet))
			{
				return true;
			}
			if (UltimateStarGatlingCombat.HasPassedShootPoint(bullet))
			{
				return true;
			}
			__result = false;
			return false;
		}
	}

	[HarmonyPatch(typeof(Bullet_ultimateStar), "Update")]
	internal static class Bullet_ultimateStar_Update_TorchRetry
	{
		[HarmonyPostfix]
		private static void Postfix(Bullet_ultimateStar __instance)
		{
			if (!((UnityEngine.Object)(object)__instance == null) && UltimateStarGatlingCombat.HasPendingTorch && UltimateStarGatlingCombat.IsUltimateStarBullet((Bullet)(object)__instance))
			{
				UltimateStarGatlingCombat.ProcessPendingTorch((Bullet)(object)__instance);
			}
		}
	}

	[HarmonyPatch(typeof(Bullet_star), "Update")]
	internal static class Bullet_star_Update_TorchMaintain
	{
		[HarmonyPostfix]
		private static void Postfix(Bullet_star __instance)
		{
			if ((UnityEngine.Object)(object)__instance == null)
			{
				return;
			}
			try
			{
				if (UltimateStarGatlingCombat.HasPendingTorch)
				{
					UltimateStarGatlingCombat.ProcessPendingTorch((Bullet)(object)__instance);
				}
			}
			catch
			{
			}
			UltimateStarGatlingTorch.ReassertTint((Bullet)(object)__instance);
		}
	}

	[HarmonyPatch(typeof(SuperSnowGatling), "GetBulletType")]
	internal static class SuperSnowGatling_GetBulletType_Patch
	{
		[HarmonyPostfix]
		private static void Postfix(SuperSnowGatling __instance, ref BulletType __result)
		{
			if (IsOurGatling(__instance))
			{
				__result = (BulletType)49;
			}
		}
	}

	[HarmonyPatch(typeof(SuperSnowGatling), "SuperShoot", new Type[]
	{
		typeof(float),
		typeof(float),
		typeof(float),
		typeof(float),
		typeof(BulletMoveWay),
		typeof(int)
	})]
	internal static class SuperSnowGatling_SuperShoot_Patch
	{
		[HarmonyPrefix]
		private static bool Prefix(SuperSnowGatling __instance, ref float angle, ref float speed, ref float x, ref float y, ref BulletMoveWay mw, ref int dmg)
		{
			if (!IsOurGatling(__instance))
			{
				return true;
			}
			if (!StarBulletMerge.AllowSpawn((Plant)(object)__instance, UltimateStarGatlingCombat.ComputeBulletDamage((Plant)(object)__instance, 50)))
			{
				return false;
			}
			Bullet val = CreateBullet.Instance.SetBullet(x, y, ((Plant)__instance).thePlantRow, (BulletType)49, mw, false);
			if ((UnityEngine.Object)(object)val == null)
			{
				return false;
			}
			((Component)(object)val).transform.Rotate(0f, 0f, angle);
			val.normalSpeed = speed;
			UltimateStarGatlingCombat.ConfigureStarBullet(val, __instance, 50);
			return false;
		}
	}

	[HarmonyPatch(typeof(SuperSnowGatling), "Shoot1")]
	internal static class SuperSnowGatling_Shoot1_Patch
	{
		private static readonly MethodInfo Shoot1Method = AccessTools.Method(typeof(SuperSnowGatling), "Shoot1");

		private static bool _shoot1StarModeExtraActive;

		[HarmonyPostfix]
		private static void Postfix(SuperSnowGatling __instance, ref Bullet __result)
		{
			if (!IsOurGatling(__instance))
			{
				return;
			}
			if ((UnityEngine.Object)(object)__result != null)
			{
				UltimateStarGatlingCombat.ConfigureStarBullet(__result, __instance, 50);
			}
			if (_shoot1StarModeExtraActive)
			{
				return;
			}
			UltimateStarGatlingBehaviour behaviour = GetBehaviour(__instance);
			if (behaviour == null || !behaviour.IsStarModeActive || Shoot1Method == null)
			{
				return;
			}
			_shoot1StarModeExtraActive = true;
			try
			{
				for (int i = 0; i < 2; i++)
				{
					Shoot1Method.Invoke(__instance, null);
				}
			}
			catch
			{
			}
			finally
			{
				_shoot1StarModeExtraActive = false;
			}
		}
	}

	[HarmonyPatch(typeof(Bullet_ultimateStar), "HitZombie")]
	internal static class Bullet_ultimateStar_HitZombie_Patch
	{
		[HarmonyPrefix]
		private static void Prefix(Bullet_ultimateStar __instance, Zombie zombie)
		{
			if (!((UnityEngine.Object)(object)__instance == null) && !((UnityEngine.Object)(object)zombie == null) && GetTorchMark((Bullet)(object)__instance) == UltimateStarGatlingTorch.EnhanceKind.HypnoOnKill)
			{
				UltimateStarGatlingTorch.MarkHypnoPending(zombie);
			}
		}

		[HarmonyPostfix]
		private static void Postfix(Bullet_ultimateStar __instance, Zombie zombie)
		{
			if ((UnityEngine.Object)(object)__instance == null || (UnityEngine.Object)(object)zombie == null)
			{
				return;
			}
			UltimateStarGatlingTorch.EnhanceKind torchMark = GetTorchMark((Bullet)(object)__instance);
			if (torchMark != UltimateStarGatlingTorch.EnhanceKind.None)
			{
				UltimateStarGatlingTorch.ApplyHitEffect((Bullet)(object)__instance, zombie, torchMark);
			}
			ClearTorchMark((Bullet)(object)__instance);
			if (!UltimateStarGatlingCombat.IsOurBullet((Bullet)(object)__instance))
			{
				return;
			}
			try
			{
				UltimateStarGatlingBehaviour behaviourFromPlant = GetBehaviourFromPlant(((Bullet)__instance).from);
				if (behaviourFromPlant != null)
				{
					behaviourFromPlant.AddCharge(1f);
				}
			}
			catch
			{
			}
			if (UltimateStarGatlingCombat.IsDirectShotBullet((Bullet)(object)__instance) && UnityEngine.Random.value < 0.005f)
			{
				UltimateStarGatlingCombat.TrySpawnUltimateMeteor();
			}
			UltimateStarGatlingCombat.UnregisterDirectShotBullet((Bullet)(object)__instance);
		}
	}

	[HarmonyPatch(typeof(Bullet_cherrySquash), "HitZombie")]
	internal static class Bullet_cherrySquash_UltimateTorchHit_Patch
	{
		[HarmonyPostfix]
		private static void Postfix(Bullet_cherrySquash __instance, Zombie zombie)
		{
			if (!((UnityEngine.Object)(object)__instance == null) && !((UnityEngine.Object)(object)zombie == null) && UltimateStarGatlingCombat.IsAnyGatlingOnBoard())
			{
				UltimateStarGatlingTorch.EnhanceKind torchMark = GetTorchMark((Bullet)(object)__instance);
				if (torchMark == UltimateStarGatlingTorch.EnhanceKind.JalaOnHit)
				{
					UltimateStarGatlingTorch.ApplyHitEffect((Bullet)(object)__instance, zombie, torchMark);
					ClearTorchMark((Bullet)(object)__instance);
				}
			}
		}
	}

	[HarmonyPatch(typeof(Board), "Start")]
	internal static class Board_Start_ClearDirectShotBullets
	{
		[HarmonyPostfix]
		private static void Postfix()
		{
			UltimateStarGatlingCombat.ResetLevelState();
		}
	}

	[HarmonyPatch(typeof(Zombie), "Die")]
	internal static class Zombie_Die_HypnoTorchClone
	{
		[HarmonyPostfix]
		private static void Postfix(Zombie __instance)
		{
			if (!((UnityEngine.Object)(object)__instance == null) && UltimateStarGatlingTorch.HasHypnoPending && UltimateStarGatlingCombat.IsAnyGatlingOnBoard())
			{
				UltimateStarGatlingTorch.TrySpawnHypnoCloneOnDeath(__instance);
			}
		}
	}

	[HarmonyPatch(typeof(TypeMgr), "UncrashablePlant")]
	internal static class TypeMgr_UncrashablePlant_Prefix
	{
		[HarmonyPrefix]
		private static bool Prefix(Plant plant, ref bool __result)
		{
			try
			{
				if (UltimateStarGatlingBehaviour.IsUncrashableInStarMode(plant))
				{
					__result = true;
					return false;
				}
			}
			catch (Exception ex)
			{
				ManualLogSource pluginLogger = Core.PluginLogger;
				if (pluginLogger != null)
				{
					bool isEnabled = true;
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(39, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[UltimateStarGatling] UncrashablePlant：");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
			}
			return true;
		}
	}

	[HarmonyPatch(typeof(SuperSnowGatling), "Crashed")]
	internal static class SuperSnowGatling_Crashed_StarModeImmune
	{
		[HarmonyPrefix]
		private static bool Prefix(SuperSnowGatling __instance)
		{
			if (IsOurGatling(__instance))
			{
				return !UltimateStarGatlingBehaviour.IsUncrashableInStarMode((Plant)(object)__instance);
			}
			return true;
		}
	}

	[HarmonyPatch(typeof(Plant), "Crashed")]
	internal static class Plant_Crashed_StarModeImmune
	{
		[HarmonyPrefix]
		private static bool Prefix(Plant __instance)
		{
			try
			{
				if ((UnityEngine.Object)(object)__instance != null && !__instance.isCrashed && UltimateStarGatlingBehaviour.IsUncrashableInStarMode(__instance))
				{
					return false;
				}
			}
			catch (Exception ex)
			{
				ManualLogSource pluginLogger = Core.PluginLogger;
				if (pluginLogger != null)
				{
					bool isEnabled = true;
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(30, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[UltimateStarGatling] Crashed：");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
			}
			return true;
		}
	}

	private static class UltimateStarTorchTriggerPatchBase
	{
		internal static bool Prefix(Collider2D collision)
		{
			return !UltimateStarGatlingTorch.ShouldSkipVanillaTorchHandler(collision);
		}

		internal static void Postfix(Plant torch, Collider2D collision)
		{
			UltimateStarGatlingTorch.OnTorchTriggerEnter(torch, collision);
		}
	}

	[HarmonyPatch(typeof(TorchWood), "OnTriggerEnter2D")]
	internal static class TorchWood_OnTriggerEnter2D_Patch
	{
		[HarmonyPrefix]
		private static bool Prefix(Collider2D collision)
		{
			return UltimateStarTorchTriggerPatchBase.Prefix(collision);
		}

		[HarmonyPostfix]
		private static void Postfix(TorchWood __instance, Collider2D collision)
		{
			UltimateStarTorchTriggerPatchBase.Postfix((Plant)(object)__instance, collision);
		}
	}

	[HarmonyPatch(typeof(IceTorch), "OnTriggerEnter2D")]
	internal static class IceTorch_OnTriggerEnter2D_Patch
	{
		[HarmonyPrefix]
		private static bool Prefix(Collider2D collision)
		{
			return UltimateStarTorchTriggerPatchBase.Prefix(collision);
		}

		[HarmonyPostfix]
		private static void Postfix(IceTorch __instance, Collider2D collision)
		{
			UltimateStarTorchTriggerPatchBase.Postfix((Plant)(object)__instance, collision);
		}
	}

	[HarmonyPatch(typeof(DoomTorch), "OnTriggerEnter2D")]
	internal static class DoomTorch_OnTriggerEnter2D_Patch
	{
		[HarmonyPrefix]
		private static bool Prefix(Collider2D collision)
		{
			return UltimateStarTorchTriggerPatchBase.Prefix(collision);
		}

		[HarmonyPostfix]
		private static void Postfix(DoomTorch __instance, Collider2D collision)
		{
			UltimateStarTorchTriggerPatchBase.Postfix((Plant)(object)__instance, collision);
		}
	}

	[HarmonyPatch(typeof(JalaTorch), "OnTriggerEnter2D")]
	internal static class JalaTorch_OnTriggerEnter2D_Patch
	{
		[HarmonyPrefix]
		private static bool Prefix(Collider2D collision)
		{
			return UltimateStarTorchTriggerPatchBase.Prefix(collision);
		}

		[HarmonyPostfix]
		private static void Postfix(JalaTorch __instance, Collider2D collision)
		{
			UltimateStarTorchTriggerPatchBase.Postfix((Plant)(object)__instance, collision);
		}
	}

	[HarmonyPatch(typeof(CherryTorch), "OnTriggerEnter2D")]
	internal static class CherryTorch_OnTriggerEnter2D_Patch
	{
		[HarmonyPrefix]
		private static bool Prefix(Collider2D collision)
		{
			return UltimateStarTorchTriggerPatchBase.Prefix(collision);
		}

		[HarmonyPostfix]
		private static void Postfix(CherryTorch __instance, Collider2D collision)
		{
			UltimateStarTorchTriggerPatchBase.Postfix((Plant)(object)__instance, collision);
		}
	}

	[HarmonyPatch(typeof(UltimateTorch), "OnTriggerEnter2D")]
	internal static class UltimateTorch_OnTriggerEnter2D_Patch
	{
		[HarmonyPrefix]
		private static bool Prefix(Collider2D collision)
		{
			return UltimateStarTorchTriggerPatchBase.Prefix(collision);
		}

		[HarmonyPostfix]
		private static void Postfix(UltimateTorch __instance, Collider2D collision)
		{
			UltimateStarTorchTriggerPatchBase.Postfix((Plant)(object)__instance, collision);
		}
	}

	[HarmonyPatch(typeof(UltimateStarTorch), "OnTriggerEnter2D")]
	internal static class UltimateStarTorch_OnTriggerEnter2D_Patch
	{
		[HarmonyPrefix]
		private static bool Prefix(Collider2D collision)
		{
			return UltimateStarTorchTriggerPatchBase.Prefix(collision);
		}

		[HarmonyPostfix]
		private static void Postfix(UltimateStarTorch __instance, Collider2D collision)
		{
			UltimateStarTorchTriggerPatchBase.Postfix((Plant)(object)__instance, collision);
		}
	}

	[HarmonyPatch(typeof(ThreeTorch), "OnTriggerEnter2D")]
	internal static class ThreeTorch_OnTriggerEnter2D_Patch
	{
		[HarmonyPrefix]
		private static bool Prefix(Collider2D collision)
		{
			return UltimateStarTorchTriggerPatchBase.Prefix(collision);
		}

		[HarmonyPostfix]
		private static void Postfix(ThreeTorch __instance, Collider2D collision)
		{
			UltimateStarTorchTriggerPatchBase.Postfix((Plant)(object)__instance, collision);
		}
	}

	[HarmonyPatch(typeof(SuperTorch), "OnTriggerEnter2D")]
	internal static class SuperTorch_OnTriggerEnter2D_Patch
	{
		[HarmonyPrefix]
		private static bool Prefix(Collider2D collision)
		{
			return UltimateStarTorchTriggerPatchBase.Prefix(collision);
		}

		[HarmonyPostfix]
		private static void Postfix(SuperTorch __instance, Collider2D collision)
		{
			UltimateStarTorchTriggerPatchBase.Postfix((Plant)(object)__instance, collision);
		}
	}

	[HarmonyPatch(typeof(HypnoTorch), "OnTriggerEnter2D")]
	internal static class HypnoTorch_OnTriggerEnter2D_Patch
	{
		[HarmonyPrefix]
		private static bool Prefix(Collider2D collision)
		{
			return UltimateStarTorchTriggerPatchBase.Prefix(collision);
		}

		[HarmonyPostfix]
		private static void Postfix(HypnoTorch __instance, Collider2D collision)
		{
			UltimateStarTorchTriggerPatchBase.Postfix((Plant)(object)__instance, collision);
		}
	}

	[HarmonyPatch(typeof(GarlicTorch), "OnTriggerEnter2D")]
	internal static class GarlicTorch_OnTriggerEnter2D_Patch
	{
		[HarmonyPrefix]
		private static bool Prefix(Collider2D collision)
		{
			return UltimateStarTorchTriggerPatchBase.Prefix(collision);
		}

		[HarmonyPostfix]
		private static void Postfix(GarlicTorch __instance, Collider2D collision)
		{
			UltimateStarTorchTriggerPatchBase.Postfix((Plant)(object)__instance, collision);
		}
	}

	private static readonly Dictionary<IntPtr, UltimateStarGatlingTorch.EnhanceKind> TorchMarks = new Dictionary<IntPtr, UltimateStarGatlingTorch.EnhanceKind>();

	internal static UltimateStarGatlingTorch.EnhanceKind GetTorchMark(Bullet bullet)
	{
		if ((UnityEngine.Object)(object)bullet == null)
		{
			return UltimateStarGatlingTorch.EnhanceKind.None;
		}
		if (!TorchMarks.TryGetValue(((Il2CppObjectBase)(object)bullet).Pointer, out var value))
		{
			return UltimateStarGatlingTorch.EnhanceKind.None;
		}
		return value;
	}

	internal static void SetTorchMark(Bullet bullet, UltimateStarGatlingTorch.EnhanceKind kind)
	{
		if (!((UnityEngine.Object)(object)bullet == null))
		{
			if (kind == UltimateStarGatlingTorch.EnhanceKind.None)
			{
				TorchMarks.Remove(((Il2CppObjectBase)(object)bullet).Pointer);
			}
			else
			{
				TorchMarks[((Il2CppObjectBase)(object)bullet).Pointer] = kind;
			}
		}
	}

	internal static void ClearTorchMark(Bullet bullet)
	{
		if (!((UnityEngine.Object)(object)bullet == null))
		{
			TorchMarks.Remove(((Il2CppObjectBase)(object)bullet).Pointer);
		}
	}

	internal static void ResetLevelTorchMarks()
	{
		TorchMarks.Clear();
		UltimateStarGatlingTorch.ResetTintRecords();
	}

	private static bool IsOurGatling(SuperSnowGatling gatling)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)gatling != null)
		{
			return (int)((Plant)gatling).thePlantType == 5166;
		}
		return false;
	}

	private static UltimateStarGatlingBehaviour GetBehaviour(SuperSnowGatling gatling)
	{
		if (!((UnityEngine.Object)(object)gatling != null))
		{
			return null;
		}
		return UltimateStarGatlingBehaviour.TryGetBehaviour((Plant)(object)gatling);
	}

	private static UltimateStarGatlingBehaviour GetBehaviourFromPlant(Plant plant)
	{
		return UltimateStarGatlingBehaviour.TryGetBehaviour(plant);
	}
}
