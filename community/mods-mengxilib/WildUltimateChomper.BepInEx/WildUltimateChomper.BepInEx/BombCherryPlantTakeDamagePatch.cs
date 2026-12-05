using Il2Cpp;
using MelonLoader;
using HarmonyLib;

namespace WildUltimateChomper.BepInEx;

[HarmonyPatch(typeof(BombCherry), "PlantTakeDamage")]
public static class BombCherryPlantTakeDamagePatch
{
	[HarmonyPrefix]
	public static bool Prefix(ref Plant plant)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		if ((int)plant.thePlantType == 5187)
		{
			plant.Recover(300f, (DamageType)0, true, false);
			return false;
		}
		return true;
	}
}
