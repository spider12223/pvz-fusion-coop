using Il2Cpp;
using MelonLoader;
using UnityEngine;

namespace GloomShroomPult.BepInEx;

internal static class GloomShroomPultTargeting
{
	public static bool HasNearbyZombie(GloomShroom plant)
	{
		return (Object)(object)FindNearbyZombie(plant) != null;
	}

	public static bool HasAheadZombie(GloomShroom plant)
	{
		return (Object)(object)FindAheadZombie(plant) != null;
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
		Vector2 attackOrigin = GetAttackOrigin(plant);
		if (((Entity)z).axis == null)
		{
			return false;
		}
		try
		{
			Vector3 position = ((Entity)z).axis.position;
			Vector2 vector = new Vector2(position.x, position.y) - attackOrigin;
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

	public static Zombie FindAheadZombie(GloomShroom plant)
	{
		Board board = ((Entity)plant).board;
		if ((((Object)(object)board != null) ? board.zombieArray : null) == null || ((Entity)plant).axis == null)
		{
			return null;
		}
		float x = ((Entity)plant).axis.position.x;
		int thePlantRow = ((Plant)plant).thePlantRow;
		Zombie result = null;
		float num = float.MaxValue;
		foreach (Zombie item in ((Entity)plant).board.zombieArray)
		{
			if ((Object)(object)item == null || !IsValidTarget(item, plant) || item.theZombieRow != thePlantRow)
			{
				continue;
			}
			float x2;
			try
			{
				if (((Entity)item).axis == null)
				{
					continue;
				}
				x2 = ((Entity)item).axis.position.x;
				goto IL_00b0;
			}
			catch
			{
			}
			continue;
			IL_00b0:
			if (x2 > x + 0.05f && x2 < num)
			{
				num = x2;
				result = item;
			}
		}
		return result;
	}

	private static Vector2 GetAttackOrigin(GloomShroom plant)
	{
		try
		{
			if (plant.center != null)
			{
				Vector3 position = plant.center.transform.position;
				return new Vector2(position.x, position.y);
			}
		}
		catch
		{
		}
		try
		{
			if (((Plant)plant).shoot != null)
			{
				Vector3 position2 = ((Plant)plant).shoot.position;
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
