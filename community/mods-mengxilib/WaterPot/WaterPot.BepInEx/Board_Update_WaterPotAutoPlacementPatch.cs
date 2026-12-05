using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace WaterPot.BepInEx;

[HarmonyPatch(typeof(Board), "Update")]
internal static class Board_Update_WaterPotAutoPlacementPatch
{
	private static float s_nextScanTime;

	private const float ScanInterval = 0.5f;

	private const float SpawnDelaySeconds = 2f;

	private static readonly System.Collections.Generic.Dictionary<Vector2Int, float> s_pendingSpawnTimes = new System.Collections.Generic.Dictionary<Vector2Int, float>();

	[HarmonyPostfix]
	public static void Postfix(Board __instance)
	{
		if (!((UnityEngine.Object)(object)__instance == null) && !((UnityEngine.Object)(object)CreatePlant.Instance == null) && !(Time.time < s_nextScanTime))
		{
			s_nextScanTime = Time.time + 0.5f;
			TryAttachMissingWaterPots(__instance);
		}
	}

	private static void TryAttachMissingWaterPots(Board board)
	{
		int num = Mathf.Max(board.columnNum, 0);
		int num2 = Mathf.Max(board.rowNum, 0);
		for (int i = 0; i < num; i++)
		{
			for (int j = 0; j < num2; j++)
			{
				if (!NeedsWaterPot(i, j, board))
				{
					ClearPendingRequest(i, j);
				}
				else if (HasWaitedLongEnough(i, j))
				{
					TrySpawnWaterPot(i, j);
				}
			}
		}
	}

	private static bool NeedsWaterPot(int column, int row, Board board)
	{
		if (!WaterPotGridUtility.ContainsWaterPotAt(column, row) && HasWaterPlant(column, row))
		{
			return !IsWaterBox(board, column, row);
		}
		return false;
	}

	private static bool HasWaterPlant(int column, int row)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Invalid comparison between Unknown and I4
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		Il2CppSystem.Collections.Generic.List<Plant> list = Lawnf.Get1x1Plants(column, row);
		if (list == null || list.Count == 0)
		{
			return false;
		}
		for (int i = 0; i < list.Count; i++)
		{
			Plant val = list[i];
			if (!((UnityEngine.Object)(object)val == null))
			{
				if ((int)val.thePlantType == 2012)
				{
					return false;
				}
				if (TypeMgr.IsWaterPlant(val.thePlantType))
				{
					return true;
				}
			}
		}
		return false;
	}

	private static bool IsWaterBox(Board board, int column, int row)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		try
		{
			return (int)board.GetBoxType(column, row) == 1;
		}
		catch
		{
			return false;
		}
	}

	private static void TrySpawnWaterPot(int column, int row)
	{
		try
		{
			ClearPendingRequest(column, row);
			CreatePlant.Instance.SetPlant(column, row, (PlantType)2012, (Plant)null, default(Vector2), false, true, (Plant)null);
		}
		catch (Exception ex)
		{
			Debug.LogWarning($"[WaterPot] 自动补全水盆失败({column},{row}): {ex.Message}");
		}
	}

	private static bool HasWaitedLongEnough(int column, int row)
	{
		Vector2Int key = new Vector2Int(column, row);
		float time = Time.time;
		if (!s_pendingSpawnTimes.TryGetValue(key, out var value))
		{
			s_pendingSpawnTimes[key] = time + 2f;
			return false;
		}
		if (time >= value)
		{
			s_pendingSpawnTimes.Remove(key);
			return true;
		}
		return false;
	}

	private static void ClearPendingRequest(int column, int row)
	{
		Vector2Int key = new Vector2Int(column, row);
		s_pendingSpawnTimes.Remove(key);
	}
}
