using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace WaterPot.BepInEx;

public class WaterPotComponent(IntPtr ptr) : MonoBehaviour(ptr)
{
	private class RiderState
	{
		public bool OriginalIsLily;

		public PlantType OriginalLilyType;

		public bool OriginalWaterTag;
	}

	private Plant _selfPlant;

	private Plant _currentRider;

	private float _nextCheckTime;

	private readonly System.Collections.Generic.Dictionary<IntPtr, RiderState> _riderStates = new System.Collections.Generic.Dictionary<IntPtr, RiderState>();

	private void Awake()
	{
		try
		{
			_selfPlant = GetComponent<Plant>();
			if ((UnityEngine.Object)(object)_selfPlant != null)
			{
				_selfPlant.alwaysLightUp = true;
				_selfPlant.isShort = true;
			}
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[WaterPot] Init failed: " + ex.Message);
		}
	}

	private void OnDestroy()
	{
		ReleaseRider();
	}

	private void Update()
	{
		if ((UnityEngine.Object)(object)_selfPlant == null || (UnityEngine.Object)(object)Board.Instance == null)
		{
			ReleaseRider();
		}
		else if (_nextCheckTime > Time.time)
		{
			if ((UnityEngine.Object)(object)_currentRider != null)
			{
				EnsureRiderState(_currentRider);
			}
		}
		else
		{
			_nextCheckTime = Time.time + 0.25f;
			SyncRider();
		}
	}

	private void SyncRider()
	{
		Plant val = FindRider();
		if ((UnityEngine.Object)(object)val == (UnityEngine.Object)(object)_currentRider)
		{
			if ((UnityEngine.Object)(object)val != null)
			{
				EnsureRiderState(val);
			}
			return;
		}
		if ((UnityEngine.Object)(object)_currentRider != null)
		{
			ResetRiderState(_currentRider);
		}
		_currentRider = val;
		if ((UnityEngine.Object)(object)_currentRider != null)
		{
			ApplyRiderState(_currentRider);
		}
	}

	private Plant FindRider()
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)_selfPlant == null)
		{
			return null;
		}
		Il2CppSystem.Collections.Generic.List<Plant> list = Lawnf.Get1x1Plants(_selfPlant.thePlantColumn, _selfPlant.thePlantRow);
		if (list == null || list.Count == 0)
		{
			return null;
		}
		for (int i = 0; i < list.Count; i++)
		{
			Plant val = list[i];
			if (!((UnityEngine.Object)(object)val == null) && !((UnityEngine.Object)(object)val == (UnityEngine.Object)(object)_selfPlant) && TypeMgr.IsWaterPlant(val.thePlantType))
			{
				return val;
			}
		}
		return null;
	}

	private void ReleaseRider()
	{
		if ((UnityEngine.Object)(object)_currentRider != null)
		{
			ResetRiderState(_currentRider);
			_currentRider = null;
		}
	}

	[HideFromIl2Cpp]
	private void EnsureStateExists(Plant rider)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		IntPtr pointer = ((Il2CppObjectBase)(object)rider).Pointer;
		if (!_riderStates.TryGetValue(pointer, out var value))
		{
			value = new RiderState
			{
				OriginalIsLily = rider.isLily,
				OriginalLilyType = rider.theLilyType,
				OriginalWaterTag = rider.plantTag.waterPlant
			};
			_riderStates[pointer] = value;
		}
	}

	private void RemoveState(Plant rider)
	{
		IntPtr pointer = ((Il2CppObjectBase)(object)rider).Pointer;
		if (_riderStates.ContainsKey(pointer))
		{
			_riderStates.Remove(pointer);
		}
	}

	private void ApplyRiderState(Plant rider)
	{
		try
		{
			EnsureStateExists(rider);
			EnsureRiderWaterlessTag(rider);
		}
		catch
		{
		}
	}

	private void EnsureRiderState(Plant rider)
	{
		EnsureStateExists(rider);
		EnsureRiderWaterlessTag(rider);
	}

	private static void EnsureRiderWaterlessTag(Plant rider)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		Plant.PlantTag plantTag = rider.plantTag;
		if (plantTag.waterPlant)
		{
			plantTag.waterPlant = false;
			rider.plantTag = plantTag;
		}
	}

	private void ResetRiderState(Plant rider)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Invalid comparison between Unknown and I4
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (_riderStates.TryGetValue(((Il2CppObjectBase)(object)rider).Pointer, out var value))
			{
				rider.isLily = value.OriginalIsLily;
				rider.theLilyType = value.OriginalLilyType;
				Plant.PlantTag plantTag = rider.plantTag;
				plantTag.waterPlant = value.OriginalWaterTag;
				rider.plantTag = plantTag;
			}
			else
			{
				rider.isLily = false;
				if ((int)rider.theLilyType == 12)
				{
					rider.theLilyType = (PlantType)(-1);
				}
				Plant.PlantTag plantTag2 = rider.plantTag;
				plantTag2.waterPlant = TypeMgr.IsWaterPlant(rider.thePlantType);
				rider.plantTag = plantTag2;
			}
			RemoveState(rider);
		}
		catch
		{
		}
	}
}
