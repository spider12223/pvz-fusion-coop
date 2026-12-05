using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace ButterGloom.BepInEx;

internal static class ButterGloomCombat
{
	private static readonly HashSet<IntPtr> StarPierceBullets = new HashSet<IntPtr>();

	internal static bool IsStarPierceBullet(Bullet bullet)
	{
		if ((UnityEngine.Object)(object)bullet == null)
		{
			return false;
		}
		try
		{
			return ((Il2CppObjectBase)(object)bullet).Pointer != IntPtr.Zero && StarPierceBullets.Contains(((Il2CppObjectBase)(object)bullet).Pointer);
		}
		catch
		{
			return false;
		}
	}

	internal static void ForgetStarPierceBullet(Bullet bullet)
	{
		if ((UnityEngine.Object)(object)bullet == null)
		{
			return;
		}
		try
		{
			if (((Il2CppObjectBase)(object)bullet).Pointer != IntPtr.Zero)
			{
				StarPierceBullets.Remove(((Il2CppObjectBase)(object)bullet).Pointer);
			}
		}
		catch
		{
		}
	}

	public static void ApplyMeleeBurst(GloomShroom plant)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (!((UnityEngine.Object)(object)plant == null))
		{
			Vector2 shootPosition = GetShootPosition(plant);
			int num = ((Plant)plant).thePlantColumn;
			int thePlantRow = ((Plant)plant).thePlantRow;
			if (num < 0)
			{
				num = ResolveGridColumn(shootPosition.x);
			}
			int damage = ((((Plant)plant).attackDamage > 0) ? ((Plant)plant).attackDamage : 200);
			ApplyGloomAreaBurst(shootPosition, num, thePlantRow, damage, ((Plant)plant).thePlantType, plant);
			FireEightWayBullets(plant, shootPosition, thePlantRow, damage);
		}
	}

	private static void FireEightWayBullets(GloomShroom plant, Vector2 origin, int row, int damage)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)CreateBullet.Instance == null)
		{
			return;
		}
		for (int i = 0; i < 8; i++)
		{
			BulletType val = (BulletType)((UnityEngine.Random.value < 0.5f) ? 54 : 55);
			Bullet val2;
			try
			{
				val2 = CreateBullet.Instance.SetBullet(origin.x, origin.y, row, val, (BulletMoveWay)5, false);
			}
			catch
			{
				continue;
			}
			if ((UnityEngine.Object)(object)val2 == null)
			{
				continue;
			}
			try
			{
				if (damage > 0)
				{
					val2.Damage = damage;
				}
				val2.from = (Plant)(object)plant;
				val2.fromType = ((Plant)plant).thePlantType;
				if ((int)val2.MoveWay != 5)
				{
					val2.MoveWay = (BulletMoveWay)5;
				}
				val2.normalSpeed *= 1.5f;
				if (((Component)(object)val2).transform != null)
				{
					((Component)(object)val2).transform.rotation = Quaternion.Euler(0f, 0f, (float)i * 45f);
				}
				if (ButterGloomStarState.IsStarGlimmer(plant))
				{
					ConfigureStarPierceBullet(val2);
				}
			}
			catch
			{
			}
		}
	}

	internal static void ConfigureStarPierceBullet(Bullet bullet)
	{
		if ((UnityEngine.Object)(object)bullet == null)
		{
			return;
		}
		try
		{
			bullet.hitCount = 0;
			bullet.maxHitCount = int.MaxValue;
			if (((Il2CppObjectBase)(object)bullet).Pointer != IntPtr.Zero)
			{
				StarPierceBullets.Add(((Il2CppObjectBase)(object)bullet).Pointer);
			}
		}
		catch
		{
		}
	}

	internal static void ApplyStarPierceHit(Bullet bullet, Zombie zombie)
	{
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Invalid comparison between Unknown and I4
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)bullet == null || (UnityEngine.Object)(object)zombie == null)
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
			return;
		}
		try
		{
			bullet.hitCount = 0;
			bullet.maxHitCount = int.MaxValue;
		}
		catch
		{
		}
		int num = bullet.Damage;
		if (num <= 0)
		{
			num = 200;
		}
		try
		{
			if ((UnityEngine.Object)(object)bullet.from != null)
			{
				_ = bullet.from.thePlantType;
			}
		}
		catch
		{
		}
		try
		{
			zombie.BodyTakeDamage(num);
		}
		catch
		{
			try
			{
				zombie.BodyTakeDamage(num);
			}
			catch
			{
			}
		}
		try
		{
			if ((int)bullet.theBulletType == 55)
			{
				zombie.Buttered(4f, true);
			}
		}
		catch
		{
		}
		try
		{
			bullet.PlaySound(zombie);
		}
		catch
		{
		}
	}

	internal static void ApplyGloomAreaBurst(Vector2 effectCenter, int gridCol, int gridRow, int damage, PlantType fromType, GloomShroom sourcePlant = null)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		PlayGloomSpraySound();
		try
		{
			SpawnGloomParticle(effectCenter, gridRow);
		}
		catch
		{
		}
		DamageZombiesInAreaGrid(ResolveBoard(), gridCol, gridRow, damage, fromType, sourcePlant);
	}

	private static void PlayGloomSpraySound()
	{
		try
		{
			GameAPP.PlaySound(1, 0.5f, 1f);
		}
		catch
		{
		}
	}

	private static Board ResolveBoard()
	{
		try
		{
			if ((UnityEngine.Object)(object)Board.Instance != null)
			{
				return Board.Instance;
			}
		}
		catch
		{
		}
		try
		{
			if (GameAPP.board != null && GameAPP.board.TryGetComponent<Board>(out var component))
			{
				return component;
			}
		}
		catch
		{
		}
		return null;
	}

	private static void DamageZombiesInAreaGrid(Board board, int centerCol, int centerRow, int damage, PlantType fromType, GloomShroom sourcePlant)
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		if ((((UnityEngine.Object)(object)board != null) ? board.zombieArray : null) == null)
		{
			return;
		}
		int bulletAreaGridRange = ButterGloomStarState.GetBulletAreaGridRange(sourcePlant);
		bool flag = centerCol >= 0;
		foreach (Zombie item in board.zombieArray)
		{
			if ((UnityEngine.Object)(object)item == null || !IsValidBulletTarget(item))
			{
				continue;
			}
			if (flag)
			{
				int zombieColumn = GetZombieColumn(item);
				if (zombieColumn < 0 || Mathf.Abs(zombieColumn - centerCol) > bulletAreaGridRange || Mathf.Abs(item.theZombieRow - centerRow) > bulletAreaGridRange)
				{
					continue;
				}
			}
			else if (Mathf.Abs(item.theZombieRow - centerRow) > bulletAreaGridRange)
			{
				continue;
			}
			ApplyDamageToZombie(item, damage, fromType);
		}
	}

	private static int ResolveGridColumn(float worldX)
	{
		try
		{
			if ((UnityEngine.Object)(object)Mouse.Instance != null)
			{
				return Mouse.Instance.GetColumnFromX(worldX);
			}
		}
		catch
		{
		}
		try
		{
			return Lawnf.GetColumnFromX(worldX);
		}
		catch
		{
			return -1;
		}
	}

	private static int GetZombieColumn(Zombie z)
	{
		try
		{
			if (((Entity)z).axis == null)
			{
				return -1;
			}
			float x = ((Entity)z).axis.position.x;
			if ((UnityEngine.Object)(object)Mouse.Instance != null)
			{
				return Mouse.Instance.GetColumnFromX(x);
			}
			return Lawnf.GetColumnFromX(x);
		}
		catch
		{
			return -1;
		}
	}

	private static bool IsValidBulletTarget(Zombie z)
	{
		try
		{
			return z.Alive && !z.isMindControlled && !z.beforeDying;
		}
		catch
		{
			return false;
		}
	}

	public static Vector2 GetShootPosition(GloomShroom plant)
	{
		try
		{
			if (((Plant)plant).shoot != null)
			{
				Vector3 position = ((Plant)plant).shoot.position;
				return new Vector2(position.x, position.y);
			}
		}
		catch
		{
		}
		try
		{
			if (plant.center != null)
			{
				Vector3 position2 = plant.center.transform.position;
				return new Vector2(position2.x, position2.y);
			}
		}
		catch
		{
		}
		try
		{
			if (((Entity)plant).axis != null)
			{
				Vector3 position3 = ((Entity)plant).axis.position;
				return new Vector2(position3.x, position3.y);
			}
		}
		catch
		{
		}
		Vector3 position4 = ((Component)(object)plant).transform.position;
		return new Vector2(position4.x, position4.y);
	}

	public static void SpawnGloomParticle(Vector2 position, int row)
	{
		try
		{
			GameObject gameObject = global::MengxiLib.MelonLoader.ParticleBridge.SpawnLegacy(37, (Vector3)position, row, true);
			if (gameObject != null && GameAPP.board != null)
			{
				gameObject.transform.SetParent(GameAPP.board.transform);
			}
		}
		catch
		{
		}
	}

	private static void ApplyDamageToZombie(Zombie zombie, int damage, PlantType fromType)
	{
		if ((UnityEngine.Object)(object)zombie == null || damage <= 0)
		{
			return;
		}
		try
		{
			zombie.BodyTakeDamage(damage);
		}
		catch
		{
			try
			{
				zombie.BodyTakeDamage(damage);
			}
			catch
			{
			}
		}
	}
}
