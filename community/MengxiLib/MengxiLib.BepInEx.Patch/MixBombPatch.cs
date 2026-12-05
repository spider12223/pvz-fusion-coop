using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using UnityEngine;

namespace MengxiLib.MelonLoader.Patch;

[HarmonyPatch(typeof(MixBomb), "AttributeEvent")]
public static class MixBombPatch
{
	[HarmonyPrefix]
	public static bool Prefix(MixBomb __instance)
	{
		bool flag = false;
		if ((UnityEngine.Object)(object)__instance != null)
		{
			List<Plant> list = Lawnf.Get1x1Plants(((Plant)__instance).thePlantColumn, ((Plant)__instance).thePlantRow).ToArray().ToList();
			if (list == null)
			{
				return true;
			}
			foreach (Plant plant in list)
			{
				if (!((UnityEngine.Object)(object)plant != null) || !CustomCore.CustomMixBombFusions.Keys.Any(((PlantType, PlantType, PlantType) k) =>
				{
					//IL_0001: Unknown result type (might be due to invalid IL or missing references)
					//IL_000c: Unknown result type (might be due to invalid IL or missing references)
					return k.Item2 == plant.thePlantType;
				}))
				{
					continue;
				}
				List<(PlantType, PlantType, PlantType)> list2 = (from kvp in CustomCore.CustomMixBombFusions.Where((KeyValuePair<(PlantType, PlantType, PlantType), (List<Action<Plant, Plant, Plant>>, List<Action<Plant, Plant, Plant>>)> kvp) =>
					{
						//IL_0007: Unknown result type (might be due to invalid IL or missing references)
						//IL_0012: Unknown result type (might be due to invalid IL or missing references)
						return kvp.Key.Item2 == plant.thePlantType;
					})
					select kvp.Key).ToList();
				List<Plant> source = Lawnf.Get1x1Plants(((Plant)__instance).thePlantColumn - 1, ((Plant)__instance).thePlantRow).ToArray().ToList();
				List<Plant> source2 = Lawnf.Get1x1Plants(((Plant)__instance).thePlantColumn + 1, ((Plant)__instance).thePlantRow).ToArray().ToList();
				foreach (var fusion in list2)
				{
					Plant val = source.FirstOrDefault((Plant p) =>
					{
						//IL_0001: Unknown result type (might be due to invalid IL or missing references)
						//IL_000c: Unknown result type (might be due to invalid IL or missing references)
						return p.thePlantType == fusion.Item1;
					});
					Plant val2 = source2.FirstOrDefault((Plant p) =>
					{
						//IL_0001: Unknown result type (might be due to invalid IL or missing references)
						//IL_000c: Unknown result type (might be due to invalid IL or missing references)
						return p.thePlantType == fusion.Item3;
					});
					if ((UnityEngine.Object)(object)val == null || (UnityEngine.Object)(object)val2 == null)
					{
						CustomCore.CustomMixBombFusions[fusion].Item2[UnityEngine.Random.Range(0, CustomCore.CustomMixBombFusions[fusion].Item2.Count)](val, plant, val2);
					}
					else if (source.Any((Plant p) =>
					{
						//IL_0001: Unknown result type (might be due to invalid IL or missing references)
						//IL_000c: Unknown result type (might be due to invalid IL or missing references)
						return p.thePlantType == fusion.Item1;
					}) && source2.Any((Plant p) =>
					{
						//IL_0001: Unknown result type (might be due to invalid IL or missing references)
						//IL_000c: Unknown result type (might be due to invalid IL or missing references)
						return p.thePlantType == fusion.Item3;
					}))
					{
						CustomCore.CustomMixBombFusions[fusion].Item1[UnityEngine.Random.Range(0, CustomCore.CustomMixBombFusions[fusion].Item1.Count)](val, plant, val2);
						flag = true;
					}
					else
					{
						CustomCore.CustomMixBombFusions[fusion].Item2[UnityEngine.Random.Range(0, CustomCore.CustomMixBombFusions[fusion].Item2.Count)](val, plant, val2);
					}
				}
			}
		}
		if (((UnityEngine.Object)(object)__instance != null) & flag)
		{
			((Plant)__instance).Die((Plant.DieReason)0);
		}
		if (flag)
		{
			return false;
		}
		return true;
	}
}
