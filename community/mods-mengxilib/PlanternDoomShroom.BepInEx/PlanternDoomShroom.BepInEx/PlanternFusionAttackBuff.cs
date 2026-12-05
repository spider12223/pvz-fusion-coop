using Il2Cpp;
using MelonLoader;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace PlanternDoomShroom.BepInEx;

internal static class PlanternFusionAttackBuff
{
	private static readonly Dictionary<int, int> BaseAttackByPlantId = new Dictionary<int, int>();

	private static FieldInfo _boardLightLevelField;

	private static float _lastTickTime = -1f;

	private static int _cachedLightLevel;

	private static int _cachedAttackBonus;

	private static float _cachedBonusTime = -1f;

	private const float TickInterval = 0.2f;

	public static void Reset()
	{
		BaseAttackByPlantId.Clear();
		_lastTickTime = -1f;
		_cachedLightLevel = 0;
		_cachedAttackBonus = 0;
		_cachedBonusTime = -1f;
	}

	internal static int GetCurrentAttackBonus()
	{
		if (!PlanternDoomShroomGameState.ExplosionEffectsActive)
		{
			return 0;
		}
		RefreshLightBonusCache();
		return _cachedAttackBonus;
	}

	internal static void ForceTick()
	{
		_lastTickTime = -1f;
		Tick();
	}

	public static void Tick()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (PlanternDoomShroomGameState.ExplosionEffectsActive && !((Object)(object)Board.Instance == null))
		{
			_ = GameAPP.theGameStatus;
		}
	}

	private static void RefreshLightBonusCache()
	{
		float time = Time.time;
		if (!(_cachedBonusTime >= 0f) || !(time - _cachedBonusTime < 0.2f))
		{
			_cachedBonusTime = time;
			_cachedLightLevel = GetBoardLightLevel(Board.Instance);
			_cachedAttackBonus = Mathf.Max(0, Mathf.RoundToInt((float)_cachedLightLevel * 0.5f));
		}
	}

	private static int GetBoardLightLevel(Board board)
	{
		if ((Object)(object)board == null)
		{
			return 0;
		}
		int num = 0;
		try
		{
			GridSystem gridSystem = board.gridSystem;
			if (gridSystem != null)
			{
				int columnNum = board.columnNum;
				int rowNum = board.rowNum;
				for (int i = 0; i < columnNum; i++)
				{
					for (int j = 0; j < rowNum; j++)
					{
						BoardGrid grid = gridSystem.GetGrid(i, j);
						if (grid != null && grid.lightLevel > num)
						{
							num = grid.lightLevel;
						}
					}
				}
			}
		}
		catch
		{
		}
		if (num > 0)
		{
			return num;
		}
		try
		{
			if (_boardLightLevelField == null)
			{
				_boardLightLevelField = typeof(Board).GetField("lightLevel", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			}
			if (_boardLightLevelField != null)
			{
				object value = _boardLightLevelField.GetValue(board);
				if (value != null)
				{
					return Mathf.Max(0, (int)value);
				}
			}
		}
		catch
		{
		}
		return num;
	}
}
