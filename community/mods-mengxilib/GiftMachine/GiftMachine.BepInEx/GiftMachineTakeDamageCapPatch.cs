using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace GiftMachine.BepInEx;

[HarmonyPatch(typeof(Plant), "TakeDamage")]
internal static class GiftMachineTakeDamageCapPatch
{
	[HarmonyPrefix]
	public static void Prefix(Plant __instance, ref int damage)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between Unknown and I4
		try
		{
			if (!((UnityEngine.Object)(object)__instance == null) && !__instance.isCrashed && !(((Il2CppObjectBase)(object)__instance).Pointer == IntPtr.Zero) && (int)__instance.thePlantType == 5146 && damage > 1000)
			{
				damage = 1000;
			}
		}
		catch
		{
		}
	}
}
