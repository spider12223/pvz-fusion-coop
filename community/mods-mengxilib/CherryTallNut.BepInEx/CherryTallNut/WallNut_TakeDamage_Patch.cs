using Il2Cpp;
using MelonLoader;
using HarmonyLib;

namespace CherryTallNut;

[HarmonyPatch(typeof(WallNut), "TakeDamage")]
public class WallNut_TakeDamage_Patch
{
	[HarmonyPrefix]
	public static bool Prefix(WallNut __instance, DamageType damageType)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		if ((int)((Plant)__instance).thePlantType == CherryTallNut.PlantID && (int)damageType == 1)
		{
			((Plant)__instance).Recover(500f, (DamageType)0, true, false);
			return false;
		}
		return true;
	}
}
