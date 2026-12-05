using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace SuperBambooShulkSpruce;

[HarmonyPatch(typeof(Bullet_spruce), "HitZombie")]
public static class Bullet_spruce_HitZombie_Patch
{
	[HarmonyPrefix]
	public static bool Prefix(Bullet_spruce __instance, ref Zombie zombie)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Invalid comparison between Unknown and I4
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Invalid comparison between Unknown and I4
		if ((Object)(object)__instance == null)
		{
			return true;
		}
		bool flag = false;
		if ((Object)(object)((Bullet)__instance).from != null && (int)((Bullet)__instance).from.thePlantType == SuperBambooShulkSpruceComponent.PlantID)
		{
			flag = true;
		}
		if ((int)((Bullet)__instance).theBulletType == Bullet_SuperBambooShulkSpruce.BulletID)
		{
			flag = true;
		}
		if (!flag)
		{
			return true;
		}
		if ((Object)(object)zombie == null || zombie.isMindControlled)
		{
			return false;
		}
		Bullet_SuperBambooShulkSpruce component = ((Component)(object)__instance).gameObject.GetComponent<Bullet_SuperBambooShulkSpruce>();
		if (component != null)
		{
			component.HandleHitZombie(zombie);
			return false;
		}
		return true;
	}
}
