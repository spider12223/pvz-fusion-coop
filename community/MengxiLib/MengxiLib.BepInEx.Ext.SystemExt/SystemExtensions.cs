using Il2Cpp;
using MelonLoader;
using System.Collections.Generic;

namespace MengxiLib.MelonLoader.Ext.SystemExt;

public static class SystemExtensions
{
	public static bool AddErrorIfDup<TKey, TValue>(this IDictionary<TKey, TValue> dictionary, TKey key, TValue value, string message)
	{
		if (dictionary.ContainsKey(key))
		{
			CustomCore.CLogger.LogError(message);
			return false;
		}
		dictionary.Add(key, value);
		return true;
	}
}
