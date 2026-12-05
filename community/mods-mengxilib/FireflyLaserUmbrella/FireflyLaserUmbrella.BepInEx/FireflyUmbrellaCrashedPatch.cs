using Il2Cpp;
using MelonLoader;
using HarmonyLib;

namespace FireflyLaserUmbrella.BepInEx;

[HarmonyPatch(typeof(Plant), "Crashed")]
public static class FireflyUmbrellaCrashedPatch
{
	public static bool Prefix(Plant __instance)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		return (int)__instance.thePlantType != 573;
	}
}
