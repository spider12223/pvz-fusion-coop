using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;

namespace WaterPot.BepInEx;

[HarmonyPatch(typeof(Mouse), "LeftClickWithSomeThing")]
internal static class Mouse_LeftClickWithSomeThing_Finalizer
{
	[HarmonyFinalizer]
	public static Exception Finalizer(Exception __exception)
	{
		if (__exception is NullReferenceException && WaterPotRemovalHelper.TryHandleShovelFallback())
		{
			return null;
		}
		return __exception;
	}
}
