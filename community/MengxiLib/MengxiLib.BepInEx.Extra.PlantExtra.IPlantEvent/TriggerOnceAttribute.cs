using Il2Cpp;
using MelonLoader;
using System;

namespace MengxiLib.MelonLoader.Extra.PlantExtra.IPlantEvent;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public class TriggerOnceAttribute : Attribute
{
	public TriggerType Trigger { get; set; } = TriggerType.Post;

	public TriggerOnceAttribute()
	{
	}

	public TriggerOnceAttribute(TriggerType trigger)
	{
		Trigger = trigger;
	}
}
