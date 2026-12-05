using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace RedRainLotusAloes.BepInEx;

public class RedRainLotusAloesComponent : MonoBehaviour
{
	private static readonly System.Collections.Generic.Dictionary<IntPtr, float> OriginalAttackIntervals = new System.Collections.Generic.Dictionary<IntPtr, float>();

	private static readonly System.Collections.Generic.Dictionary<IntPtr, int> OriginalAttackDamages = new System.Collections.Generic.Dictionary<IntPtr, int>();

	private static int _activeCount;

	private static float _nextShieldTime;

	private static float _nextBurnTime;

	private static float _nextShootTime;

	private static GameObject _rainInstance;

	private static float _nextRecalcTime;

	private Plant _selfPlant;

	internal static bool IsBuffActive => _activeCount > 0;

	public RedRainLotusAloesComponent(IntPtr ptr)
		: base(ptr)
	{
	}

	private void Awake()
	{
		_selfPlant = GetComponent<Plant>();
		if (!((UnityEngine.Object)(object)_selfPlant == null))
		{
			_activeCount++;
			if (_activeCount == 1)
			{
				_nextShieldTime = Time.time + 5f;
				_nextBurnTime = Time.time + 1f;
				_nextShootTime = Time.time + 5f;
			}
		}
	}

	private void OnDestroy()
	{
		_activeCount = Math.Max(0, _activeCount - 1);
		if (_activeCount == 0)
		{
			ResetAllPlantsAttackInterval();
			DestroyRainEffect();
		}
	}

	private void Update()
	{
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		RecalculateActiveCountIfNeeded();
		if (!IsBuffActive || (UnityEngine.Object)(object)Board.Instance == null)
		{
			if (!IsBuffActive)
			{
				DestroyRainEffect();
			}
			return;
		}
		try
		{
			EnsureRainEffect();
			Il2CppSystem.Collections.Generic.List<Plant> allPlants = Lawnf.GetAllPlants();
			if (allPlants == null || allPlants.Count == 0)
			{
				return;
			}
			foreach (Plant item in allPlants)
			{
				if ((UnityEngine.Object)(object)item == null || item.isCrashed || !((Component)(object)item).gameObject.activeInHierarchy)
				{
					continue;
				}
				IntPtr pointer = ((Il2CppObjectBase)(object)item).Pointer;
				if (pointer == IntPtr.Zero)
				{
					continue;
				}
				if (!OriginalAttackIntervals.ContainsKey(pointer))
				{
					OriginalAttackIntervals[pointer] = item.thePlantAttackInterval;
				}
				float num = OriginalAttackIntervals[pointer];
				if (num > 0f)
				{
					item.thePlantAttackInterval = num * 0.5f;
				}
				if (!OriginalAttackDamages.ContainsKey(pointer))
				{
					OriginalAttackDamages[pointer] = item.attackDamage;
				}
				int num2 = OriginalAttackDamages[pointer];
				if (num2 > 0)
				{
					int num3 = Math.Max(1, item.thePlantMaxHealth);
					float num4 = ((Math.Max(0, item.thePlantHealth) * 2 < num3) ? 1.5f : 1.3f);
					int num5 = Mathf.Max(0, Mathf.RoundToInt((float)num2 * num4));
					if (item.attackDamage != num5)
					{
						item.attackDamage = num5;
					}
				}
			}
			float time = Time.time;
			if (time >= _nextBurnTime)
			{
				_nextBurnTime = time + 1f;
				foreach (Plant item2 in allPlants)
				{
					if (!((UnityEngine.Object)(object)item2 == null) && !item2.isCrashed && ((Component)(object)item2).gameObject.activeInHierarchy)
					{
						int num6 = Math.Max(1, item2.thePlantMaxHealth);
						int num7 = Math.Max(1, Mathf.RoundToInt((float)num6 * 0.01f));
						int thePlantHealth = item2.thePlantHealth;
						if (thePlantHealth > num7)
						{
							int num8 = Math.Max(1, Mathf.RoundToInt((float)num6 * 0.01f));
							int thePlantHealth2 = Mathf.Max(num7, thePlantHealth - num8);
							item2.thePlantHealth = thePlantHealth2;
							RefreshPlantUI(item2);
						}
					}
				}
			}
			if (time >= _nextShootTime)
			{
				_nextShootTime = time + 5f;
				PlantType val = (PlantType)4020;
				foreach (Plant item3 in allPlants)
				{
					if ((UnityEngine.Object)(object)item3 == null || item3.isCrashed || !((Component)(object)item3).gameObject.activeInHierarchy || item3.thePlantType != val)
					{
						continue;
					}
					try
					{
						Animator component = ((Component)(object)item3).GetComponent<Animator>();
						if (component != null)
						{
							component.SetTrigger("shoot");
						}
					}
					catch
					{
					}
				}
			}
			if (!(time >= _nextShieldTime))
			{
				return;
			}
			_nextShieldTime = time + 5f;
			int num9 = 0;
			foreach (Plant item4 in allPlants)
			{
				if (!((UnityEngine.Object)(object)item4 == null) && !item4.isCrashed && ((Component)(object)item4).gameObject.activeInHierarchy)
				{
					item4.theShieldHealth += 250;
					num9++;
					RefreshPlantUI(item4);
				}
			}
			if (num9 <= 0)
			{
				return;
			}
			int num10 = 250 * num9;
			try
			{
				Il2CppSystem.Collections.Generic.List<Zombie> allZombies = Lawnf.GetAllZombies(true);
				if (allZombies == null || allZombies.Count <= 0 || num10 <= 0)
				{
					return;
				}
				int num11 = Mathf.Max(1, num10 / allZombies.Count);
				foreach (Zombie item5 in allZombies)
				{
					if (!((UnityEngine.Object)(object)item5 == null) && item5.theHealth > 0)
					{
						item5.theHealth += num11;
						try
						{
							item5.UpdateHealthText();
						}
						catch
						{
						}
					}
				}
			}
			catch (Exception ex)
			{
				if (Core.LoggerInstance != null)
				{
					ManualLogSource loggerInstance = Core.LoggerInstance;
					bool isEnabled = true;
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(33, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[RedRainLotusAloes] 魅惑僵尸回血时发生异常: ");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					loggerInstance.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
			}
		}
		catch (Exception ex2)
		{
			if (Core.LoggerInstance != null)
			{
				ManualLogSource loggerInstance2 = Core.LoggerInstance;
				bool isEnabled2 = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler2 = new BepInExWarningLogInterpolatedStringHandler(36, 1, ref isEnabled2);
				if (isEnabled2)
				{
					bepInExWarningLogInterpolatedStringHandler2.AppendLiteral("[RedRainLotusAloes] Update 过程中发生异常: ");
					bepInExWarningLogInterpolatedStringHandler2.AppendFormatted(ex2.Message);
				}
				loggerInstance2.LogWarning(bepInExWarningLogInterpolatedStringHandler2);
			}
		}
	}

	private static void EnsureRainEffect()
	{
		try
		{
			if (_rainInstance != null)
			{
				if (!_rainInstance.activeSelf)
				{
					_rainInstance.SetActive(value: true);
				}
			}
			else
			{
				if (Core.RainPrefab == null)
				{
					return;
				}
				_rainInstance = UnityEngine.Object.Instantiate(Core.RainPrefab);
				if ((UnityEngine.Object)(object)Board.Instance != null)
				{
					_rainInstance.transform.SetParent(((Component)(object)Board.Instance).transform, worldPositionStays: false);
				}
				try
				{
					foreach (AudioSource componentsInChild in _rainInstance.GetComponentsInChildren<AudioSource>())
					{
						if (componentsInChild != null)
						{
							componentsInChild.enabled = false;
						}
					}
				}
				catch
				{
				}
				Camera main = Camera.main;
				if (main != null)
				{
					Vector3 position = main.transform.position;
					_rainInstance.transform.position = new Vector3(position.x, position.y, 0f);
				}
				_rainInstance.SetActive(value: true);
			}
		}
		catch
		{
		}
	}

	private static void RecalculateActiveCountIfNeeded()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			float time = Time.time;
			if (!(time >= _nextRecalcTime))
			{
				return;
			}
			_nextRecalcTime = time + 0.5f;
			if ((UnityEngine.Object)(object)Board.Instance == null)
			{
				_activeCount = 0;
				return;
			}
			Il2CppSystem.Collections.Generic.List<Plant> allPlants = Lawnf.GetAllPlants();
			if (allPlants == null)
			{
				_activeCount = 0;
				return;
			}
			int num = 0;
			PlantType val = (PlantType)4020;
			foreach (Plant item in allPlants)
			{
				if (!((UnityEngine.Object)(object)item == null) && !item.isCrashed && ((Component)(object)item).gameObject.activeInHierarchy && item.thePlantType == val)
				{
					num++;
				}
			}
			_activeCount = num;
		}
		catch
		{
		}
	}

	private static void RefreshPlantUI(Plant plant)
	{
		try
		{
			if ((UnityEngine.Object)(object)plant == null)
			{
				return;
			}
			HealthSlider healthSlider = plant.healthSlider;
			if (!((UnityEngine.Object)(object)healthSlider == null))
			{
				if (((Component)(object)healthSlider).gameObject != null && !((Component)(object)healthSlider).gameObject.activeSelf)
				{
					((Component)(object)healthSlider).gameObject.SetActive(value: true);
				}
				plant.UpdateText();
			}
		}
		catch
		{
		}
	}

	private static void ResetAllPlantsAttackInterval()
	{
		try
		{
			Il2CppSystem.Collections.Generic.List<Plant> allPlants = Lawnf.GetAllPlants();
			if (allPlants == null)
			{
				return;
			}
			foreach (Plant item in allPlants)
			{
				if ((UnityEngine.Object)(object)item == null)
				{
					continue;
				}
				IntPtr pointer = ((Il2CppObjectBase)(object)item).Pointer;
				if (!(pointer == IntPtr.Zero))
				{
					if (OriginalAttackIntervals.TryGetValue(pointer, out var value))
					{
						item.thePlantAttackInterval = value;
					}
					if (OriginalAttackDamages.TryGetValue(pointer, out var value2))
					{
						item.attackDamage = value2;
					}
				}
			}
		}
		catch
		{
		}
		finally
		{
			OriginalAttackIntervals.Clear();
			OriginalAttackDamages.Clear();
		}
	}

	private static void DestroyRainEffect()
	{
		try
		{
			if (_rainInstance != null)
			{
				UnityEngine.Object.Destroy(_rainInstance);
				_rainInstance = null;
			}
		}
		catch
		{
		}
	}
}
