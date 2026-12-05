using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;

namespace MengxiLib.MelonLoader.ToolInterfaces;

public static class EventListenr
{
	private static Dictionary<ListenerType, List<Action>> Listeners = new Dictionary<ListenerType, List<Action>>();

	public static void AddListener(ListenerType type, Action callback)
	{
		if (Listeners.ContainsKey(type))
		{
			Listeners[type].Add(callback);
			return;
		}
		Listeners.Add(type, new List<Action>(1) { callback });
	}

	public static void RemoveListener(ListenerType type, Action callback)
	{
		if (Listeners.ContainsKey(type) && Listeners[type].Contains(callback))
		{
			Listeners[type].Remove(callback);
		}
	}

	public static void Trigger(ListenerType type)
	{
		if (!Listeners.TryGetValue(type, out List<Action> value))
		{
			return;
		}
		foreach (Action item in value)
		{
			item();
		}
	}
}
