using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace SuperObsidianGatling2;

[HarmonyPatch(typeof(Plant), "TakeDamage")]
internal static class Plant_TakeDamage_StarRedirect_Patch
{
	[HarmonyPrefix]
	private static bool Prefix(Plant __instance, ref int damage, DamageType damageType)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)__instance == null)
			{
				return true;
			}
			if (damage <= 0)
			{
				return true;
			}
			if (__instance.isCrashed || __instance.thePlantHealth <= 0)
			{
				return true;
			}
			if ((int)__instance.thePlantType == SuperObsidianGatling.PlantID)
			{
				return true;
			}
			if (StarEffectHelper.IsRedirectingDamage)
			{
				return true;
			}
			IntPtr pointer = ((Il2CppObjectBase)(object)__instance).Pointer;
			if (StarEffectHelper.RedirectingPlants.Contains(pointer))
			{
				return true;
			}
			Plant val = StarEffectHelper.FindStarCarrierIn3x3(__instance);
			if ((UnityEngine.Object)(object)val == null)
			{
				return true;
			}
			SuperSnowGatling val2 = ((Il2CppObjectBase)(object)val).TryCast<SuperSnowGatling>();
			if ((UnityEngine.Object)(object)val2 == null)
			{
				return true;
			}
			StarEffectHelper.IsRedirectingDamage = true;
			StarEffectHelper.RedirectingPlants.Add(((Il2CppObjectBase)(object)val2).Pointer);
			try
			{
				((Plant)val2).thePlantHealth = ((Plant)val2).thePlantHealth - damage;
				((Plant)val2).UpdateText();
				if (((Plant)val2).thePlantHealth <= 0)
				{
					((Plant)val2).thePlantHealth = 0;
					((Plant)val2).Broken();
				}
			}
			finally
			{
				StarEffectHelper.RedirectingPlants.Remove(((Il2CppObjectBase)(object)val2).Pointer);
				StarEffectHelper.IsRedirectingDamage = false;
			}
			return false;
		}
		catch
		{
		}
		return true;
	}
}
