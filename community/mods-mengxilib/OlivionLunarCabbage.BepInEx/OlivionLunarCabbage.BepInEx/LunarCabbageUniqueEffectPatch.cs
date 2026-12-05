using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace OlivionLunarCabbage.BepInEx;

[HarmonyPatch(typeof(LunarCabbage), "UniqueEffect")]
public static class LunarCabbageUniqueEffectPatch
{
	[HarmonyPostfix]
	public static void Postfix(LunarCabbage __instance, Bullet bullet)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between Unknown and I4
		if (!((Object)(object)__instance == null) && !((Object)(object)bullet == null) && (int)((Plant)__instance).thePlantType == OblivionLunarCabbageComponent.PlantID && !(((Component)(object)__instance).gameObject.GetComponent<OblivionLunarCabbageComponent>() == null))
		{
			int currentLightLevel = ((Plant)__instance).currentLightLevel;
			int num = currentLightLevel;
			if (FrostMoonlightHelper.IsActive())
			{
				num = currentLightLevel * 2;
			}
			int damage = 100 * (num + 6) * 5;
			bullet.Damage = damage;
		}
	}
}
