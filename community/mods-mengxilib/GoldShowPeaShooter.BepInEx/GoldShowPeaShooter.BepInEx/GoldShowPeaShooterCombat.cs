using Il2Cpp;
using MelonLoader;
using UnityEngine;

namespace GoldShowPeaShooter.BepInEx;

internal static class GoldShowPeaShooterCombat
{
	public const BulletMoveWay GodBulletMoveWay = (BulletMoveWay)0;

	public static Bullet FireGodSnowBullet(SnowPeaShooter shooter)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)shooter == null || (Object)(object)CreateBullet.Instance == null)
		{
			return null;
		}
		Transform transform = ((((Plant)shooter).shoot != null) ? ((Plant)shooter).shoot : ((Entity)shooter).axis);
		if (transform == null)
		{
			transform = ((Component)(object)shooter).transform;
		}
		Vector3 position = transform.position;
		Bullet val;
		try
		{
			val = CreateBullet.Instance.SetBullet(position.x, position.y, ((Plant)shooter).thePlantRow, Core.BulletTypeId, (BulletMoveWay)0, false);
		}
		catch
		{
			return null;
		}
		if ((Object)(object)val == null)
		{
			return null;
		}
		ConfigureGodBullet(val, (Plant)(object)shooter);
		AttachBulletDriver(val);
		return val;
	}

	internal static void ConfigureGodBullet(Bullet bullet, Plant from)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)bullet == null)
		{
			return;
		}
		try
		{
			bullet.Damage = 2100000000;
			bullet.maxHitCount = int.MaxValue;
			bullet.hitCount = 0;
			if ((int)bullet.MoveWay != 0)
			{
				bullet.MoveWay = (BulletMoveWay)0;
			}
			if ((Object)(object)from != null)
			{
				bullet.from = from;
				bullet.fromType = from.thePlantType;
			}
		}
		catch
		{
		}
	}

	internal static void AttachBulletDriver(Bullet bullet)
	{
		if ((Object)(object)bullet == null)
		{
			return;
		}
		try
		{
			GoldGodSnowPeaBulletDriver goldGodSnowPeaBulletDriver = ((Component)(object)bullet).gameObject.GetComponent<GoldGodSnowPeaBulletDriver>();
			if (goldGodSnowPeaBulletDriver == null)
			{
				goldGodSnowPeaBulletDriver = ((Component)(object)bullet).gameObject.AddComponent<GoldGodSnowPeaBulletDriver>();
			}
			goldGodSnowPeaBulletDriver.Bind(bullet);
		}
		catch
		{
		}
	}

	internal static void ApplyGodBulletHit(Bullet bullet, Zombie zombie)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)bullet == null || (Object)(object)zombie == null)
		{
			return;
		}
		try
		{
			if (zombie.isMindControlled || zombie.beforeDying)
			{
				return;
			}
		}
		catch
		{
		}
		try
		{
			bullet.hitCount = 0;
			bullet.maxHitCount = int.MaxValue;
			bullet.Damage = 2100000000;
		}
		catch
		{
		}
		try
		{
			zombie.Die(0);
			return;
		}
		catch
		{
		}
		try
		{
			try
			{
				if ((Object)(object)bullet.from != null)
				{
					_ = bullet.from.thePlantType;
				}
			}
			catch
			{
			}
			zombie.BodyTakeDamage(int.MaxValue);
		}
		catch
		{
			try
			{
				zombie.BodyTakeDamage(int.MaxValue);
			}
			catch
			{
			}
		}
	}
}
