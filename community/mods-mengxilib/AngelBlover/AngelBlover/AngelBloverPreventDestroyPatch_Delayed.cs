using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using UnityEngine;

namespace AngelBlover;

[HarmonyPatch(typeof(UnityEngine.Object), "Destroy", new Type[]
{
	typeof(UnityEngine.Object),
	typeof(float)
})]
public class AngelBloverPreventDestroyPatch_Delayed
{
	[HarmonyPrefix]
	public static bool Prefix(UnityEngine.Object obj, float t)
	{
		return AngelBloverDestroyHelper.ShouldAllowDestroy(obj);
	}
}
