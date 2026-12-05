using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using UnityEngine;

namespace ObsidianPotatoCat.BepInEx;

public class ObsidianPotatoCatComponent(IntPtr ptr) : MonoBehaviour(ptr)
{
	private Plant _plant;

	private int _lastHealth = -1;

	private int _currentStage = -1;

	private int _baseMaxHealth = -1;

	private bool _centuryShieldApplied;

	private void Awake()
	{
		_plant = GetComponent<Plant>();
		if ((UnityEngine.Object)(object)_plant != null)
		{
			try
			{
				_plant.isShort = true;
			}
			catch
			{
			}
			_lastHealth = _plant.thePlantHealth;
			_currentStage = GetStage(_plant.thePlantHealth, _plant.thePlantMaxHealth);
		}
	}

	private void Update()
	{
		if (!((UnityEngine.Object)(object)_plant == null) && _plant.thePlantHealth > 0)
		{
			ApplyCenturyShieldOnce();
			int stage = GetStage(_plant.thePlantHealth, _plant.thePlantMaxHealth);
			if (stage != _currentStage)
			{
				OnStageChanged(_currentStage, stage);
				_currentStage = stage;
			}
			_lastHealth = _plant.thePlantHealth;
		}
	}

	public void OnDamaged(int damage, int damageType)
	{
		if (damage > 0 && !((UnityEngine.Object)(object)_plant == null))
		{
			TrySpawnMiniCat(isStageReward: false);
		}
	}

	private int GetStage(int health, int maxHealth)
	{
		if (maxHealth <= 0)
		{
			return 3;
		}
		float num = (float)health / (float)maxHealth;
		if (num > 2f / 3f)
		{
			return 1;
		}
		if (num > 1f / 3f)
		{
			return 2;
		}
		return 3;
	}

	private void OnStageChanged(int oldStage, int newStage)
	{
		TrySpawnMiniCat(isStageReward: true);
		TryDropCard();
	}

	private void TrySpawnMiniCat(bool isStageReward)
	{
		if ((UnityEngine.Object)(object)_plant == null || ((Entity)_plant).axis == null || (UnityEngine.Object)(object)((Entity)_plant).board == null || (!isStageReward && UnityEngine.Random.value > 0.1f))
		{
			return;
		}
		try
		{
			GameObject gameObject = null;
			gameObject = Resources.Load<GameObject>("LittleSquash");
			if (gameObject == null)
			{
				gameObject = Resources.Load<GameObject>("littleSquash");
			}
			if (gameObject == null)
			{
				gameObject = Resources.Load<GameObject>("MiniCatSquash");
			}
			if (gameObject == null)
			{
				gameObject = Resources.Load<GameObject>("MiniSquash");
			}
			if (gameObject == null)
			{
				gameObject = Resources.Load<GameObject>("LittleSquashPrefab");
			}
			if (gameObject == null && Core.CachedBundle != null)
			{
				try
				{
					UnityEngine.Object obj = Core.CachedBundle.LoadAsset("LittleSquash_lour");
					gameObject = ((obj != null) ? obj.TryCast<GameObject>() : null);
					if (gameObject == null)
					{
						UnityEngine.Object obj2 = Core.CachedBundle.LoadAsset("MiniCatSquash");
						gameObject = ((obj2 != null) ? obj2.TryCast<GameObject>() : null);
					}
					if (gameObject == null)
					{
						UnityEngine.Object obj3 = Core.CachedBundle.LoadAsset("LittleSquash");
						gameObject = ((obj3 != null) ? obj3.TryCast<GameObject>() : null);
					}
					if (gameObject == null)
					{
						foreach (UnityEngine.Object item in Core.CachedBundle.LoadAllAssets())
						{
							GameObject gameObject2 = item as GameObject;
							if (!(gameObject2 != null) || !((UnityEngine.Object)(object)gameObject2.GetComponent<LittleSquash>() != null))
							{
								continue;
							}
							gameObject = gameObject2;
							ManualLogSource logger = Core.Logger;
							if (logger != null)
							{
								bool isEnabled = true;
								BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(47, 1, ref isEnabled);
								if (isEnabled)
								{
									bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[ObsidianPotatoCat] 在 AssetBundle 中自动识别到小猫瓜预制体：");
									bepInExInfoLogInterpolatedStringHandler.AppendFormatted(gameObject2.name);
								}
								logger.LogInfo(bepInExInfoLogInterpolatedStringHandler);
							}
							break;
						}
					}
				}
				catch (Exception ex)
				{
					ManualLogSource logger2 = Core.Logger;
					if (logger2 != null)
					{
						bool isEnabled2 = true;
						BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(44, 1, ref isEnabled2);
						if (isEnabled2)
						{
							bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[ObsidianPotatoCat] 从嵌入 AssetBundle 搜索小猫瓜失败：");
							bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
						}
						logger2.LogWarning(bepInExWarningLogInterpolatedStringHandler);
					}
				}
			}
			if (gameObject == null)
			{
				Core.Logger?.LogWarning("[ObsidianPotatoCat] 未找到任何小猫瓜预制体（包括 AssetBundle 中自动搜索），仅播放特效，不生成单位。");
			}
			if (gameObject != null && (UnityEngine.Object)(object)gameObject.GetComponent<LittleSquash>() != null)
			{
				Vector3 position = ((Entity)_plant).axis.position;
				LittleSquash component = UnityEngine.Object.Instantiate(gameObject, position, Quaternion.identity, ((Component)(object)((Entity)_plant).board).transform).GetComponent<LittleSquash>();
				if ((UnityEngine.Object)(object)component != null)
				{
					component.theRow = _plant.thePlantRow;
					component.theDamage = 500;
				}
			}
			else if (gameObject != null)
			{
				ManualLogSource logger3 = Core.Logger;
				if (logger3 != null)
				{
					bool isEnabled3 = true;
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler2 = new BepInExWarningLogInterpolatedStringHandler(63, 1, ref isEnabled3);
					if (isEnabled3)
					{
						bepInExWarningLogInterpolatedStringHandler2.AppendLiteral("[ObsidianPotatoCat] 找到的预制体 ");
						bepInExWarningLogInterpolatedStringHandler2.AppendFormatted(gameObject.name);
						bepInExWarningLogInterpolatedStringHandler2.AppendLiteral(" 不包含 LittleSquash 组件，已跳过生成，避免生成异常单位。");
					}
					logger3.LogWarning(bepInExWarningLogInterpolatedStringHandler2);
				}
			}
			global::MengxiLib.MelonLoader.ParticleBridge.SpawnLegacy(1, ((Entity)_plant).axis.position, _plant.thePlantRow, true);
			GameAPP.PlaySound(22, 0.5f, 1f);
		}
		catch (Exception ex2)
		{
			ManualLogSource logger4 = Core.Logger;
			if (logger4 != null)
			{
				bool isEnabled4 = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler3 = new BepInExWarningLogInterpolatedStringHandler(29, 1, ref isEnabled4);
				if (isEnabled4)
				{
					bepInExWarningLogInterpolatedStringHandler3.AppendLiteral("[ObsidianPotatoCat] 生成小猫瓜失败: ");
					bepInExWarningLogInterpolatedStringHandler3.AppendFormatted(ex2.Message);
				}
				logger4.LogWarning(bepInExWarningLogInterpolatedStringHandler3);
			}
		}
	}

	private void ApplyCenturyShieldOnce()
	{
		if (_centuryShieldApplied || (UnityEngine.Object)(object)_plant == null)
		{
			return;
		}
		try
		{
			if (Core.IsUltimateBuffActive(16))
			{
				int num = ((_baseMaxHealth > 0) ? _baseMaxHealth : _plant.thePlantMaxHealth) * 3;
				_plant.thePlantMaxHealth = num;
				if (_plant.thePlantHealth < num)
				{
					_plant.thePlantHealth = num;
					_plant.UpdateText();
				}
				_centuryShieldApplied = true;
			}
		}
		catch
		{
		}
	}

	private void TryDropCard()
	{
		if (!((UnityEngine.Object)(object)_plant == null) && !(((Entity)_plant).axis == null))
		{
			Core.DropCard(((Entity)_plant).axis.position, (PlantType)13);
		}
	}
}
