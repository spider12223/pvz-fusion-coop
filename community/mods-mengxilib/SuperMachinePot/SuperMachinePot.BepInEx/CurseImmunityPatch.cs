using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;

namespace SuperMachinePot.BepInEx;

[HarmonyPatch]
public static class CurseImmunityPatch
{
	public static class SuperLadderZombieGetDamagePatch
	{
		private static bool Prepare()
		{
			return AccessTools.Method(typeof(Zombie), "GetDamage") != null;
		}

		[HarmonyPatch(typeof(Zombie), "GetDamage")]
		[HarmonyPrefix]
		public static bool Prefix(Zombie __instance, ref long __result)
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Invalid comparison between Unknown and I4
			try
			{
				if ((UnityEngine.Object)(object)__instance == null || (int)__instance.theZombieType != 72)
				{
					return true;
				}
				SuperLadderZombie val = ((Il2CppObjectBase)(object)__instance).TryCast<SuperLadderZombie>();
				if ((UnityEngine.Object)(object)val != null && (UnityEngine.Object)(object)val.ladder != null && ShouldImmuneCurse())
				{
					__result = 0L;
					return false;
				}
			}
			catch
			{
			}
			return true;
		}
	}

	private static FieldInfo _cachedCursedPlantsField;

	private static float _curseClearTimer;

	private const float _curseClearInterval = 1f;

	private static bool ShouldImmuneCurse(Plant targetPlant = null)
	{
		try
		{
			if ((UnityEngine.Object)(object)Board.Instance == null)
			{
				return false;
			}
			if ((UnityEngine.Object)(object)targetPlant != null)
			{
				return PlantHelper.IsPlantIn3x3RangeOf(targetPlant, 1669);
			}
			return PlantHelper.HasPlantOfType(1669);
		}
		catch
		{
			return false;
		}
	}

	[HarmonyPatch(typeof(EffectManager), "SetEffect", new Type[]
	{
		typeof(Plant),
		typeof(EffectType),
		typeof(float),
		typeof(float)
	})]
	[HarmonyPrefix]
	private static bool EffectManagerSetCursePrefix(Plant plant, EffectType effectType, ref bool __result)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Invalid comparison between Unknown and I4
		try
		{
			if ((int)effectType != 103 || (UnityEngine.Object)(object)plant == null)
			{
				return true;
			}
			if (!ShouldImmuneCurse(plant))
			{
				return true;
			}
			__result = false;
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
			return false;
		}
		catch
		{
			return true;
		}
	}

	[HarmonyPatch(typeof(Zombie), "TakeDamage")]
	[HarmonyPrefix]
	public static bool ZombieTakeDamagePrefix(Zombie __instance, DamageType theDamageType, ref int theDamage, bool fix)
	{
		try
		{
			if (ShouldImmuneCurse())
			{
				if (_cachedCursedPlantsField == null)
				{
					_cachedCursedPlantsField = typeof(Zombie).GetField("cursedPlants", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				}
				if (_cachedCursedPlantsField != null && _cachedCursedPlantsField.GetValue(__instance) is List<Plant> { Count: >0 } list)
				{
					List<Plant> list2 = new List<Plant>();
					foreach (Plant item in list)
					{
						if ((UnityEngine.Object)(object)item != null && ShouldImmuneCurse(item))
						{
							list2.Add(item);
						}
					}
					foreach (Plant item2 in list2)
					{
						list.Remove(item2);
					}
				}
			}
		}
		catch
		{
		}
		return true;
	}

	[HarmonyPatch(typeof(Board), "Update")]
	[HarmonyPostfix]
	public static void BoardUpdatePostfix()
	{
		try
		{
			if (_curseClearTimer >= 1f)
			{
				_curseClearTimer = 0f;
				if (!ShouldImmuneCurse() || !((UnityEngine.Object)(object)Board.Instance != null))
				{
					return;
				}
				try
				{
					Plant[] allPlantsSafe = PlantHelper.GetAllPlantsSafe();
					foreach (Plant val in allPlantsSafe)
					{
						if ((UnityEngine.Object)(object)val != null && val.thePlantHealth > 0 && ShouldImmuneCurse(val))
						{
							ClearPlantCurseVisual(val);
						}
					}
					return;
				}
				catch
				{
					return;
				}
			}
			_curseClearTimer += Time.deltaTime;
		}
		catch
		{
		}
	}

	private static void ClearPlantCurseVisual(Plant plant)
	{
		try
		{
			if ((UnityEngine.Object)(object)plant == null || ((Component)(object)plant).gameObject == null)
			{
				return;
			}
			Il2CppArrayBase<SpriteRenderer> componentsInChildren = ((Component)(object)plant).GetComponentsInChildren<SpriteRenderer>();
			if (componentsInChildren == null)
			{
				return;
			}
			foreach (SpriteRenderer item in componentsInChildren)
			{
				if (item != null && item.material != null)
				{
					item.color = Color.white;
				}
			}
		}
		catch
		{
		}
	}
}
