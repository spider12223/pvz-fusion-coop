using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace WaterDrop.BepInEx;

[HarmonyPatch(typeof(CherryJalapeno), "Update")]
public static class CherryJalapeno_Update_Patch
{
	[HarmonyPrefix]
	public static bool Prefix(CherryJalapeno __instance)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)__instance == null || (int)((Plant)__instance).thePlantType != 1743)
		{
			return true;
		}
		if (((Component)(object)__instance).gameObject == null)
		{
			return true;
		}
		if (((Component)(object)__instance).gameObject.GetComponent<WaterDropComponent>() == null)
		{
			return true;
		}
		_ = GameAPP.theGameStatus;
		return false;
	}
}
