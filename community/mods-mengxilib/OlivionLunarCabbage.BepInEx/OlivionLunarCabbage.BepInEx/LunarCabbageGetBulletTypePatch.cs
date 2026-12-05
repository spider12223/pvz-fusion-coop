using Il2Cpp;
using MelonLoader;
using HarmonyLib;

namespace OlivionLunarCabbage.BepInEx;

[HarmonyPatch(typeof(LunarCabbage), "GetBulletType")]
public static class LunarCabbageGetBulletTypePatch
{
	[HarmonyPostfix]
	public static void Postfix(LunarCabbage __instance, ref BulletType __result)
	{
	}
}
