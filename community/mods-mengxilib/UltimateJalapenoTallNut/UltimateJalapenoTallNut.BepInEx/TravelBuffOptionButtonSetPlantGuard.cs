using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using MengxiLib.MelonLoader;

namespace UltimateJalapenoTallNut.BepInEx;

[HarmonyPatch(typeof(TravelBuffOptionButton), "SetPlant", new System.Type[] { })]
internal static class TravelBuffOptionButtonSetPlantGuard
{
	[HarmonyPrefix]
	internal static bool Prefix(TravelBuffOptionButton __instance)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Invalid comparison between Unknown and I4
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			Il2CppSystem.Object buff = __instance.buff;
			if (buff == null)
			{
				return true;
			}
			List<PlantType> allStrongUltimtePlant = TravelDictionary.allStrongUltimtePlant;
			if (allStrongUltimtePlant == null)
			{
				return true;
			}
			int count = allStrongUltimtePlant.Count;
			if (count <= 0)
			{
				return false;
			}
			var (val, num) = TravelExtensions.GetTypeAndID(buff);
			int num2;
			if ((int)val == 2)
			{
				num2 = num / 2;
			}
			else
			{
				if ((int)val != 0)
				{
					return true;
				}
				num2 = num;
			}
			if (num2 < 0 || num2 >= count)
			{
				return false;
			}
			return true;
		}
		catch
		{
			return true;
		}
	}
}
