using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using UnityEngine;

namespace ObsidianFortress.BepInEx;

[HarmonyPatch(typeof(Plant), "Crashed")]
internal static class PlantCrashedPatch
{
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
	public static bool Prefix(Plant __instance, ref Zombie zombie)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)__instance == null || (UnityEngine.Object)(object)zombie == null)
		{
			return true;
		}
		if ((int)__instance.thePlantType == 2029)
		{
			return false;
		}
		if ((UnityEngine.Object)(object)Board.Instance != null)
		{
			Plant[] allPlantsOnBoard = GetAllPlantsOnBoard();
			if (allPlantsOnBoard != null && allPlantsOnBoard.Length != 0)
			{
				Plant[] array = allPlantsOnBoard;
				foreach (Plant val in array)
				{
					if (!((UnityEngine.Object)(object)val == null) && (int)val.thePlantType == 2029 && IsInProtectionRange(val, __instance) && !(((Component)(object)val).gameObject.GetComponent<ObsidianFortressComponent>() == null))
					{
						global::MengxiLib.MelonLoader.ParticleBridge.SpawnLegacy(53, ((Component)(object)__instance).transform.position, __instance.thePlantRow, true);
						return false;
					}
				}
			}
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
}
