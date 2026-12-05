using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace IceDoublePuff.BepInEx;

[HarmonyPatch(typeof(CreatePlant), "CheckBox")]
public static class CreatePlant_CheckBox_Patch
{
	[HarmonyPostfix]
	public static void Postfix(int theBoxColumn, int theBoxRow, PlantType theSeedType, ref bool __result)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		if ((int)theSeedType != IceDoublePuff.PlantID && (int)theSeedType != IceSplitPuff.PlantID)
		{
			return;
		}
		try
		{
			List<Plant> list = Lawnf.Get1x1Plants(theBoxColumn, theBoxRow);
			if (list == null)
			{
				return;
			}
			int num = 0;
			foreach (Plant item in list)
			{
				if ((UnityEngine.Object)(object)item != null && CustomCore.TypeMgrExtra.IsPuff.Contains(item.thePlantType))
				{
					num++;
				}
			}
			if (num < 3)
			{
				__result = true;
			}
		}
		catch (Exception ex)
		{
			Core instance = Core.Instance;
			if (instance != null)
			{
				ManualLogSource log = instance.Log;
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(32, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[IceDoublePuff] CheckBox补丁执行失败: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}
}
