using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace GoldApple.BepInEx;

public class EnchantmentGoldAppleComponent : MonoBehaviour
{
	private float _lastSkillTime;

	private const float SKILL_COOLDOWN = 30f;

	private const int SKILL_ENERGY_COST = 0;

	private float _skillTimer;

	private float _energyRegenPauseTimer;

	public Apple Plant => gameObject.GetComponent<Apple>();

	public EnchantmentGoldAppleComponent()
		: base(ClassInjector.DerivedConstructorPointer<EnchantmentGoldAppleComponent>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public EnchantmentGoldAppleComponent(IntPtr i)
		: base(i)
	{
	}

	private void Start()
	{
		if ((UnityEngine.Object)(object)Plant == null)
		{
			Debug.LogWarning("EnchantmentGoldAppleComponent: 无法获取Apple组件");
		}
		_skillTimer = 0f;
		_energyRegenPauseTimer = 0f;
	}

	private void Update()
	{
		if ((UnityEngine.Object)(object)Plant == null || !((Plant)Plant).Active)
		{
			return;
		}
		if (_energyRegenPauseTimer > 0f)
		{
			_energyRegenPauseTimer -= Time.deltaTime;
			if (_energyRegenPauseTimer < 0f)
			{
				_energyRegenPauseTimer = 0f;
			}
		}
		_skillTimer += Time.deltaTime;
		if (_skillTimer >= 30f)
		{
			if (CanUseSkill())
			{
				UseSkill();
				_skillTimer = 0f;
			}
			else
			{
				_skillTimer = 0f;
			}
		}
	}

	public void PauseEnergyRegen(float duration)
	{
		_energyRegenPauseTimer = Mathf.Max(_energyRegenPauseTimer, duration);
	}

	public bool IsEnergyRegenPaused()
	{
		return _energyRegenPauseTimer > 0f;
	}

	public bool CanUseSkill()
	{
		if (!((UnityEngine.Object)(object)Plant == null))
		{
			return Time.time - _lastSkillTime >= 30f;
		}
		return false;
	}

	public void UseSkill()
	{
		if (CanUseSkill())
		{
			Plant plant = (Plant)(object)Plant;
			if (!((UnityEngine.Object)(object)plant == null))
			{
				_lastSkillTime = Time.time;
				EnchantmentGoldApplePatches.ApplySkillBuff(plant);
			}
		}
	}
}
