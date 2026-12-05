using Il2Cpp;
using MelonLoader;
using HarmonyLib;

namespace UltimateHorseBossMusic.BepInEx;

[HarmonyPatch(typeof(Board), "OnDestroy")]
public static class BoardOnDestroyBgmCleanupPatch
{
	[HarmonyPostfix]
	public static void PostDestroy()
	{
		try
		{
			BossMusicManager.OnHostDestroyed();
		}
		catch
		{
		}
	}
}
