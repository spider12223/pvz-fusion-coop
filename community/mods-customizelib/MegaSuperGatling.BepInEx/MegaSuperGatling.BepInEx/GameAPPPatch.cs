using Il2Cpp;
using MelonLoader;
using CustomizeLib.MelonLoader.ExtensionData.Unity;
using HarmonyLib;
using UnityEngine;

namespace MegaSuperGatling.BepInEx;

[HarmonyPatch(typeof(GameAPP))]
public static class GameAPPPatch
{
	[HarmonyPatch("Start")]
	[HarmonyPostfix]
	public static void PostStart(GameAPP __instance)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		ExtensionDataUnity.SetData((Component)(object)__instance, "MegaSuperGatling_BuffID", (object)Core.BuffID);
	}
}
