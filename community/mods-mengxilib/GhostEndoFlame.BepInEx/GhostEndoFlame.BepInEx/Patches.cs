using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace GhostEndoFlame.BepInEx;

[HarmonyPatch]
public static class Patches
{
	private static bool IsGhostPlant(Plant __instance)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if ((Object)(object)__instance != null)
		{
			return (int)__instance.thePlantType == 5117;
		}
		return false;
	}

	private static bool InHalfSquare(int centerCol, int centerRow, int col, int row, int half)
	{
		if (Mathf.Abs(col - centerCol) <= half)
		{
			return Mathf.Abs(row - centerRow) <= half;
		}
		return false;
	}

	private static int GetZombieMaxHealthForAbsorb(Zombie zombie)
	{
		if ((Object)(object)zombie == null)
		{
			return 0;
		}
		int num = (int)zombie.theMaxHealth;
		if (num <= 0)
		{
			return 0;
		}
		try
		{
			Il2CppArrayBase<MonoBehaviour> components = ((Component)(object)zombie).gameObject.GetComponents<MonoBehaviour>();
			for (int i = 0; i < components.Length; i++)
			{
				MonoBehaviour monoBehaviour = components[i];
				if (!(monoBehaviour == null) && monoBehaviour.GetType().Name == "UltimateGoldJackBox")
				{
					int num2 = num - 18003;
					return (num2 > 0) ? num2 : 0;
				}
			}
		}
		catch
		{
		}
		return num;
	}

	[HarmonyPatch(typeof(EndoFlame), "FireBullets")]
	[HarmonyPrefix]
	private static bool EndoFlame_FireBullets_Prefix(EndoFlame __instance)
	{
		try
		{
			if ((Object)(object)__instance != null && IsGhostPlant((Plant)(object)__instance))
			{
				return false;
			}
		}
		catch
		{
		}
		return true;
	}

	[HarmonyPatch(typeof(EndoFlame), "OnFire")]
	[HarmonyPrefix]
	private static bool EndoFlame_OnFire_Prefix(EndoFlame __instance)
	{
		try
		{
			if ((Object)(object)__instance != null && IsGhostPlant((Plant)(object)__instance))
			{
				return false;
			}
		}
		catch
		{
		}
		return true;
	}

	[HarmonyPatch(typeof(Plant), "Start")]
	[HarmonyPostfix]
	private static void PlantStart_Postfix(Plant __instance)
	{
		try
		{
			if (IsGhostPlant(__instance) && ((Component)(object)__instance).GetComponent<GhostEndoFlameComponent>() == null)
			{
				((Component)(object)__instance).gameObject.AddComponent<GhostEndoFlameComponent>();
			}
		}
		catch
		{
		}
	}

	[HarmonyPatch(typeof(Plant), "TakeDamage")]
	[HarmonyPrefix]
	private static void PlantTakeDamage_Prefix(Plant __instance, ref int damage, DamageType damageType)
	{
		try
		{
			if (IsGhostPlant(__instance) && !__instance.isCrashed && damage > 8000)
			{
				damage = 8000;
			}
		}
		catch
		{
		}
	}

	[HarmonyPatch(typeof(Plant), "Die")]
	[HarmonyPostfix]
	private static void PlantDie_Postfix(Plant __instance, Plant.DieReason reason)
	{
		try
		{
			if ((Object)(object)Board.Instance == null || Lawnf.GetPlantCount((PlantType)5117, Board.Instance) <= 0)
			{
				return;
			}
			int thePlantColumn = __instance.thePlantColumn;
			int thePlantRow = __instance.thePlantRow;
			int thePlantMaxHealth = __instance.thePlantMaxHealth;
			if (thePlantMaxHealth <= 0)
			{
				return;
			}
			Board instance = Board.Instance;
			List<Plant> list;
			if ((Object)(object)instance == null)
			{
				list = null;
			}
			else
			{
				BoardEntity boardEntity = instance.boardEntity;
				list = ((boardEntity != null) ? boardEntity.plants : null);
			}
			List<Plant> list2 = list;
			if (list2 == null || list2.Count == 0)
			{
				return;
			}
			for (int i = 0; i < list2.Count; i++)
			{
				Plant val = list2[i];
				if (!((Object)(object)val == null) && IsGhostPlant(val) && !((Object)(object)val == (Object)(object)__instance) && InHalfSquare(thePlantColumn, thePlantRow, val.thePlantColumn, val.thePlantRow, 2))
				{
					GhostEndoFlameComponent component = ((Component)(object)val).GetComponent<GhostEndoFlameComponent>();
					if (!(component == null))
					{
						component.OnEntityDiedAbsorb80PercentBlood(((Object)(object)__instance).GetInstanceID(), thePlantMaxHealth);
					}
				}
			}
		}
		catch
		{
		}
	}

	[HarmonyPatch(typeof(EndoFlame), "DieEvent")]
	[HarmonyPrefix]
	private static bool EndoFlame_DieEvent_Prefix(EndoFlame __instance, Plant.DieReason reason = (Plant.DieReason)0)
	{
		try
		{
			if ((Object)(object)__instance != null && IsGhostPlant((Plant)(object)__instance))
			{
				return false;
			}
		}
		catch
		{
		}
		return true;
	}

	[HarmonyPatch(typeof(Zombie), "Die")]
	[HarmonyPostfix]
	private static void ZombieDie_Postfix(Zombie __instance)
	{
		try
		{
			if ((Object)(object)Board.Instance == null || (Object)(object)Mouse.Instance == null || Lawnf.GetPlantCount((PlantType)5117, Board.Instance) <= 0)
			{
				return;
			}
			Vector3 position = ((Component)(object)__instance).transform.position;
			int columnFromX = Mouse.Instance.GetColumnFromX(position.x);
			int rowFromY = Mouse.Instance.GetRowFromY(position.x, position.y);
			_ = __instance.theHealth;
			int zombieMaxHealthForAbsorb = GetZombieMaxHealthForAbsorb(__instance);
			if (zombieMaxHealthForAbsorb <= 0)
			{
				return;
			}
			Board instance = Board.Instance;
			List<Plant> list;
			if ((Object)(object)instance == null)
			{
				list = null;
			}
			else
			{
				BoardEntity boardEntity = instance.boardEntity;
				list = ((boardEntity != null) ? boardEntity.plants : null);
			}
			List<Plant> list2 = list;
			if (list2 == null || list2.Count == 0)
			{
				return;
			}
			for (int i = 0; i < list2.Count; i++)
			{
				Plant val = list2[i];
				if (!((Object)(object)val == null) && IsGhostPlant(val) && InHalfSquare(columnFromX, rowFromY, val.thePlantColumn, val.thePlantRow, 2))
				{
					GhostEndoFlameComponent component = ((Component)(object)val).GetComponent<GhostEndoFlameComponent>();
					if (!(component == null))
					{
						component.OnEntityDiedAbsorb80PercentBlood(((Object)(object)__instance).GetInstanceID(), zombieMaxHealthForAbsorb);
					}
				}
			}
		}
		catch
		{
		}
	}
}
