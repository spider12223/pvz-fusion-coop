using Il2Cpp;
using MelonLoader;
using HarmonyLib;

namespace MelonadeMortar_BepInEx;

[HarmonyPatch(typeof(Thrower), "Shoot1")]
internal static class MelonadeMortarThrowerShootPatch
{
	private const int PlantId = 264;

	[HarmonyPrefix]
	public static bool Prefix(Thrower __instance, ref Bullet __result)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if ((int)((Plant)__instance).thePlantType != 264)
		{
			return true;
		}
		__result = null;
		return false;
	}
}
