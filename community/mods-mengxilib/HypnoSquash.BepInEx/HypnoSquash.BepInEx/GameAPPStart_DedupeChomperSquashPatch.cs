using Il2Cpp;
using MelonLoader;
using HarmonyLib;

namespace HypnoSquash.BepInEx;

[HarmonyPatch(typeof(GameAPP), "Start")]
internal static class GameAPPStart_DedupeChomperSquashPatch
{
	private static bool _done;

	private static void Prefix()
	{
		if (_done)
		{
			return;
		}
		_done = true;
		try
		{
			PlantPrefabNameFix.DedupeGameObjectNameGlobal("ChomperSquash", "ChomperSquash__dup");
		}
		catch
		{
		}
	}
}
