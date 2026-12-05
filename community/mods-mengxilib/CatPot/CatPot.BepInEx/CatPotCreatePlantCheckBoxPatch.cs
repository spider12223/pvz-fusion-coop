using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace CatPot.BepInEx;

[HarmonyPatch(typeof(CreatePlant), "CheckBox")]
internal static class CatPotCreatePlantCheckBoxPatch
{
	[HarmonyPostfix]
	public static void Postfix(int theBoxColumn, int theBoxRow, PlantType theSeedType, ref bool __result)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Invalid comparison between Unknown and I4
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Invalid comparison between Unknown and I4
		try
		{
			List<Plant> list = Lawnf.Get1x1Plants(theBoxColumn, theBoxRow);
			if (list == null)
			{
				return;
			}
			bool flag = false;
			bool flag2 = false;
			for (int i = 0; i < list.Count; i++)
			{
				Plant val = list[i];
				if (!((UnityEngine.Object)(object)val == null) && !val.isCrashed)
				{
					if ((int)val.thePlantType == 5145)
					{
						flag = true;
					}
					else
					{
						flag2 = true;
					}
				}
			}
			if ((int)theSeedType == 5145)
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
			Debug.LogWarning("[CatPot] CheckBox: " + ex.Message);
		}
	}
}
