using Il2Cpp;
using MelonLoader;
using System;
using UnityEngine;

namespace UltimateJalapenoTallNut.BepInEx;

public class UltimateJalapenoTallNutComponent(IntPtr ptr) : MonoBehaviour(ptr)
{
	private UltimateJalapeno _selfPlant;

	private int _energyCount;

	private int _lastDisplayedEnergy = int.MinValue;

	private float _recoverTimer;

	private const float RECOVER_INTERVAL = 15f;

	private GameObject _wallnutBody;

	private GameObject _wallnutCracked1;

	private GameObject _wallnutCracked2;

	private int _lastHealthForVisual = -1;

	private bool _shareDamageUntilFull;

	private int _lastCrushTriggerFrame = -999999;

	private void Awake()
	{
		try
		{
			_selfPlant = GetComponent<UltimateJalapeno>();
			if ((UnityEngine.Object)(object)_selfPlant != null)
			{
				((Plant)_selfPlant).alwaysLightUp = true;
				((Plant)_selfPlant).thePlantMaxHealth = 96000;
				if (transform != null)
				{
					transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[UltimateJalapenoTallNut] 初始化失败: " + ex.Message);
		}
	}

	private void Start()
	{
		try
		{
			if ((UnityEngine.Object)(object)_selfPlant != null)
			{
				((Plant)_selfPlant).thePlantMaxHealth = 96000;
				int num = 96000;
				((Plant)_selfPlant).thePlantHealth = num;
				_lastHealthForVisual = num;
				int val = 0;
				try
				{
					val = ((Plant)_selfPlant).attributeCount;
				}
				catch
				{
				}
				if (_energyCount <= 0)
				{
					_energyCount = Math.Max(0, val);
				}
				else
				{
					_energyCount = Math.Max(_energyCount, val);
				}
				_lastDisplayedEnergy = int.MinValue;
				try
				{
					((Plant)_selfPlant).attributeCount = _energyCount;
				}
				catch
				{
				}
				_recoverTimer = 0f;
				InitializeVisualComponents();
				if ((UnityEngine.Object)(object)Board.Instance != null)
				{
					((Plant)_selfPlant).UpdateText();
					UpdateCrackVisualByHealth();
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[UltimateJalapenoTallNut] Start初始化失败: " + ex.Message);
		}
	}

	private void Update()
	{
		if (!((UnityEngine.Object)(object)_selfPlant == null) && !((UnityEngine.Object)(object)Board.Instance == null) && !((Plant)_selfPlant).isCrashed)
		{
			if (!_shareDamageUntilFull && ((Plant)_selfPlant).thePlantHealth <= 3000)
			{
				_shareDamageUntilFull = true;
			}
			else if (_shareDamageUntilFull && ((Plant)_selfPlant).thePlantHealth >= 96000)
			{
				_shareDamageUntilFull = false;
			}
			UpdateEnergyText();
			UpdateAutoRecover();
			UpdateCrackVisualByHealth();
		}
	}

	private void InitializeVisualComponents()
	{
		try
		{
			Transform transform = base.transform;
			if (!(transform == null))
			{
				Transform transform2 = transform.Find("Wallnut_body");
				_wallnutBody = ((transform2 != null) ? transform2.gameObject : null);
				Transform transform3 = transform.Find("Wallnut_cracked1");
				_wallnutCracked1 = ((transform3 != null) ? transform3.gameObject : null);
				Transform transform4 = transform.Find("Wallnut_cracked2");
				_wallnutCracked2 = ((transform4 != null) ? transform4.gameObject : null);
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[UltimateJalapenoTallNut] 初始化外观组件失败: " + ex.Message);
		}
	}

	private void UpdateCrackVisualByHealth()
	{
		try
		{
			if ((UnityEngine.Object)(object)_selfPlant == null)
			{
				return;
			}
			int thePlantHealth = ((Plant)_selfPlant).thePlantHealth;
			if (thePlantHealth == _lastHealthForVisual)
			{
				return;
			}
			_lastHealthForVisual = thePlantHealth;
			if (thePlantHealth < 30000)
			{
				if (_wallnutCracked2 != null)
				{
					_wallnutCracked2.SetActive(value: true);
				}
				if (_wallnutCracked1 != null)
				{
					_wallnutCracked1.SetActive(value: false);
				}
				if (_wallnutBody != null)
				{
					_wallnutBody.SetActive(value: false);
				}
			}
			else if (thePlantHealth >= 30000 && thePlantHealth < 60000)
			{
				if (_wallnutCracked1 != null)
				{
					_wallnutCracked1.SetActive(value: true);
				}
				if (_wallnutCracked2 != null)
				{
					_wallnutCracked2.SetActive(value: false);
				}
				if (_wallnutBody != null)
				{
					_wallnutBody.SetActive(value: false);
				}
			}
			else
			{
				if (_wallnutBody != null)
				{
					_wallnutBody.SetActive(value: true);
				}
				if (_wallnutCracked1 != null)
				{
					_wallnutCracked1.SetActive(value: false);
				}
				if (_wallnutCracked2 != null)
				{
					_wallnutCracked2.SetActive(value: false);
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[UltimateJalapenoTallNut] 更新外观失败: " + ex.Message);
		}
	}

	private void UpdateAutoRecover()
	{
		try
		{
			if ((UnityEngine.Object)(object)_selfPlant == null || ((Plant)_selfPlant).isCrashed)
			{
				return;
			}
			if (((Plant)_selfPlant).thePlantHealth >= 96000)
			{
				_recoverTimer = 0f;
				return;
			}
			if (_energyCount <= 0)
			{
				_recoverTimer = 0f;
				return;
			}
			_recoverTimer += Time.deltaTime;
			if (_recoverTimer >= 15f)
			{
				_recoverTimer = 0f;
				if (ConsumeEnergy(1))
				{
					int num = 3000;
					((Plant)_selfPlant).Recover((float)num, (DamageType)0, true, false);
					((Plant)_selfPlant).UpdateText();
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[UltimateJalapenoTallNut] 定时回血失败: " + ex.Message);
		}
	}

	public void AddEnergy(int amount)
	{
		try
		{
			if (amount > 0)
			{
				_energyCount += amount;
				UpdateEnergyText();
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[UltimateJalapenoTallNut] 添加充能失败: " + ex.Message);
		}
	}

	public bool ConsumeEnergy(int amount)
	{
		try
		{
			if (_energyCount >= amount)
			{
				_energyCount -= amount;
				UpdateEnergyText();
				return true;
			}
			return false;
		}
		catch (Exception ex)
		{
			Debug.LogError("[UltimateJalapenoTallNut] 消耗充能失败: " + ex.Message);
			return false;
		}
	}

	private void UpdateEnergyText()
	{
		try
		{
			if (!((UnityEngine.Object)(object)_selfPlant == null) && !((UnityEngine.Object)(object)Board.Instance == null) && _lastDisplayedEnergy != _energyCount)
			{
				try
				{
					((Plant)_selfPlant).attributeCount = _energyCount;
				}
				catch
				{
				}
				_lastDisplayedEnergy = _energyCount;
				try
				{
					((Plant)_selfPlant).UpdateText();
					return;
				}
				catch
				{
					return;
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[UltimateJalapenoTallNut] 更新充能文本失败: " + ex.Message);
		}
	}

	public int GetEnergyCount()
	{
		return _energyCount;
	}

	public float GetDamageReductionByEnergy()
	{
		if (_energyCount >= 40)
		{
			return 0.66f;
		}
		if (_energyCount >= 25)
		{
			return 0.5f;
		}
		if (_energyCount >= 10)
		{
			return 0.33f;
		}
		return 0f;
	}

	public bool IsLowHealth()
	{
		if (!((UnityEngine.Object)(object)_selfPlant == null))
		{
			return ((Plant)_selfPlant).thePlantHealth <= 3000;
		}
		return false;
	}

	public bool ShouldShareDamageUntilFull()
	{
		return _shareDamageUntilFull;
	}

	public void EnterShareDamageUntilFull()
	{
		_shareDamageUntilFull = true;
	}

	public bool TryConsumeCrushTrigger(int minFrameInterval = 120)
	{
		int frameCount = Time.frameCount;
		if (frameCount - _lastCrushTriggerFrame < minFrameInterval)
		{
			return false;
		}
		_lastCrushTriggerFrame = frameCount;
		return true;
	}
}
