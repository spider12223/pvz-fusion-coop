using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using UnityEngine;

namespace AngelBlover;

[HarmonyPatch(typeof(UnityEngine.Object), "Destroy", new Type[] { typeof(UnityEngine.Object) })]
public class AngelBloverPreventDestroyPatch_Immediate
{
	[HarmonyPrefix]
	public static bool Prefix(UnityEngine.Object obj)
	{
		return AngelBloverDestroyHelper.ShouldAllowDestroy(obj);
	}
}
