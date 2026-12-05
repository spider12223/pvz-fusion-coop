using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace GatlingPeaPot.BepInEx;

[HarmonyPatch(typeof(CreatePlant), "CheckBox")]
internal static class GatlingPeaPotCreatePlantCheckBoxPatch
{
	[HarmonyPostfix]
	public static void Postfix(int theBoxColumn, int theBoxRow, PlantType theSeedType, ref bool __result)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Invalid comparison between Unknown and I4
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Invalid comparison between Unknown and I4
		try
		{
			List<Plant> list = Lawnf.Get1x1Plants(theBoxColumn, theBoxRow);
			if (list == null)
			{
				return;
			}
			bool flag = false;
			bool flag2 = false;
			foreach (Plant item in list)
			{
				if (!((UnityEngine.Object)(object)item == null) && !item.isCrashed)
				{
					if ((int)item.thePlantType == 5156)
					{
						flag = true;
					}
					else
					{
						flag2 = true;
					}
				}
			}
			if ((int)theSeedType == 5156)
			{
				if (flag)
				{
					__result = false;
				}
				else if (flag2)
				{
					__result = true;
				}
			}
			else if (flag && !flag2)
			{
				__result = true;
			}
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[GatlingPeaPot] CheckBox: " + ex.Message);
		}
	}
}
