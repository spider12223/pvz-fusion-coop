using Il2Cpp;
using MelonLoader;
using System;
using System.Runtime.InteropServices;
using MengxiLib.MelonLoader.Hook;
using UnityEngine;

namespace MengxiLib.MelonLoader.Extra.PlantExtra.IPlantEvent;

public class SavePlantDataConstructorHook
{
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate void SavePlantDataConstructor(IntPtr @this, IntPtr plant, IntPtr method);

	private static SavePlantDataConstructor Original;

	public static void ApplyHook()
	{
		LibNativeHook.CreateAndApply<SavePlantDataConstructor>(LibNativeHook.GetAndInitMethodAddr(typeof(SavePlantData), typeof(SavePlantData).GetConstructor(new Type[1] { typeof(Plant) })), OnSavePlantDataConstructor, out Original, "SavePlantData..ctor（存档序列化）", "SavePlantData..ctor");
	}

	public static void OnSavePlantDataConstructor(IntPtr @this, IntPtr p, IntPtr method)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected Obj, but got Unknown
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected Obj, but got Unknown
		//IL_0031: Expected Obj, but got Unknown
		if (Original != null)
		{
			Plant val = new Plant(p);
			SavePlantData data = new SavePlantData(@this);
			PlantEvent.BeforeSerialized((Component)val, data, TriggerType.Pre);
			Original(@this, p, method);
			PlantEvent.BeforeSerialized((Component)val, data, TriggerType.Post);
		}
	}
}
