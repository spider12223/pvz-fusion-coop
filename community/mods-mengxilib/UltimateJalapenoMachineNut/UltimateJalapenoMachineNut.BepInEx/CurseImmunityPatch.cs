using Il2Cpp;
using MelonLoader;
using System;
using System.Collections;
using System.Reflection;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace UltimateJalapenoMachineNut.BepInEx;

[HarmonyPatch]
internal static class CurseImmunityPatch
{
	[HarmonyPatch(typeof(EffectManager), "SetEffect", new Type[]
	{
		typeof(Plant),
		typeof(EffectType),
		typeof(float),
		typeof(float)
	})]
	private static class EffectManagerSetCursePatch
	{
		[HarmonyPrefix]
		private static bool Prefix(Plant plant, EffectType effectType, ref bool __result)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0003: Invalid comparison between Unknown and I4
			if ((int)effectType != 103 || !ShouldImmuneCurse(plant))
			{
				return true;
			}
			__result = false;
			return false;
		}
	}

	[HarmonyPatch(typeof(Zombie), "GetDamage", new Type[]
	{
		typeof(long),
		typeof(DamageType),
		typeof(bool),
		typeof(PlantType)
	})]
	private static class ZombieGetDamagePatch
	{
		[HarmonyPrefix]
		private static bool Prefix(Zombie __instance, long theDamage, ref long __result)
		{
			if (HasMachineNutOnField())
			{
				SuperLadderZombie val = (SuperLadderZombie)(object)((__instance is SuperLadderZombie) ? __instance : null);
				if (val != null)
				{
					try
					{
						if (_superLadderLadderField == null)
						{
							_superLadderLadderField = typeof(SuperLadderZombie).GetField("ladder", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
						}
						if (_superLadderLadderField != null && _superLadderLadderField.GetValue(val) != null)
						{
							__result = theDamage;
							return false;
						}
					}
					catch
					{
					}
					return true;
				}
			}
			return true;
		}
	}

	[HarmonyPatch(typeof(Zombie), "TakeDamage", new Type[]
	{
		typeof(int),
		typeof(IDamageMaker),
		typeof(DamageType),
		typeof(PlantType),
		typeof(bool)
	})]
	private static class ZombieTakeDamagePatch
	{
		[HarmonyPrefix]
		private static void Prefix(Zombie __instance)
		{
			if (HasMachineNutOnField())
			{
				ClearZombieCursedPlants(__instance);
			}
		}
	}

	[HarmonyPatch(typeof(Plant), "TakeDamage", new Type[]
	{
		typeof(int),
		typeof(IDamageMaker),
		typeof(DamageType),
		typeof(PlantType),
		typeof(bool)
	})]
	private static class PlantCurseTakeDamagePatch
	{
		[HarmonyPrefix]
		private static void Prefix(Plant __instance)
		{
			if (ShouldImmuneCurse(__instance))
			{
				RemovePlantCurseEffect(__instance);
			}
		}
	}

	[HarmonyPatch(typeof(Board), "Update")]
	private static class BoardUpdatePatch
	{
		[HarmonyPostfix]
		private static void Postfix()
		{
			if (!HasMachineNutOnField())
			{
				return;
			}
			try
			{
				_curseClearTimer += Time.deltaTime;
				if (_curseClearTimer < 0.5f)
				{
					return;
				}
				_curseClearTimer = 0f;
				List<Zombie> allZombies = Lawnf.GetAllZombies(false);
				if (allZombies != null)
				{
					for (int i = 0; i < allZombies.Count; i++)
					{
						ClearZombieCursedPlants(allZombies[i]);
					}
				}
				List<Plant> allPlants = Lawnf.GetAllPlants();
				if (allPlants == null)
				{
					return;
				}
				for (int j = 0; j < allPlants.Count; j++)
				{
					Plant val = allPlants[j];
					if ((UnityEngine.Object)(object)val != null && val.thePlantHealth > 0 && ShouldImmuneCurse(val))
					{
						RemovePlantCurseEffect(val);
					}
				}
			}
			catch
			{
			}
		}
	}

	private static FieldInfo _zombieCursedPlantsField;

	private static FieldInfo _superLadderLadderField;

	private static float _curseClearTimer;

	internal static bool IsOurPlant(Plant plant)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)plant != null && !plant.isCrashed)
		{
			return (int)plant.thePlantType == 5110;
		}
		return false;
	}

	internal static bool HasMachineNutOnField()
	{
		try
		{
			List<Plant> allPlants = Lawnf.GetAllPlants();
			if (allPlants == null)
			{
				return false;
			}
			foreach (Plant item in allPlants)
			{
				if (IsOurPlant(item) && item.thePlantHealth > 0)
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

	private static bool ShouldImmuneCurse(Plant plant)
	{
		if ((UnityEngine.Object)(object)plant != null && IsOurPlant(plant))
		{
			return true;
		}
		return HasMachineNutOnField();
	}

	private static void RemovePlantCurseEffect(Plant plant)
	{
		if ((UnityEngine.Object)(object)plant == null)
		{
			return;
		}
		try
		{
			if (((Entity)plant).HasBuff((EffectType)103))
			{
				((Entity)plant).RemoveBuff((EffectType)103);
			}
		}
		catch
		{
		}
	}

	private static void ClearCursedPlantsList(IList cursedPlants, Plant onlyForPlant)
	{
		if (cursedPlants == null || cursedPlants.Count == 0)
		{
			return;
		}
		if ((UnityEngine.Object)(object)onlyForPlant == null && HasMachineNutOnField())
		{
			cursedPlants.Clear();
			return;
		}
		for (int num = cursedPlants.Count - 1; num >= 0; num--)
		{
			object? obj = cursedPlants[num];
			Plant val = (Plant)((obj is Plant) ? obj : null);
			if ((UnityEngine.Object)(object)val != null && ShouldImmuneCurse(val))
			{
				cursedPlants.RemoveAt(num);
			}
		}
	}

	private static void ClearZombieCursedPlants(Zombie zombie)
	{
		if ((UnityEngine.Object)(object)zombie == null)
		{
			return;
		}
		try
		{
			if (_zombieCursedPlantsField == null)
			{
				_zombieCursedPlantsField = typeof(Zombie).GetField("cursedPlants", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			}
			if (_zombieCursedPlantsField != null)
			{
				ClearCursedPlantsList(_zombieCursedPlantsField.GetValue(zombie) as IList, null);
			}
		}
		catch
		{
		}
	}
}
