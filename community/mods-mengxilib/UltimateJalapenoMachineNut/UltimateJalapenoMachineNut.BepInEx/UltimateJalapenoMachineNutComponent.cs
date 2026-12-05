using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace UltimateJalapenoMachineNut.BepInEx;

public class UltimateJalapenoMachineNutComponent(System.IntPtr ptr) : MonoBehaviour(ptr)
{
	private const float FireLineCooldownSeconds = 1f;

	private const float FreezeCooldownSeconds = 1f;

	private static float _nextFireLineAllowedTime;

	private static float _nextFreezeAllowedTime;

	private UltimateJalapeno _selfPlant;

	private GameObject _goBody;

	private GameObject _goCracked1;

	private GameObject _goCracked2;

	private int _energyCount;

	private int _lastHealth = -1;

	private int _lastDisplayedEnergy = int.MinValue;

	public static readonly System.Collections.Generic.HashSet<System.IntPtr> _processingPlants = new System.Collections.Generic.HashSet<System.IntPtr>();

	private float _mutualDamageReduction;

	private int _recoverAllTriggerCount;

	private void Awake()
	{
		try
		{
			_selfPlant = GetComponent<UltimateJalapeno>();
			if ((UnityEngine.Object)(object)_selfPlant != null)
			{
				((Plant)_selfPlant).alwaysLightUp = true;
				((Plant)_selfPlant).thePlantMaxHealth = 1000000000;
			}
		}
		catch (System.Exception ex)
		{
			Debug.LogWarning("[UltimateJalapenoMachineNut] 初始化失败: " + ex.Message);
		}
	}

	private void Start()
	{
		try
		{
			if ((UnityEngine.Object)(object)_selfPlant != null)
			{
				((Plant)_selfPlant).thePlantMaxHealth = 1000000000;
				int num = 32000;
				((Plant)_selfPlant).thePlantHealth = num;
				_lastHealth = num;
				_energyCount = 0;
				_lastDisplayedEnergy = int.MinValue;
				try
				{
					((Plant)_selfPlant).attributeCount = 0;
				}
				catch
				{
				}
				try
				{
					Transform transform = base.transform;
					Transform transform2 = transform.Find("Wallnut_body");
					Transform transform3 = transform.Find("Wallnut_cracked1");
					Transform transform4 = transform.Find("Wallnut_cracked2");
					_goBody = ((transform2 != null) ? transform2.gameObject : null);
					_goCracked1 = ((transform3 != null) ? transform3.gameObject : null);
					_goCracked2 = ((transform4 != null) ? transform4.gameObject : null);
				}
				catch
				{
				}
				if ((UnityEngine.Object)(object)Board.Instance != null)
				{
					((Plant)_selfPlant).UpdateText();
				}
			}
		}
		catch (System.Exception ex)
		{
			Debug.LogWarning("[UltimateJalapenoMachineNut] Start初始化失败: " + ex.Message);
		}
	}

	private void Update()
	{
		if (!((UnityEngine.Object)(object)_selfPlant == null) && !((UnityEngine.Object)(object)Board.Instance == null) && !((Plant)_selfPlant).isCrashed)
		{
			CheckEnergyGain();
			UpdateEnergyText();
			CalculateMutualDamageReduction();
			UpdateCrackVisualByHealth();
		}
	}

	private void UpdateCrackVisualByHealth()
	{
		try
		{
			if (!((UnityEngine.Object)(object)_selfPlant == null))
			{
				int thePlantHealth = ((Plant)_selfPlant).thePlantHealth;
				bool active = false;
				bool active2 = false;
				bool active3 = false;
				if (thePlantHealth < 10000)
				{
					active3 = true;
				}
				else if (thePlantHealth <= 30000)
				{
					active2 = true;
				}
				else
				{
					active = true;
				}
				if (_goBody != null)
				{
					_goBody.SetActive(active);
				}
				if (_goCracked1 != null)
				{
					_goCracked1.SetActive(active2);
				}
				if (_goCracked2 != null)
				{
					_goCracked2.SetActive(active3);
				}
			}
		}
		catch (System.Exception ex)
		{
			Debug.LogError("[UltimateJalapenoMachineNut] 更新外观裂纹状态失败: " + ex.Message);
		}
	}

	private void CalculateMutualDamageReduction()
	{
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)_selfPlant == null || (UnityEngine.Object)(object)((Entity)_selfPlant).board == null)
			{
				return;
			}
			Il2CppSystem.Collections.Generic.List<Plant> allPlants = Lawnf.GetAllPlants();
			if (allPlants == null)
			{
				_mutualDamageReduction = 0f;
				return;
			}
			int num = 0;
			foreach (Plant item in allPlants)
			{
				if ((UnityEngine.Object)(object)item != null && !item.isCrashed)
				{
					num++;
				}
			}
			if (num <= 0)
			{
				_mutualDamageReduction = 0f;
				return;
			}
			System.Collections.Generic.List<Plant> list = new System.Collections.Generic.List<Plant>();
			int thePlantColumn = ((Plant)_selfPlant).thePlantColumn;
			int thePlantRow = ((Plant)_selfPlant).thePlantRow;
			foreach (Plant item2 in allPlants)
			{
				if (!((UnityEngine.Object)(object)item2 == null) && !((UnityEngine.Object)(object)item2 == (UnityEngine.Object)(object)_selfPlant) && !item2.isCrashed && item2.thePlantHealth > 0 && (int)item2.thePlantType == 5110)
				{
					int num2 = System.Math.Abs(item2.thePlantColumn - thePlantColumn);
					int num3 = System.Math.Abs(item2.thePlantRow - thePlantRow);
					if (num2 <= 1 && num3 <= 1)
					{
						list.Add(item2);
					}
				}
			}
			if (list.Count >= 1)
			{
				_ = list.Count;
				float num4 = 400f / (float)num;
				_mutualDamageReduction = num4 / 100f;
			}
			else
			{
				_mutualDamageReduction = 0f;
			}
		}
		catch (System.Exception ex)
		{
			Debug.LogError("[UltimateJalapenoMachineNut] 计算互承伤减伤失败: " + ex.Message);
			_mutualDamageReduction = 0f;
		}
	}

	private void CheckEnergyGain()
	{
		try
		{
			if ((UnityEngine.Object)(object)_selfPlant == null)
			{
				return;
			}
			int thePlantHealth = ((Plant)_selfPlant).thePlantHealth;
			if (_lastHealth < 0)
			{
				_lastHealth = thePlantHealth;
				return;
			}
			if (thePlantHealth > _lastHealth)
			{
				_lastHealth = thePlantHealth;
				return;
			}
			int num = _lastHealth - thePlantHealth;
			if (num >= 1000)
			{
				int amount = num / 1000;
				AddEnergy(amount);
				_lastHealth = thePlantHealth + num % 1000;
			}
		}
		catch (System.Exception ex)
		{
			Debug.LogError("[UltimateJalapenoMachineNut] 检查充能失败: " + ex.Message);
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
		catch (System.Exception ex)
		{
			Debug.LogError("[UltimateJalapenoMachineNut] 添加充能失败: " + ex.Message);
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
		catch (System.Exception ex)
		{
			Debug.LogError("[UltimateJalapenoMachineNut] 消耗充能失败: " + ex.Message);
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
		catch (System.Exception ex)
		{
			Debug.LogError("[UltimateJalapenoMachineNut] 更新充能文本失败: " + ex.Message);
		}
	}

	public void OnUseBucket(BucketType bucketType)
	{
		try
		{
			if (!((UnityEngine.Object)(object)_selfPlant == null) && !((Plant)_selfPlant).isCrashed)
			{
				if (Core.Trait1ID >= 0 && Lawnf.TravelUltimate((UltiBuff)Core.Trait1ID) && ConsumeEnergy(3))
				{
					TriggerRecoverAllEffect();
					return;
				}
				int healAmount = 32000;
				healAmount = ApplyTrait1HealingMultiplier(healAmount);
				((Plant)_selfPlant).Recover((float)healAmount, (DamageType)0, true, false);
				((Plant)_selfPlant).UpdateText();
			}
		}
		catch (System.Exception ex)
		{
			Debug.LogError("[UltimateJalapenoMachineNut] 使用铁器失败: " + ex.Message);
		}
	}

	public void TriggerRecoverAllEffect()
	{
		try
		{
			if (!((UnityEngine.Object)(object)_selfPlant == null) && !((Plant)_selfPlant).isCrashed && !((UnityEngine.Object)(object)((Entity)_selfPlant).board == null))
			{
				Board board = ((Entity)_selfPlant).board;
				int healAmount = (int)((float)RecoverAllPlants() * 0.01f);
				healAmount = ApplyTrait1HealingMultiplier(healAmount);
				((Plant)_selfPlant).Recover((float)healAmount, (DamageType)0, true, false);
				((Plant)_selfPlant).UpdateText();
				ReleaseFireLines(board);
				ReleaseFreezeEffect(board);
				_recoverAllTriggerCount++;
				if (_recoverAllTriggerCount >= 3)
				{
					TriggerRenjiTianxia();
					_recoverAllTriggerCount = 0;
				}
			}
		}
		catch (System.Exception ex)
		{
			Debug.LogError("[UltimateJalapenoMachineNut] 触发③效果失败: " + ex.Message);
		}
	}

	private int RecoverAllPlants()
	{
		int num = 0;
		try
		{
			Il2CppSystem.Collections.Generic.List<Plant> allPlants = Lawnf.GetAllPlants();
			if (allPlants == null)
			{
				return 0;
			}
			foreach (Plant item in allPlants)
			{
				if (!((UnityEngine.Object)(object)item == null) && !item.isCrashed && !((UnityEngine.Object)(object)item == (UnityEngine.Object)(object)_selfPlant))
				{
					int thePlantMaxHealth = item.thePlantMaxHealth;
					int thePlantHealth = item.thePlantHealth;
					int num2 = thePlantMaxHealth - thePlantHealth;
					if (num2 > 0)
					{
						int num3 = ApplyTrait1HealingMultiplier(num2);
						item.Recover((float)num3, (DamageType)0, true, false);
						num += num2;
					}
				}
			}
		}
		catch (System.Exception ex)
		{
			Debug.LogError("[UltimateJalapenoMachineNut] 为全场植物回血失败: " + ex.Message);
		}
		return num;
	}

	private void ReleaseFireLines(Board board)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if ((UnityEngine.Object)(object)board == null || (UnityEngine.Object)(object)_selfPlant == null)
			{
				return;
			}
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			if (!(realtimeSinceStartup >= _nextFireLineAllowedTime))
			{
				return;
			}
			_nextFireLineAllowedTime = realtimeSinceStartup + 1f;
			int num = ((Plant)_selfPlant).attackDamage;
			if (num <= 0)
			{
				num = 3600;
			}
			try
			{
				for (int i = 0; i < board.rowNum; i++)
				{
					board.boardAction.CreateFireLine(i, num, false, false, true, (Il2CppSystem.Action<Zombie>)null, ((Plant)_selfPlant).thePlantType);
				}
			}
			catch
			{
				for (int j = 0; j < board.rowNum; j++)
				{
					foreach (Zombie item in board.zombieArray)
					{
						if (!((UnityEngine.Object)(object)item == null) && item.theZombieRow == j)
						{
							item.BodyTakeDamage(num);
							item.SetJalaed();
						}
					}
				}
			}
		}
		catch (System.Exception ex)
		{
			Debug.LogError("[UltimateJalapenoMachineNut] 释放火爆辣椒效果失败: " + ex.Message);
		}
	}

	private void ReleaseFreezeEffect(Board board)
	{
		try
		{
			if ((UnityEngine.Object)(object)board == null || (UnityEngine.Object)(object)_selfPlant == null || ((Entity)_selfPlant).axis == null)
			{
				return;
			}
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			if (!(realtimeSinceStartup >= _nextFreezeAllowedTime))
			{
				return;
			}
			_nextFreezeAllowedTime = realtimeSinceStartup + 1f;
			Vector3 position = ((Entity)_selfPlant).axis.position;
			try
			{
				board.boardAction.CreateFreeze(new Vector2(position.x, position.y), 4f, true);
			}
			catch
			{
				foreach (Zombie item in board.zombieArray)
				{
					if (!((UnityEngine.Object)(object)item == null))
					{
						item.SetFreeze(4f, 0);
					}
				}
			}
		}
		catch (System.Exception ex)
		{
			Debug.LogError("[UltimateJalapenoMachineNut] 释放寒冰菇效果失败: " + ex.Message);
		}
	}

	private void TriggerRenjiTianxia()
	{
		try
		{
			Plant val = FindHighestObsidianMachineNut();
			if ((UnityEngine.Object)(object)val == null)
			{
				return;
			}
			int thePlantHealth = val.thePlantHealth;
			Il2CppSystem.Collections.Generic.List<Plant> allPlants = Lawnf.GetAllPlants();
			if (allPlants == null)
			{
				return;
			}
			int num = 0;
			foreach (Plant item in allPlants)
			{
				if ((UnityEngine.Object)(object)item != null && !item.isCrashed && (UnityEngine.Object)(object)item != (UnityEngine.Object)(object)_selfPlant)
				{
					num++;
				}
			}
			if (num <= 0)
			{
				return;
			}
			int num2 = thePlantHealth / num;
			foreach (Plant item2 in allPlants)
			{
				if ((UnityEngine.Object)(object)item2 != null && !item2.isCrashed && (UnityEngine.Object)(object)item2 != (UnityEngine.Object)(object)_selfPlant)
				{
					item2.thePlantHealth += num2;
					item2.thePlantMaxHealth += num2;
					item2.UpdateText();
				}
			}
		}
		catch (System.Exception ex)
		{
			Debug.LogError("[UltimateJalapenoMachineNut] 触发仁济天下失败: " + ex.Message);
		}
	}

	private Plant FindHighestObsidianMachineNut()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Invalid comparison between Unknown and I4
		Plant result = null;
		int num = 0;
		Il2CppSystem.Collections.Generic.List<Plant> allPlants = Lawnf.GetAllPlants();
		if (allPlants == null)
		{
			return null;
		}
		foreach (Plant item in allPlants)
		{
			if (!((UnityEngine.Object)(object)item == null) && !item.isCrashed && !((UnityEngine.Object)(object)item == (UnityEngine.Object)(object)_selfPlant) && (int)item.thePlantType == 5110 && item.thePlantHealth > num)
			{
				num = item.thePlantHealth;
				result = item;
			}
		}
		return result;
	}

	public int GetEnergyCount()
	{
		return _energyCount;
	}

	public float GetMutualDamageReduction()
	{
		return _mutualDamageReduction;
	}

	public void SetMutualDamageReduction(float reduction)
	{
		_mutualDamageReduction = reduction;
	}

	private int ApplyTrait1HealingMultiplier(int healAmount)
	{
		if (Core.Trait1ID >= 0 && Lawnf.TravelUltimate((UltiBuff)Core.Trait1ID))
		{
			return healAmount * 2;
		}
		return healAmount;
	}
}
