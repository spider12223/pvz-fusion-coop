using Il2Cpp;
using MelonLoader;
using System;
using System.Collections;
using System.Reflection;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace SuperMachineTallNut.BepInEx;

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
			if ((int)effectType != 103)
			{
				return true;
			}
			if (!IsOurPlant(plant) && !IsIn3x3OfOurPlant(plant))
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
			if (HasOurPlantOnField())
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
			ClearZombieCursedPlants(__instance);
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
			if (IsOurPlant(__instance) || IsIn3x3OfOurPlant(__instance))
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
			if (!HasOurPlantOnField())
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
				Plant[] allPlantsSafe = PlantHelper.GetAllPlantsSafe();
				foreach (Plant val in allPlantsSafe)
				{
					if ((UnityEngine.Object)(object)val != null && val.thePlantHealth > 0 && (IsOurPlant(val) || IsIn3x3OfOurPlant(val)))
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
			return (int)plant.thePlantType == 5191;
		}
		return false;
	}

	internal static bool HasOurPlantOnField()
	{
		try
		{
			Plant[] allPlantsSafe = PlantHelper.GetAllPlantsSafe();
			foreach (Plant val in allPlantsSafe)
			{
				if (IsOurPlant(val) && val.thePlantHealth > 0)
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

	private static bool IsIn3x3OfOurPlant(Plant plant)
	{
		if ((UnityEngine.Object)(object)plant == null || (UnityEngine.Object)(object)Board.Instance == null)
		{
			return false;
		}
		try
		{
			Plant[] allPlantsSafe = PlantHelper.GetAllPlantsSafe();
			foreach (Plant val in allPlantsSafe)
			{
				if (IsOurPlant(val) && val.thePlantHealth > 0)
				{
					int num = Math.Abs(plant.thePlantColumn - val.thePlantColumn);
					int num2 = Math.Abs(plant.thePlantRow - val.thePlantRow);
					if (num <= 1 && num2 <= 1)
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

	private static void ClearCursedPlantsList(IList cursedPlants)
	{
		if (cursedPlants == null || cursedPlants.Count == 0)
		{
			return;
		}
		for (int num = cursedPlants.Count - 1; num >= 0; num--)
		{
			object? obj = cursedPlants[num];
			Plant val = (Plant)((obj is Plant) ? obj : null);
			if ((UnityEngine.Object)(object)val != null && (IsOurPlant(val) || IsIn3x3OfOurPlant(val)))
			{
				cursedPlants.RemoveAt(num);
			}
		}
	}

	private static void ClearZombieCursedPlants(Zombie zombie)
	{
		if ((UnityEngine.Object)(object)zombie == null || !HasOurPlantOnField())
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
				ClearCursedPlantsList(_zombieCursedPlantsField.GetValue(zombie) as IList);
			}
		}
		catch
		{
		}
	}
}
