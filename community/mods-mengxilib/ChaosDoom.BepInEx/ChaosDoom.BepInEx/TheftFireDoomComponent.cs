using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Reflection;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using MengxiLib.MelonLoader;
using Il2CppTMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChaosDoom.BepInEx;

public class TheftFireDoomComponent : MonoBehaviour
{
	private GoldDoom _plant;

	private const int PLANT_ID = 1734;

	private const int MAX_HEALTH = 32000;

	private const int DAMAGE_LIMIT = 12;

	private const int MAX_SEED_COUNT = 12;

	private const int SEED_COST = 12000;

	private const float RANGE_DAMAGE_INTERVAL = 3f;

	private const int BASE_DAMAGE_PER_SEED = 1000;

	private const int EXTRA_DAMAGE_PER_SEED = 1800;

	private const int EXHAUSTION_DAMAGE_PER_LAYER = 500;

	private const float EXHAUSTION_TICK_INTERVAL = 1f;

	private const float HEAL_PERCENT_PER_EXHAUSTION = 0.2f;

	private const int MAX_EXHAUSTION_LAYERS = 20;

	private const int OVERFLOW_DAMAGE = 11183;

	private const float OVERFLOW_DURATION = 30f;

	public int _seedCount;

	private float _lastRangeDamageTime = -999f;

	private int _exhaustionLayers;

	private float _lastExhaustionTickTime = -999f;

	private Dictionary<Zombie, int> _zombieExhaustionLayers = new Dictionary<Zombie, int>();

	private Dictionary<Zombie, float> _zombieExhaustionDamage = new Dictionary<Zombie, float>();

	private bool _isOverflowActive;

	private float _overflowStartTime = -1f;

	private TextMeshPro _seedText;

	private TextMeshPro _seedTextShadow;

	private bool _isTextInitialized;

	private int _lastDisplayedSeedCount = -1;

	private float _lastTextInitTime = -1f;

	private static PropertyInfo _cachedHealthSliderProperty;

	private static PropertyInfo _cachedTextHeadProperty;

	private static bool _reflectionInitialized;

	private bool _hasPlayedAppear;

	private GameObject _doomChaosEffect;

	public GoldDoom plant
	{
		get
		{
			if ((UnityEngine.Object)(object)_plant == null)
			{
				_plant = gameObject.GetComponent<GoldDoom>();
			}
			return _plant;
		}
	}

	public TheftFireDoomComponent()
		: base(ClassInjector.DerivedConstructorPointer<TheftFireDoomComponent>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public TheftFireDoomComponent(IntPtr i)
		: base(i)
	{
	}

	private void Awake()
	{
		try
		{
			_plant = gameObject.GetComponent<GoldDoom>();
			if ((UnityEngine.Object)(object)_plant != null)
			{
				((Plant)_plant).thePlantMaxHealth = 32000;
				((Plant)_plant).thePlantHealth = 32000;
				((Plant)_plant).alwaysLightUp = true;
			}
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[TheftFireDoom] Awake失败: " + ex.Message);
		}
	}

	private void Start()
	{
		try
		{
			if ((UnityEngine.Object)(object)_plant != null)
			{
				((Plant)_plant).thePlantMaxHealth = 32000;
				((Plant)_plant).thePlantHealth = 32000;
				((Plant)_plant).UpdateText();
				PlayAppearAnimation();
				InitializeDoomChaosEffect();
			}
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[TheftFireDoom] Start失败: " + ex.Message);
		}
	}

	private void Update()
	{
		try
		{
			if ((UnityEngine.Object)(object)_plant == null || ((Plant)_plant).isCrashed || (UnityEngine.Object)(object)Board.Instance == null)
			{
				return;
			}
			HandleRangeDamage();
			HandleExhaustionDamage();
			HandleOverflowEffect();
			if (!_isTextInitialized)
			{
				if (_lastTextInitTime < 0f || Time.time - _lastTextInitTime >= 0.5f)
				{
					_lastTextInitTime = Time.time;
					InitializeText();
				}
			}
			else if ((UnityEngine.Object)(object)_seedText != null && (UnityEngine.Object)(object)_seedTextShadow != null)
			{
				if (_seedCount != _lastDisplayedSeedCount)
				{
					UpdateSeedText();
				}
			}
			else
			{
				_isTextInitialized = false;
			}
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[TheftFireDoom] Update失败: " + ex.Message);
		}
	}

	private void PlayAppearAnimation()
	{
		try
		{
			if ((UnityEngine.Object)(object)_plant != null && ((Entity)_plant).anim != null && !_hasPlayedAppear)
			{
				((Entity)_plant).anim.SetTrigger("appear");
				_hasPlayedAppear = true;
			}
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[TheftFireDoom] 播放appear动画失败: " + ex.Message);
		}
	}

	private void HandleRangeDamage()
	{
		if (Time.time - _lastRangeDamageTime >= 3f)
		{
			_lastRangeDamageTime = Time.time;
			if ((UnityEngine.Object)(object)_plant != null)
			{
				AddSeed(1);
			}
		}
	}

	private void DealRangeDamage(int damage)
	{
		try
		{
			if ((UnityEngine.Object)(object)_plant == null || (UnityEngine.Object)(object)Board.Instance == null || Board.Instance.zombieArray == null)
			{
				return;
			}
			_ = ((Plant)_plant).thePlantColumn;
			_ = ((Plant)_plant).thePlantRow;
			for (int num = Board.Instance.zombieArray.Count - 1; num >= 0; num--)
			{
				Zombie val = Board.Instance.zombieArray[num];
				if (!((UnityEngine.Object)(object)val == null) && val.theHealth > 0)
				{
					try
					{
						Vector3 position = ((Component)(object)_plant).transform.position;
						Vector3 position2 = ((Component)(object)val).transform.position;
						if (Vector3.Distance(position, position2) <= 3.5f)
						{
							val.TakeDamage(DmgType.NormalAll, damage, (PlantType)(-1));
							ApplyGrayEffect(val);
							ApplySeedDamageAndExhaustion(val, damage);
						}
					}
					catch
					{
					}
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[TheftFireDoom] 范围伤害失败: " + ex.Message);
		}
	}

	private void HandleExhaustionDamage()
	{
		if (_zombieExhaustionLayers.Count <= 0 || !(Time.time - _lastExhaustionTickTime >= 1f))
		{
			return;
		}
		_lastExhaustionTickTime = Time.time;
		List<Zombie> list = new List<Zombie>();
		foreach (KeyValuePair<Zombie, int> zombieExhaustionLayer in _zombieExhaustionLayers)
		{
			Zombie key = zombieExhaustionLayer.Key;
			int value = zombieExhaustionLayer.Value;
			if ((UnityEngine.Object)(object)key == null || key.theHealth <= 0)
			{
				list.Add(key);
				continue;
			}
			float num;
			if (!_zombieExhaustionDamage.ContainsKey(key))
			{
				num = value * 500;
				if (HasDarkSwordBuff())
				{
					num *= 3f;
				}
				_zombieExhaustionDamage[key] = num;
			}
			else
			{
				num = _zombieExhaustionDamage[key] * 0.5f;
				_zombieExhaustionDamage[key] = num;
			}
			if (num < 1f)
			{
				RemoveColorEffect(key);
				list.Add(key);
				_zombieExhaustionDamage.Remove(key);
			}
			else
			{
				int theDamage = Mathf.RoundToInt(num);
				key.TakeDamage(DmgType.RealDamage, theDamage, (PlantType)(-1));
				ApplyGrayEffect(key);
			}
		}
		foreach (Zombie item in list)
		{
			if ((UnityEngine.Object)(object)item != null && item.theHealth > 0)
			{
				RemoveColorEffect(item);
			}
			_zombieExhaustionLayers.Remove(item);
			_zombieExhaustionDamage.Remove(item);
		}
		if ((UnityEngine.Object)(object)_plant != null && list.Count > 0)
		{
			float num2 = (float)((Plant)_plant).thePlantMaxHealth * 0.2f;
			for (int i = 0; i < list.Count; i++)
			{
				((Plant)_plant).Recover(num2, (DamageType)0, false, false);
			}
			((Plant)_plant).UpdateText();
		}
	}

	private void HandleOverflowEffect()
	{
		if (_isOverflowActive && Time.time - _overflowStartTime >= 30f)
		{
			_isOverflowActive = false;
			_overflowStartTime = -1f;
		}
	}

	public void AddSeed(int count)
	{
		if (_seedCount >= 12)
		{
			TriggerOverflowEffect();
			_seedCount = 0;
		}
		else
		{
			_seedCount += count;
			if (_seedCount > 12)
			{
				_seedCount = 1;
			}
			if ((UnityEngine.Object)(object)_plant != null && _seedCount > 0)
			{
				int damage = _seedCount * 1000;
				DealRangeDamage(damage);
			}
		}
		UpdateSeedText();
	}

	private void TriggerOverflowEffect()
	{
		try
		{
			_isOverflowActive = true;
			_overflowStartTime = Time.time;
			if ((UnityEngine.Object)(object)Board.Instance != null && Board.Instance.zombieArray != null)
			{
				for (int num = Board.Instance.zombieArray.Count - 1; num >= 0; num--)
				{
					Zombie val = Board.Instance.zombieArray[num];
					if ((UnityEngine.Object)(object)val != null && val.theHealth > 0)
					{
						val.TakeDamage(DmgType.RealDamage, 11183, (PlantType)(-1));
					}
				}
			}
			SpawnDoomChaosEffect();
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[TheftFireDoom] 触发溢出效果失败: " + ex.Message);
		}
	}

	public void ApplySeedDamageAndExhaustion(Zombie zombie, int baseDamage)
	{
		try
		{
			if ((UnityEngine.Object)(object)zombie == null || zombie.theHealth <= 0 || _seedCount <= 0)
			{
				return;
			}
			int num = _seedCount * 1800;
			if (num > 0)
			{
				zombie.TakeDamage(DmgType.NormalAll, num, (PlantType)(-1));
				ApplyGrayEffect(zombie);
			}
			if (!_zombieExhaustionLayers.ContainsKey(zombie))
			{
				_zombieExhaustionLayers[zombie] = 0;
			}
			int num2 = _zombieExhaustionLayers[zombie];
			_zombieExhaustionLayers[zombie] = Math.Min(num2 + _seedCount, 20);
			int num3 = _zombieExhaustionLayers[zombie];
			if (!_zombieExhaustionDamage.ContainsKey(zombie) || num3 > num2)
			{
				float num4 = num3 * 500;
				if (HasDarkSwordBuff())
				{
					num4 *= 3f;
				}
				_zombieExhaustionDamage[zombie] = num4;
			}
			_exhaustionLayers = Math.Min(_exhaustionLayers + _seedCount, 20);
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[TheftFireDoom] 应用火种伤害和衰竭失败: " + ex.Message);
		}
	}

	private void ApplyGrayEffect(Zombie zombie)
	{
		try
		{
			if ((UnityEngine.Object)(object)zombie == null || zombie.theHealth <= 0)
			{
				return;
			}
			Il2CppArrayBase<SpriteRenderer> componentsInChildren = ((Component)(object)zombie).GetComponentsInChildren<SpriteRenderer>(true);
			if (componentsInChildren == null || componentsInChildren.Length <= 0)
			{
				return;
			}
			Color color = new Color(0.5f, 0.5f, 0.5f, 1f);
			foreach (SpriteRenderer item in componentsInChildren)
			{
				if (item != null)
				{
					item.color = color;
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[TheftFireDoom] 应用灰色特效失败: " + ex.Message);
		}
	}

	private void RemoveColorEffect(Zombie zombie)
	{
		try
		{
			if ((UnityEngine.Object)(object)zombie == null || zombie.theHealth <= 0)
			{
				return;
			}
			Il2CppArrayBase<SpriteRenderer> componentsInChildren = ((Component)(object)zombie).GetComponentsInChildren<SpriteRenderer>(true);
			if (componentsInChildren == null || componentsInChildren.Length <= 0)
			{
				return;
			}
			Color white = Color.white;
			foreach (SpriteRenderer item in componentsInChildren)
			{
				if (item != null)
				{
					item.color = white;
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[TheftFireDoom] 去除颜色特效失败: " + ex.Message);
		}
	}

	private bool HasDarkSwordBuff()
	{
		try
		{
			int buffDarkSwordId = Core.BuffDarkSwordId;
			if (buffDarkSwordId < 0)
			{
				return false;
			}
			try
			{
				if (Lawnf.TravelAdvanced((AdvBuff)buffDarkSwordId))
				{
					return true;
				}
			}
			catch
			{
			}
			return false;
		}
		catch
		{
			return false;
		}
	}

	public int GetSeedCount()
	{
		return _seedCount;
	}

	public void SetSeedCount(int count)
	{
		_seedCount = Math.Min(count, 12);
		UpdateSeedText();
	}

	public void BuySeed()
	{
		try
		{
			if (!((UnityEngine.Object)(object)_plant == null) && !((UnityEngine.Object)(object)Board.Instance == null))
			{
				if (_seedCount >= 12)
				{
					Debug.Log($"[TheftFireDoom] 火种数量已达上限: {_seedCount}");
				}
				else if (Board.Instance.theMoney < 12000)
				{
					Debug.Log($"[TheftFireDoom] 金钱不足，需要 {12000}，当前 {Board.Instance.theMoney}");
				}
				else
				{
					Board instance = Board.Instance;
					instance.theMoney -= 12000;
					AddSeed(1);
					Debug.Log($"[TheftFireDoom] 花钱增加火种成功，当前火种数: {_seedCount}");
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[TheftFireDoom] 花钱增加火种失败: " + ex.Message);
		}
	}

	public bool IsOverflowActive()
	{
		return _isOverflowActive;
	}

	private void InitializeText()
	{
		if ((UnityEngine.Object)(object)_plant == null)
		{
			return;
		}
		Transform transform = null;
		try
		{
			if (!_reflectionInitialized)
			{
				_reflectionInitialized = true;
				_cachedHealthSliderProperty = ((object)_plant).GetType().GetProperty("healthSlider");
			}
			PropertyInfo cachedHealthSliderProperty = _cachedHealthSliderProperty;
			if (cachedHealthSliderProperty != null)
			{
				object value = cachedHealthSliderProperty.GetValue(_plant);
				if (value != null)
				{
					if (_cachedTextHeadProperty == null)
					{
						_cachedTextHeadProperty = value.GetType().GetProperty("textHead");
					}
					PropertyInfo cachedTextHeadProperty = _cachedTextHeadProperty;
					if (cachedTextHeadProperty != null)
					{
						object value2 = cachedTextHeadProperty.GetValue(value);
						if (value2 != null)
						{
							Transform transform2 = value2 as Transform;
							if (transform2 != null)
							{
								transform = transform2;
							}
						}
					}
				}
			}
		}
		catch
		{
		}
		if (transform == null)
		{
			try
			{
				transform = ((Component)(object)_plant).transform.FindChild("textHead");
				if (transform == null)
				{
					transform = ((Component)(object)_plant).transform.FindChild("TextHead");
				}
			}
			catch
			{
			}
		}
		if (transform == null)
		{
			return;
		}
		if ((UnityEngine.Object)(object)_seedText != null && (UnityEngine.Object)(object)_seedTextShadow != null)
		{
			_isTextInitialized = true;
			return;
		}
		try
		{
			if ((UnityEngine.Object)(object)_seedText == null)
			{
				_seedText = TrySetPlantText("TheftFireDoomSeed", new Color(1f, 0.84f, 0f), new Vector2(0f, -0.5f), transform, "0", 1);
			}
			if ((UnityEngine.Object)(object)_seedTextShadow == null)
			{
				_seedTextShadow = TrySetPlantText("TheftFireDoomSeedShadow", Color.black, new Vector2(0.02f, -0.52f), transform, "0", 0);
			}
			if ((UnityEngine.Object)(object)_seedText != null && (UnityEngine.Object)(object)_seedTextShadow != null)
			{
				_isTextInitialized = true;
				_lastDisplayedSeedCount = -1;
				UpdateSeedText();
			}
		}
		catch
		{
		}
	}

	private void UpdateSeedText()
	{
		try
		{
			if ((UnityEngine.Object)(object)_seedText != null && (UnityEngine.Object)(object)_seedTextShadow != null)
			{
				if (_seedCount != _lastDisplayedSeedCount)
				{
					string text = _seedCount.ToString();
					((TMP_Text)_seedText).text = text;
					((TMP_Text)_seedTextShadow).text = text;
					_lastDisplayedSeedCount = _seedCount;
				}
			}
			else if (!_isTextInitialized)
			{
				InitializeText();
			}
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[TheftFireDoom] 更新火种文本失败: " + ex.Message);
		}
	}

	private void InitializeDoomChaosEffect()
	{
		try
		{
			if (Core.assetBundle != null)
			{
				_doomChaosEffect = Core.assetBundle.GetAsset<GameObject>("Doom_Chaos");
			}
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[TheftFireDoom] 初始化Doom_Chaos特效失败: " + ex.Message);
		}
	}

	private void SpawnDoomChaosEffect()
	{
		try
		{
			if (!((UnityEngine.Object)(object)_plant == null) && !(((Component)(object)_plant).transform == null) && _doomChaosEffect != null)
			{
				UnityEngine.Object.Instantiate(_doomChaosEffect, ((Component)(object)_plant).transform.position, Quaternion.identity);
			}
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[TheftFireDoom] 释放Doom_Chaos特效失败: " + ex.Message);
		}
	}

	private TextMeshPro TrySetPlantText(string name, Color color, Vector2 offset, Transform anchor, string text, int order)
	{
		if (anchor == null)
		{
			return null;
		}
		try
		{
			Transform transform = anchor.Find(name);
			TextMeshPro val;
			if (transform != null)
			{
				val = transform.GetComponent<TextMeshPro>();
				if ((UnityEngine.Object)(object)val == null)
				{
					return null;
				}
			}
			else
			{
				GameObject gameObject = new GameObject(name);
				gameObject.transform.SetParent(anchor, worldPositionStays: false);
				val = gameObject.AddComponent<TextMeshPro>();
				((TMP_Text)val).alignment = (TextAlignmentOptions)514;
				((TMP_Text)val).fontSize = 2.5f;
			}
			((TMP_Text)val).text = text;
			((Graphic)(object)val).color = color;
			val.sortingOrder = order;
			val.transform.localPosition = new Vector3(offset.x, offset.y, val.transform.localPosition.z);
			return val;
		}
		catch
		{
			return null;
		}
	}
}
