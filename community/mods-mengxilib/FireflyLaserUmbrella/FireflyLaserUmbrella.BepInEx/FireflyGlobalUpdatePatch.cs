using Il2Cpp;
using MelonLoader;
using HarmonyLib;

namespace FireflyLaserUmbrella.BepInEx;

[HarmonyPatch(typeof(GameAPP), "Update")]
public static class FireflyGlobalUpdatePatch
{
	public static void Postfix()
	{
		try
		{
			Core.TickTrackedLineHousekeeping();
		}
		catch
		{
		}
	}
}
