using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace UltimateCherrySpruce;

[HarmonyPatch(typeof(Bullet_shulkLeaf_ultimate), "HitZombie")]
public static class Bullet_CherrySpruce_HitZombie_Patch
{
	public static bool Prefix(Bullet_shulkLeaf_ultimate __instance, ref Zombie zombie)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Invalid comparison between Unknown and I4
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		bool flag = false;
		if ((Object)(object)((Bullet)__instance).from != null && (int)((Bullet)__instance).from.thePlantType == UltimateCherrySpruceComponent.PlantID)
		{
			flag = true;
		}
		if ((int)((Bullet)__instance).theBulletType == Bullet_CherrySpruce.BulletID)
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
		int hitCount = ((Bullet)__instance).hitCount;
		((Bullet)__instance).hitCount = hitCount + 1;
		zombie.BodyTakeDamage(((Bullet)__instance).Damage);
		if ((Object)(object)zombie != null)
		{
			((Bullet)__instance).PlaySound(zombie);
		}
		zombie.SetCold(1f, 1, false);
		zombie.AddfreezeLevel(2, 0);
		if ((Object)(object)((Bullet)__instance).from != null)
		{
			Plant val = ((Bullet)__instance).from;
			UltimateSpruce val2 = (UltimateSpruce)(object)((val is UltimateSpruce) ? val : null);
			if ((Object)(object)val2 != null)
			{
				UltimateCherrySpruceComponent component = ((Component)(object)val2).gameObject.GetComponent<UltimateCherrySpruceComponent>();
				if (component != null)
				{
					component.AddEnergy(1);
				}
			}
		}
		return false;
	}

	public static void CreateCherryExplosion(Bullet_shulkLeaf_ultimate bullet, Vector3 position)
	{
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Invalid comparison between Unknown and I4
		if ((Object)(object)bullet == null || (Object)(object)Board.Instance == null)
		{
			return;
		}
		bool flag = Bullet_CherrySpruce.IsWord1Active();
		int num = (flag ? 3600 : 1800);
		float num2 = (flag ? 1.5f : 0.8f);
		if (flag)
		{
			Vector2 vector = new Vector2(position.x, position.y);
			Vector2 pointA = vector - new Vector2(num2, num2);
			Vector2 pointB = vector + new Vector2(num2, num2);
			foreach (Collider2D item in Physics2D.OverlapAreaAll(pointA, pointB))
			{
				if (item != null && item.gameObject != null && item.gameObject.TryGetComponent<Zombie>(out var component) && (Object)(object)component != null && !component.isMindControlled)
				{
					component.BodyTakeDamage(num);
				}
			}
			global::MengxiLib.MelonLoader.ParticleBridge.SpawnLegacy(49, position, ((Bullet)bullet).theBulletRow, true);
		}
		else
		{
			Vector2 vector2 = new Vector2(position.x, position.y);
			float num3 = 0.8f;
			Vector2 pointA2 = vector2 - new Vector2(num3, num3);
			Vector2 pointB2 = vector2 + new Vector2(num3, num3);
			foreach (Collider2D item2 in Physics2D.OverlapAreaAll(pointA2, pointB2))
			{
				if (item2 != null && item2.gameObject != null && item2.gameObject.TryGetComponent<Zombie>(out var component2) && (Object)(object)component2 != null && !component2.isMindControlled)
				{
					component2.BodyTakeDamage(num);
				}
			}
			global::MengxiLib.MelonLoader.ParticleBridge.SpawnLegacy(49, position, ((Bullet)bullet).theBulletRow, true);
		}
		if ((Object)(object)((Bullet)bullet).from != null && (int)((Bullet)bullet).from.thePlantType == UltimateCherrySpruceComponent.PlantID)
		{
			Plant val = ((Bullet)bullet).from;
			val.theShieldHealth += 10;
		}
		GameAPP.PlaySound(40, 0.3f, 1f);
	}
}
