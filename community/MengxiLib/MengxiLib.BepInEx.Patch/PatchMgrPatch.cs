using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;

namespace MengxiLib.MelonLoader.Patch;

[HarmonyPatch(typeof(PatchMgr))]
public static class PatchMgrPatch
{
	[HarmonyPatch("ShowCards")]
	[HarmonyFinalizer]
	public static Exception ShowFinalizer()
	{
		return null;
	}
}
