using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using UnityEngine;

namespace ObsidianFortress.BepInEx;

[HarmonyPatch(typeof(Plant), "TakeDamage")]
public static class AdjacentPlantProtectionPatch
{
	private static bool isProcessingProtection;

	private static Plant[] GetAllPlantsOnBoard()
	{
		if ((UnityEngine.Object)(object)Board.Instance == null)
		{
			return Array.Empty<Plant>();
		}
		try
		{
			return ((Component)(object)Board.Instance).GetComponentsInChildren<Plant>();
		}
		catch
		{
			return Array.Empty<Plant>();
		}
	}

	[HarmonyPrefix]
	public static bool PreTakeDamage(Plant __instance, ref int damage)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Invalid comparison between Unknown and I4
		if (isProcessingProtection)
		{
			return true;
		}
		if ((int)__instance.thePlantType == 2029)
		{
			return true;
		}
		if ((UnityEngine.Object)(object)Board.Instance == null)
		{
			return true;
		}
		Plant[] allPlantsOnBoard = GetAllPlantsOnBoard();
		if (allPlantsOnBoard == null || allPlantsOnBoard.Length == 0)
		{
			return true;
		}
		Plant[] array = allPlantsOnBoard;
		foreach (Plant val in array)
		{
			if ((UnityEngine.Object)(object)val == null || (int)val.thePlantType != 2029 || !IsInProtectionRange(val, __instance) || ((Component)(object)val).gameObject.GetComponent<ObsidianFortressComponent>() == null)
			{
				continue;
			}
			isProcessingProtection = true;
			try
			{
				int num = Mathf.RoundToInt((float)damage * 0.100000024f);
				if (num > 500)
				{
					num = 500;
				}
				((Entity)val).TakeDamage(num, (IDamageMaker)null, (DamageType)0, (PlantType)(-1), false);
				damage = 0;
				global::MengxiLib.MelonLoader.ParticleBridge.SpawnLegacy(53, ((Component)(object)__instance).transform.position, __instance.thePlantRow, true);
			}
			finally
			{
				isProcessingProtection = false;
			}
			return false;
		}
		return true;
	}

	private static bool IsInProtectionRange(Plant protector, Plant target)
	{
		if (protector.thePlantRow != target.thePlantRow)
		{
			return false;
		}
		int thePlantColumn = protector.thePlantColumn;
		int num = target.thePlantColumn - thePlantColumn;
		if (num != 2)
		{
			return num == -1;
		}
		return true;
	}

	private static bool HasWordEntry17(Plant plant)
	{
		return true;
	}
}
