using Il2Cpp;
using MelonLoader;
using UnityEngine;

namespace GloomPumpkin.BepInEx;

internal static class GloomPumpkinCombat
{
	public static void ApplyMeleeSingleBurst(GloomShroom plant)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)plant == null))
		{
			Vector2 shootPosition = GetShootPosition(plant);
			int num = ((Plant)plant).thePlantColumn;
			int thePlantRow = ((Plant)plant).thePlantRow;
			if (num < 0)
			{
				num = ResolveGridColumn(shootPosition.x);
			}
			int damage = ((((Plant)plant).attackDamage > 0) ? ((Plant)plant).attackDamage : 200);
			ApplyGloomAreaBurst(shootPosition, num, thePlantRow, damage, ((Plant)plant).thePlantType);
		}
	}

	internal static void ApplyGloomAreaBurst(Vector2 effectCenter, int gridCol, int gridRow, int damage, PlantType fromType)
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
		DamageZombiesIn3x3Grid(ResolveBoard(), gridCol, gridRow, damage, fromType);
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

	private static void DamageZombiesIn3x3Grid(Board board, int centerCol, int centerRow, int damage, PlantType fromType)
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		if ((((Object)(object)board != null) ? board.zombieArray : null) == null)
		{
			return;
		}
		int num = 1;
		bool flag = centerCol >= 0;
		foreach (Zombie item in board.zombieArray)
		{
			if ((Object)(object)item == null || !IsValidBulletTarget(item))
			{
				continue;
			}
			if (flag)
			{
				int zombieColumn = GetZombieColumn(item);
				if (zombieColumn < 0 || Mathf.Abs(zombieColumn - centerCol) > num || Mathf.Abs(item.theZombieRow - centerRow) > num)
				{
					continue;
				}
			}
			else if (Mathf.Abs(item.theZombieRow - centerRow) > num)
			{
				continue;
			}
			ApplyDamageToZombie(item, damage, fromType);
		}
	}

	private static Board ResolveBoard()
	{
		try
		{
			if ((Object)(object)Board.Instance != null)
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

	private static int ResolveGridColumn(float worldX)
	{
		try
		{
			if ((Object)(object)Mouse.Instance != null)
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
			if ((Object)(object)Mouse.Instance != null)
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
		if ((Object)(object)zombie == null || damage <= 0)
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
