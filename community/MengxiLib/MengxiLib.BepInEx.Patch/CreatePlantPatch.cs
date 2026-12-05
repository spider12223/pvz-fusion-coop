using Lawnf = Il2Cpp.Lawnf;
using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Linq;
using Il2CppCore;
using HarmonyLib;
using Il2CppPlaceRule;
using UnityEngine;

namespace MengxiLib.MelonLoader.Patch;

[HarmonyPatch(typeof(CreatePlant))]
public static class CreatePlantPatch
{
	[HarmonyPatch(typeof(CreatePlant), "MixBombCheck")]
	internal static class MixBombCheckPatch
	{
		[HarmonyPrepare]
		private static bool Prepare()
		{
			return AccessTools.Method(typeof(CreatePlant), "MixBombCheck", new Type[2]
			{
				typeof(int),
				typeof(int)
			}) != null;
		}

		[HarmonyPrefix]
		public static bool Prefix(ref int theBoxColumn, ref int theBoxRow, ref bool __result)
		{
			foreach (Plant plant in Lawnf.Get1x1Plants(theBoxColumn, theBoxRow).ToArray().ToList())
			{
				if (!((UnityEngine.Object)(object)plant == null) && CustomCore.CustomMixBombFusions.Any((KeyValuePair<(PlantType, PlantType, PlantType), (List<Action<Plant, Plant, Plant>>, List<Action<Plant, Plant, Plant>>)> kvp) =>
				{
					//IL_0007: Unknown result type (might be due to invalid IL or missing references)
					//IL_0012: Unknown result type (might be due to invalid IL or missing references)
					return kvp.Key.Item2 == plant.thePlantType;
				}))
				{
					__result = true;
					return false;
				}
			}
			return true;
		}
	}

	[HarmonyPatch("PlaceRule.MixBombRule", "Check")]
	internal static class MixBombRulePatch
	{
		[HarmonyPrepare]
		private static bool Prepare()
		{
			return AccessTools.TypeByName("PlaceRule.MixBombRule") != null;
		}

		[HarmonyPostfix]
		public static void Postfix(BoardGrid grid, ref bool __result)
		{
			if (__result || grid == null || CustomCore.CustomMixBombFusions.Count == 0)
			{
				return;
			}
			foreach (Plant plant in Lawnf.Get1x1Plants(grid.theColumn, grid.theRow).ToArray().ToList())
			{
				if (!((UnityEngine.Object)(object)plant == null) && CustomCore.CustomMixBombFusions.Any((KeyValuePair<(PlantType, PlantType, PlantType), (List<Action<Plant, Plant, Plant>>, List<Action<Plant, Plant, Plant>>)> kvp) =>
				{
					//IL_0007: Unknown result type (might be due to invalid IL or missing references)
					//IL_0012: Unknown result type (might be due to invalid IL or missing references)
					return kvp.Key.Item2 == plant.thePlantType;
				}))
				{
					__result = true;
					break;
				}
			}
		}
	}

	[HarmonyPatch(typeof(TypeConfiguration), "GetLayer")]
	internal static class TypeConfigurationLayerPatch
	{
		[HarmonyPostfix]
		public static void Postfix(ref PlantType type, ref Layer __result)
		{
			if ((int)__result != 0 || !CustomCore.CustomPlantTypes.Contains(type))
			{
				return;
			}
			try
			{
				if (TypeMgr.FlyingPlants(type))
				{
					__result = (Layer)4;
				}
				else if (TypeMgr.IsPot(type))
				{
					__result = (Layer)3;
				}
				else if (TypeMgr.IsPumpkin(type))
				{
					__result = (Layer)2;
				}
			}
			catch (Exception ex)
			{
				CustomCore.CLogger?.LogWarning("[放置层级兜底] TypeConfiguration.GetLayer 兜底失败：" + ex.Message);
			}
		}
	}

	[HarmonyPatch("SetPlant")]
	[HarmonyPostfix]
	public static void Postfix_SetPlant(CreatePlant __instance, ref int newColumn, ref int newRow, ref Plant __result)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)__result != null && ((Component)(object)__result).TryGetComponent(out Plant component) && CustomCore.CustomPlantTypes.Contains(component.thePlantType))
		{
			TypeMgr.GetPlantTag(component);
		}
	}

	[HarmonyPatch("Lim")]
	[HarmonyPostfix]
	public static void PostLim(CreatePlant __instance, ref PlantType theSeedType, ref bool __result)
	{
		if (CustomCore.CustomBanMix.ContainsKey(theSeedType) && CustomCore.CustomBanMix[theSeedType].Item1 != null)
		{
			if (CustomCore.CustomBanMix[theSeedType].Item1())
			{
				CustomCore.CustomBanMix[theSeedType].Item2?.Invoke();
				return;
			}
			__result = true;
			InGameTextPatch.disable = true;
			CustomCore.CustomBanMix[theSeedType].Item3?.Invoke();
		}
	}

	[HarmonyPatch("LimTravel")]
	[HarmonyPostfix]
	public static void Postfix_LimTravel(CreatePlant __instance, ref PlantType theSeedType, ref bool __result)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		if ((UnityEngine.Object)(object)TravelMgr.Instance != null && Board.Instance.boardTag.isTravel)
		{
			flag = true;
		}
		if (__instance.board.boardTag.enableAllTravelPlant || __instance.board.boardTag.enableTravelPlant || __instance.board.boardTag.isTravel)
		{
			flag = true;
		}
		if (CustomCore.CustomUltimatePlants.Contains(theSeedType) && !flag)
		{
			__result = true;
			InGameText.Instance.ShowText("该配方仅旅行生存系列或深渊可用", 3f, false, -400f);
		}
		if (CustomCore.CustomStrongUltimatePlants.ContainsKey(theSeedType))
		{
			if ((UnityEngine.Object)(object)__instance.board == null)
			{
				__result = false;
			}
			else if (!__instance.board.boardTag.enableAllTravelPlant && !__instance.board.boardTag.enableTravelPlant && !__instance.board.boardTag.isSuperRandom && !__instance.board.boardTag.isUltimateSuperRandom)
			{
				__result = true;
				InGameText.Instance.ShowText("该配方仅旅行模式或深渊可用", 4f, false, -400f);
			}
			else if ((UnityEngine.Object)(object)TravelMgr.Instance == null)
			{
				__result = false;
			}
			else if (TravelMgr.Instance.data.unlockedPlants.Contains((TravelUnlocks)CustomCore.CustomStrongUltimatePlants[theSeedType]) || __instance.board.boardTag.enableAllTravelPlant || __instance.board.boardTag.isSuperRandom || __instance.board.boardTag.isUltimateSuperRandom)
			{
				__result = false;
			}
			else
			{
				__result = true;
				InGameText.Instance.ShowText("该配方需要抽取", 4f, false, -400f);
			}
		}
	}
}
