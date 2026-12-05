using Il2Cpp;
using MelonLoader;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Il2CppAlmanacData;
using HarmonyLib;

namespace MengxiLib.MelonLoader.Patch;

[HarmonyPatch(typeof(AlmanacDataLoader))]
public static class AlmanacDataLoaderPatch
{
	[HarmonyPatch("LoadZombieData")]
	[HarmonyPostfix]
	public static void PostLoadZombieData()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected Obj, but got Unknown
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		foreach (KeyValuePair<ZombieType, (string, string, ZombieInfo)> item in CustomCore.ZombiesAlmanac)
		{
			if (!AlmanacDataLoader.zombieDatas.ContainsKey(item.Key))
			{
				if (item.Value.Item3 != null)
				{
					AlmanacDataLoader.zombieDatas.Add(item.Key, item.Value.Item3);
					continue;
				}
				ZombieInfo val = new ZombieInfo();
				string name = Regex.Replace(item.Value.Item1, "\\([^()]*\\)", "");
				val.name = name;
				val.info = item.Value.Item2;
				val.introduce = "";
				val.theZombieType = item.Key;
				AlmanacDataLoader.zombieDatas.Add(item.Key, val);
			}
		}
	}

	[HarmonyPatch("LoadPlantData")]
	[HarmonyPostfix]
	public static void PostLoadPlantData()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected Obj, but got Unknown
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Expected I4, but got Unknown
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		foreach (var (key, plantAlmanac2) in CustomCore.PlantsAlmanac)
		{
			if (!AlmanacDataLoader.plantDatas.TryGetValue(key, out var value) || value == null || (string.IsNullOrEmpty(value.info) && string.IsNullOrEmpty(value.introduce)))
			{
				PlantInfo val2 = new PlantInfo();
				string name = Regex.Replace(plantAlmanac2.name, "\\([^()]*\\)", "");
				val2.name = name;
				val2.info = plantAlmanac2.info;
				val2.introduce = plantAlmanac2.introduce ?? "";
				val2.seedType = (int)plantAlmanac2.plantType;
				val2.cost = plantAlmanac2.cost;
				AlmanacDataLoader.plantDatas[key] = val2;
			}
		}
	}
}
