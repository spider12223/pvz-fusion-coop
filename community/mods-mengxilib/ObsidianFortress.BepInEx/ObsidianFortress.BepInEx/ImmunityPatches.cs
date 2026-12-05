using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace ObsidianFortress.BepInEx;

[HarmonyPatch]
public static class ImmunityPatches
{
	[HarmonyPatch(typeof(Pickaxe_a), "ZombieUpdate")]
	public class Pickaxe_aZombieUpdatePatch
	{
		[HarmonyPrefix]
		public static bool Prefix(Pickaxe_a __instance)
		{
			try
			{
				if ((((UnityEngine.Object)(object)__instance != null) ? ((Zombie)__instance).theAttackTarget : null) != null)
				{
					Plant val = ((Il2CppObjectBase)(object)((Zombie)__instance).theAttackTarget).TryCast<Plant>();
					if ((UnityEngine.Object)(object)val != null && IsObsidianFortress(val))
					{
						return false;
					}
				}
			}
			catch (Exception ex)
			{
				Debug.LogError("[黑曜石堡垒] Pickaxe_a补丁错误：" + ex.Message);
			}
			return true;
		}
	}

	[HarmonyPatch(typeof(PickaxeZombie), "ZombieUpdate")]
	public class PickaxeZombieZombieUpdatePatch
	{
		[HarmonyPrefix]
		public static bool Prefix(PickaxeZombie __instance)
		{
			try
			{
				if ((((UnityEngine.Object)(object)__instance != null) ? ((Zombie)__instance).theAttackTarget : null) != null)
				{
					Plant val = ((Il2CppObjectBase)(object)((Zombie)__instance).theAttackTarget).TryCast<Plant>();
					if ((UnityEngine.Object)(object)val != null && IsObsidianFortress(val))
					{
						return false;
					}
				}
			}
			catch (Exception ex)
			{
				Debug.LogError("[黑曜石堡垒] PickaxeZombie补丁错误：" + ex.Message);
			}
			return true;
		}
	}

	private static bool IsObsidianFortress(Plant plant)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)plant == null)
		{
			return false;
		}
		try
		{
			if (((Component)(object)plant).gameObject != null && ((Component)(object)plant).gameObject.tag == "Preview")
			{
				return false;
			}
			PlantType thePlantType;
			try
			{
				thePlantType = plant.thePlantType;
			}
			catch
			{
				return false;
			}
			return (int)thePlantType == 2029;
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
			if (!IsObsidianFortress(plant))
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

	[HarmonyPatch(typeof(Board), "Update")]
	[HarmonyPostfix]
	public static void BoardUpdatePostfix()
	{
		try
		{
			if ((UnityEngine.Object)(object)Board.Instance == null)
			{
				return;
			}
			List<Plant> allPlants = Lawnf.GetAllPlants();
			if (allPlants == null)
			{
				return;
			}
			foreach (Plant item in allPlants)
			{
				if ((UnityEngine.Object)(object)item != null && IsObsidianFortress(item) && item.thePlantHealth > 0)
				{
					ClearPlantCurseVisual(item);
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[黑曜石堡垒] 清除诅咒视觉效果错误：" + ex.Message);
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
					Material material = item.material;
					if (material.shader != null)
					{
						material.HasProperty("_Color");
					}
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[黑曜石堡垒] 清除诅咒视觉效果失败：" + ex.Message);
		}
	}
}
