using Il2Cpp;
using MelonLoader;
using System;
using System.Reflection;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace UltimateIronGargantuarMod;

public static class ResourceLoader
{
	public static T GetAsset<T>(this AssetBundle ab, string name) where T : UnityEngine.Object
	{
		MethodInfo methodInfo = typeof(Il2CppObjectBase).GetMethod("TryCast", BindingFlags.Instance | BindingFlags.Public).MakeGenericMethod(typeof(T));
		foreach (UnityEngine.Object allAsset in ab.LoadAllAssetsAsync().allAssets)
		{
			try
			{
				Il2CppObjectBase il2CppObjectBase = allAsset;
				if (il2CppObjectBase != null)
				{
					T val = (T)methodInfo.Invoke(il2CppObjectBase, null);
					if (val != null && val.name == name)
					{
						return val;
					}
				}
			}
			catch
			{
			}
		}
		throw new ArgumentException("Could not find " + name + " from " + ab.name);
	}
}
