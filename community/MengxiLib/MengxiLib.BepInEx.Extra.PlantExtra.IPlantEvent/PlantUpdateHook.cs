using Il2Cpp;
using MelonLoader;
using System;
using System.Runtime.InteropServices;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using MengxiLib.MelonLoader.Hook;
using UnityEngine;

namespace MengxiLib.MelonLoader.Extra.PlantExtra.IPlantEvent;

public class PlantUpdateHook
{
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate void PlantUpdate(IntPtr @this, IntPtr method);

	private static PlantUpdate Original;

	public static void ApplyHook()
	{
		LibNativeHook.CreateAndApply<PlantUpdate>(LibNativeHook.GetAndInitMethodAddr(typeof(Plant), "Update"), OnPlantUpdate, out Original, "Plant.Update（每帧回调驱动）", "Plant.Update");
	}

	public static void OnPlantUpdate(IntPtr @this, IntPtr method)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected Obj, but got Unknown
		if (Original == null)
		{
			return;
		}
		Plant self = new Plant(@this);
		bool isEnabled = true;
		try
		{
			PlantEvent.OnUpdate((Component)(object)self, TriggerType.Pre);
		}
		catch (Exception t)
		{
			ManualLogSource cLogger = CustomCore.CLogger;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(33, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[IPlantEvent] OnUpdate(Pre) 抛出异常：");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(t);
			}
			cLogger.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
		Original(@this, method);
		try
		{
			PlantEvent.OnUpdate((Component)(object)self, TriggerType.Post);
		}
		catch (Exception t2)
		{
			ManualLogSource cLogger2 = CustomCore.CLogger;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(34, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[IPlantEvent] OnUpdate(Post) 抛出异常：");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(t2);
			}
			cLogger2.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
	}
}
