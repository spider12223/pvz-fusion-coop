using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Reflection;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace HealPot.BepInEx;

public class HealPotComponent(IntPtr ptr) : MonoBehaviour(ptr)
{
	private Plant _selfPlant;

	private float _nextHealTime;

	private float _nextProduceTime;

	private float _lastPlantsCheckTime;

	private const float PLANTS_CHECK_INTERVAL = 0.1f;

	private const float HEAL_INTERVAL = 1f;

	private const int HEAL_AMOUNT = 300;

	private const float ATTACK_SPEED_BOOST = 0.5f;

	private const int SUN_PRODUCTION = 1;

	private const int COIN_PRODUCTION = 1;

	private const float PRODUCE_INTERVAL = 5f;

	private readonly System.Collections.Generic.Dictionary<IntPtr, float> _plantOriginalAttackIntervals = new System.Collections.Generic.Dictionary<IntPtr, float>();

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
			_nextHealTime = Time.time + 1f;
			_nextProduceTime = Time.time + 5f;
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[HealPot] 初始化失败: " + ex.Message);
		}
	}

	private void Start()
	{
		try
		{
			if ((UnityEngine.Object)(object)_selfPlant != null)
			{
				_selfPlant.alwaysLightUp = true;
				_selfPlant.isShort = true;
			}
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[HealPot] Start 初始化失败: " + ex.Message);
		}
	}

	private void Update()
	{
		if ((UnityEngine.Object)(object)_selfPlant == null || _selfPlant.isCrashed || !((Component)(object)_selfPlant).gameObject.activeInHierarchy || (UnityEngine.Object)(object)Board.Instance == null)
		{
			return;
		}
		try
		{
			if (Time.time >= _nextHealTime)
			{
				_nextHealTime = Time.time + 1f;
				HealAndBoostPlants();
			}
			if (Time.time >= _nextProduceTime)
			{
				ProduceSunAndCoins();
				_nextProduceTime = Time.time + 5f;
			}
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[HealPot] Update 执行失败: " + ex.Message);
		}
	}

	private void HealAndBoostPlants()
	{
		if ((UnityEngine.Object)(object)_selfPlant == null || (UnityEngine.Object)(object)Board.Instance == null || _selfPlant.isCrashed)
		{
			return;
		}
		try
		{
			if (!((Component)(object)_selfPlant).gameObject.activeInHierarchy || !(Time.time - _lastPlantsCheckTime >= 0.1f))
			{
				return;
			}
			_lastPlantsCheckTime = Time.time;
			if (_selfPlant.thePlantColumn < 0 || _selfPlant.thePlantRow < 0)
			{
				return;
			}
			Il2CppSystem.Collections.Generic.List<Plant> list = Lawnf.Get1x1Plants(_selfPlant.thePlantColumn, _selfPlant.thePlantRow);
			if (list == null || list.Count == 0)
			{
				return;
			}
			foreach (Plant item in list)
			{
				if ((UnityEngine.Object)(object)item == null || item.isCrashed || !((Component)(object)item).gameObject.activeInHierarchy || (UnityEngine.Object)(object)item == (UnityEngine.Object)(object)_selfPlant || item.thePlantHealth <= 0)
				{
					continue;
				}
				try
				{
					int num = item.thePlantMaxHealth - item.thePlantHealth;
					if (num > 0)
					{
						int num2 = Mathf.Min(300, num);
						item.Recover((float)num2, (DamageType)0, true, false);
					}
					ApplyAttackSpeedBoost(item);
				}
				catch (Exception ex)
				{
					Debug.LogWarning("[HealPot] 处理植物失败: " + ex.Message);
				}
			}
		}
		catch (Exception ex2)
		{
			Debug.LogWarning("[HealPot] 回血和攻速加成失败: " + ex2.Message);
		}
	}

	private void ApplyAttackSpeedBoost(Plant plant)
	{
		if ((UnityEngine.Object)(object)plant == null || plant.isCrashed || !((Component)(object)plant).gameObject.activeInHierarchy)
		{
			return;
		}
		try
		{
			Il2CppStructArray<float> timers = plant.Timers;
			if (timers == null || timers.Length <= 5)
			{
				return;
			}
			IntPtr pointer = ((Il2CppObjectBase)(object)plant).Pointer;
			if (pointer == IntPtr.Zero)
			{
				return;
			}
			if (!_plantOriginalAttackIntervals.ContainsKey(pointer))
			{
				FieldInfo field = ((object)plant).GetType().GetField("cd", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				if (field != null)
				{
					object value = field.GetValue(plant);
					if (value != null)
					{
						_plantOriginalAttackIntervals[pointer] = (float)value;
					}
					else
					{
						_plantOriginalAttackIntervals[pointer] = 1f;
					}
				}
				else
				{
					_plantOriginalAttackIntervals[pointer] = 1f;
				}
			}
			timers[5] = 1f;
			float num = _plantOriginalAttackIntervals[pointer];
			if (num > 0f)
			{
				float num2 = num * 0.5f;
				FieldInfo field2 = ((object)plant).GetType().GetField("cd", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				if (field2 != null)
				{
					field2.SetValue(plant, num2);
				}
				FieldInfo field3 = ((object)plant).GetType().GetField("thePlantAttackInterval", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				if (field3 != null)
				{
					field3.SetValue(plant, num2);
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[HealPot] 攻速加成失败: " + ex.Message);
		}
	}

	private void ProduceSunAndCoins()
	{
		if ((UnityEngine.Object)(object)_selfPlant == null || _selfPlant.isCrashed || (UnityEngine.Object)(object)CreateItem.Instance == null || !((Component)(object)_selfPlant).gameObject.activeInHierarchy)
		{
			return;
		}
		try
		{
			int thePlantColumn = _selfPlant.thePlantColumn;
			int thePlantRow = _selfPlant.thePlantRow;
			Vector3 vector = ((((Entity)_selfPlant).axis != null && ((Entity)_selfPlant).axis.gameObject != null) ? ((Entity)_selfPlant).axis.position : Vector3.zero);
			CreateItem.Instance.SetCoin(thePlantColumn, thePlantRow, 0, 0, vector, false);
			CreateItem.Instance.SetCoin(thePlantColumn, thePlantRow, 35, 0, vector, false);
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[HealPot] 生产阳光和金钱失败: " + ex.Message);
		}
	}

	private void OnDestroy()
	{
		try
		{
			if ((UnityEngine.Object)(object)_selfPlant != null && (UnityEngine.Object)(object)Board.Instance != null)
			{
				Il2CppSystem.Collections.Generic.List<Plant> list = Lawnf.Get1x1Plants(_selfPlant.thePlantColumn, _selfPlant.thePlantRow);
				if (list != null)
				{
					foreach (Plant item in list)
					{
						if ((UnityEngine.Object)(object)item != null && _plantOriginalAttackIntervals.TryGetValue(((Il2CppObjectBase)(object)item).Pointer, out var value))
						{
							FieldInfo field = ((object)item).GetType().GetField("cd", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
							if (field != null)
							{
								field.SetValue(item, value);
							}
							FieldInfo field2 = ((object)item).GetType().GetField("thePlantAttackInterval", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
							if (field2 != null)
							{
								field2.SetValue(item, value);
							}
							Il2CppStructArray<float> timers = item.Timers;
							if (timers != null && timers.Length > 5)
							{
								timers[5] = 0f;
							}
						}
					}
				}
			}
			_plantOriginalAttackIntervals.Clear();
		}
		catch
		{
		}
	}
}
