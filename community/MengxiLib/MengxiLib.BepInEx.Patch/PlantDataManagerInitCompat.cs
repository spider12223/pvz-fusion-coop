using Il2Cpp;
using MelonLoader;
using HarmonyLib;

namespace MengxiLib.MelonLoader.Patch;

[HarmonyPatch(typeof(PlantDataManager), "Init")]
internal static class PlantDataManagerInitCompat
{
	[HarmonyPostfix]
	private static void Postfix()
	{
		SetPlant405Compat.ReRegisterAll();
	}
}
