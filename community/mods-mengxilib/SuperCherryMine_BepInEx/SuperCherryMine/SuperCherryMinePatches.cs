using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using Il2CppSystem;
using UnityEngine;

namespace SuperCherryMine;

[HarmonyPatch]
public static class SuperCherryMinePatches
{
	[HarmonyPatch(typeof(CherryMine), "DieEvent")]
	[HarmonyPrefix]
	public static bool DieEvent_Prefix(CherryMine __instance, Plant.DieReason reason)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if ((UnityEngine.Object)(object)__instance == null || (int)((Plant)__instance).thePlantType != 278)
			{
				return true;
			}
			if ((int)reason == 9)
			{
				return true;
			}
			Transform axis = ((Entity)__instance).axis;
			if (axis == null)
			{
				return true;
			}
			Vector3 position = axis.position;
			int thePlantRow = ((Plant)__instance).thePlantRow;
			int thePlantColumn = ((Plant)__instance).thePlantColumn;
			LayerMask zombieLayer = ((Entity)__instance).zombieLayer;
			PlantType thePlantType = ((Plant)__instance).thePlantType;
			AoeDamage.SmallBombPotato(new Vector3(position.x, position.y, position.z), 1.5f, zombieLayer, thePlantRow, 1800, thePlantType, (Il2CppSystem.Action<Zombie>)null);
			CreateCherryBombsIn3x3Grid((Plant)(object)__instance, thePlantColumn, thePlantRow, position);
			try
			{
				try
				{
					global::MengxiLib.MelonLoader.ParticleBridge.SpawnLegacy(8, position, thePlantRow, true);
				}
				catch
				{
				}
				GameAPP.PlaySound(47, 0.5f, 1f);
				ScreenShake.TriggerShake(0.15f);
			}
			catch
			{
			}
			((Plant)__instance).isCrashed = true;
			return false;
		}
		catch (System.Exception ex)
		{
			ManualLogSource logger = Core.Logger;
			if (logger != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(26, 2, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[超级樱桃炸弹] DieEvent补丁执行失败: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("\n");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.StackTrace);
				}
				logger.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
			return true;
		}
	}

	public static void CreateCherryBombsIn3x3Grid(Plant plant, int centerColumn, int centerRow, Vector3 centerPosition)
	{
		if ((UnityEngine.Object)(object)plant == null || (UnityEngine.Object)(object)Board.Instance == null)
		{
			return;
		}
		LayerMask zombieLayer = ((Entity)plant).zombieLayer;
		try
		{
			for (int i = centerColumn - 1; i <= centerColumn + 1; i++)
			{
				for (int j = centerRow - 1; j <= centerRow + 1; j++)
				{
					try
					{
						int num = j;
						if (num < 0)
						{
							num = 0;
						}
						if (num >= 5)
						{
							num = 4;
						}
						Vector3 gridCellPosition = GetGridCellPosition(i, j, centerColumn, centerRow, centerPosition);
						Board.Instance.boardAction.CreateCherryExplode((Vector2)gridCellPosition, num, (CherryBombType)0, 1800, (PlantType)278, (Il2CppSystem.Action<Zombie>)null, true);
						Vector2 vector = new Vector2(gridCellPosition.x, gridCellPosition.y);
						Vector2 pointA = vector - new Vector2(1.5f, 1.5f);
						Vector2 pointB = vector + new Vector2(1.5f, 1.5f);
						foreach (Collider2D item in Physics2D.OverlapAreaAll(pointA, pointB, zombieLayer.m_Mask))
						{
							if (item != null && item.gameObject != null && item.gameObject.TryGetComponent<Zombie>(out var component) && (UnityEngine.Object)(object)component != null && !component.isMindControlled)
							{
								component.BodyTakeDamage(1800);
							}
						}
					}
					catch
					{
					}
				}
			}
		}
		catch (System.Exception ex)
		{
			ManualLogSource logger = Core.Logger;
			if (logger != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(23, 2, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[超级樱桃炸弹] 创建3×3樱桃炸弹失败: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("\n");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.StackTrace);
				}
				logger.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	public static Vector3 GetGridCellPosition(int column, int row, int centerColumn, int centerRow, Vector3 centerPosition)
	{
		try
		{
			int num = column - centerColumn;
			int num2 = row - centerRow;
			float num3 = 0.9f;
			float num4 = 1.2f;
			float num5 = (float)num * num3;
			float num6 = (float)num2 * num4;
			return new Vector3(centerPosition.x + num5, centerPosition.y + num6, centerPosition.z);
		}
		catch
		{
			return centerPosition;
		}
	}
}
