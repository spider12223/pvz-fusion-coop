using Il2Cpp;
using MelonLoader;
using System.Collections.Generic;
using System.Linq;
using CustomizeLib.MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace UltimateCornFume.BepInEx;

[HarmonyPatch(typeof(CreatePlant))]
public static class CreatePlantPatch
{
	[HarmonyPatch("CheckBox")]
	[HarmonyPrefix]
	public static bool PreCheckBox(CreatePlant __instance, int theBoxColumn, int theBoxRow, PlantType theSeedType, ref bool __result)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected I4, but got Unknown
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Invalid comparison between Unknown and I4
		BoxType boxType = __instance.board.GetBoxType(theBoxColumn, theBoxRow);
		bool flag;
		switch ((int)boxType - 1)
		{
		case 0:
		case 2:
		case 4:
			flag = true;
			break;
		default:
			flag = false;
			break;
		}
		if (flag && (int)theSeedType == 17)
		{
			List<Plant> source = Il2CppExtensions.ToSystemList<Plant>(Lawnf.Get1x1Plants(theBoxColumn, theBoxRow));
			if (source.Any((Plant p) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				//IL_000b: Unknown result type (might be due to invalid IL or missing references)
				return p.thePlantType == ((ID)(UltimateCornFume.PlantID));
			}))
			{
				__result = false;
				return false;
			}
		}
		return true;
	}

	[HarmonyPatch("MixFail")]
	[HarmonyPrefix]
	public static bool PreMixFail(CreatePlant __instance, int theBoxColumn, int theBoxRow, PlantType newPlantType, ref bool __result)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected I4, but got Unknown
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Invalid comparison between Unknown and I4
		BoxType boxType = __instance.board.GetBoxType(theBoxColumn, theBoxRow);
		bool flag;
		switch ((int)boxType - 1)
		{
		case 0:
		case 2:
		case 4:
			flag = true;
			break;
		default:
			flag = false;
			break;
		}
		if (flag && (int)newPlantType == 970)
		{
			List<Plant> source = Il2CppExtensions.ToSystemList<Plant>(Lawnf.Get1x1Plants(theBoxColumn, theBoxRow));
			if (source.Any((Plant p) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				//IL_000b: Unknown result type (might be due to invalid IL or missing references)
				return p.thePlantType == ((ID)(UltimateCornFume.PlantID));
			}))
			{
				__result = false;
				return false;
			}
		}
		return true;
	}

	[HarmonyPatch("CheckMix")]
	[HarmonyPostfix]
	public static void PostCheckMix(CreatePlant __instance, int theColumn, int theRow, ref Plant __result)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected I4, but got Unknown
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Invalid comparison between Unknown and I4
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Invalid comparison between Unknown and I4
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Invalid comparison between Unknown and I4
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		if (!CoreTools.IsObjExist((Component)(object)__result))
		{
			return;
		}
		BoxType boxType = __instance.board.GetBoxType(theColumn, theRow);
		bool flag;
		switch ((int)boxType - 1)
		{
		case 0:
		case 2:
		case 4:
			flag = true;
			break;
		default:
			flag = false;
			break;
		}
		if (!flag || (int)__result.thePlantType != 970)
		{
			return;
		}
		(PlantType, PlantType) tuple = (__result.firstParent, __result.secondParent);
		(PlantType, PlantType) tuple2 = tuple;
		PlantType val = ((ID)(UltimateCornFume.PlantID));
		if (tuple2.Item1 != val || (int)tuple2.Item2 != 17)
		{
			tuple2 = tuple;
			val = ((ID)(UltimateCornFume.PlantID));
			if ((int)tuple2.Item1 != 17 || tuple2.Item2 != val)
			{
				return;
			}
		}
		__result.Die((Plant.DieReason)0);
	}
}
