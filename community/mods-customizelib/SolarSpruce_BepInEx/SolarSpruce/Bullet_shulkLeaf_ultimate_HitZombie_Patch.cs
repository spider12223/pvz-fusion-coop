using Il2Cpp;
using MelonLoader;
using CustomizeLib.MelonLoader;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Unity.VisualScripting;
using UnityEngine;

namespace SolarSpruce;

[HarmonyPatch(typeof(Bullet_shulkLeaf_ultimate), "HitZombie")]
public static class Bullet_shulkLeaf_ultimate_HitZombie_Patch
{
	public static bool Prefix(Bullet_shulkLeaf_ultimate __instance, ref Zombie zombie)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Invalid comparison between Unknown and I4
		if ((int)((Bullet)__instance).theBulletType == Bullet_shulkSolarSpruce.BulletID)
		{
			if (Lawnf.TravelAdvanced((AdvBuff)45) && Lawnf.GetPlantCount((PlantType)909, Board.Instance) + Lawnf.GetPlantCount((PlantType)920, Board.Instance) >= 10 && Lawnf.GetPlantCount((PlantType)934, Board.Instance) >= 10)
			{
				Zombie val = default;
				foreach (RaycastHit2D item in (Il2CppArrayBase<RaycastHit2D>)(object)Physics2D.RaycastAll(((Vector2)(((Component)__instance).transform.position)), Vector2.zero))
				{
					RaycastHit2D current = item;
					if (((Component)current.collider).gameObject.TryGetComponent<Zombie>(out val) && (Object)(object)val != (Object)null && !UnityObjectUtility.IsDestroyed((Object)(object)val) && !TypeMgr.IsAirZombie(val.theZombieType) && (int)val.theStatus != 12 && !val.isMindControlled)
					{
						PlantExtensions.TakeDamage(val, (DmgType)4, ((Bullet)__instance).Damage, (PlantType)(-1), false);
					}
				}
			}
			else
			{
				PlantExtensions.TakeDamage(zombie, (DmgType)4, ((Bullet)__instance).Damage, (PlantType)(-1), false);
			}
			if ((Object)(object)zombie != (Object)null)
			{
				((Bullet)__instance).PlaySound(zombie);
			}
			if (((Bullet)__instance).hitCount >= 15)
			{
				((Bullet)__instance).hitCount = 0;
				if (Lawnf.TravelUltimate((UltiBuff)23))
				{
					CreateItem.Instance.SetCoin(0, 0, 2, 0, ((Component)((Entity)zombie).axis).transform.position, false);
				}
				else
				{
					CreateItem.Instance.SetCoin(0, 0, 13, 0, ((Component)((Entity)zombie).axis).transform.position, false);
				}
			}
			return false;
		}
		return true;
	}
}
