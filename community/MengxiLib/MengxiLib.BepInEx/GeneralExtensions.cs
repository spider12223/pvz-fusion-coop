using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace MengxiLib.MelonLoader;

public static class GeneralExtensions
{
	public static void Swap<T>(ref T a, ref T b)
	{
		T val = a;
		T val2 = b;
		b = val;
		a = val2;
	}

	public static T GetRandomItem<T>(this IList<T> list)
	{
		return list[UnityEngine.Random.RandomRangeInt(0, list.Count)];
	}

	public static List<(T1, T2)> ToEnumList<T1, T2>(this List<(int, int)> list) where T1 : Enum where T2 : Enum
	{
		List<(T1, T2)> list2 = new List<(T1, T2)>();
		foreach (var (value, value2) in list)
		{
			list2.Add((value.ToEnumVal<T1>(), value2.ToEnumVal<T2>()));
		}
		return list2;
	}

	public static List<(int, int)> ToIntegerList<T1, T2>(this List<(T1, T2)> list) where T1 : Enum where T2 : Enum
	{
		return list.Select(((T1, T2) tuple) => (tuple.Item1.ToIntVal(), tuple.Item2.ToIntVal())).ToList();
	}

	public static T ToEnumVal<T>(this int value) where T : Enum
	{
		return (T)Enum.ToObject(typeof(T), value);
	}

	public static int ToIntVal<T>(this T value) where T : Enum
	{
		return (int)Enum.ToObject(typeof(T), value);
	}

	public static void AddOrUpdateValue<TKey, TValue>(this IDictionary<TKey, TValue> dic, TKey key, TValue value)
	{
		if (dic != null)
		{
			if (dic.ContainsKey(key))
			{
				dic[key] = value;
			}
			else
			{
				dic.Add(key, value);
			}
		}
	}

	public static int SafeToInt(this object value)
	{
		long num = Convert.ToInt64(value);
		if (num < int.MinValue)
		{
			return int.MinValue;
		}
		if (num > int.MaxValue)
		{
			return int.MaxValue;
		}
		return (int)num;
	}

	public static long SafeToLong(this object value)
	{
		long num = Convert.ToInt64(value);
		if (num < long.MinValue)
		{
			return long.MinValue;
		}
		if (num > long.MaxValue)
		{
			return long.MaxValue;
		}
		return num;
	}
}
