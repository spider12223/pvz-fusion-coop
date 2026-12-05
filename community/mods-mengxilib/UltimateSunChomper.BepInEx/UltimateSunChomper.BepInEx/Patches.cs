using Lawnf = Il2Cpp.Lawnf;
using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Reflection;
using Il2CppCore;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace UltimateSunChomper.BepInEx;

public static class Patches
{
	[HarmonyPatch(typeof(Plant), "TakeDamage", new Type[]
	{
		typeof(int),
		typeof(IDamageMaker),
		typeof(DamageType),
		typeof(PlantType),
		typeof(bool)
	})]
	public static class PlantTakeDamagePatch
	{
		[HarmonyPrefix]
		public static bool Prefix(Plant __instance, ref int damage, IDamageMaker damageFrom, DamageType damageType, PlantType reportType, bool fix)
		{
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				if (!IsOurs(__instance))
				{
					return true;
				}
				UltimateSunChomperComponent ultimateSunChomperComponent = Comp(__instance);
				if (ultimateSunChomperComponent == null)
				{
					return true;
				}
				return ultimateSunChomperComponent.HandleTakeDamage(__instance, ref damage, damageType, damageFrom);
			}
			catch (Exception ex)
			{
				Core.Log?.LogWarning("[圣樱战神] TakeDamage 补丁异常: " + ex.Message);
				return true;
			}
		}
	}

	[HarmonyPatch(typeof(Plant), "RealTakeDamage")]
	public static class PlantRealTakeDamagePatch
	{
		[HarmonyPrefix]
		public static bool Prefix(Plant __instance, ref int damage)
		{
			try
			{
				if (!IsOurs(__instance))
				{
					return true;
				}
				UltimateSunChomperComponent ultimateSunChomperComponent = Comp(__instance);
				if (ultimateSunChomperComponent != null && damage > 0)
				{
					ultimateSunChomperComponent.TryDropSun(__instance);
				}
				if (damage <= 200)
				{
					return true;
				}
				damage = 200;
			}
			catch
			{
			}
			return true;
		}
	}

	[HarmonyPatch(typeof(TypeMgr), "UncrashablePlant")]
	public static class UncrashablePlantPatch
	{
		[HarmonyPrefix]
		public static bool Prefix(ref Plant plant, ref bool __result)
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Invalid comparison between Unknown and I4
			try
			{
				if ((UnityEngine.Object)(object)plant != null && (int)plant.thePlantType == 5247)
				{
					__result = true;
					return false;
				}
			}
			catch
			{
			}
			return true;
		}
	}

	[HarmonyPatch(typeof(UltimateChomper), "LimHealth")]
	public static class LimHealthPatch
	{
		[HarmonyPrefix]
		public static bool Prefix(UltimateChomper __instance)
		{
			if (!IsOurs((Plant)(object)__instance))
			{
				return true;
			}
			return false;
		}
	}

	[HarmonyPatch(typeof(Mouse), "TryToSetPlantByCard")]
	public static class FusionBlockPatch
	{
		[HarmonyPrefix]
		public static bool Prefix(Mouse __instance)
		{
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Expected I4, but got Unknown
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Expected I4, but got Unknown
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Expected I4, but got Unknown
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Invalid comparison between Unknown and I4
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				if (__instance == null)
				{
					return true;
				}
				if (Core.IsTraitFinalWillUnlocked())
				{
					return true;
				}
				if (UltimateSunChomperComponent.AliveCount < 1)
				{
					return true;
				}
				PlantType thePlantTypeOnMouse = __instance.thePlantTypeOnMouse;
				if ((int)thePlantTypeOnMouse <= 0)
				{
					return true;
				}
				int theMouseColumn = __instance.theMouseColumn;
				int theMouseRow = __instance.theMouseRow;
				Plant val = FindPlantInCell(theMouseColumn, theMouseRow);
				if (val == null)
				{
					return true;
				}
				if (!TryMixIntoUs(val.thePlantType, thePlantTypeOnMouse, out var result))
				{
					return true;
				}
				try
				{
					if ((UnityEngine.Object)(object)InGameText.Instance != null)
					{
						InGameText.Instance.ShowText("Only 1 Terminal-Class Sacred Cherry War God allowed on the field", 5f, false, -400f);
					}
				}
				catch
				{
				}
				Core.LogV("[圣樱战神] 阻止融合：场上" + (int)val.thePlantType + " + 卡片" + (int)thePlantTypeOnMouse + " → " + (int)result + "（已有 " + UltimateSunChomperComponent.AliveCount + " 株）");
				return false;
			}
			catch
			{
				return true;
			}
		}

		internal static Plant FindPlantInCell(int col, int row)
		{
			try
			{
				Il2CppSystem.Collections.Generic.List<Plant> allPlants = Lawnf.GetAllPlants();
				if (allPlants == null)
				{
					return null;
				}
				foreach (Plant item in allPlants)
				{
					if (item != null && item.thePlantColumn == col && item.thePlantRow == row)
					{
						return item;
					}
				}
			}
			catch
			{
			}
			return null;
		}

		internal static bool MixIntoUs(PlantType a, PlantType b)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Invalid comparison between Unknown and I4
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Invalid comparison between Unknown and I4
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Invalid comparison between Unknown and I4
			try
			{
				PlantType val = default;
				if (MixData.TryGetMix(a, b, out val, true) && (int)val == 5247)
				{
					return true;
				}
				if (MixData.TryGetMix(b, a, out val, true) && (int)val == 5247)
				{
					return true;
				}
				if (MixData.TryGetMix(a, b, out val, false) && (int)val == 5247)
				{
					return true;
				}
			}
			catch
			{
			}
			return false;
		}

		private static bool TryMixIntoUs(PlantType boardType, PlantType cardType, out PlantType result)
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Invalid comparison between Unknown and I4
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Invalid comparison between Unknown and I4
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Expected I4, but got Unknown
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Invalid comparison between Unknown and I4
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected I4, but got Unknown
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Expected I4, but got Unknown
			result = (PlantType)(-1);
			try
			{
				PlantType val = default;
				if (MixData.TryGetMix(boardType, cardType, out val, true) && (int)val == 5247)
				{
					result = (PlantType)(int)val;
					return true;
				}
				if (MixData.TryGetMix(cardType, boardType, out val, true) && (int)val == 5247)
				{
					result = (PlantType)(int)val;
					return true;
				}
				if (MixData.TryGetMix(boardType, cardType, out val, false) && (int)val == 5247)
				{
					result = (PlantType)(int)val;
					return true;
				}
			}
			catch
			{
			}
			return false;
		}
	}

	[HarmonyPatch(typeof(CreatePlant), "SetPlant")]
	public static class SingleInstancePatch
	{
		[HarmonyPrefix]
		public static bool Prefix(PlantType theSeedType, Plant targetPlant, bool isFreeSet, Plant hidplant, int newColumn, int newRow, ref Plant __result)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Invalid comparison between Unknown and I4
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Expected I4, but got Unknown
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Expected I4, but got Unknown
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Expected I4, but got Unknown
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Invalid comparison between Unknown and I4
			try
			{
				if ((int)theSeedType == 5247)
				{
					int boardParentType = 0;
					int cardParentType = 0;
					try
					{
						if ((UnityEngine.Object)(object)targetPlant != null)
						{
							boardParentType = (int)targetPlant.thePlantType;
						}
					}
					catch
					{
					}
					try
					{
						Mouse instance = Mouse.Instance;
						if ((UnityEngine.Object)(object)instance != null)
						{
							cardParentType = (int)instance.thePlantTypeOnMouse;
						}
					}
					catch
					{
					}
					int num = Core.CalcInitialSaintStacks(boardParentType, cardParentType);
					if (num > 0)
					{
						Core.PendingSaintStacks = num;
						Core.LogV("[圣樱战神] 融合材料识别：地上亲本=" + boardParentType + " 卡片亲本=" + cardParentType + " → 初始圣噬 " + num + " 层");
					}
				}
				if (!Core.IsTraitFinalWillUnlocked() && UltimateSunChomperComponent.AliveCount >= 1 && WouldFuseIntoUs(newColumn, newRow, theSeedType))
				{
					__result = null;
					ShowLimitText();
					Core.LogV("[圣樱战神] 阻止融合（含手套搬运触发）：落点 (" + newColumn + "," + newRow + ") 类型 " + (int)theSeedType + "，场上已有 " + UltimateSunChomperComponent.AliveCount + " 株");
					return false;
				}
				if (isFreeSet)
				{
					return true;
				}
				if ((UnityEngine.Object)(object)targetPlant != null && targetPlant.thePlantType == theSeedType)
				{
					return true;
				}
				Plant val = FusionBlockPatch.FindPlantInCell(newColumn, newRow);
				if ((UnityEngine.Object)(object)val != null && IsOurs(val))
				{
					return true;
				}
				if ((int)theSeedType != 5247)
				{
					return true;
				}
				if (Core.IsTraitFinalWillUnlocked())
				{
					return true;
				}
				if (UltimateSunChomperComponent.AliveCount >= 1)
				{
					__result = null;
					ShowLimitText();
					Core.LogV("[圣樱战神] 场上已存在，拒绝再种植/融合（上限 " + 1 + "，来源=" + (((UnityEngine.Object)(object)targetPlant != null) ? "融合" : "种植") + "）");
					return false;
				}
			}
			catch
			{
			}
			return true;
		}

		internal static void ShowLimitText()
		{
			try
			{
				if ((UnityEngine.Object)(object)InGameText.Instance != null)
				{
					InGameText.Instance.ShowText("Only 1 Terminal-Class Sacred Cherry War God allowed on the field", 5f, false, -400f);
				}
			}
			catch (Exception ex)
			{
				Core.Log?.LogWarning("[圣樱战神] 弹字提示失败: " + ex.Message);
			}
		}

		internal static bool WouldFuseIntoUs(int col, int row, PlantType seed)
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				Plant val = FusionBlockPatch.FindPlantInCell(col, row);
				if (val == null)
				{
					return false;
				}
				if (val.thePlantType == seed)
				{
					return false;
				}
				return FusionBlockPatch.MixIntoUs(val.thePlantType, seed);
			}
			catch
			{
			}
			return false;
		}
	}

	[HarmonyPatch(typeof(Chomper), "get_ChompRange")]
	public static class ChompRangePatch
	{
		[HarmonyPrefix]
		public static bool Prefix(Chomper __instance, ref float __result)
		{
			if (!IsOurs((Plant)(object)__instance))
			{
				return true;
			}
			__result = 2.5f;
			return false;
		}
	}

	[HarmonyPatch(typeof(UltimateChomper), "BiteEvent")]
	public static class BiteEventPatch
	{
		[HarmonyPrefix]
		public static bool Prefix(UltimateChomper __instance)
		{
			try
			{
				if (__instance == null)
				{
					return true;
				}
				if (!IsOurs((Plant)(object)__instance))
				{
					return true;
				}
				try
				{
					Zombie targetZombie = ((Plant)__instance).targetZombie;
					if ((UnityEngine.Object)(object)targetZombie == null || targetZombie.beforeDying || targetZombie.isMindControlled)
					{
						((Plant)__instance).targetZombie = null;
						((Chomper)__instance).ChomperSearchZombie((Collider2D)null);
					}
				}
				catch
				{
				}
				Zombie val = null;
				try
				{
					val = ((Plant)__instance).targetZombie;
				}
				catch
				{
				}
				if ((UnityEngine.Object)(object)val == null)
				{
					try
					{
						((Plant)__instance).theStatus = (PlantStatus)0;
					}
					catch
					{
					}
					try
					{
						((Plant)__instance).attributeCountdown = 0f;
					}
					catch
					{
					}
					return false;
				}
				return true;
			}
			catch
			{
				return true;
			}
		}
	}

	[HarmonyPatch(typeof(UltimateChomper), "AnimShoot")]
	public static class AnimShootPatch
	{
		[HarmonyPrefix]
		public static bool Prefix(UltimateChomper __instance)
		{
			try
			{
				if (__instance == null)
				{
					return true;
				}
				if (!IsOurs((Plant)(object)__instance))
				{
					return true;
				}
				UltimateSunChomperComponent ultimateSunChomperComponent = Comp((Plant)(object)__instance);
				if (ultimateSunChomperComponent == null)
				{
					return true;
				}
				ultimateSunChomperComponent.PerformGroupAttack();
				return false;
			}
			catch (Exception ex)
			{
				Core.Log?.LogWarning("[圣樱战神] AnimShoot 前缀异常: " + ex.Message);
				return false;
			}
		}
	}

	[HarmonyPatch(typeof(CreateBullet), "SetBullet")]
	public static class RedirectNativeCherryPatch
	{
		[HarmonyPrefix]
		public static void Prefix(ref BulletType theBulletType, bool fromEnermy)
		{
			try
			{
				if (!fromEnermy && (int)theBulletType == 3 && UltimateSunChomperComponent.IsSpittingNativeCherry)
				{
					theBulletType = (BulletType)5247;
				}
			}
			catch
			{
			}
		}
	}

	[HarmonyPatch(typeof(UltimateChomper), "Bite")]
	public static class BitePatch
	{
		[HarmonyPostfix]
		public static void Postfix(UltimateChomper __instance)
		{
			try
			{
				if (__instance != null && IsOurs((Plant)(object)__instance))
				{
					((Plant)__instance).theStatus = (PlantStatus)0;
				}
			}
			catch
			{
			}
		}
	}

	[HarmonyPatch(typeof(UltimateChomper), "SuperShoot")]
	public static class SuperShootPatch
	{
		[HarmonyPrefix]
		public static bool Prefix(UltimateChomper __instance)
		{
			try
			{
				if (!IsOurs((Plant)(object)__instance))
				{
					return true;
				}
				UltimateSunChomperComponent ultimateSunChomperComponent = Comp((Plant)(object)__instance);
				if (ultimateSunChomperComponent != null)
				{
					ultimateSunChomperComponent.SpitSunCherryScatter();
				}
				return false;
			}
			catch
			{
				return true;
			}
		}
	}

	[HarmonyPatch(typeof(Plant), "Crashed", new Type[]
	{
		typeof(int),
		typeof(int),
		typeof(Zombie)
	})]
	public static class ForcedCrashPatch
	{
		[HarmonyPrefix]
		public static bool Prefix(Plant __instance, int level, int soundID, Zombie zombie)
		{
			try
			{
				if (__instance == null)
				{
					return true;
				}
				if (!IsOurs(__instance))
				{
					return true;
				}
				if (__instance.isCrashed)
				{
					return true;
				}
				UltimateSunChomperComponent ultimateSunChomperComponent = Comp(__instance);
				if (ultimateSunChomperComponent == null)
				{
					return true;
				}
				ultimateSunChomperComponent.ConsumeCrushLenient();
				try
				{
					float[] array = __instance.Timers;
					if (array != null && array.Length > 3)
					{
						array[3] = 5f;
					}
				}
				catch
				{
				}
				if ((UnityEngine.Object)(object)zombie != null)
				{
					Core.KnockBackZombie(zombie);
				}
				try
				{
					__instance.FlashOnce();
				}
				catch
				{
				}
				try
				{
					if (__instance.thePlantHealth < 1)
					{
						__instance.thePlantHealth = 1;
					}
				}
				catch
				{
				}
				ultimateSunChomperComponent.StartGuardWindow();
				return false;
			}
			catch
			{
				return true;
			}
		}
	}

	[HarmonyPatch(typeof(CreateZombie), "SetZombie")]
	public static class BlackGeneralSpawnBlockPatch
	{
		[HarmonyPrefix]
		public static bool Prefix(int theRow, ZombieType theZombieType, float theX)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Invalid comparison between Unknown and I4
			try
			{
				if ((int)theZombieType == 204 && FindOurPlantAt(theRow, theX) != null)
				{
					Core.LogV("[圣樱战神] 拦下黑将军转化：不生成 BlackFootball（row=" + theRow + ", x=" + theX + "）");
					return false;
				}
			}
			catch
			{
			}
			return true;
		}

		[HarmonyPostfix]
		public static void Postfix(int theRow, ZombieType theZombieType, float theX, Zombie __result)
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Expected I4, but got Unknown
			try
			{
				if (__result == null)
				{
					return;
				}
				int t = (int)theZombieType;
				if (!IsBlackOliveFamily(t) || FindOurPlantInRow(theRow) == null || !FootballBossInRow(theRow))
				{
					return;
				}
				Core.LogV("[圣樱战神] 清掉 boss 级黑将军领袖的召唤物 type=" + t + "（row=" + theRow + "）");
				try
				{
					__result.Die(0);
				}
				catch
				{
				}
				try
				{
					if ((UnityEngine.Object)(object)__result != null && ((Component)(object)__result).gameObject != null)
					{
						UnityEngine.Object.Destroy(((Component)(object)__result).gameObject);
					}
				}
				catch
				{
				}
			}
			catch
			{
			}
		}

		internal static bool IsBlackOliveFamily(int t)
		{
			if (t != 204 && t != 256 && t != 257)
			{
				if (t >= 303)
				{
					return t <= 306;
				}
				return false;
			}
			return true;
		}

		internal static Plant FindOurPlantInRow(int row)
		{
			try
			{
				Il2CppSystem.Collections.Generic.List<Plant> allPlants = Lawnf.GetAllPlants();
				if (allPlants == null)
				{
					return null;
				}
				foreach (Plant item in allPlants)
				{
					if (item != null && IsOurs(item) && item.thePlantRow == row)
					{
						return item;
					}
				}
			}
			catch
			{
			}
			return null;
		}

		internal static bool FootballBossInRow(int row)
		{
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Invalid comparison between Unknown and I4
			try
			{
				Board instance = Board.Instance;
				if (instance == null)
				{
					return false;
				}
				Il2CppSystem.Collections.Generic.List<Zombie> zombieArray = instance.zombieArray;
				if (zombieArray == null)
				{
					return false;
				}
				foreach (Zombie item in zombieArray)
				{
					if (item != null && item.theZombieRow == row && (int)item.theZombieType == 260)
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

		internal static bool FootballBossNear(int row, float x)
		{
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Invalid comparison between Unknown and I4
			try
			{
				Board instance = Board.Instance;
				if (instance == null)
				{
					return false;
				}
				Il2CppSystem.Collections.Generic.List<Zombie> zombieArray = instance.zombieArray;
				if (zombieArray == null)
				{
					return false;
				}
				foreach (Zombie item in zombieArray)
				{
					if (item != null && item.theZombieRow == row && (int)item.theZombieType == 260)
					{
						float num;
						try
						{
							num = ((((Entity)item).axis != null) ? ((Entity)item).axis.position.x : ((Component)(object)item).transform.position.x);
						}
						catch
						{
							continue;
						}
						if (Mathf.Abs(num - x) <= 2f)
						{
							return true;
						}
					}
				}
			}
			catch
			{
			}
			return false;
		}

		internal static Plant FindOurPlantAt(int row, float x)
		{
			try
			{
				Il2CppSystem.Collections.Generic.List<Plant> allPlants = Lawnf.GetAllPlants();
				if (allPlants == null)
				{
					return null;
				}
				foreach (Plant item in allPlants)
				{
					if (item != null && IsOurs(item) && item.thePlantRow == row)
					{
						float num;
						try
						{
							num = ((((Entity)item).axis != null) ? ((Entity)item).axis.position.x : ((Component)(object)item).transform.position.x);
						}
						catch
						{
							continue;
						}
						if (Mathf.Abs(num - x) <= 0.75f)
						{
							return item;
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

	[HarmonyPatch(typeof(UltimateFootballZombie), "AttackEffect")]
	public static class BlackGeneralConversionPatch
	{
		[HarmonyPrefix]
		public static bool Prefix(UltimateFootballZombie __instance, Plant plant)
		{
			return GuardAttack(plant);
		}
	}

	[HarmonyPatch(typeof(BlackFootballZombie), "AttackEffect")]
	public static class BlackFootballConversionPatch
	{
		[HarmonyPrefix]
		public static bool Prefix(BlackFootballZombie __instance, Plant plant)
		{
			return GuardAttack(plant);
		}
	}

	[HarmonyPatch(typeof(BlackFootballZombie_c), "AttackEffect")]
	public static class BlackFootballCConversionPatch
	{
		[HarmonyPrefix]
		public static bool Prefix(BlackFootballZombie_c __instance, Plant plant)
		{
			return GuardAttack(plant);
		}
	}

	[HarmonyPatch(typeof(BlackFlagFootball), "AttackEffect")]
	public static class BlackFlagFootballConversionPatch
	{
		[HarmonyPrefix]
		public static bool Prefix(BlackFlagFootball __instance, Plant plant)
		{
			return GuardAttack(plant);
		}
	}

	[HarmonyPatch(typeof(FootballBoss), "OnTriggerStay2D")]
	public static class FootballBossStopPatch
	{
		private static readonly System.Collections.Generic.Dictionary<int, FootballBoss> Frozen = new System.Collections.Generic.Dictionary<int, FootballBoss>();

		private static readonly System.Collections.Generic.Dictionary<int, float> SavedSpeed = new System.Collections.Generic.Dictionary<int, float>();

		private static readonly System.Collections.Generic.Dictionary<int, float> TouchTime = new System.Collections.Generic.Dictionary<int, float>();

		private static MethodInfo _eatEffect;

		[HarmonyPrefix]
		public static bool Prefix(FootballBoss __instance, Collider2D collision)
		{
			try
			{
				if (__instance == null || (object)collision == null)
				{
					return true;
				}
				Plant componentInParent = collision.GetComponentInParent<Plant>();
				if (componentInParent == null || !IsOurs(componentInParent))
				{
					return true;
				}
				int instanceID = ((UnityEngine.Object)(object)__instance).GetInstanceID();
				if (!Frozen.ContainsKey(instanceID))
				{
					Frozen[instanceID] = __instance;
					try
					{
						SavedSpeed[instanceID] = ((Zombie)__instance).theSpeed;
					}
					catch
					{
						SavedSpeed[instanceID] = 0.2f;
					}
					Core.LogV("[圣樱战神] FootballBoss 啃咬战神（跳过它的秒杀+召唤，走常规啃咬）");
				}
				TouchTime[instanceID] = Time.time;
				try
				{
					((Zombie)__instance).theAttackTarget = ((Il2CppObjectBase)(object)componentInParent).TryCast<IDamageable>();
				}
				catch
				{
				}
				try
				{
					((Zombie)__instance).theSpeed = 0f;
				}
				catch
				{
				}
				try
				{
					((Zombie)__instance).theOriginSpeed = 0f;
				}
				catch
				{
				}
				try
				{
					if (_eatEffect == null)
					{
						_eatEffect = AccessTools.Method(typeof(Zombie), "EatEffect", new Type[1] { typeof(Plant) });
					}
					if (_eatEffect != null)
					{
						_eatEffect.Invoke(__instance, new object[1] { componentInParent });
					}
				}
				catch
				{
				}
				return false;
			}
			catch
			{
			}
			return true;
		}

		internal static void Tick()
		{
			try
			{
				if (Frozen.Count == 0)
				{
					return;
				}
				System.Collections.Generic.List<int> list = null;
				foreach (System.Collections.Generic.KeyValuePair<int, FootballBoss> item in Frozen)
				{
					if (TouchTime.TryGetValue(item.Key, out var value) && Time.time - value < 0.3f)
					{
						continue;
					}
					(list ?? (list = new System.Collections.Generic.List<int>())).Add(item.Key);
					try
					{
						FootballBoss value2 = item.Value;
						if ((UnityEngine.Object)(object)value2 != null)
						{
							float value3 = (((Zombie)value2).theOriginSpeed = (((Zombie)value2).theSpeed = (SavedSpeed.TryGetValue(item.Key, out value3) ? value3 : 0.2f)));
						}
					}
					catch
					{
					}
				}
				if (list == null)
				{
					return;
				}
				foreach (int item2 in list)
				{
					Frozen.Remove(item2);
					SavedSpeed.Remove(item2);
					TouchTime.Remove(item2);
				}
			}
			catch
			{
			}
		}
	}

	[HarmonyPatch(typeof(Board), "Update")]
	public static class BoardFxCleanupPatch
	{
		[HarmonyPostfix]
		public static void Postfix()
		{
			try
			{
				SaintEntranceEffect.TickFx();
			}
			catch
			{
			}
		}
	}

	[HarmonyPatch(typeof(Plant), "Die", new Type[] { typeof(Plant.DieReason) })]
	public static class PlantDiePatch
	{
		[HarmonyPrefix]
		public static bool Prefix(Plant __instance, Plant.DieReason reason)
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Expected I4, but got Unknown
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				if (__instance == null)
				{
					return true;
				}
				if (!IsOurs(__instance))
				{
					return true;
				}
				int num = (int)reason;
				if (num == 2 || num == 3 || num == 4 || num == 7)
				{
					return true;
				}
				if (__instance.isCrashed)
				{
					UltimateSunChomperComponent ultimateSunChomperComponent = Comp(__instance);
					if (ultimateSunChomperComponent == null)
					{
						return true;
					}
					ultimateSunChomperComponent.ConsumeCrushLenient();
					try
					{
						__instance.isCrashed = false;
					}
					catch
					{
					}
					try
					{
						if (__instance.thePlantHealth < 1)
						{
							__instance.thePlantHealth = 1;
						}
					}
					catch
					{
					}
					try
					{
						float[] array = __instance.Timers;
						if (array != null && array.Length > 3)
						{
							array[3] = 5f;
						}
					}
					catch
					{
					}
					try
					{
						__instance.UpdateText();
					}
					catch
					{
					}
					ultimateSunChomperComponent.StartGuardWindow();
					Core.LogV("[圣樱战神] 强制碾压（Die 兜底）→ 消耗 " + 3 + " 层圣噬，拒绝死亡");
					return false;
				}
				if (__instance.thePlantHealth > 0 && (int)GameAPP.theGameStatus == 0 && BlackGeneralNear(__instance))
				{
					try
					{
						__instance.isCrashed = false;
					}
					catch
					{
					}
					try
					{
						if (__instance.thePlantHealth < 1)
						{
							__instance.thePlantHealth = 1;
						}
					}
					catch
					{
					}
					try
					{
						__instance.UpdateText();
					}
					catch
					{
					}
					try
					{
						__instance.ReplaceSprite();
					}
					catch
					{
					}
					Core.LogV("[圣樱战神] 拒绝黑将军系强制死亡（DieReason=" + num + "，血量 " + __instance.thePlantHealth + " > 0）");
					return false;
				}
				return true;
			}
			catch
			{
				return true;
			}
		}

		internal static bool BlackGeneralNear(Plant p)
		{
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Expected I4, but got Unknown
			try
			{
				Board instance = Board.Instance;
				if (instance == null)
				{
					return false;
				}
				Il2CppSystem.Collections.Generic.List<Zombie> zombieArray = instance.zombieArray;
				if (zombieArray == null)
				{
					return false;
				}
				float num;
				try
				{
					num = ((((Entity)p).axis != null) ? ((Entity)p).axis.position.x : ((Component)(object)p).transform.position.x);
				}
				catch
				{
					return false;
				}
				foreach (Zombie item in zombieArray)
				{
					if (item == null || item.theZombieRow != p.thePlantRow)
					{
						continue;
					}
					int num2 = (int)item.theZombieType;
					if (num2 == 220 || num2 == 260 || num2 == 204 || num2 == 256 || num2 == 257 || (num2 >= 303 && num2 <= 306))
					{
						float num3;
						try
						{
							num3 = ((((Entity)item).axis != null) ? ((Entity)item).axis.position.x : ((Component)(object)item).transform.position.x);
						}
						catch
						{
							continue;
						}
						if (Mathf.Abs(num3 - num) <= 1.5f)
						{
							return true;
						}
					}
				}
			}
			catch
			{
			}
			return false;
		}
	}

	[HarmonyPatch(typeof(ZombieBall), "ZombieBallEffect")]
	public static class ZombieBallEffectPatch
	{
		[HarmonyPostfix]
		public static void Postfix(ZombieBall __instance, Collider2D collision)
		{
			try
			{
				if (__instance == null || (object)collision == null || __instance.boss)
				{
					return;
				}
				Plant componentInParent = collision.GetComponentInParent<Plant>();
				if (componentInParent != null && IsOurs(componentInParent))
				{
					try
					{
						((Obstacle)__instance).Die();
					}
					catch
					{
					}
					try
					{
						componentInParent.FlashOnce();
					}
					catch
					{
					}
					Core.LogV("[圣樱战神] 车类（ZombieBall）撞击 → 击退（摧毁球体）");
				}
			}
			catch
			{
			}
		}
	}

	[HarmonyPatch(typeof(SnowMonsterRider), "CrashPlant")]
	public static class SnowMonsterRiderCrashPlantPatch
	{
		[HarmonyPrefix]
		public static bool Prefix(SnowMonsterRider __instance, Plant plant)
		{
			try
			{
				if ((UnityEngine.Object)(object)plant == null || !IsOurs(plant))
				{
					return true;
				}
				UltimateSunChomperComponent ultimateSunChomperComponent = Comp(plant);
				if (ultimateSunChomperComponent == null)
				{
					return true;
				}
				if (ultimateSunChomperComponent.ConsumeForBossCrush())
				{
					Core.KnockBackZombie((Zombie)(object)__instance);
					try
					{
						plant.FlashOnce();
					}
					catch
					{
					}
					ultimateSunChomperComponent.StartGuardWindow();
					Core.LogV("[圣樱战神] 强制碾压（雪怪骑士）→ 消耗 3 层圣噬免疫 + 5 秒无敌");
					return false;
				}
				return true;
			}
			catch
			{
				return true;
			}
		}
	}

	[HarmonyPatch(typeof(EffectManager), "SetEffect", new Type[]
	{
		typeof(Plant),
		typeof(EffectType),
		typeof(float),
		typeof(float)
	})]
	public static class PlantSetEffectPatch
	{
		[HarmonyPrefix]
		public static bool Prefix(Plant plant, EffectType effectType, ref bool __result)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				if (ShouldBlockEffect(plant, effectType))
				{
					__result = false;
					return false;
				}
			}
			catch (Exception ex)
			{
				Core.Log?.LogWarning("[圣樱战神] SetEffect 补丁异常: " + ex.Message);
			}
			return true;
		}
	}

	[HarmonyPatch(typeof(FreezedPlant), "CanFreeze", new Type[] { typeof(Plant) })]
	public static class CanFreezePatch
	{
		[HarmonyPrefix]
		public static bool Prefix(Plant plant, ref bool __result)
		{
			try
			{
				if (IsOurs(plant))
				{
					__result = false;
					return false;
				}
			}
			catch
			{
			}
			return true;
		}
	}

	[HarmonyPatch(typeof(FreezedPlant), "CanFreezeFire", new Type[] { typeof(Plant) })]
	public static class CanFreezeFirePatch
	{
		[HarmonyPrefix]
		public static bool Prefix(Plant plant, ref bool __result)
		{
			try
			{
				if (IsOurs(plant))
				{
					__result = false;
					return false;
				}
			}
			catch
			{
			}
			return true;
		}
	}

	[HarmonyPatch(typeof(FreezedPlant), "FreezePlant", new Type[]
	{
		typeof(Plant),
		typeof(bool)
	})]
	public static class FreezePlantPatch
	{
		[HarmonyPrefix]
		public static bool Prefix(Plant plant, ref FreezedPlant __result)
		{
			try
			{
				if (IsOurs(plant))
				{
					__result = null;
					return false;
				}
			}
			catch
			{
			}
			return true;
		}
	}

	[HarmonyPatch(typeof(Plant), "TryBeDisable", new Type[]
	{
		typeof(float),
		typeof(bool)
	})]
	public static class TryBeDisablePatch
	{
		[HarmonyPrefix]
		public static bool Prefix(Plant __instance)
		{
			try
			{
				if (IsOurs(__instance))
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

	[HarmonyPatch(typeof(BombCherry), "Explode", new Type[] { typeof(float) })]
	public static class CherryExplodeHealPatch
	{
		[HarmonyPostfix]
		public static void Postfix(BombCherry __instance, float range)
		{
			try
			{
				if (__instance == null)
				{
					return;
				}
				Vector2 bombPosition = __instance.bombPosition;
				int bombRow = __instance.bombRow;
				int num = ((__instance.maxRow <= 0) ? 1 : __instance.maxRow);
				float radius = ((range > 0f) ? range : 2f);
				Collider2D[] array = Physics2D.OverlapCircleAll(bombPosition, radius);
				if (array == null)
				{
					return;
				}
				Collider2D[] array2 = array;
				foreach (Collider2D collider2D in array2)
				{
					if ((object)collider2D == null)
					{
						continue;
					}
					Plant component = collider2D.GetComponent<Plant>();
					if (IsOurs(component) && component.thePlantHealth > 0 && Mathf.Abs(component.thePlantRow - bombRow) <= num)
					{
						UltimateSunChomperComponent ultimateSunChomperComponent = Comp(component);
						if (ultimateSunChomperComponent != null)
						{
							ultimateSunChomperComponent.Recover(2000);
						}
						try
						{
							component.FlashOnce();
						}
						catch
						{
						}
						Core.LogV("[圣樱战神] 受附近樱桃爆炸，回血 " + 2000 + "（当前血量 " + component.thePlantHealth + "）");
					}
				}
			}
			catch (Exception ex)
			{
				Core.Log?.LogWarning("[圣樱战神] 樱桃爆炸回血异常: " + ex.Message);
			}
		}
	}

	internal const int BlackFootballType = 204;

	internal static bool IsOurs(Plant p)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		if (p != null)
		{
			return (int)p.thePlantType == 5247;
		}
		return false;
	}

	internal static UltimateSunChomperComponent Comp(Plant p)
	{
		return ((Component)(object)p)?.GetComponent<UltimateSunChomperComponent>();
	}

	internal static bool GuardAttack(Plant plant)
	{
		try
		{
			if (plant == null)
			{
				return true;
			}
			bool flag = IsOurs(plant);
			if (!flag)
			{
				float num = 0f;
				try
				{
					num = ((((Entity)plant).axis != null) ? ((Entity)plant).axis.position.x : ((Component)(object)plant).transform.position.x);
				}
				catch
				{
					return true;
				}
				flag = BlackGeneralSpawnBlockPatch.FindOurPlantAt(plant.thePlantRow, num) != null;
			}
			if (!flag)
			{
				return true;
			}
			try
			{
				plant.FlashOnce();
			}
			catch
			{
			}
			Core.LogV("[圣樱战神] 免疫黑将军的强制死亡转化（不生成黑橄榄球僵尸、不死亡）");
			return false;
		}
		catch
		{
			return true;
		}
	}

	internal static bool ShouldBlockEffect(Plant plant, EffectType effectType)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Invalid comparison between I4 and Unknown
		if (!IsOurs(plant))
		{
			return false;
		}
		if (Core.IsAllowedEffect(effectType))
		{
			return false;
		}
		EffectType[] plantDebuffs = Core.PlantDebuffs;
		for (int i = 0; i < plantDebuffs.Length; i++)
		{
			if ((int)plantDebuffs[i] == (int)effectType)
			{
				return true;
			}
		}
		return false;
	}
}
