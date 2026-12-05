using Il2Cpp;
using MelonLoader;
using System;
using System.Runtime.InteropServices;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using MengxiLib.MelonLoader.Hook;
using UnityEngine;

namespace MengxiLib.MelonLoader.Extra.PlantExtra.IPlantEvent;

public class PlantFixedUpdateHook
{
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate void PlantFixedUpdate(IntPtr @this, IntPtr method);

	private static PlantFixedUpdate Original;

	public static void ApplyHook()
	{
		LibNativeHook.CreateAndApply<PlantFixedUpdate>(LibNativeHook.GetAndInitMethodAddr(typeof(Plant), "FixedUpdate"), OnPlantFixedUpdate, out Original, "Plant.FixedUpdate（物理帧回调驱动）", "Plant.FixedUpdate");
	}

	public static void OnPlantFixedUpdate(IntPtr @this, IntPtr method)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected Obj, but got Unknown
		if (Original == null)
		{
			return;
		}
		Plant val = new Plant(@this);
		bool isEnabled = true;
		try
		{
			PlantEvent.OnFixedUpdate((Component)(object)val, val, TriggerType.Pre);
		}
		catch (Exception t)
		{
			ManualLogSource cLogger = CustomCore.CLogger;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(38, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[IPlantEvent] OnFixedUpdate(Pre) 抛出异常：");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(t);
			}
			cLogger.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
		Original(@this, method);
		try
		{
			PlantEvent.OnFixedUpdate((Component)(object)val, val, TriggerType.Post);
		}
		catch (Exception t2)
		{
			ManualLogSource cLogger2 = CustomCore.CLogger;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(39, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[IPlantEvent] OnFixedUpdate(Post) 抛出异常：");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(t2);
			}
			cLogger2.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
	}
}
