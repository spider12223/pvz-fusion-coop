using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace SolarEclipseCabbage.BepInEx;

[HarmonyPatch(typeof(Solar), "Awake")]
public static class Solar_Awake_Patch
{
	[HarmonyPostfix]
	public static void Postfix(Solar __instance)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)Board.Instance == (Object)null)
		{
			return;
		}
		var enumerator = Board.Instance.boardEntity.plants.GetEnumerator();
		while (enumerator.MoveNext())
		{
			Plant current = enumerator.Current;
			if (((Object)(object)current != (Object)null && current.thePlantType == SolarEclipseCabbage.PlantID) || (Object)(object)SolarEclipse.Instance != (Object)null)
			{
				if ((Object)(object)SolarEclipse.Instance == (Object)null)
				{
					SolarEclipse component = Object.Instantiate<GameObject>(Core.SolarEclipse, new Vector3(-25f, 33f, 0f), Quaternion.identity, ((Component)((Entity)current).board).transform).GetComponent<SolarEclipse>();
					component.targetPosition = new Vector3(-9.5f, 6.5f);
				}
				Object.Destroy((Object)(object)((Component)__instance).gameObject);
				break;
			}
		}
	}
}
