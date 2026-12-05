using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace WaterDrop.BepInEx;

[HarmonyPatch(typeof(CherryJalapeno), "AttributeEvent")]
public static class CherryJalapeno_AttributeEvent_Patch
{
	[HarmonyPrefix]
	public static bool Prefix(CherryJalapeno __instance)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if (!((Object)(object)__instance == null))
		{
			return (int)((Plant)__instance).thePlantType != 1743;
		}
		return true;
	}
}
