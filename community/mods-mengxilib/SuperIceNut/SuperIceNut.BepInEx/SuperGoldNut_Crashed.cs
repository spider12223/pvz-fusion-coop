using Il2Cpp;
using MelonLoader;
using HarmonyLib;

namespace SuperIceNut.BepInEx;

[HarmonyPatch(typeof(Plant), "Crashed")]
public static class SuperGoldNut_Crashed
{
	[HarmonyPrefix]
	public static bool Prefix(Plant __instance, int level, int soundID, Zombie zombie)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if ((int)__instance.thePlantType != SuperIceNut.PlantID)
		{
			return true;
		}
		zombie.KnockBack(1f, (Zombie.KnockBackReason)0);
		__instance.RealTakeDamage(50);
		return false;
	}
}
