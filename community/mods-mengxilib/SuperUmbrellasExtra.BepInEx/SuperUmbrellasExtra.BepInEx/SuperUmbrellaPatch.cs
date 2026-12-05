using Il2Cpp;
using MelonLoader;
using HarmonyLib;

namespace SuperUmbrellasExtra.BepInEx;

[HarmonyPatch(typeof(SuperUmbrella), "BlockEffect")]
public static class SuperUmbrellaPatch
{
	public static bool Prefix(SuperUmbrella __instance, ref Zombie zombie)
	{
		if (SuperCornUmbrella.SuperBlockEffect(__instance, ref zombie) && SuperHypnoUmbrella.SuperBlockEffect(__instance, ref zombie) && SuperChomperUmbrella.SuperBlockEffect(__instance, ref zombie) && SuperDoomUmbrella.SuperBlockEffect(__instance, ref zombie) && SuperGarlicUmbrella.SuperBlockEffect(__instance, ref zombie) && SuperIceUmbrella.SuperBlockEffect(__instance, ref zombie))
		{
			return SuperJalapenoUmbrella.SuperBlockEffect(__instance, ref zombie);
		}
		return false;
	}
}
