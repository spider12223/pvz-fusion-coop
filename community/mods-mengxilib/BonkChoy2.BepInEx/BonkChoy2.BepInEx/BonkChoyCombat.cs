using Il2Cpp;
using MelonLoader;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace BonkChoy2.BepInEx;

internal static class BonkChoyCombat
{
	internal enum Side
	{
		None = 0,
		Left = -1,
		Right = 1
	}

	internal struct TargetScan
	{
		internal bool HasLeft;

		internal bool HasRight;

		internal bool HasCenter;

		internal Side PreferredSide;
	}

	internal static TargetScan ScanAdjacentTargets(Plant plant)
	{
		TargetScan result = default;
		if (!((Object)(object)plant == null))
		{
			Board board = ((Entity)plant).board;
			if ((((Object)(object)board != null) ? board.zombieArray : null) != null)
			{
				int thePlantColumn = plant.thePlantColumn;
				int thePlantRow = plant.thePlantRow;
				if (thePlantColumn < 0 || thePlantRow < 0)
				{
					return result;
				}
				List<Zombie> zombieArray = ((Entity)plant).board.zombieArray;
				for (int i = 0; i < zombieArray.Count; i++)
				{
					Zombie val = zombieArray[i];
					if (IsValidTarget(val) && (GetZombieRow(val) == thePlantRow || val.theZombieRow == thePlantRow))
					{
						int zombieGridColumn = GetZombieGridColumn(val);
						if (IsOnSameCell(thePlantColumn, zombieGridColumn))
						{
							result.HasCenter = true;
						}
						else if (IsOnLeftSide(thePlantColumn, zombieGridColumn))
						{
							result.HasLeft = true;
						}
						else if (IsOnRightSide(thePlantColumn, zombieGridColumn))
						{
							result.HasRight = true;
						}
						else if (IsZombieInMeleeRangeByPosition(plant, val))
						{
							result.HasCenter = true;
						}
					}
				}
				if (result.HasLeft && !result.HasRight && !result.HasCenter)
				{
					result.PreferredSide = Side.Left;
				}
				else if (result.HasRight && !result.HasLeft && !result.HasCenter)
				{
					result.PreferredSide = Side.Right;
				}
				else if (result.HasLeft)
				{
					result.PreferredSide = Side.Left;
				}
				else if (result.HasRight)
				{
					result.PreferredSide = Side.Right;
				}
				return result;
			}
		}
		return result;
	}

	internal static bool HasAdjacentTarget(Plant plant)
	{
		return (Object)(object)PickSingleMeleeTarget(plant) != null;
	}

	internal static void DealSingleMeleeDamage(Plant plant)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		Zombie val = PickSingleMeleeTarget(plant);
		if (!((Object)(object)val == null))
		{
			DealDamage(val, 15, plant.thePlantType);
		}
	}

	internal static void DealArea3x3Damage(Plant plant)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		bool flag;
		if ((Object)(object)plant == null)
		{
			flag = false;
		}
		else
		{
			Board board = ((Entity)plant).board;
			flag = (((Object)(object)board != null) ? board.zombieArray : null) != null;
		}
		if (!flag)
		{
			return;
		}
		PlantType thePlantType = plant.thePlantType;
		List<Zombie> zombieArray = ((Entity)plant).board.zombieArray;
		for (int i = 0; i < zombieArray.Count; i++)
		{
			Zombie zombie = zombieArray[i];
			if (IsValidTarget(zombie) && IsZombieInArea3x3(plant, zombie))
			{
				DealDamage(zombie, 60, thePlantType);
			}
		}
	}

	internal static bool IsZombieInArea3x3(Plant plant, Zombie zombie)
	{
		if ((Object)(object)plant == null || (Object)(object)zombie == null)
		{
			return false;
		}
		if (IsZombieInArea3x3ByPosition(plant, zombie))
		{
			return true;
		}
		int thePlantColumn = plant.thePlantColumn;
		int thePlantRow = plant.thePlantRow;
		if (thePlantColumn < 0 || thePlantRow < 0)
		{
			return false;
		}
		int zombieGridColumn = GetZombieGridColumn(zombie);
		int num = GetZombieRow(zombie);
		if (num < 0)
		{
			num = zombie.theZombieRow;
		}
		if (zombieGridColumn >= 0 && num >= 0 && Mathf.Abs(zombieGridColumn - thePlantColumn) <= 1)
		{
			return Mathf.Abs(num - thePlantRow) <= 1;
		}
		return false;
	}

	internal static bool IsZombieInMeleeRange(Plant plant, Zombie zombie)
	{
		if ((Object)(object)plant == null || (Object)(object)zombie == null)
		{
			return false;
		}
		int thePlantColumn = plant.thePlantColumn;
		int thePlantRow = plant.thePlantRow;
		if (thePlantColumn < 0 || thePlantRow < 0)
		{
			return IsZombieInMeleeRangeByPosition(plant, zombie);
		}
		int num = GetZombieRow(zombie);
		if (num < 0)
		{
			num = zombie.theZombieRow;
		}
		if (num != thePlantRow)
		{
			return false;
		}
		int zombieGridColumn = GetZombieGridColumn(zombie);
		if (zombieGridColumn < 0 || !IsInAttackRange(thePlantColumn, zombieGridColumn))
		{
			return IsZombieInMeleeRangeByPosition(plant, zombie);
		}
		return true;
	}

	private static Zombie PickSingleMeleeTarget(Plant plant)
	{
		bool flag;
		if ((Object)(object)plant == null)
		{
			flag = false;
		}
		else
		{
			Board board = ((Entity)plant).board;
			flag = (((Object)(object)board != null) ? board.zombieArray : null) != null;
		}
		if (!flag)
		{
			return null;
		}
		Zombie result = null;
		int num = int.MaxValue;
		List<Zombie> zombieArray = ((Entity)plant).board.zombieArray;
		for (int i = 0; i < zombieArray.Count; i++)
		{
			Zombie val = zombieArray[i];
			if (IsValidTarget(val) && IsZombieInMeleeRange(plant, val))
			{
				int targetPriority = GetTargetPriority(plant, val);
				if (targetPriority < num)
				{
					num = targetPriority;
					result = val;
				}
			}
		}
		return result;
	}

	private static int GetTargetPriority(Plant plant, Zombie zombie)
	{
		int thePlantColumn = plant.thePlantColumn;
		int zombieGridColumn = GetZombieGridColumn(zombie);
		if (thePlantColumn >= 0 && zombieGridColumn >= 0 && zombieGridColumn == thePlantColumn)
		{
			return 0;
		}
		if (((Entity)plant).axis != null && ((Entity)zombie).axis != null)
		{
			float num = Vector3.Distance(((Entity)plant).axis.position, ((Entity)zombie).axis.position);
			return 100 + Mathf.RoundToInt(num * 100f);
		}
		if (thePlantColumn >= 0 && zombieGridColumn >= 0)
		{
			return 1000 + Mathf.Abs(zombieGridColumn - thePlantColumn);
		}
		return 2147483646;
	}

	internal static int GetZombieRow(Zombie zombie)
	{
		try
		{
			if ((((Object)(object)zombie != null) ? ((Entity)zombie).axis : null) != null)
			{
				Vector3 position = ((Entity)zombie).axis.position;
				if ((Object)(object)Mouse.Instance != null)
				{
					return Mouse.Instance.GetRowFromY(position.x, position.y);
				}
				return Lawnf.GetRowFromY(position.y);
			}
		}
		catch
		{
		}
		if ((Object)(object)zombie == null)
		{
			return -1;
		}
		return zombie.theZombieRow;
	}

	internal static int GetZombieGridColumn(Zombie zombie)
	{
		try
		{
			if (zombie.Column >= 0)
			{
				return zombie.Column;
			}
		}
		catch
		{
		}
		return GetZombieColumn(zombie);
	}

	private static bool IsZombieInArea3x3ByPosition(Plant plant, Zombie zombie)
	{
		if ((((Object)(object)plant != null) ? ((Entity)plant).axis : null) == null || (((Object)(object)zombie != null) ? ((Entity)zombie).axis : null) == null)
		{
			return false;
		}
		Vector3 position = ((Entity)plant).axis.position;
		Vector3 position2 = ((Entity)zombie).axis.position;
		int num = 1;
		float cellWidth = GetCellWidth(plant.thePlantColumn);
		float cellHeight = GetCellHeight(plant.thePlantRow);
		float num2 = cellWidth * ((float)num + 0.5f);
		float num3 = cellHeight * ((float)num + 0.5f);
		if (Mathf.Abs(position2.x - position.x) <= num2)
		{
			return Mathf.Abs(position2.y - position.y) <= num3;
		}
		return false;
	}

	private static bool IsZombieInMeleeRangeByPosition(Plant plant, Zombie zombie)
	{
		if ((((Object)(object)plant != null) ? ((Entity)plant).axis : null) == null || (((Object)(object)zombie != null) ? ((Entity)zombie).axis : null) == null)
		{
			return false;
		}
		Vector3 position = ((Entity)plant).axis.position;
		Vector3 position2 = ((Entity)zombie).axis.position;
		float num = GetCellWidth(plant.thePlantColumn) * 2.5f;
		float num2 = GetCellHeight(plant.thePlantRow) * 0.6f;
		if (Mathf.Abs(position2.x - position.x) <= num)
		{
			return Mathf.Abs(position2.y - position.y) <= num2;
		}
		return false;
	}

	private static float GetCellWidth(int col)
	{
		try
		{
			int num = ((col >= 0) ? col : 0);
			float num2 = Mathf.Abs(Lawnf.GetBoxXFromColumn(num + 1) - Lawnf.GetBoxXFromColumn(num));
			if (num2 > 0.01f)
			{
				return num2;
			}
		}
		catch
		{
		}
		return 1.35f;
	}

	private static float GetCellHeight(int row)
	{
		try
		{
			if ((Object)(object)Mouse.Instance != null && row >= 0)
			{
				float num = Mathf.Abs(Mouse.Instance.GetBoxYFromRow(row + 1) - Mouse.Instance.GetBoxYFromRow(row));
				if (num > 0.01f)
				{
					return num;
				}
			}
		}
		catch
		{
		}
		return 1.35f;
	}

	internal static void PlayBonkSound()
	{
		try
		{
			GameAPP.PlaySound(64, 1f, 1f);
		}
		catch
		{
		}
	}

	private static bool IsInAttackRange(int plantCol, int zCol)
	{
		if (zCol >= 0)
		{
			return Mathf.Abs(zCol - plantCol) <= 2;
		}
		return false;
	}

	private static bool IsOnSameCell(int plantCol, int zCol)
	{
		if (zCol >= 0)
		{
			return zCol == plantCol;
		}
		return false;
	}

	private static bool IsOnLeftSide(int plantCol, int zCol)
	{
		if (zCol >= 0 && zCol - plantCol <= -1)
		{
			return zCol - plantCol >= -2;
		}
		return false;
	}

	private static bool IsOnRightSide(int plantCol, int zCol)
	{
		if (zCol >= 0 && zCol - plantCol >= 1)
		{
			return zCol - plantCol <= 2;
		}
		return false;
	}

	private static void DealDamage(Zombie zombie, int damage, PlantType fromType)
	{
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

	private static int GetZombieColumn(Zombie zombie)
	{
		try
		{
			if ((((Object)(object)zombie != null) ? ((Entity)zombie).axis : null) == null)
			{
				return -1;
			}
			float x = ((Entity)zombie).axis.position.x;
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

	internal static bool IsValidTarget(Zombie zombie)
	{
		if ((Object)(object)zombie == null || ((Component)(object)zombie).gameObject == null || !((Component)(object)zombie).gameObject.activeInHierarchy)
		{
			return false;
		}
		try
		{
			if (!zombie.Alive || zombie.beforeDying || zombie.isMindControlled)
			{
				return false;
			}
		}
		catch
		{
			return false;
		}
		return true;
	}
}
