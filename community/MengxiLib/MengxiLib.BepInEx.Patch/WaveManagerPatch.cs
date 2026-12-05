using Il2Cpp;
using MelonLoader;
using HarmonyLib;

namespace MengxiLib.MelonLoader.Patch;

[HarmonyPatch(typeof(WaveManager))]
public static class WaveManagerPatch
{
	[HarmonyPatch("GetMaxWave")]
	[HarmonyPostfix]
	public static void PostGetMaxWave(ref int __result)
	{
		if (Utils.IsCustomLevel(out var levelData))
		{
			__result = levelData.WaveCount();
		}
	}
}
