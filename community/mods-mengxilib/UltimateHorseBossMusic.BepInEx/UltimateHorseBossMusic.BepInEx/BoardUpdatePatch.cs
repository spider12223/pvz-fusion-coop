using Il2Cpp;
using MelonLoader;
using HarmonyLib;

namespace UltimateHorseBossMusic.BepInEx;

[HarmonyPatch(typeof(Board))]
public static class BoardUpdatePatch
{
	[HarmonyPostfix]
	[HarmonyPatch("Update")]
	public static void PostUpdate()
	{
		try
		{
			BossMusicManager.Tick();
		}
		catch
		{
		}
	}
}
