using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace MowerPumpkin.BepInEx;

public class MowerPumpkinManager : MonoBehaviour
{
	private const float ScanInterval = 0.25f;

	private readonly System.Collections.Generic.Dictionary<long, float> _progress = new System.Collections.Generic.Dictionary<long, float>();

	private readonly System.Collections.Generic.HashSet<long> _seen = new System.Collections.Generic.HashSet<long>();

	private readonly System.Collections.Generic.List<long> _stale = new System.Collections.Generic.List<long>();

	private float _accumulator;

	public MowerPumpkinManager()
		: base(ClassInjector.DerivedConstructorPointer<MowerPumpkinManager>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public MowerPumpkinManager(IntPtr pointer)
		: base(pointer)
	{
	}

	private void Update()
	{
		try
		{
			if (!InLevel())
			{
				if (_progress.Count > 0)
				{
					_progress.Clear();
				}
				_accumulator = 0f;
				return;
			}
			if (!IsRunning())
			{
				_accumulator = 0f;
				return;
			}
			_accumulator += Time.deltaTime;
			if (!(_accumulator < 0.25f))
			{
				float accumulator = _accumulator;
				_accumulator = 0f;
				Scan(accumulator);
			}
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLog = Core.PluginLog;
			if (pluginLog != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(16, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[小推车保护壳] 配方计时异常：");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLog.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	private static bool InLevel()
	{
		try
		{
			return (UnityEngine.Object)(object)Board.Instance != null;
		}
		catch
		{
			return false;
		}
	}

	private static bool IsRunning()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		try
		{
			return (int)GameAPP.theGameStatus == 0;
		}
		catch
		{
			return false;
		}
	}

	private void Scan(float step)
	{
		Board instance = Board.Instance;
		if ((UnityEngine.Object)(object)instance == null || instance.boardEntity == null)
		{
			return;
		}
		_seen.Clear();
		Il2CppSystem.Collections.Generic.List<Plant> allPlants = Lawnf.GetAllPlants();
		if (allPlants != null)
		{
			foreach (Plant item in allPlants)
			{
				if (IsCandidate(item, instance))
				{
					long num = ((Il2CppObjectBase)(object)item).Pointer.ToInt64();
					_seen.Add(num);
					_progress.TryGetValue(num, out var value);
					value += step;
					if (value >= 60f)
					{
						_progress.Remove(num);
						Transform(item);
					}
					else
					{
						_progress[num] = value;
					}
				}
			}
		}
		if (_progress.Count <= 0)
		{
			return;
		}
		_stale.Clear();
		foreach (System.Collections.Generic.KeyValuePair<long, float> item2 in _progress)
		{
			if (!_seen.Contains(item2.Key))
			{
				_stale.Add(item2.Key);
			}
		}
		foreach (long item3 in _stale)
		{
			_progress.Remove(item3);
		}
	}

	private static bool IsCandidate(Plant plant, Board board)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Invalid comparison between Unknown and I4
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if ((UnityEngine.Object)(object)plant == null || ((Component)(object)plant).gameObject == null)
			{
				return false;
			}
			if ((UnityEngine.Object)(object)((Entity)plant).board == null || plant.dying || plant.isCrashed)
			{
				return false;
			}
			if (plant.thePlantColumn != 0)
			{
				return false;
			}
			int thePlantRow = plant.thePlantRow;
			if (thePlantRow < 0 || thePlantRow >= board.rowNum)
			{
				return false;
			}
			PlantType thePlantType = plant.thePlantType;
			if ((int)thePlantType == 8001)
			{
				return false;
			}
			if (!TypeMgr.IsPumpkin(thePlantType) || !IsMagnetMember(plant))
			{
				return false;
			}
			return MowerPumpkinUtil.IsCellEmptyExceptSelf(plant, plant.thePlantColumn, thePlantRow);
		}
		catch
		{
			return false;
		}
	}

	private static bool IsMagnetMember(Plant plant)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			Plant.PlantTag plantTag = plant.plantTag;
			if (plantTag.magnetPlant)
			{
				return true;
			}
			if (plantTag.pumpkinPlant || plantTag.nutPlant || plantTag.tallNutPlant || plantTag.potPlant)
			{
				return false;
			}
			return TypeMgr.IsMagnetPlants(plant.thePlantType);
		}
		catch
		{
			return false;
		}
	}

	private static void Transform(Plant plant)
	{
		int num = 0;
		int thePlantRow;
		try
		{
			num = plant.thePlantColumn;
			thePlantRow = plant.thePlantRow;
		}
		catch
		{
			return;
		}
		bool isEnabled = true;
		try
		{
			plant.Die((Plant.DieReason)2);
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLog = Core.PluginLog;
			if (pluginLog != null)
			{
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(20, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[小推车保护壳] 变身时清除原植物失败：");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLog.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
			return;
		}
		try
		{
			if (!((UnityEngine.Object)(object)CreatePlant.Instance == null))
			{
				CreatePlant.Instance.SetPlant(num, thePlantRow, (PlantType)8001, (Plant)null, default(Vector2), true, true, (Plant)null);
			}
		}
		catch (Exception ex2)
		{
			ManualLogSource pluginLog = Core.PluginLog;
			if (pluginLog != null)
			{
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(14, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[小推车保护壳] 变身失败：");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex2.Message);
				}
				pluginLog.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}
}
