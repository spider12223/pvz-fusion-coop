using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace SuperCherryGatling;

[HarmonyPatch(typeof(Plant), "TakeDamage")]
internal static class SuperCherryGatlingProtectPatch
{
	[HarmonyPrefix]
	private static bool Prefix(Plant __instance, int damage, IDamageMaker damageFrom, DamageType damageType, PlantType reportType, bool fix)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (!SuperCherryGatlingExtra.EnableRightProtect)
			{
				return true;
			}
			if ((Object)(object)__instance == null || damage <= 0)
			{
				return true;
			}
			if (SuperCherryGatlingExtra.IsOurs(__instance))
			{
				return true;
			}
			Plant val = SuperCherryGatlingExtra.FindOurGuardianOf(__instance);
			if ((Object)(object)val == null)
			{
				return true;
			}
			((Entity)val).TakeDamage(damage, damageFrom, damageType, reportType, fix);
			return false;
		}
		catch
		{
			return true;
		}
	}
}
