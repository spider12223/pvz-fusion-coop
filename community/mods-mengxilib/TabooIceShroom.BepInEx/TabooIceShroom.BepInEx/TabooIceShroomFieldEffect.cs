using Il2Cpp;
using MelonLoader;
using System;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace TabooIceShroom.BepInEx;

internal static class TabooIceShroomFieldEffect
{
	internal static void Apply(IceShroom sourcePlant)
	{
		Board val = (((UnityEngine.Object)(object)sourcePlant != null) ? ((Entity)sourcePlant).board : null) ?? Board.Instance;
		if (!((UnityEngine.Object)(object)val == null))
		{
			FreezeAllZombies(val, 30f);
			TabooIceDeathrattleTracker.MarkAllOnBoard(val);
		}
	}

	private static void FreezeAllZombies(Board board, float seconds)
	{
		try
		{
			Vector2 zero = Vector2.zero;
			if (board.boardAction != null)
			{
				try
				{
					board.boardAction.CreateFreeze(zero, seconds, true);
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
		List<Zombie> zombieArray = board.zombieArray;
		if (zombieArray == null)
		{
			return;
		}
		for (int i = 0; i < zombieArray.Count; i++)
		{
			Zombie val = zombieArray[i];
			if (TabooIceDeathrattleTracker.IsValidTarget(val))
			{
				try
				{
					val.SetFreeze(seconds, 0);
				}
				catch
				{
				}
			}
		}
	}

	internal static void ApplyColdToZombiesIn3x3(Board board, int centerCol, int centerRow, float coldDuration, int coldLevel)
	{
		ForEachZombieIn3x3(board, centerCol, centerRow, (Zombie z) =>
		{
			z.SetCold(coldDuration, coldLevel, false);
		});
	}

	internal static void FreezeZombiesIn3x3(Board board, int centerCol, int centerRow, float seconds)
	{
		ForEachZombieIn3x3(board, centerCol, centerRow, (Zombie z) =>
		{
			z.SetFreeze(seconds, 0);
		});
		try
		{
			Mouse instance = Mouse.Instance;
			if (!((UnityEngine.Object)(object)instance == null) && (((UnityEngine.Object)(object)board != null) ? board.boardAction : null) != null)
			{
				Vector2 vector = new Vector2(instance.GetBoxXFromColumn(centerCol), instance.GetBoxYFromRow(centerRow));
				board.boardAction.CreateFreeze(vector, seconds, true);
			}
		}
		catch
		{
		}
	}

	private static void ForEachZombieIn3x3(Board board, int centerCol, int centerRow, Action<Zombie> action)
	{
		if ((((UnityEngine.Object)(object)board != null) ? board.zombieArray : null) == null || action == null)
		{
			return;
		}
		for (int i = 0; i < board.zombieArray.Count; i++)
		{
			Zombie val = board.zombieArray[i];
			if (!TabooIceDeathrattleTracker.IsValidTarget(val))
			{
				continue;
			}
			try
			{
				if (Mathf.Abs(val.theZombieRow - centerRow) <= 1 && Mathf.Abs(val.Column - centerCol) <= 1)
				{
					action(val);
				}
			}
			catch
			{
			}
		}
	}
}
