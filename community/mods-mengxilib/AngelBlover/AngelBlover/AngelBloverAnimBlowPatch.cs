using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace AngelBlover;

[HarmonyPatch(typeof(Blover), "AnimBlow")]
public class AngelBloverAnimBlowPatch
{
	[HarmonyPrefix]
	public static bool Prefix(Blover __instance)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if ((Object)(object)__instance == null || (int)((Plant)__instance).thePlantType != 2014)
		{
			return true;
		}
		if (((Component)(object)__instance).gameObject.TryGetComponent<AngelBloverComponent>(out var component) && component != null && component.ShouldSkipAnimBlow())
		{
			component.FinishAnimBlowBypass();
			return false;
		}
		return true;
	}
}
