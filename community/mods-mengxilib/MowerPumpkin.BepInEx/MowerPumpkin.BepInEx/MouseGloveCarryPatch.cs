using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace MowerPumpkin.BepInEx;

[HarmonyPatch(typeof(Mouse), "TryToSetPlantByGlove")]
internal static class MouseGloveCarryPatch
{
	private static readonly System.Collections.Generic.List<Plant> Carried = new System.Collections.Generic.List<Plant>();

	private static Plant _shell;

	private static bool _active;

	private static int _destColumn;

	private static int _destRow;

	[HarmonyPrefix]
	public static void Prefix(Mouse __instance)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Invalid comparison between Unknown and I4
		Carried.Clear();
		_shell = null;
		_active = false;
		try
		{
			if ((UnityEngine.Object)(object)__instance == null)
			{
				return;
			}
			Plant thePlantOnGlove = __instance.thePlantOnGlove;
			if ((UnityEngine.Object)(object)thePlantOnGlove == null || (int)thePlantOnGlove.thePlantType != 8001)
			{
				return;
			}
			Board instance = Board.Instance;
			if ((UnityEngine.Object)(object)instance == null)
			{
				return;
			}
			int thePlantColumn = thePlantOnGlove.thePlantColumn;
			int thePlantRow = thePlantOnGlove.thePlantRow;
			int theMouseColumn = __instance.theMouseColumn;
			int theMouseRow = __instance.theMouseRow;
			if (theMouseColumn < 0 || theMouseRow < 0 || theMouseColumn >= instance.columnNum || theMouseRow >= instance.rowNum || (theMouseColumn == thePlantColumn && theMouseRow == thePlantRow))
			{
				return;
			}
			Il2CppSystem.Collections.Generic.List<Plant> list = Lawnf.Get1x1Plants(thePlantColumn, thePlantRow);
			if (list == null)
			{
				return;
			}
			foreach (Plant item in list)
			{
				if (!((UnityEngine.Object)(object)item == null) && !((UnityEngine.Object)(object)item == (UnityEngine.Object)(object)thePlantOnGlove) && MowerPumpkinUtil.IsCarryable(item))
				{
					Carried.Add(item);
				}
			}
			if (Carried.Count != 0)
			{
				_destColumn = theMouseColumn;
				_destRow = theMouseRow;
				_shell = thePlantOnGlove;
				_active = true;
			}
		}
		catch (Exception ex)
		{
			Carried.Clear();
			_shell = null;
			_active = false;
			ManualLogSource pluginLog = Core.PluginLog;
			if (pluginLog != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(24, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[小推车保护壳] 手套携带 Prefix 异常：");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLog.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	[HarmonyPostfix]
	public static void Postfix(Mouse __instance)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		if (!_active || Carried.Count == 0 || (UnityEngine.Object)(object)_shell == null)
		{
			Reset();
			return;
		}
		bool isEnabled = true;
		try
		{
			if ((UnityEngine.Object)(object)__instance == null || (UnityEngine.Object)(object)__instance.thePlantOnGlove != null || !ShellLandedAt(_destColumn, _destRow))
			{
				return;
			}
			foreach (Plant item in Carried)
			{
				if (!MowerPumpkinUtil.IsCarryable(item))
				{
					continue;
				}
				PlantType thePlantType = item.thePlantType;
				MowerPumpkinUtil.PlantSnapshot snap = MowerPumpkinUtil.Capture(item);
				try
				{
					item.Die((Plant.DieReason)2);
				}
				catch (Exception ex)
				{
					ManualLogSource pluginLog = Core.PluginLog;
					if (pluginLog != null)
					{
						BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(18, 1, ref isEnabled);
						if (isEnabled)
						{
							bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[小推车保护壳] 携带植物清除失败：");
							bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
						}
						pluginLog.LogError(bepInExErrorLogInterpolatedStringHandler);
					}
					continue;
				}
				Plant val = null;
				try
				{
					if ((UnityEngine.Object)(object)CreatePlant.Instance != null)
					{
						val = CreatePlant.Instance.SetPlant(_destColumn, _destRow, thePlantType, (Plant)null, default(Vector2), true, true, (Plant)null);
					}
				}
				catch (Exception ex2)
				{
					ManualLogSource pluginLog = Core.PluginLog;
					if (pluginLog != null)
					{
						BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(18, 1, ref isEnabled);
						if (isEnabled)
						{
							bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[小推车保护壳] 携带植物放置失败：");
							bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex2.Message);
						}
						pluginLog.LogError(bepInExErrorLogInterpolatedStringHandler);
					}
				}
				if ((UnityEngine.Object)(object)val != null)
				{
					MowerPumpkinUtil.Restore(val, snap);
				}
			}
		}
		catch (Exception ex3)
		{
			ManualLogSource pluginLog = Core.PluginLog;
			if (pluginLog != null)
			{
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(25, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[小推车保护壳] 手套携带 Postfix 异常：");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex3.Message);
				}
				pluginLog.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
		finally
		{
			Reset();
		}
	}

	private static void Reset()
	{
		Carried.Clear();
		_shell = null;
		_active = false;
	}

	private static bool ShellLandedAt(int column, int row)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Invalid comparison between Unknown and I4
		try
		{
			Il2CppSystem.Collections.Generic.List<Plant> list = Lawnf.Get1x1Plants(column, row);
			if (list == null)
			{
				return false;
			}
			foreach (Plant item in list)
			{
				if (!((UnityEngine.Object)(object)item == null) && (int)item.thePlantType == 8001 && ((Il2CppObjectBase)(object)item).Pointer == ((Il2CppObjectBase)(object)_shell).Pointer)
				{
					return true;
				}
			}
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLog = Core.PluginLog;
			if (pluginLog != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(17, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[小推车保护壳] 目标格校验异常：");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLog.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
		return false;
	}
}
