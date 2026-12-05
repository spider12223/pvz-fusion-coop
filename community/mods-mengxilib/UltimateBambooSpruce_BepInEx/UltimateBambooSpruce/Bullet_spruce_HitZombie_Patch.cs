using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace UltimateBambooSpruce;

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
		if ((Object)(object)((Bullet)__instance).from != null && (int)((Bullet)__instance).from.thePlantType == UltimateBambooSpruceComponent.PlantID)
		{
			flag = true;
		}
		if ((int)((Bullet)__instance).theBulletType == Bullet_UltimateBambooSpruce.BulletID)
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
		Bullet_UltimateBambooSpruce component = ((Component)(object)__instance).gameObject.GetComponent<Bullet_UltimateBambooSpruce>();
		if (component != null && component.HandleHitZombie(zombie))
		{
			try
			{
				if (((Bullet)__instance).hitCount >= ((Bullet)__instance).maxHitCount)
				{
					((Bullet)__instance).Die();
				}
			}
			catch
			{
			}
			return false;
		}
		return true;
	}
}
