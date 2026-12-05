using Il2Cpp;
using MelonLoader;
using HarmonyLib;

namespace MengxiLib.MelonLoader.Patch;

[HarmonyPatch(typeof(UIButton))]
public static class HideCustomPlantCards
{
	[HarmonyPatch("OnMouseUpAsButton")]
	[HarmonyPostfix]
	public static void PostfixStart(UIButton __instance)
	{
		if (SelectCustomPlants.Instance != null && SelectCustomPlants.CustomPage != null && SelectCustomPlants.CustomPage.activeSelf)
		{
			SelectCustomPlants.CustomPage.SetActive(value: false);
		}
	}
}
