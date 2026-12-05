using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using Il2CppSystem;

namespace MengxiLib.MelonLoader.Patch;

[HarmonyPatch(typeof(TravelBuffOptionButton))]
public static class TravelBuffOptionButtonPatch
{
	[HarmonyPatch("SetBuff")]
	[HarmonyPrefix]
	public static void PreSetBuff(TravelBuffOptionButton __instance, Il2CppSystem.Object buff)
	{
		__instance.GeneralSet(buff);
	}

	[HarmonyPatch("SetPlant", new System.Type[] { })]
	[HarmonyPostfix]
	public static void PostSetPlant(TravelBuffOptionButton __instance)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Invalid comparison between Unknown and I4
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Invalid comparison between Unknown and I4
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		(BuffType, int) tuple = __instance.TryGetTypeAndID();
		BuffType item = tuple.Item1;
		int buffIndex = tuple.Item2;
		List<KeyValuePair<int, (PlantType, string, int)>> list = CustomCore.CustomUltimateBuffs.Where((KeyValuePair<int, (PlantType, string, int)> kvp) => kvp.Key == buffIndex).ToList();
		if ((int)item != 2 || list.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<int, (PlantType, string, int)> item2 in list)
		{
			if ((int)item2.Value.Item1 == -1)
			{
				__instance.SetPlant((PlantType)254);
			}
			else
			{
				__instance.SetPlant(item2.Value.Item1);
			}
		}
	}
}
