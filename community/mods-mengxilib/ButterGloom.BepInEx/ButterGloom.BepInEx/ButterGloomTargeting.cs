using Il2Cpp;
using MelonLoader;
using UnityEngine;

namespace ButterGloom.BepInEx;

internal static class ButterGloomTargeting
{
	public static bool HasNearbyZombie(GloomShroom plant)
	{
		return (Object)(object)FindNearbyZombie(plant) != null;
	}

	public static Zombie FindNearbyZombie(GloomShroom plant)
	{
		Board board = ((Entity)plant).board;
		if ((((Object)(object)board != null) ? board.zombieArray : null) == null)
		{
			return null;
		}
		foreach (Zombie item in ((Entity)plant).board.zombieArray)
		{
			if (!((Object)(object)item == null) && IsValidTarget(item, plant) && IsZombieInPlantArea(plant, item))
			{
				return item;
			}
		}
		return null;
	}

	public static bool IsZombieInPlantArea(GloomShroom plant, Zombie z)
	{
		if ((Object)(object)plant == null || (Object)(object)z == null)
		{
			return false;
		}
		int bulletAreaGridRange = ButterGloomStarState.GetBulletAreaGridRange(plant);
		int thePlantColumn = ((Plant)plant).thePlantColumn;
		if (thePlantColumn >= 0)
		{
			int zombieColumn = GetZombieColumn(z);
			if (zombieColumn >= 0 && Mathf.Abs(zombieColumn - thePlantColumn) <= bulletAreaGridRange)
			{
				return Mathf.Abs(z.theZombieRow - ((Plant)plant).thePlantRow) <= bulletAreaGridRange;
			}
			return false;
		}
		Vector2 attackOrigin = GetAttackOrigin(plant);
		if (((Entity)z).axis == null)
		{
			return false;
		}
		try
		{
			Vector3 position = ((Entity)z).axis.position;
			Vector2 vector = new Vector2(position.x, position.y) - attackOrigin;
			float num = 1.35f * ((float)bulletAreaGridRange + 0.5f);
			return Mathf.Abs(vector.x) <= num && Mathf.Abs(vector.y) <= num;
		}
		catch
		{
			return false;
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

	private static Vector2 GetAttackOrigin(GloomShroom plant)
	{
		return ButterGloomCombat.GetShootPosition(plant);
	}

	private static bool IsValidTarget(Zombie z, GloomShroom plant)
	{
		try
		{
			if (!z.Alive || z.isMindControlled || z.beforeDying)
			{
				return false;
			}
		}
		catch
		{
			return false;
		}
		try
		{
			if (((Plant)plant).SearchUniqueZombie(z))
			{
				return true;
			}
		}
		catch
		{
			return true;
		}
		return true;
	}
}
