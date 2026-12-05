using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem.Collections.Generic;
using Il2CppTMPro;
using UnityEngine;
using UnityEngine.UI;

namespace HammerShroom.BepInEx;

public class HammershroomBehaviour : MonoBehaviour
{
	public const int FallbackBaseDamage = 200;

	public const float ChargeStepSeconds = 0.5f;

	public const int ChargeDamagePerStep = 100;

	public const float AttackLengthCells = 2f;

	private const float CellWidth = 1.35f;

	private const float BackMargin = 0.5f;

	private const float MaxHalfWidthCells = 1f;

	private const float ReleaseFallbackSeconds = 1.6f;

	private const float ResolveDedupSeconds = 0.25f;

	private static readonly int[] SmashSoundIds = new int[1] { 74 };

	private const float SmashSoundVolume = 0.5f;

	private const float SmashSoundPitch = 1f;

	private const float SmashScreenShake = 0.05f;

	private Plant _plant;

	private Swordshroom _shroom;

	private bool _inited;

	private bool _charging;

	private float _chargeTimer;

	private int _chargeBonus;

	private float _pendingRelease = -1f;

	private float _lastResolveTime = -999f;

	private int _fallbackResolveCount;

	private TextMeshProUGUI _chargeText;

	private string _lastText;

	public bool SuppressAutoAttack => _charging;

	private void Update()
	{
		try
		{
			EnsureInit();
			if ((UnityEngine.Object)(object)_plant == null)
			{
				return;
			}
			if (_charging)
			{
				_chargeTimer += Time.deltaTime;
				while (_chargeTimer >= 0.5f)
				{
					_chargeTimer -= 0.5f;
					_chargeBonus += 100;
				}
			}
			if (_pendingRelease >= 0f)
			{
				_pendingRelease -= Time.deltaTime;
				if (_pendingRelease <= 0f)
				{
					_pendingRelease = -1f;
					_fallbackResolveCount++;
					if (_fallbackResolveCount <= 3)
					{
						Core.Log?.LogWarning("[重槌菇] 释放攻击后未收到 Shoot1 动画事件，已由兜底直接结算" + $"（第 {_fallbackResolveCount} 次；请检查 attack clip 的动画事件）");
					}
					ResolveAttack();
				}
			}
			UpdateChargeText();
		}
		catch (Exception ex)
		{
			Core.Log?.LogWarning("[重槌菇] Update 异常：" + ex.Message);
		}
	}

	private void OnDestroy()
	{
		try
		{
			if ((UnityEngine.Object)(object)_chargeText != null && ((Component)(object)_chargeText).gameObject != null)
			{
				UnityEngine.Object.Destroy(((Component)(object)_chargeText).gameObject);
			}
		}
		catch
		{
		}
		_chargeText = null;
	}

	private void EnsureInit()
	{
		if (!_inited)
		{
			_inited = true;
			_plant = GetComponent<Plant>();
			_shroom = GetComponent<Swordshroom>();
			if ((UnityEngine.Object)(object)_shroom != null && _shroom.AttackRange <= 0.01f)
			{
				_shroom.AttackRange = 2f;
			}
		}
	}

	public void HandleClick()
	{
		try
		{
			EnsureInit();
			if ((UnityEngine.Object)(object)_plant == null)
			{
				return;
			}
			if (!_charging)
			{
				_charging = true;
				_chargeTimer = 0f;
				_chargeBonus = 0;
				_pendingRelease = -1f;
				UpdateChargeText();
			}
			else
			{
				_pendingRelease = 1.6f;
				if (((Entity)_plant).anim != null)
				{
					((Entity)_plant).anim.SetTrigger("shoot");
				}
			}
		}
		catch (Exception ex)
		{
			Core.Log?.LogWarning("[重槌菇] HandleClick 异常：" + ex.Message);
		}
	}

	public int CurrentDamage()
	{
		int num = 200;
		try
		{
			if ((UnityEngine.Object)(object)_plant != null && _plant.attackDamage > 0)
			{
				num = _plant.attackDamage;
			}
		}
		catch
		{
		}
		if (!_charging)
		{
			return num;
		}
		return num + _chargeBonus;
	}

	public void ResolveAttack()
	{
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			EnsureInit();
			if ((UnityEngine.Object)(object)_plant == null || (UnityEngine.Object)(object)((Entity)_plant).board == null)
			{
				return;
			}
			float time = Time.time;
			if (time - _lastResolveTime < 0.25f)
			{
				return;
			}
			_lastResolveTime = time;
			int num = CurrentDamage();
			int thePlantRow = _plant.thePlantRow;
			float axisX = GetAxisX();
			float num2 = 2.7f;
			float b = 1.35f;
			List<Zombie> allZombies = Lawnf.GetAllZombies(false);
			if (allZombies == null)
			{
				FinishAttack();
				return;
			}
			int num3 = 0;
			int count = allZombies.Count;
			for (int i = 0; i < count; i++)
			{
				Zombie val = allZombies[i];
				if ((UnityEngine.Object)(object)val == null || val.theZombieRow != thePlantRow || !val.Alive)
				{
					continue;
				}
				float axisX2 = GetAxisX(val);
				float num4 = Mathf.Min(ZombieHalfWidth(val), b);
				float num5 = axisX2 - num4;
				if (!(axisX2 + num4 < axisX - 0.5f) && !(num5 > axisX + num2))
				{
					try
					{
						((Entity)val).TakeDamage(num, ((Il2CppObjectBase)(object)_plant).TryCast<IDamageMaker>(), (DamageType)1, _plant.thePlantType, false);
						num3++;
					}
					catch (Exception ex)
					{
						Core.Log?.LogWarning("[重槌菇] 对僵尸造成伤害失败：" + ex.Message);
					}
				}
			}
			if (num3 > 0)
			{
				PlaySmashSound();
			}
			FinishAttack();
		}
		catch (Exception ex2)
		{
			Core.Log?.LogWarning("[重槌菇] ResolveAttack 异常：" + ex2.Message);
		}
	}

	private static void PlaySmashSound()
	{
		try
		{
			GameAPP.PlaySound((SmashSoundIds.Length == 1) ? SmashSoundIds[0] : SmashSoundIds[UnityEngine.Random.Range(0, SmashSoundIds.Length)], 0.5f, 1f);
			ScreenShake.TriggerShake(0.05f);
		}
		catch (Exception ex)
		{
			Core.Log?.LogWarning("[重槌菇] 播放砸击音效失败：" + ex.Message);
		}
	}

	private void FinishAttack()
	{
		_pendingRelease = -1f;
		if (_charging)
		{
			_charging = false;
			_chargeTimer = 0f;
			_chargeBonus = 0;
			UpdateChargeText();
		}
	}

	private float GetAxisX()
	{
		try
		{
			if (((Entity)_plant).axis != null)
			{
				return ((Entity)_plant).axis.position.x;
			}
			return ((Component)(object)_plant).transform.position.x;
		}
		catch
		{
			return 0f;
		}
	}

	private static float GetAxisX(Zombie z)
	{
		try
		{
			if (((Entity)z).axis != null)
			{
				return ((Entity)z).axis.position.x;
			}
			return ((Component)(object)z).transform.position.x;
		}
		catch
		{
			return 0f;
		}
	}

	private static float ZombieHalfWidth(Zombie z)
	{
		try
		{
			Collider2D component = ((Component)(object)z).GetComponent<Collider2D>();
			if (component != null)
			{
				return component.bounds.extents.x;
			}
		}
		catch
		{
		}
		try
		{
			Il2CppArrayBase<SpriteRenderer> componentsInChildren = ((Component)(object)z).GetComponentsInChildren<SpriteRenderer>();
			if (componentsInChildren != null)
			{
				float num = 0f;
				int length = componentsInChildren.Length;
				for (int i = 0; i < length; i++)
				{
					SpriteRenderer spriteRenderer = componentsInChildren[i];
					if (!(spriteRenderer == null))
					{
						float x = spriteRenderer.bounds.extents.x;
						if (x > num)
						{
							num = x;
						}
					}
				}
				if (num > 0f)
				{
					return num;
				}
			}
		}
		catch
		{
		}
		return 0f;
	}

	private void UpdateChargeText()
	{
		if ((UnityEngine.Object)(object)_plant == null)
		{
			return;
		}
		if (!_charging)
		{
			if ((UnityEngine.Object)(object)_chargeText != null && _lastText != string.Empty)
			{
				((TMP_Text)_chargeText).text = string.Empty;
				_lastText = string.Empty;
			}
			return;
		}
		if ((UnityEngine.Object)(object)_chargeText == null)
		{
			EnsureChargeText();
			if ((UnityEngine.Object)(object)_chargeText == null)
			{
				return;
			}
		}
		string text = ((_chargeBonus > 0) ? $"蓄力 +{_chargeBonus}" : "蓄力中…");
		if (text != _lastText)
		{
			((TMP_Text)_chargeText).text = text;
			_lastText = text;
		}
	}

	private void EnsureChargeText()
	{
		try
		{
			HealthSlider healthSlider = _plant.healthSlider;
			if ((UnityEngine.Object)(object)healthSlider == null)
			{
				return;
			}
			TextMeshProUGUI healthText = healthSlider.healthText;
			RectTransform healthTextContainer = healthSlider.healthTextContainer;
			if ((UnityEngine.Object)(object)healthText == null || healthTextContainer == null)
			{
				return;
			}
			GameObject gameObject = UnityEngine.Object.Instantiate(((Component)(object)healthText).gameObject, healthTextContainer);
			if (!(gameObject == null))
			{
				TextMeshProUGUI component = gameObject.GetComponent<TextMeshProUGUI>();
				if ((UnityEngine.Object)(object)component == null)
				{
					UnityEngine.Object.Destroy(gameObject);
					return;
				}
				((Graphic)(object)component).color = new Color(1f, 0.45f, 0.05f, 1f);
				((TMP_Text)component).fontSize = 14f;
				((TMP_Text)component).text = string.Empty;
				_chargeText = component;
				_lastText = null;
			}
		}
		catch (Exception ex)
		{
			Core.Log?.LogWarning("[重槌菇] 创建蓄力文本失败：" + ex.Message);
		}
	}
}
