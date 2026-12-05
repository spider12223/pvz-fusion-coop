using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace MowerPumpkin.BepInEx;

internal static class MowerPumpkinUtil
{
	internal struct PlantSnapshot
	{
		public int MaxHealth;

		public int Health;

		public int Shield;

		public int AttackDamage;

		public int MagnetCount;

		public float[] Timers;
	}

	private static bool IsOurPlant(Plant plant)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)plant != null)
		{
			return (int)plant.thePlantType == 8001;
		}
		return false;
	}

	private static void LogError(string what, Exception ex)
	{
		ManualLogSource pluginLog = Core.PluginLog;
		if (pluginLog != null)
		{
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(10, 2, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[小推车保护壳] ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(what);
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("：");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			pluginLog.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
	}

	internal static void HealFromIron(Plant plant)
	{
		try
		{
			if (IsOurPlant(plant) && !plant.dying && !plant.isCrashed)
			{
				int num = ((plant.thePlantMaxHealth > 0) ? plant.thePlantMaxHealth : 8000);
				int num2 = plant.thePlantHealth + 1000;
				if (num2 > num)
				{
					num2 = num;
				}
				if (num2 < 0)
				{
					num2 = 0;
				}
				plant.thePlantHealth = num2;
				RefreshHealthText(plant);
			}
		}
		catch (Exception ex)
		{
			LogError("铁器回血失败", ex);
		}
	}

	internal static void RefreshHealthText(Plant plant)
	{
		try
		{
			if (!((UnityEngine.Object)(object)plant == null) && !(((Component)(object)plant).gameObject == null) && ((Component)(object)plant).gameObject.activeInHierarchy && !((UnityEngine.Object)(object)((Entity)plant).board == null) && plant.thePlantColumn >= 0 && plant.thePlantRow >= 0)
			{
				plant.UpdateText();
			}
		}
		catch
		{
		}
	}

	internal static void ResetRowMower(int row)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			Board instance = Board.Instance;
			if ((UnityEngine.Object)(object)instance == null || row < 0 || row >= instance.rowNum || instance.boardTag.disableMower)
			{
				return;
			}
			List<Mower> mowerArray = instance.mowerArray;
			if (mowerArray != null)
			{
				for (int num = mowerArray.Count - 1; num >= 0; num--)
				{
					Mower val = mowerArray[num];
					if (!((UnityEngine.Object)(object)val == null) && val.theMowerRow == row)
					{
						try
						{
							val.Die();
						}
						catch (Exception ex)
						{
							LogError("销毁旧小推车失败", ex);
						}
					}
				}
			}
			if (CreateMower.Instance != null)
			{
				CreateMower.Instance.SetMower(PickMowerType(instance, row), -6.6f, row);
			}
		}
		catch (Exception ex2)
		{
			LogError("重置小推车失败", ex2);
		}
	}

	private static MowerType PickMowerType(Board board, int row)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Invalid comparison between Unknown and I4
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			BoxType[] array = board.roadType;
			if (array != null && row < array.Length)
			{
				BoxType val = array[row];
				if ((int)val == 1 || (int)val == 5)
				{
					return (MowerType)1;
				}
			}
		}
		catch
		{
		}
		return (MowerType)0;
	}

	internal static bool IsCellEmptyExceptSelf(Plant self, int column, int row)
	{
		try
		{
			List<Plant> list = Lawnf.Get1x1Plants(column, row);
			if (list == null)
			{
				return false;
			}
			foreach (Plant item in list)
			{
				if ((UnityEngine.Object)(object)item != null && (UnityEngine.Object)(object)item != (UnityEngine.Object)(object)self)
				{
					return false;
				}
			}
			return true;
		}
		catch (Exception ex)
		{
			LogError("枚举同格植物失败", ex);
			return false;
		}
	}

	internal static Plant FindProtectorAt(int column, int row)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Invalid comparison between Unknown and I4
		try
		{
			if (column < 0 || row < 0)
			{
				return null;
			}
			List<Plant> list = Lawnf.Get1x1Plants(column, row);
			if (list == null)
			{
				return null;
			}
			foreach (Plant item in list)
			{
				if (!((UnityEngine.Object)(object)item == null) && !item.isCrashed && item.thePlantHealth > 0 && (int)item.thePlantType == 8001)
				{
					return item;
				}
			}
		}
		catch (Exception ex)
		{
			LogError("查找本格保护壳失败", ex);
		}
		return null;
	}

	internal static bool HasProtectorAt(int column, int row)
	{
		return (UnityEngine.Object)(object)FindProtectorAt(column, row) != null;
	}

	internal static void DamageStructure(Plant plant, int damage)
	{
		try
		{
			if (!((UnityEngine.Object)(object)plant == null) && damage > 0 && !plant.isCrashed && !plant.dying)
			{
				int num = plant.thePlantHealth - damage;
				plant.thePlantHealth = ((num > 0) ? num : 0);
				RefreshHealthText(plant);
			}
		}
		catch (Exception ex)
		{
			LogError("保护壳承伤失败", ex);
		}
	}

	internal static bool IsCarryable(Plant plant)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if ((UnityEngine.Object)(object)plant == null || plant.dying || plant.isCrashed || ((Component)(object)plant).gameObject == null)
			{
				return false;
			}
			PlantType thePlantType = plant.thePlantType;
			if (TypeMgr.FlyingPlants(thePlantType) || plant.plantTag.flyingPlant)
			{
				return false;
			}
			if (TypeMgr.IsPot(thePlantType) || plant.plantTag.potPlant)
			{
				return false;
			}
			if (TypeMgr.IsLily(thePlantType) || plant.isLily)
			{
				return false;
			}
			return true;
		}
		catch
		{
			return false;
		}
	}

	internal static PlantSnapshot Capture(Plant plant)
	{
		PlantSnapshot result = default;
		try
		{
			result.MaxHealth = plant.thePlantMaxHealth;
			result.Health = plant.thePlantHealth;
			result.Shield = plant.theShieldHealth;
			result.AttackDamage = plant.attackDamage;
			result.MagnetCount = plant.magnetCount;
			Il2CppStructArray<float> timers = plant.Timers;
			if (timers != null && timers.Length > 0)
			{
				result.Timers = new float[timers.Length];
				for (int i = 0; i < timers.Length; i++)
				{
					result.Timers[i] = timers[i];
				}
			}
		}
		catch (Exception ex)
		{
			LogError("快照植物状态失败", ex);
		}
		return result;
	}

	internal static void Restore(Plant plant, PlantSnapshot snap)
	{
		try
		{
			if ((UnityEngine.Object)(object)plant == null)
			{
				return;
			}
			if (snap.MaxHealth > 0)
			{
				plant.thePlantMaxHealth = snap.MaxHealth;
			}
			plant.thePlantHealth = snap.Health;
			plant.theShieldHealth = snap.Shield;
			plant.attackDamage = snap.AttackDamage;
			plant.magnetCount = snap.MagnetCount;
			if (snap.Timers != null && snap.Timers.Length != 0)
			{
				Il2CppStructArray<float> timers = plant.Timers;
				if (timers != null && timers.Length > 0)
				{
					int num = Math.Min(timers.Length, snap.Timers.Length);
					for (int i = 0; i < num; i++)
					{
						timers[i] = snap.Timers[i];
					}
				}
			}
			RefreshHealthText(plant);
		}
		catch (Exception ex)
		{
			LogError("回填植物状态失败", ex);
		}
	}
}
