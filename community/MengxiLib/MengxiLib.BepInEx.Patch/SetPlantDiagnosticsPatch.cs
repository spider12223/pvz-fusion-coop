using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using HarmonyLib;

namespace MengxiLib.MelonLoader.Patch;

[HarmonyPatch(typeof(CreatePlant), "SetPlant")]
internal static class SetPlantDiagnosticsPatch
{
	[HarmonyPrefix]
	private static void Prefix(CreatePlant __instance, int newColumn, int newRow, PlantType theSeedType)
	{
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Expected I4, but got Unknown
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		if (!SetPlant405Compat.DiagEnabled)
		{
			return;
		}
		try
		{
			List<string> list = new List<string>(4);
			if (__instance == null)
			{
				list.Add("__instance==null");
			}
			else if (__instance.board == null)
			{
				list.Add("CreatePlant.board==null");
			}
			ResourcesManager resourcesManager = GameAPP.resourcesManager;
			if (resourcesManager == null)
			{
				list.Add("GameAPP.resourcesManager==null");
			}
			else if (resourcesManager.plantPrefabs == null)
			{
				list.Add("resourcesManager.plantPrefabs==null");
			}
			else if (!resourcesManager.plantPrefabs.ContainsKey(theSeedType))
			{
				list.Add("plantPrefabs 缺该 PlantType");
			}
			if (Board.Instance == null)
			{
				list.Add("Board.Instance==null");
			}
			else
			{
				if (Board.Instance.gridSystem == null)
				{
					list.Add("Board.gridSystem==null");
				}
				if (Board.Instance.boardEntity == null)
				{
					list.Add("Board.boardEntity==null");
				}
			}
			if (GameAPP.config == null)
			{
				list.Add("GameAPP.config==null");
			}
			try
			{
				if (PlantDataManager.GetPlantData(theSeedType) == null)
				{
					list.Add("GetPlantData 返回 null（★ native 会直接解引用它）");
				}
			}
			catch (Exception ex)
			{
				list.Add("GetPlantData 直接抛出 " + ex.GetType().Name + "（★ 另一条分支，兜底补数据救不了）");
			}
			if (list.Count > 0)
			{
				SetPlant405Compat.ReportOnce($"setplant:{theSeedType}", $"theSeedType={theSeedType}({(int)theSeedType}) 列={newColumn} 行={newRow} theBoardType={GameAPP.theBoardType} 是梦汐植物={CustomCore.CustomPlantTypes.Contains(theSeedType)} → 可疑项：{string.Join(" | ", list)}");
			}
		}
		catch (Exception ex2)
		{
			SetPlant405Compat.ReportOnce("diag-ex", "诊断前缀自身抛出：" + ex2.GetType().Name + " " + ex2.Message);
		}
	}
}
