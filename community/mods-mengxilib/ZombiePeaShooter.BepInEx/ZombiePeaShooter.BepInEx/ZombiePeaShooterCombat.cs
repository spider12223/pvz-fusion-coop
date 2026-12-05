using Il2Cpp;
using MelonLoader;
using UnityEngine;

namespace ZombiePeaShooter.BepInEx;

internal static class ZombiePeaShooterCombat
{
	internal static Bullet FireZombieHeadBullet(PeaShooter plant)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)plant == null || ((Plant)plant).isCrashed || (Object)(object)CreateBullet.Instance == null)
		{
			return null;
		}
		Transform transform;
		try
		{
			transform = ((((Plant)plant).shoot != null) ? ((Plant)plant).shoot : ((Component)(object)plant).transform);
		}
		catch
		{
			return null;
		}
		try
		{
			Vector3 position = transform.position;
			Bullet val = CreateBullet.Instance.SetBullet(position.x + 0.1f, position.y, ((Plant)plant).thePlantRow, Core.ZombieHeadBulletType, (BulletMoveWay)0, false);
			if ((Object)(object)val == null)
			{
				return null;
			}
			val.Damage = ((((Plant)plant).attackDamage > 0) ? ((Plant)plant).attackDamage : 100);
			val.from = (Plant)(object)plant;
			val.fromType = (PlantType)5169;
			return val;
		}
		catch
		{
			return null;
		}
	}

	internal static void SummonHypnoPeaZombie(PeaShooter plant)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)plant == null) && !((Plant)plant).isCrashed && !((Object)(object)CreateZombie.Instance == null) && !((Object)(object)Board.Instance == null))
		{
			_ = GameAPP.theGameStatus;
		}
	}

	internal static void ApplySummonAttack(Zombie zombie)
	{
		if ((Object)(object)zombie == null)
		{
			return;
		}
		try
		{
			zombie.theAttackDamage = 4500;
		}
		catch
		{
		}
	}
}
