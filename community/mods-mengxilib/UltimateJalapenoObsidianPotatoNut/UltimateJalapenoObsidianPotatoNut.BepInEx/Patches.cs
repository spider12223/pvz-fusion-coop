using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace UltimateJalapenoObsidianPotatoNut.BepInEx;

[HarmonyPatch]
public static class Patches
{
	[HarmonyPatch]
	private static class ZombieOnTriggerStay2DPatch
	{
		private static bool Prepare()
		{
			return false;
		}
	}

	private static readonly System.Collections.Generic.HashSet<IntPtr> Processing = new System.Collections.Generic.HashSet<IntPtr>();

	private static float _nextTriggerTime;

	private static int _zombieDeathCounter;

	private static readonly System.Collections.Generic.Dictionary<int, float> RecentDoomCells = new System.Collections.Generic.Dictionary<int, float>();

	private const float DoomCellProtectWindow = 0.8f;

	private static bool IsMine(Plant p)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)p != null)
		{
			return (int)p.thePlantType == 5119;
		}
		return false;
	}

	private static int CellKey(int col, int row)
	{
		return (col << 16) ^ (row & 0xFFFF);
	}

	[HarmonyPatch(typeof(TypeMgr), "UncrashablePlant")]
	[HarmonyPrefix]
	private static bool TypeMgrUncrashablePlant_Prefix(ref Plant plant, ref bool __result)
	{
		if (IsMine(plant))
		{
			__result = true;
			return false;
		}
		return true;
	}

	[HarmonyPatch(typeof(GridItem), "SetGridItem")]
	[HarmonyPrefix]
	private static bool GridItemSetGridItem_Prefix(int theColumn, int theRow, ref GridItemType theType)
	{
		try
		{
			if ((int)theType >= 3)
			{
				return true;
			}
			Il2CppSystem.Collections.Generic.List<Plant> allPlants = Lawnf.GetAllPlants();
			if (allPlants == null)
			{
				return true;
			}
			foreach (Plant item in allPlants)
			{
				if (IsMine(item) && !item.isCrashed && item.thePlantColumn == theColumn && item.thePlantRow == theRow)
				{
					return false;
				}
			}
		}
		catch
		{
		}
		return true;
	}

	[HarmonyPatch(typeof(BoardAction), "SetDoom")]
	[HarmonyPrefix]
	private static void BoardSetDoom_Prefix(object[] __args)
	{
		try
		{
			int num = int.MinValue;
			int num2 = int.MinValue;
			if (__args != null && __args.Length >= 2 && __args[0] is int num3 && __args[1] is int num4)
			{
				num = num3;
				num2 = num4;
			}
			if ((num == int.MinValue || num2 == int.MinValue) && __args != null)
			{
				foreach (object obj in __args)
				{
					if (obj is Vector3 vector)
					{
						num = Lawnf.GetColumnFromX(vector.x);
						num2 = Lawnf.GetRowFromY(vector.y);
						break;
					}
					if (obj is Vector2 vector2)
					{
						num = Lawnf.GetColumnFromX(vector2.x);
						num2 = Lawnf.GetRowFromY(vector2.y);
						break;
					}
				}
			}
			if (num == int.MinValue || num2 == int.MinValue)
			{
				return;
			}
			CleanupExpiredDoomCells();
			for (int j = -1; j <= 1; j++)
			{
				for (int k = -1; k <= 1; k++)
				{
					MarkRecentDoomCell(num + j, num2 + k);
				}
			}
		}
		catch
		{
		}
	}

	[HarmonyPatch(typeof(Plant), "Die")]
	[HarmonyPrefix]
	private static bool PlantDie_HoleGuard_Prefix(Plant __instance, Plant.DieReason reason)
	{
		try
		{
			if (!IsMine(__instance) || (UnityEngine.Object)(object)__instance == null || __instance.isCrashed)
			{
				return true;
			}
			if ((UnityEngine.Object)(object)((Entity)__instance).board == null)
			{
				return true;
			}
			if (IsRecentDoomCell(__instance.thePlantColumn, __instance.thePlantRow))
			{
				if (__instance.thePlantHealth <= 0)
				{
					__instance.thePlantHealth = 1;
					__instance.UpdateText();
				}
				return false;
			}
			if (HasHoleGridAt(((Entity)__instance).board, __instance.thePlantColumn, __instance.thePlantRow))
			{
				if (__instance.thePlantHealth <= 0)
				{
					__instance.thePlantHealth = Math.Max(1, __instance.thePlantMaxHealth);
					__instance.UpdateText();
				}
				return false;
			}
		}
		catch
		{
		}
		return true;
	}

	private static bool HasHoleGridAt(Board board, int col, int row)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Invalid comparison between Unknown and I4
		try
		{
			Il2CppSystem.Collections.Generic.List<GridItem> griditemArray = board.griditemArray;
			if (griditemArray == null)
			{
				return false;
			}
			for (int num = griditemArray.Count - 1; num >= 0; num--)
			{
				GridItem val = griditemArray[num];
				if (!((UnityEngine.Object)(object)val == null) && val.theItemColumn == col && val.theItemRow == row && (int)val.theItemType < 3)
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

	private static void CleanupExpiredDoomCells()
	{
		if (RecentDoomCells.Count == 0)
		{
			return;
		}
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		System.Collections.Generic.List<int> list = new System.Collections.Generic.List<int>();
		foreach (System.Collections.Generic.KeyValuePair<int, float> recentDoomCell in RecentDoomCells)
		{
			if (recentDoomCell.Value <= realtimeSinceStartup)
			{
				list.Add(recentDoomCell.Key);
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			RecentDoomCells.Remove(list[i]);
		}
	}

	private static void MarkRecentDoomCell(int col, int row)
	{
		if (col >= 0 && row >= 0)
		{
			RecentDoomCells[CellKey(col, row)] = Time.realtimeSinceStartup + 0.8f;
		}
	}

	private static bool IsRecentDoomCell(int col, int row)
	{
		CleanupExpiredDoomCells();
		if (col >= 0 && row >= 0 && RecentDoomCells.TryGetValue(CellKey(col, row), out var value))
		{
			return value > Time.realtimeSinceStartup;
		}
		return false;
	}

	[HarmonyPatch(typeof(Plant), "Start")]
	[HarmonyPostfix]
	private static void PlantStart_Postfix(Plant __instance)
	{
		if (IsMine(__instance) && ((Component)(object)__instance).GetComponent<UltimateJalapenoObsidianPotatoNutComponent>() == null)
		{
			((Component)(object)__instance).gameObject.AddComponent<UltimateJalapenoObsidianPotatoNutComponent>();
		}
	}

	[HarmonyPatch(typeof(Plant), "Crashed")]
	[HarmonyPrefix]
	private static bool PlantCrashed_Prefix(Plant __instance, Zombie zombie)
	{
		if (!IsMine(__instance))
		{
			return true;
		}
		UltimateJalapenoObsidianPotatoNutComponent component = ((Component)(object)__instance).GetComponent<UltimateJalapenoObsidianPotatoNutComponent>();
		if (component != null && component.TryConsumeCrushTrigger())
		{
			component.AddEnergy(1);
			if ((UnityEngine.Object)(object)zombie != null)
			{
				zombie.KnockBack(2f, (Zombie.KnockBackReason)2);
			}
			if (Core.Trait2ID >= 0 && Lawnf.TravelUltimate((UltiBuff)Core.Trait2ID) && (UnityEngine.Object)(object)((Entity)__instance).board != null)
			{
				foreach (Zombie item in ((Entity)__instance).board.zombieArray)
				{
					if (!((UnityEngine.Object)(object)item == null) && item.theZombieRow == __instance.thePlantRow)
					{
						((Entity)item).TakeDamage(500, (IDamageMaker)null, (DamageType)10, (PlantType)(-1), false);
						item.SetJalaed();
					}
				}
				component.ReleasePotatoExplosion(500, showMash: true);
			}
		}
		return false;
	}

	[HarmonyPatch(typeof(Plant), "TakeDamage")]
	[HarmonyPrefix]
	private static bool PlantTakeDamage_Prefix(Plant __instance, ref int damage, DamageType damageType)
	{
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Expected I4, but got Unknown
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Expected I4, but got Unknown
		if ((UnityEngine.Object)(object)__instance == null || __instance.isCrashed)
		{
			return true;
		}
		if (Processing.Contains(((Il2CppObjectBase)(object)__instance).Pointer))
		{
			return true;
		}
		if (IsMine(__instance))
		{
			if (IsRecentDoomCell(__instance.thePlantColumn, __instance.thePlantRow))
			{
				int thePlantHealth = __instance.thePlantHealth;
				if (thePlantHealth > 1 && damage >= thePlantHealth)
				{
					damage = thePlantHealth - 1;
				}
			}
			if (Core.Trait1ID >= 0 && Lawnf.TravelUltimate((UltiBuff)Core.Trait1ID) && AreAllInSameColumn())
			{
				damage = (int)((float)damage * 0.4f);
			}
			if (damage > 100)
			{
				damage = 100;
			}
			UltimateJalapenoObsidianPotatoNutComponent component = ((Component)(object)__instance).GetComponent<UltimateJalapenoObsidianPotatoNutComponent>();
			if (component != null)
			{
				int thePlantHealth2 = __instance.thePlantHealth;
				if (component.ShouldShareDamageUntilFull() || thePlantHealth2 <= 3000)
				{
					component.EnterShareDamageUntilFull();
					DistributeDamageToOthers(__instance, damage, (int)damageType);
					damage = 0;
				}
				else if (thePlantHealth2 - damage < 3000)
				{
					int num = Math.Max(0, thePlantHealth2 - 3000);
					int num2 = damage - num;
					if (num2 > 0)
					{
						DistributeDamageToOthers(__instance, num2, (int)damageType);
					}
					damage = num;
					component.EnterShareDamageUntilFull();
				}
			}
		}
		else
		{
			int thePlantHealth3 = __instance.thePlantHealth;
			if (thePlantHealth3 > 0 && thePlantHealth3 - damage <= 0)
			{
				TryProtectOtherPlant(__instance);
			}
		}
		return true;
	}

	[HarmonyPatch(typeof(Plant), "TakeDamage")]
	[HarmonyPostfix]
	private static void PlantTakeDamage_Postfix(Plant __instance, int damage, DamageType damageType)
	{
		if (IsMine(__instance) && damage > 0)
		{
			UltimateJalapenoObsidianPotatoNutComponent component = ((Component)(object)__instance).GetComponent<UltimateJalapenoObsidianPotatoNutComponent>();
			if (!(component == null))
			{
				component.OnSelfDamaged(damage);
			}
		}
	}

	[HarmonyPatch(typeof(BoardAction), "CreateFireLine")]
	[HarmonyPostfix]
	private static void BoardCreateFireLine_Postfix(object[] __args)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between Unknown and I4
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		PlantType val = (PlantType)(-1);
		if (__args != null)
		{
			foreach (object obj in __args)
			{
				if (obj is PlantType)
				{
					val = (PlantType)obj;
					break;
				}
			}
		}
		TriggerEffect3All(((int)val == 977) ? 16 : 8);
	}

	[HarmonyPatch(typeof(BoardAction), "CreateFreeze")]
	[HarmonyPostfix]
	private static void BoardCreateFreeze_Postfix()
	{
		TriggerEffect3All(3);
	}

	[HarmonyPatch(typeof(Zombie), "Die")]
	[HarmonyPostfix]
	private static void ZombieDie_Postfix()
	{
		_zombieDeathCounter++;
		if (_zombieDeathCounter < 100)
		{
			return;
		}
		_zombieDeathCounter = 0;
		Il2CppSystem.Collections.Generic.List<Plant> allPlants = Lawnf.GetAllPlants();
		if (allPlants == null)
		{
			return;
		}
		foreach (Plant item in allPlants)
		{
			if (IsMine(item))
			{
				UltimateJalapenoObsidianPotatoNutComponent component = ((Component)(object)item).GetComponent<UltimateJalapenoObsidianPotatoNutComponent>();
				if (component != null)
				{
					component.AddEnergy(50);
				}
			}
		}
	}

	[HarmonyPatch(typeof(MinerZombie), "OnTriggerStay2D")]
	[HarmonyPostfix]
	private static void MinerZombieOnTriggerStay2D_Postfix(MinerZombie __instance, Collider2D collision)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Invalid comparison between Unknown and I4
		if (!((UnityEngine.Object)(object)__instance == null) && !(collision == null) && (int)((Zombie)__instance).theStatus == 12 && IsMine(collision.GetComponent<Plant>()))
		{
			ForceMinerRiseAndRepel((Zombie)(object)__instance);
		}
	}

	[HarmonyPatch(typeof(Pickaxe_b), "OnTriggerStay2D")]
	[HarmonyPostfix]
	private static void PickaxeB_OnTriggerStay2D_Postfix(Pickaxe_b __instance, Collider2D collision)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Invalid comparison between Unknown and I4
		if (!((UnityEngine.Object)(object)__instance == null) && !(collision == null) && (int)((Zombie)__instance).theStatus == 12 && IsMine(collision.GetComponent<Plant>()))
		{
			ForceMinerRiseAndRepel((Zombie)(object)__instance);
		}
	}

	[HarmonyPatch(typeof(Pickaxe_a), "ZombieUpdate")]
	[HarmonyPrefix]
	private static bool PickaxeA_ZombieUpdate_Prefix(Pickaxe_a __instance)
	{
		try
		{
			if ((((UnityEngine.Object)(object)__instance != null) ? ((Zombie)__instance).theAttackTarget : null) != null && IsMine(((Il2CppObjectBase)(object)((Zombie)__instance).theAttackTarget).TryCast<Plant>()))
			{
				return false;
			}
		}
		catch
		{
		}
		return true;
	}

	[HarmonyPatch(typeof(PickaxeZombie), "ZombieUpdate")]
	[HarmonyPrefix]
	private static bool PickaxeZombie_ZombieUpdate_Prefix(PickaxeZombie __instance)
	{
		try
		{
			if ((((UnityEngine.Object)(object)__instance != null) ? ((Zombie)__instance).theAttackTarget : null) != null && IsMine(((Il2CppObjectBase)(object)((Zombie)__instance).theAttackTarget).TryCast<Plant>()))
			{
				return false;
			}
		}
		catch
		{
		}
		return true;
	}

	[HarmonyPatch(typeof(HypnoJalapenoPickaxeZombie), "ZombieUpdate")]
	[HarmonyPrefix]
	private static bool HypnoPickaxe_ZombieUpdate_Prefix(HypnoJalapenoPickaxeZombie __instance)
	{
		try
		{
			if ((((UnityEngine.Object)(object)__instance != null) ? ((Zombie)__instance).theAttackTarget : null) != null && IsMine(((Il2CppObjectBase)(object)((Zombie)__instance).theAttackTarget).TryCast<Plant>()))
			{
				return false;
			}
		}
		catch
		{
		}
		return true;
	}

	private static void TriggerEffect3All(int gain)
	{
		Il2CppSystem.Collections.Generic.List<Plant> allPlants = Lawnf.GetAllPlants();
		if (allPlants == null)
		{
			return;
		}
		foreach (Plant item in allPlants)
		{
			if (IsMine(item))
			{
				UltimateJalapenoObsidianPotatoNutComponent component = ((Component)(object)item).GetComponent<UltimateJalapenoObsidianPotatoNutComponent>();
				if (component != null)
				{
					component.TriggerEffect3(gain);
				}
			}
		}
	}

	private static void ShareSameDamageToOthers(Plant source, int damage, int damageType)
	{
		Il2CppSystem.Collections.Generic.List<Plant> allPlants = Lawnf.GetAllPlants();
		if (allPlants == null)
		{
			return;
		}
		foreach (Plant item in allPlants)
		{
			if (!IsMine(item) || (UnityEngine.Object)(object)item == (UnityEngine.Object)(object)source || item.isCrashed || Processing.Contains(((Il2CppObjectBase)(object)item).Pointer))
			{
				continue;
			}
			Processing.Add(((Il2CppObjectBase)(object)item).Pointer);
			try
			{
				((Entity)item).TakeDamage(damage, (IDamageMaker)null, (DamageType)damageType, (PlantType)5119, false);
			}
			catch
			{
			}
			finally
			{
				Processing.Remove(((Il2CppObjectBase)(object)item).Pointer);
			}
		}
	}

	private static void DistributeDamageToOthers(Plant source, int damage, int damageType)
	{
		if (damage <= 0)
		{
			return;
		}
		Il2CppSystem.Collections.Generic.List<Plant> allPlants = Lawnf.GetAllPlants();
		if (allPlants == null)
		{
			return;
		}
		System.Collections.Generic.List<Plant> list = new System.Collections.Generic.List<Plant>();
		foreach (Plant item in allPlants)
		{
			if (IsMine(item) && (UnityEngine.Object)(object)item != (UnityEngine.Object)(object)source && !item.isCrashed)
			{
				list.Add(item);
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		int num = damage / list.Count;
		int num2 = damage % list.Count;
		foreach (Plant item2 in list)
		{
			int num3 = num + ((num2-- > 0) ? 1 : 0);
			if (num3 <= 0 || Processing.Contains(((Il2CppObjectBase)(object)item2).Pointer))
			{
				continue;
			}
			Processing.Add(((Il2CppObjectBase)(object)item2).Pointer);
			try
			{
				((Entity)item2).TakeDamage(num3, (IDamageMaker)null, (DamageType)damageType, (PlantType)5119, false);
			}
			catch
			{
			}
			finally
			{
				Processing.Remove(((Il2CppObjectBase)(object)item2).Pointer);
			}
		}
	}

	private static bool TryProtectOtherPlant(Plant dyingPlant)
	{
		if (Time.realtimeSinceStartup < _nextTriggerTime)
		{
			return false;
		}
		Il2CppSystem.Collections.Generic.List<Plant> allPlants = Lawnf.GetAllPlants();
		if (allPlants == null)
		{
			return false;
		}
		foreach (Plant item in allPlants)
		{
			if (!IsMine(item) || item.isCrashed)
			{
				continue;
			}
			UltimateJalapenoObsidianPotatoNutComponent component = ((Component)(object)item).GetComponent<UltimateJalapenoObsidianPotatoNutComponent>();
			if (component == null)
			{
				continue;
			}
			int num = Math.Max(1, dyingPlant.thePlantMaxHealth / 200);
			if (!component.ConsumeEnergy(num))
			{
				continue;
			}
			dyingPlant.thePlantHealth = dyingPlant.thePlantMaxHealth;
			dyingPlant.UpdateText();
			foreach (Plant item2 in allPlants)
			{
				if (!((UnityEngine.Object)(object)item2 == null) && !item2.isCrashed)
				{
					item2.Recover((float)Math.Max(1, item2.thePlantMaxHealth / 2), (DamageType)0, true, false);
				}
			}
			if ((UnityEngine.Object)(object)((Entity)item).board != null)
			{
				foreach (Zombie item3 in ((Entity)item).board.zombieArray)
				{
					if (!((UnityEngine.Object)(object)item3 == null))
					{
						item3.SetFreeze(4f, 0);
						if (item3.theZombieRow == item.thePlantRow)
						{
							((Entity)item3).TakeDamage(500, (IDamageMaker)null, (DamageType)10, (PlantType)(-1), false);
							item3.SetJalaed();
						}
					}
				}
			}
			component.ReleasePotatoExplosion(num * 500, showMash: true);
			_nextTriggerTime = Time.realtimeSinceStartup + 1f;
			return true;
		}
		return false;
	}

	private static void ForceMinerRiseAndRepel(Zombie zombie)
	{
		try
		{
			MinerZombie val = (MinerZombie)(object)((zombie is MinerZombie) ? zombie : null);
			if ((UnityEngine.Object)(object)val != null)
			{
				val.Rise();
			}
			else
			{
				Pickaxe_b val2 = (Pickaxe_b)(object)((zombie is Pickaxe_b) ? zombie : null);
				if ((UnityEngine.Object)(object)val2 != null)
				{
					val2.Rise();
				}
				else
				{
					HypnoJalapenoPickaxeZombie val3 = (HypnoJalapenoPickaxeZombie)(object)((zombie is HypnoJalapenoPickaxeZombie) ? zombie : null);
					if ((UnityEngine.Object)(object)val3 != null)
					{
						((Pickaxe_b)val3).Rise();
					}
					else if (zombie is Pickaxe_a || zombie is PickaxeZombie)
					{
						zombie.ChangeStatus((ZombieStatus)13);
					}
				}
			}
		}
		catch
		{
		}
		try
		{
			MinerZombie val4 = (MinerZombie)(object)((zombie is MinerZombie) ? zombie : null);
			if ((UnityEngine.Object)(object)val4 != null)
			{
				if (val4.audioSource != null)
				{
					val4.audioSource.Pause();
				}
				val4.audioSourcePlaying = false;
			}
		}
		catch
		{
		}
		try
		{
			zombie.KnockBack(1.5f, (Zombie.KnockBackReason)2);
		}
		catch
		{
		}
	}

	private static bool AreAllInSameColumn()
	{
		Il2CppSystem.Collections.Generic.List<Plant> allPlants = Lawnf.GetAllPlants();
		if (allPlants == null)
		{
			return false;
		}
		int num = int.MinValue;
		int num2 = 0;
		foreach (Plant item in allPlants)
		{
			if (IsMine(item) && !item.isCrashed)
			{
				if (num == int.MinValue)
				{
					num = item.thePlantColumn;
				}
				else if (item.thePlantColumn != num)
				{
					return false;
				}
				num2++;
			}
		}
		return num2 >= 2;
	}
}
