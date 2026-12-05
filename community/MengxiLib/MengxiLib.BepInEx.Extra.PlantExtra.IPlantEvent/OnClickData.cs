using Il2Cpp;
using MelonLoader;
using System;

namespace MengxiLib.MelonLoader.Extra.PlantExtra.IPlantEvent;

public struct OnClickData
{
	public bool success = false;

	public bool block = false;

	public static Type DataType => typeof(OnClickData);

	public static OnClickData Success => new OnClickData(success: true, block: true);

	public static OnClickData NotSuccess => new OnClickData(success: false, block: false);

	public OnClickData()
	{
	}

	public OnClickData(bool success, bool block)
	{
		this.success = success;
		this.block = block;
	}
}
