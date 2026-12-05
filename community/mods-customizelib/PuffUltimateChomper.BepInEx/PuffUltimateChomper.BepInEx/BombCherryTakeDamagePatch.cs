using Il2Cpp;
using MelonLoader;
using CustomizeLib.MelonLoader;
using HarmonyLib;

namespace PuffUltimateChomper.BepInEx;

[HarmonyPatch(typeof(BombCherry), "PlantTakeDamage")]
public static class BombCherryTakeDamagePatch
{
	[HarmonyPrefix]
	public static bool Prefix(ref Plant plant)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		if (plant.thePlantType == ((ID)(PuffUltimateChomper.PlantID)))
		{
			plant.Recover(200f, (DamageType)0, true, false);
			return false;
		}
		return true;
	}
}
