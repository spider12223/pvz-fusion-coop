using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace UltimateStarGatling.BepInEx;

internal static class HolyStarGatlingPatches
{
	[HarmonyPatch(typeof(SuperSnowGatling), "GetBulletType")]
	internal static class SuperSnowGatling_GetBulletType_Holy
	{
		[HarmonyPostfix]
		private static void Postfix(SuperSnowGatling __instance, ref BulletType __result)
		{
			if (IsOurs((Plant)(object)__instance))
			{
				__result = (BulletType)249;
			}
		}
	}

	[HarmonyPatch(typeof(SuperSnowGatling), "Shoot1")]
	internal static class SuperSnowGatling_Shoot1_Holy
	{
		[HarmonyPostfix]
		private static void Postfix(SuperSnowGatling __instance, ref Bullet __result)
		{
			if (!IsOurs((Plant)(object)__instance) || (UnityEngine.Object)(object)__result == null)
			{
				return;
			}
			try
			{
				HolyStarCombat.ConfigureBullet(__result, __instance, 300);
			}
			catch
			{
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
	internal static class SuperSnowGatling_SuperShoot_Bullet_Holy
	{
		[HarmonyPrefix]
		private static bool Prefix(SuperSnowGatling __instance, float angle, float speed, float x, float y, BulletMoveWay mw)
		{
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			if (!IsOurs((Plant)(object)__instance))
			{
				return true;
			}
			try
			{
				if (!StarBulletMerge.AllowSpawn((Plant)(object)__instance, HolyStarCombat.ComputeDamage((Plant)(object)__instance, 300)))
				{
					return false;
				}
				CreateBullet instance = CreateBullet.Instance;
				if ((UnityEngine.Object)(object)instance == null)
				{
					return false;
				}
				Bullet val = instance.SetBullet(x, y, ((Plant)__instance).thePlantRow, (BulletType)249, mw, false);
				if ((UnityEngine.Object)(object)val == null)
				{
					return false;
				}
				((Component)(object)val).transform.Rotate(0f, 0f, angle);
				val.normalSpeed = speed;
				HolyStarCombat.ConfigureBullet(val, __instance, 300);
			}
			catch
			{
			}
			return false;
		}
	}

	[HarmonyPatch(typeof(Bullet_star_holy), "InitData")]
	internal static class Bullet_star_holy_InitData_Holy
	{
		[HarmonyPostfix]
		private static void Postfix(Bullet_star_holy __instance)
		{
			if (!((UnityEngine.Object)(object)__instance == null) && HolyStarCombat.IsHolyGatlingOnBoard() && UltimateStarGatlingPatches.GetTorchMark((Bullet)(object)__instance) == UltimateStarGatlingTorch.EnhanceKind.None)
			{
				HolyStarTorch.ResetBulletState((Bullet)(object)__instance);
			}
		}
	}

	[HarmonyPatch(typeof(Bullet_star_holy), "HitZombie")]
	internal static class Bullet_star_holy_HitZombie_Holy
	{
		[HarmonyPrefix]
		private static void Prefix(Bullet_star_holy __instance, Zombie zombie)
		{
			if (!((UnityEngine.Object)(object)__instance == null) && !((UnityEngine.Object)(object)zombie == null) && UltimateStarGatlingPatches.GetTorchMark((Bullet)(object)__instance) == UltimateStarGatlingTorch.EnhanceKind.HypnoOnKill)
			{
				UltimateStarGatlingTorch.MarkHypnoPending(zombie);
			}
		}

		[HarmonyPostfix]
		private static void Postfix(Bullet_star_holy __instance, Zombie zombie)
		{
			if ((UnityEngine.Object)(object)__instance == null)
			{
				return;
			}
			try
			{
				UltimateStarGatlingTorch.EnhanceKind torchMark = UltimateStarGatlingPatches.GetTorchMark((Bullet)(object)__instance);
				if (torchMark != UltimateStarGatlingTorch.EnhanceKind.None && (UnityEngine.Object)(object)zombie != null)
				{
					HolyStarTorch.ApplyHitEffect((Bullet)(object)__instance, zombie, torchMark);
				}
				UltimateStarGatlingPatches.ClearTorchMark((Bullet)(object)__instance);
			}
			catch
			{
			}
			if (!HolyStarCombat.IsOurBullet((Bullet)(object)__instance))
			{
				return;
			}
			try
			{
				HolyStarGatlingBehaviour holyStarGatlingBehaviour = HolyStarGatlingBehaviour.TryGetBehaviour(((Bullet)__instance).from);
				if (holyStarGatlingBehaviour != null)
				{
					holyStarGatlingBehaviour.AddCharge(1f);
				}
			}
			catch
			{
			}
			if (UnityEngine.Random.value < 0.03f)
			{
				HolyStarCombat.TrySpawnUltimateMeteor();
				HolyStarCombat.SpawnSatellite(((Bullet)__instance).from);
			}
			HolyStarCombat.UnregisterBullet((Bullet)(object)__instance);
		}
	}

	[HarmonyPatch(typeof(Zombie), "Die")]
	internal static class Zombie_Die_HypnoClone_Holy
	{
		[HarmonyPostfix]
		private static void Postfix(Zombie __instance)
		{
			if (!((UnityEngine.Object)(object)__instance == null) && UltimateStarGatlingTorch.HasHypnoPending && HolyStarCombat.IsHolyGatlingOnBoard())
			{
				UltimateStarGatlingTorch.TrySpawnHypnoCloneOnDeath(__instance);
			}
		}
	}

	[HarmonyPatch(typeof(Plant), "Shootable")]
	internal static class Plant_Shootable_HolyAlwaysFire
	{
		[HarmonyPostfix]
		private static void Postfix(Plant __instance, ref bool __result)
		{
			if (__result || !HolyStarCombat.IsHolyGatlingOnBoard() || !IsOurs(__instance))
			{
				return;
			}
			try
			{
				HolyStarGatlingBehaviour holyStarGatlingBehaviour = HolyStarGatlingBehaviour.TryGetBehaviour(__instance);
				if (holyStarGatlingBehaviour == null || holyStarGatlingBehaviour.AliveSeconds < 4f)
				{
					return;
				}
			}
			catch
			{
				return;
			}
			__result = true;
		}
	}

	[HarmonyPatch(typeof(SuperSnowGatling), "SuperShoot", new Type[] { typeof(float) })]
	internal static class SuperSnowGatling_SuperShoot_NoEnemyGate
	{
		[HarmonyPrefix]
		private static bool Prefix(SuperSnowGatling __instance)
		{
			if (!IsOurs((Plant)(object)__instance))
			{
				return true;
			}
			return HasEnemyZombie();
		}
	}

	[HarmonyPatch(typeof(TorchWood), "OnTriggerEnter2D")]
	internal static class TorchWood_OnTriggerEnter2D_Holy
	{
		[HarmonyPrefix]
		private static bool Prefix(TorchWood __instance, Collider2D collision)
		{
			return !HolyStarTorch.ShouldSkipVanillaTorchHandler((Plant)(object)__instance, collision);
		}

		[HarmonyPostfix]
		private static void Postfix(TorchWood __instance, Collider2D collision)
		{
			HolyStarTorch.OnTorchTriggerEnter((Plant)(object)__instance, collision);
		}
	}

	[HarmonyPatch(typeof(ThreeTorch), "OnTriggerEnter2D")]
	internal static class ThreeTorch_OnTriggerEnter2D_Holy
	{
		[HarmonyPrefix]
		private static bool Prefix(ThreeTorch __instance, Collider2D collision)
		{
			return !HolyStarTorch.ShouldSkipVanillaTorchHandler((Plant)(object)__instance, collision);
		}

		[HarmonyPostfix]
		private static void Postfix(ThreeTorch __instance, Collider2D collision)
		{
			HolyStarTorch.OnTorchTriggerEnter((Plant)(object)__instance, collision);
		}
	}

	[HarmonyPatch(typeof(CherryTorch), "OnTriggerEnter2D")]
	internal static class CherryTorch_OnTriggerEnter2D_Holy
	{
		[HarmonyPrefix]
		private static bool Prefix(CherryTorch __instance, Collider2D collision)
		{
			return !HolyStarTorch.ShouldSkipVanillaTorchHandler((Plant)(object)__instance, collision);
		}

		[HarmonyPostfix]
		private static void Postfix(CherryTorch __instance, Collider2D collision)
		{
			HolyStarTorch.OnTorchTriggerEnter((Plant)(object)__instance, collision);
		}
	}

	[HarmonyPatch(typeof(IceTorch), "OnTriggerEnter2D")]
	internal static class IceTorch_OnTriggerEnter2D_Holy
	{
		[HarmonyPrefix]
		private static bool Prefix(IceTorch __instance, Collider2D collision)
		{
			return !HolyStarTorch.ShouldSkipVanillaTorchHandler((Plant)(object)__instance, collision);
		}

		[HarmonyPostfix]
		private static void Postfix(IceTorch __instance, Collider2D collision)
		{
			HolyStarTorch.OnTorchTriggerEnter((Plant)(object)__instance, collision);
		}
	}

	[HarmonyPatch(typeof(DoomTorch), "OnTriggerEnter2D")]
	internal static class DoomTorch_OnTriggerEnter2D_Holy
	{
		[HarmonyPrefix]
		private static bool Prefix(DoomTorch __instance, Collider2D collision)
		{
			return !HolyStarTorch.ShouldSkipVanillaTorchHandler((Plant)(object)__instance, collision);
		}

		[HarmonyPostfix]
		private static void Postfix(DoomTorch __instance, Collider2D collision)
		{
			HolyStarTorch.OnTorchTriggerEnter((Plant)(object)__instance, collision);
		}
	}

	[HarmonyPatch(typeof(UltimateTorch), "OnTriggerEnter2D")]
	internal static class UltimateTorch_OnTriggerEnter2D_Holy
	{
		[HarmonyPrefix]
		private static bool Prefix(UltimateTorch __instance, Collider2D collision)
		{
			return !HolyStarTorch.ShouldSkipVanillaTorchHandler((Plant)(object)__instance, collision);
		}

		[HarmonyPostfix]
		private static void Postfix(UltimateTorch __instance, Collider2D collision)
		{
			HolyStarTorch.OnTorchTriggerEnter((Plant)(object)__instance, collision);
		}
	}

	[HarmonyPatch(typeof(UltimateStarTorch), "OnTriggerEnter2D")]
	internal static class UltimateStarTorch_OnTriggerEnter2D_Holy
	{
		[HarmonyPrefix]
		private static bool Prefix(UltimateStarTorch __instance, Collider2D collision)
		{
			return !HolyStarTorch.ShouldSkipVanillaTorchHandler((Plant)(object)__instance, collision);
		}

		[HarmonyPostfix]
		private static void Postfix(UltimateStarTorch __instance, Collider2D collision)
		{
			HolyStarTorch.OnTorchTriggerEnter((Plant)(object)__instance, collision);
		}
	}

	[HarmonyPatch(typeof(SuperTorch), "OnTriggerEnter2D")]
	internal static class SuperTorch_OnTriggerEnter2D_Holy
	{
		[HarmonyPrefix]
		private static bool Prefix(SuperTorch __instance, Collider2D collision)
		{
			return !HolyStarTorch.ShouldSkipVanillaTorchHandler((Plant)(object)__instance, collision);
		}

		[HarmonyPostfix]
		private static void Postfix(SuperTorch __instance, Collider2D collision)
		{
			HolyStarTorch.OnTorchTriggerEnter((Plant)(object)__instance, collision);
		}
	}

	[HarmonyPatch(typeof(JalaTorch), "OnTriggerEnter2D")]
	internal static class JalaTorch_OnTriggerEnter2D_Holy
	{
		[HarmonyPrefix]
		private static bool Prefix(JalaTorch __instance, Collider2D collision)
		{
			return !HolyStarTorch.ShouldSkipVanillaTorchHandler((Plant)(object)__instance, collision);
		}

		[HarmonyPostfix]
		private static void Postfix(JalaTorch __instance, Collider2D collision)
		{
			HolyStarTorch.OnTorchTriggerEnter((Plant)(object)__instance, collision);
		}
	}

	[HarmonyPatch(typeof(HypnoTorch), "OnTriggerEnter2D")]
	internal static class HypnoTorch_OnTriggerEnter2D_Holy
	{
		[HarmonyPrefix]
		private static bool Prefix(HypnoTorch __instance, Collider2D collision)
		{
			return !HolyStarTorch.ShouldSkipVanillaTorchHandler((Plant)(object)__instance, collision);
		}

		[HarmonyPostfix]
		private static void Postfix(HypnoTorch __instance, Collider2D collision)
		{
			HolyStarTorch.OnTorchTriggerEnter((Plant)(object)__instance, collision);
		}
	}

	[HarmonyPatch(typeof(GarlicTorch), "OnTriggerEnter2D")]
	internal static class GarlicTorch_OnTriggerEnter2D_Holy
	{
		[HarmonyPrefix]
		private static bool Prefix(GarlicTorch __instance, Collider2D collision)
		{
			return !HolyStarTorch.ShouldSkipVanillaTorchHandler((Plant)(object)__instance, collision);
		}

		[HarmonyPostfix]
		private static void Postfix(GarlicTorch __instance, Collider2D collision)
		{
			HolyStarTorch.OnTorchTriggerEnter((Plant)(object)__instance, collision);
		}
	}

	[HarmonyPatch(typeof(TorchWood), "CheckFire")]
	internal static class TorchWood_CheckFire_Holy
	{
		[HarmonyPrefix]
		private static bool Prefix(TorchWood __instance, Bullet bullet, ref bool __result)
		{
			try
			{
				if (!HolyStarTorch.ShouldHandle(bullet) || !HolyStarTorch.IsSupportedTorch((Plant)(object)__instance))
				{
					return true;
				}
				if (HolyStarCombat.HasPassedShootPoint(bullet, null))
				{
					return true;
				}
				__result = false;
				return false;
			}
			catch
			{
				return true;
			}
		}
	}

	[HarmonyPatch(typeof(Mouse), "LeftClickWithNothing")]
	internal static class Mouse_LeftClickWithNothing_HolySupernova
	{
		private static bool _entryLogged;

		private static float _diagAt = -99f;

		[HarmonyPrefix]
		private static bool Prefix(Mouse __instance)
		{
			try
			{
				if ((UnityEngine.Object)(object)__instance == null)
				{
					return true;
				}
				if (!_entryLogged)
				{
					_entryLogged = true;
					HolyStarGatling.LogVerbose("[终焉·撰星极帝机枪射手] 左键入口已生效（Mouse.LeftClickWithNothing 补丁被调用）");
				}
				HolyStarGatlingBehaviour holyStarGatlingBehaviour = FindOurClickedPlant(__instance);
				if (holyStarGatlingBehaviour == null)
				{
					return true;
				}
				if (holyStarGatlingBehaviour.TryClickAction())
				{
					return false;
				}
				return true;
			}
			catch (Exception ex)
			{
				if (Time.time - _diagAt > 2f)
				{
					_diagAt = Time.time;
					HolyStarGatling.LogWarn("[终焉·撰星极帝机枪射手] 左键入口异常：" + ex.Message);
				}
			}
			return true;
		}

		private static HolyStarGatlingBehaviour FindOurClickedPlant(Mouse mouse)
		{
			try
			{
				List<Plant> plantsOnMouse = mouse.GetPlantsOnMouse();
				if (plantsOnMouse != null)
				{
					int count = plantsOnMouse.Count;
					for (int i = 0; i < count; i++)
					{
						HolyStarGatlingBehaviour holyStarGatlingBehaviour = HolyStarGatlingBehaviour.TryGetBehaviour(plantsOnMouse[i]);
						if (holyStarGatlingBehaviour != null)
						{
							return holyStarGatlingBehaviour;
						}
					}
				}
			}
			catch
			{
			}
			try
			{
				List<Plant> list = Lawnf.Get1x1Plants(mouse.theMouseColumn, mouse.theMouseRow);
				if (list != null)
				{
					int count2 = list.Count;
					for (int j = 0; j < count2; j++)
					{
						HolyStarGatlingBehaviour holyStarGatlingBehaviour2 = HolyStarGatlingBehaviour.TryGetBehaviour(list[j]);
						if (holyStarGatlingBehaviour2 != null)
						{
							return holyStarGatlingBehaviour2;
						}
					}
				}
			}
			catch
			{
			}
			return null;
		}
	}

	[HarmonyPatch(typeof(TypeMgr), "UncrashablePlant")]
	internal static class TypeMgr_UncrashablePlant_Holy
	{
		[HarmonyPrefix]
		private static bool Prefix(ref bool __result)
		{
			if (!HolyStarCombat.SupernovaActive)
			{
				return true;
			}
			__result = true;
			return false;
		}
	}

	[HarmonyPatch(typeof(Plant), "Crashed")]
	internal static class Plant_Crashed_Holy
	{
		[HarmonyPrefix]
		private static bool Prefix(Plant __instance)
		{
			try
			{
				if ((UnityEngine.Object)(object)__instance != null && !__instance.isCrashed && HolyStarCombat.SupernovaActive)
				{
					return false;
				}
			}
			catch
			{
			}
			return true;
		}
	}

	[HarmonyPatch(typeof(SuperSnowGatling), "Crashed")]
	internal static class SuperSnowGatling_Crashed_Holy
	{
		[HarmonyPrefix]
		private static bool Prefix(SuperSnowGatling __instance)
		{
			return !HolyStarCombat.SupernovaActive;
		}
	}

	[HarmonyPatch(typeof(Plant), "Die")]
	internal static class Plant_Die_HolyRevive
	{
		[HarmonyPrefix]
		private static bool Prefix(Plant __instance, Plant.DieReason reason)
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Invalid comparison between Unknown and I4
			if (!IsOurs(__instance))
			{
				return true;
			}
			if ((int)reason == 7)
			{
				return true;
			}
			HolyStarGatlingBehaviour holyStarGatlingBehaviour = HolyStarGatlingBehaviour.TryGetBehaviour(__instance);
			if (holyStarGatlingBehaviour != null && !holyStarGatlingBehaviour.TryConsumeRevive())
			{
				HolyStarGatling.LogVerbose("[终焉·撰星极帝机枪射手] 复活名额已用完（" + 1 + " 次），按普通植物正常死亡");
				return true;
			}
			try
			{
				__instance.thePlantHealth = __instance.thePlantMaxHealth;
				__instance.dying = false;
				__instance.isCrashed = false;
				try
				{
					__instance.UpdateText();
				}
				catch
				{
				}
				try
				{
					__instance.Recover(0f, (DamageType)0, true, false);
				}
				catch
				{
				}
				HolyStarCombat.TrySpawnUltimateMeteor();
				HolyStarCombat.SpawnSatellite(__instance);
				if (holyStarGatlingBehaviour != null)
				{
					holyStarGatlingBehaviour.ResetAllState();
				}
				HolyStarGatling.LogVerbose("[终焉·撰星极帝机枪射手] 首次死亡触发：化作究极流星重返战场并重置全部状态（原因 " + ((object)reason/*cast due to constrained. prefix*/).ToString() + "）");
			}
			catch (Exception ex)
			{
				HolyStarGatling.LogWarn("[终焉·撰星极帝机枪射手] 复活失败：" + ex.Message);
			}
			return false;
		}
	}

	[HarmonyPatch(typeof(Board), "Start")]
	internal static class Board_Start_HolyReset
	{
		[HarmonyPostfix]
		private static void Postfix()
		{
			HolyStarCombat.ResetLevelState();
		}
	}

	private static bool IsOurs(Plant plant)
	{
		return HolyStarCombat.IsOurPlant(plant);
	}

	internal static bool HasEnemyZombie()
	{
		try
		{
			Board instance = Board.Instance;
			if ((UnityEngine.Object)(object)instance == null || instance.zombieArray == null)
			{
				return false;
			}
			List<Zombie> zombieArray = instance.zombieArray;
			int count = zombieArray.Count;
			for (int i = 0; i < count; i++)
			{
				Zombie val = zombieArray[i];
				if (!((UnityEngine.Object)(object)val == null) && !val.beforeDying && !val.isMindControlled && val.theHealth > 0)
				{
					return true;
				}
			}
		}
		catch
		{
		}
		return false;
	}
}
