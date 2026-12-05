using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace SuperCherryGatling;

[HarmonyPatch(typeof(SuperSnowGatling), "TakeDamage")]
internal static class SuperCherryGatlingCherryImmunePatch
{
	[HarmonyPrefix]
	private static bool Prefix(SuperSnowGatling __instance, IDamageMaker damageFrom, DamageType damageType)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		try
		{
			if (!SuperCherryGatlingExtra.IsOurs((Plant)(object)__instance))
			{
				return true;
			}
			if ((int)damageType != 15)
			{
				return true;
			}
			if (damageFrom == null)
			{
				return true;
			}
			Bullet val = ((Il2CppObjectBase)(object)damageFrom).TryCast<Bullet>();
			if ((Object)(object)val == null)
			{
				return true;
			}
			if (!val.shootByZombie)
			{
				return true;
			}
			return false;
		}
		catch
		{
			return true;
		}
	}
}
