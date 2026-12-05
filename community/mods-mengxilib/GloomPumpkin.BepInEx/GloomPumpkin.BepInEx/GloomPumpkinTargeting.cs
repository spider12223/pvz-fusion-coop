using Il2Cpp;
using MelonLoader;
using UnityEngine;

namespace GloomPumpkin.BepInEx;

internal static class GloomPumpkinTargeting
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
			if (!((Object)(object)item == null) && IsValidTarget(item, plant) && IsZombieInPlant3x3(plant, item))
			{
				return item;
			}
		}
		return null;
	}

	public static bool IsZombieInPlant3x3(GloomShroom plant, Zombie z)
	{
		if ((Object)(object)plant == null || (Object)(object)z == null)
		{
			return false;
		}
		int num = 1;
		int thePlantColumn = ((Plant)plant).thePlantColumn;
		if (thePlantColumn >= 0)
		{
			int zombieColumn = GetZombieColumn(z);
			if (zombieColumn >= 0 && Mathf.Abs(zombieColumn - thePlantColumn) <= num)
			{
				return Mathf.Abs(z.theZombieRow - ((Plant)plant).thePlantRow) <= num;
			}
			return false;
		}
		Vector2 shootPosition = GloomPumpkinCombat.GetShootPosition(plant);
		if (((Entity)z).axis == null)
		{
			return false;
		}
		try
		{
			Vector3 position = ((Entity)z).axis.position;
			Vector2 vector = new Vector2(position.x, position.y) - shootPosition;
			float num2 = 1.35f * ((float)num + 0.5f);
			return Mathf.Abs(vector.x) <= num2 && Mathf.Abs(vector.y) <= num2;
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
