using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace GoldApple.BepInEx;

public class GoldAppleComponent : MonoBehaviour
{
	private float _lastSkillTime;

	private const float SKILL_COOLDOWN = 30f;

	private float _skillTimer;

	private float _energyRegenPauseTimer;

	public Apple Plant => gameObject.GetComponent<Apple>();

	public Plant PlantComponent => gameObject.GetComponent<Plant>();

	public bool IsStarUp
	{
		get
		{
			Plant plantComponent = PlantComponent;
			if (!((UnityEngine.Object)(object)plantComponent == null))
			{
				return StarUpHelper.HasStarUp(plantComponent);
			}
			return false;
		}
	}

	public GoldAppleComponent()
		: base(ClassInjector.DerivedConstructorPointer<GoldAppleComponent>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public GoldAppleComponent(IntPtr i)
		: base(i)
	{
	}

	private void Start()
	{
		if ((UnityEngine.Object)(object)Plant == null)
		{
			Debug.LogWarning("GoldAppleComponent: 无法获取Apple组件");
		}
		_skillTimer = 0f;
		_energyRegenPauseTimer = 0f;
	}

	private void Update()
	{
		Plant plantComponent = PlantComponent;
		if ((UnityEngine.Object)(object)plantComponent == null || !plantComponent.Active || !IsStarUp)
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
		if (!((UnityEngine.Object)(object)PlantComponent == null))
		{
			return Time.time - _lastSkillTime >= 30f;
		}
		return false;
	}

	public void UseSkill()
	{
		if (CanUseSkill())
		{
			Plant plantComponent = PlantComponent;
			if (!((UnityEngine.Object)(object)plantComponent == null))
			{
				_lastSkillTime = Time.time;
				EnchantmentGoldApplePatches.ApplySkillBuff(plantComponent);
			}
		}
	}
}
