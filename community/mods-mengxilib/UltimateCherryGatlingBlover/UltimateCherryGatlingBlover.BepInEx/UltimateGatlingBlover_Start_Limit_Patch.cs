using Lawnf = Il2Cpp.Lawnf;
using Il2Cpp;
using MelonLoader;
using System;
using Il2CppCore;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace UltimateCherryGatlingBlover.BepInEx;

[HarmonyPatch(typeof(UltimateGatlingBlover), "Start")]
public static class UltimateGatlingBlover_Start_Limit_Patch
{
	private static bool isCheckingLimit;

	[HarmonyPrefix]
	public static bool Prefix(UltimateGatlingBlover __instance)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Invalid comparison between Unknown and I4
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Invalid comparison between Unknown and I4
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Invalid comparison between Unknown and I4
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)__instance == null)
		{
			return true;
		}
		PlantType thePlantType;
		try
		{
			thePlantType = ((Plant)__instance).thePlantType;
		}
		catch
		{
			return true;
		}
		if ((int)thePlantType != 1722 && (int)thePlantType != 939)
		{
			return true;
		}
		if ((int)GameAPP.theGameStatus != 0)
		{
			return true;
		}
		if (((Component)(object)__instance).transform == null)
		{
			return true;
		}
		Board board;
		try
		{
			board = ((Entity)__instance).board;
		}
		catch
		{
			return true;
		}
		if ((UnityEngine.Object)(object)board == null)
		{
			return true;
		}
		if (isCheckingLimit)
		{
			return true;
		}
		try
		{
			isCheckingLimit = true;
			int num = 0;
			int num2 = 0;
			try
			{
				List<Plant> allPlants = Lawnf.GetAllPlants();
				if (allPlants != null)
				{
					foreach (Plant item in allPlants)
					{
						if (!((UnityEngine.Object)(object)item == null) && !((UnityEngine.Object)(object)((Entity)item).board != (UnityEngine.Object)(object)board) && !((UnityEngine.Object)(object)item == (UnityEngine.Object)(object)__instance))
						{
							if ((int)item.thePlantType == 939)
							{
								num++;
							}
							else if ((int)item.thePlantType == 1722)
							{
								num2++;
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				Debug.LogError("[UltimateCherryGatlingBlover] 计算植物数量时出错: " + ex.Message);
				return true;
			}
			int num3 = num + num2;
			int num4 = board.rowNum * 2;
			if (num3 >= num4)
			{
				Vector3 vector = Vector3.zero;
				try
				{
					if (((Component)(object)__instance).transform != null)
					{
						vector = ((Component)(object)__instance).transform.position;
					}
					else if (((Component)(object)board).transform != null)
					{
						vector = ((Component)(object)board).transform.position;
					}
				}
				catch
				{
				}
				try
				{
					if ((UnityEngine.Object)(object)InGameText.Instance != null)
					{
						InGameText.Instance.ShowText("Max count limit reached", 3f, false, -400f);
					}
					if (vector != Vector3.zero)
					{
						Lawnf.SetDroppedCard(new Vector2(vector.x, vector.y), (PlantType)939, 0);
					}
					if (((Component)(object)__instance).gameObject != null)
					{
						UnityEngine.Object.Destroy(((Component)(object)__instance).gameObject);
					}
				}
				catch (Exception ex2)
				{
					Debug.LogError("[UltimateCherryGatlingBlover] 销毁植物时出错: " + ex2.Message);
				}
				return false;
			}
			try
			{
				if ((UnityEngine.Object)(object)__instance != null)
				{
					((Plant)__instance).Start();
				}
			}
			catch (Exception ex3)
			{
				Debug.LogError("[UltimateCherryGatlingBlover] 调用Plant.Start时出错: " + ex3.Message);
				return true;
			}
			return true;
		}
		finally
		{
			isCheckingLimit = false;
		}
	}
}
