using Il2Cpp;
using MelonLoader;
using System;
using System.Reflection;
using Il2CppInterop.Runtime.Injection;
using MengxiLib.MelonLoader;
using Il2CppTMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChaosDoom.BepInEx;

public class ChaosDoomComponent : MonoBehaviour
{
	private GoldDoom _plant;

	private const int PLANT_ID = 1733;

	private const int MAX_HEALTH = 32000;

	private const int DAMAGE_LIMIT = 12;

	private const float DAMAGE_COUNT_DURATION = 20f;

	private const int BASE_DAMAGE = 1800;

	private const int SEED_COST = 12000;

	private const float SKILL_COOLDOWN = 10f;

	private float _damageCountStartTime = -1f;

	private int _totalDamageTaken;

	private int _damageHitCount;

	private bool _isCountingDamage;

	public int _seedCount;

	private float _lastSkillTime = -999f;

	private TextMeshPro _seedText;

	private TextMeshPro _seedTextShadow;

	private bool _isTextInitialized;

	private int _lastDisplayedSeedCount = -1;

	private float _lastTextInitTime = -1f;

	private static PropertyInfo _cachedHealthSliderProperty;

	private static PropertyInfo _cachedTextHeadProperty;

	private static bool _reflectionInitialized;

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

	public ChaosDoomComponent()
		: base(ClassInjector.DerivedConstructorPointer<ChaosDoomComponent>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public ChaosDoomComponent(IntPtr i)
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
			Debug.LogWarning("[ChaosDoom] Awake失败: " + ex.Message);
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
			}
			InitializeDoomChaosEffect();
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[ChaosDoom] Start失败: " + ex.Message);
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
			HandleDamageCounting();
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
			Debug.LogWarning("[ChaosDoom] Update失败: " + ex.Message);
		}
	}

	private void HandleDamageCounting()
	{
		if (_isCountingDamage && Time.time - _damageCountStartTime >= 20f)
		{
			TriggerFullScreenDamage();
			_isCountingDamage = false;
			_damageCountStartTime = -1f;
		}
	}

	private void TriggerFullScreenDamage()
	{
		try
		{
			if ((UnityEngine.Object)(object)_plant == null || (UnityEngine.Object)(object)Board.Instance == null)
			{
				return;
			}
			float num = (float)_damageHitCount / 100f;
			int theDamage = 1800 + (int)((float)_totalDamageTaken * num);
			PlaySkillMusic();
			Board instance = Board.Instance;
			if (instance.zombieArray != null)
			{
				for (int num2 = instance.zombieArray.Count - 1; num2 >= 0; num2--)
				{
					Zombie val = instance.zombieArray[num2];
					if ((UnityEngine.Object)(object)val != null && val.theHealth > 0)
					{
						val.TakeDamage(DmgType.Normal, theDamage, (PlantType)(-1));
					}
				}
			}
			SpawnDoomChaosEffect();
			if ((UnityEngine.Object)(object)_plant != null)
			{
				((Plant)_plant).thePlantHealth = 32000;
				((Plant)_plant).UpdateText();
			}
			_totalDamageTaken = 0;
			_damageHitCount = 0;
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[ChaosDoom] 触发全屏伤害失败: " + ex.Message);
		}
	}

	public void ActivateSuperSkill()
	{
		try
		{
			if ((UnityEngine.Object)(object)_plant == null)
			{
				Debug.LogWarning("[ChaosDoom] ActivateSuperSkill: _plant is null");
				return;
			}
			if (Time.time - _lastSkillTime < 10f)
			{
				Debug.LogWarning($"[ChaosDoom] ActivateSuperSkill: 冷却中，剩余时间 = {10f - (Time.time - _lastSkillTime)}");
				return;
			}
			if (!_isTextInitialized)
			{
				InitializeText();
			}
			_seedCount++;
			Debug.Log($"[ChaosDoom] ActivateSuperSkill: 火种数量增加到 {_seedCount}");
			UpdateSeedText();
			if (_seedCount >= 13)
			{
				int damage = 33550336;
				TriggerFullScreenDamageWithCustomDamage(damage);
				Debug.Log("[ChaosDoom] 卡厄斯再次踏上轮回");
				_seedCount = 0;
				Debug.Log("[ChaosDoom] ActivateSuperSkill: 第13次开大，重置火种为0");
				UpdateSeedText();
			}
			else
			{
				int skillDamage = GetSkillDamage(_seedCount);
				Debug.Log($"[ChaosDoom] ActivateSuperSkill: 第{_seedCount}次开大，伤害 = {skillDamage}");
				TriggerFullScreenDamageWithCustomDamage(skillDamage);
			}
			_lastSkillTime = Time.time;
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[ChaosDoom] 激活大招技能失败: " + ex.Message + "\n" + ex.StackTrace);
		}
	}

	private int GetSkillDamage(int seedCount)
	{
		if (seedCount >= 1 && seedCount <= 3)
		{
			return 6;
		}
		if (seedCount >= 4 && seedCount <= 6)
		{
			return 28;
		}
		if (seedCount >= 7 && seedCount <= 9)
		{
			return 496;
		}
		if (seedCount >= 10 && seedCount <= 12)
		{
			return 8128;
		}
		return 6;
	}

	private void TriggerFullScreenDamageWithCustomDamage(int damage)
	{
		try
		{
			if ((UnityEngine.Object)(object)Board.Instance == null)
			{
				return;
			}
			Board instance = Board.Instance;
			PlaySkillMusic();
			if (instance.zombieArray != null)
			{
				for (int num = instance.zombieArray.Count - 1; num >= 0; num--)
				{
					Zombie val = instance.zombieArray[num];
					if ((UnityEngine.Object)(object)val != null && val.theHealth > 0)
					{
						val.TakeDamage(DmgType.Normal, damage, (PlantType)(-1));
					}
				}
			}
			SpawnDoomChaosEffect();
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[ChaosDoom] 触发自定义全屏伤害失败: " + ex.Message);
		}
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
				_seedText = TrySetPlantText("ChaosDoomSeed", new Color(1f, 0.84f, 0f), new Vector2(0f, -0.5f), transform, "0", 1);
			}
			if ((UnityEngine.Object)(object)_seedTextShadow == null)
			{
				_seedTextShadow = TrySetPlantText("ChaosDoomSeedShadow", Color.black, new Vector2(0.02f, -0.52f), transform, "0", 0);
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
			Debug.LogWarning("[ChaosDoom] 更新火种文本失败: " + ex.Message);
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
			Debug.LogWarning("[ChaosDoom] 初始化Doom_Chaos特效失败: " + ex.Message);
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
			Debug.LogWarning("[ChaosDoom] 释放Doom_Chaos特效失败: " + ex.Message);
		}
	}

	public void StartDamageCounting(int actualDamage, int hitCount)
	{
		if (!_isCountingDamage)
		{
			_isCountingDamage = true;
			_damageCountStartTime = Time.time;
			_totalDamageTaken = 0;
			_damageHitCount = 0;
		}
		_totalDamageTaken += actualDamage;
		_damageHitCount += hitCount;
	}

	private void PlaySkillMusic()
	{
		try
		{
			if (Core.EnableCustomSkillMusic && Core.skillMusicClip != null)
			{
				AudioSource audioSource = gameObject.GetComponent<AudioSource>();
				if (audioSource == null)
				{
					audioSource = gameObject.AddComponent<AudioSource>();
					audioSource.playOnAwake = false;
					audioSource.spatialBlend = 0f;
					audioSource.volume = 0.6f;
				}
				audioSource.PlayOneShot(Core.skillMusicClip, 0.6f);
			}
			try
			{
				GameAPP.PlaySound(120, 0.6f, 1f);
			}
			catch
			{
			}
		}
		catch
		{
			try
			{
				if (Core.skillMusicClip != null)
				{
					Vector3 position = (((UnityEngine.Object)(object)_plant != null && ((Component)(object)_plant).transform != null) ? ((Component)(object)_plant).transform.position : transform.position);
					AudioSource.PlayClipAtPoint(Core.skillMusicClip, position, 0.6f);
				}
				try
				{
					GameAPP.PlaySound(120, 0.6f, 1f);
				}
				catch
				{
				}
			}
			catch
			{
			}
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
