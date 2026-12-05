using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace UltimateDevourChomper.BepInEx;

public class DevourChomperComponent : MonoBehaviour
{
	private UltimateChomper _plant;

	private float _devourCd;

	internal bool RageActive;

	private float _rageDamageWindowTimer;

	private DevourCrater _crater;

	private bool _initialized;

	private float _animSpeedBeforeRage = 1f;

	internal int DevourStacks
	{
		get
		{
			if (!((UnityEngine.Object)(object)_plant != null))
			{
				return 0;
			}
			return ((Plant)_plant).attributeCount;
		}
	}

	internal float DamageMultiplier
	{
		get
		{
			if (!RageActive)
			{
				return 1f;
			}
			return 10f;
		}
	}

	internal UltimateChomper Plant => _plant;

	internal bool IsDevourReady => _devourCd <= 0f;

	public DevourChomperComponent()
		: base(ClassInjector.DerivedConstructorPointer<DevourChomperComponent>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public DevourChomperComponent(IntPtr ptr)
		: base(ptr)
	{
	}

	private void ApplyRageSpeed(bool rage)
	{
		try
		{
			Animator animator = (((UnityEngine.Object)(object)_plant != null) ? ((Entity)_plant).anim : null);
			if (!(animator == null))
			{
				if (rage)
				{
					float speed = animator.speed;
					_animSpeedBeforeRage = ((speed > 0.001f) ? speed : 1f);
					animator.speed = _animSpeedBeforeRage * 10f;
				}
				else
				{
					animator.speed = _animSpeedBeforeRage;
				}
			}
		}
		catch
		{
		}
	}

	private void Start()
	{
		TryInit();
	}

	private void Update()
	{
		if (!TryInit())
		{
			return;
		}
		try
		{
			float deltaTime = Time.deltaTime;
			TickTimers(deltaTime);
			TickHealthCap(deltaTime);
			TickRage(deltaTime);
			TickUndeadArm();
			TickSelfTriggerBite();
			DevourImmunity.PurgeDebuffs((Plant)(object)_plant);
			if (((Plant)_plant).thePlantHealth <= 0)
			{
				SpawnCraterOnDeath();
			}
		}
		catch (Exception ex)
		{
			ManualLogSource log = Core.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(19, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[究极幽噬战神] Update 异常：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}

	private bool TryInit()
	{
		if (_initialized)
		{
			return (UnityEngine.Object)(object)_plant != null;
		}
		_plant = GetComponent<UltimateChomper>();
		if ((UnityEngine.Object)(object)_plant == null)
		{
			return false;
		}
		if ((UnityEngine.Object)(object)((Entity)_plant).board == null)
		{
			return false;
		}
		_initialized = true;
		ArmUndead("出生");
		float value = float.NaN;
		try
		{
			value = ((Chomper)_plant).ChompRange;
		}
		catch
		{
		}
		Core.Verbose($"[究极幽噬战神] 初始化 列{((Plant)_plant).thePlantColumn} 行{((Plant)_plant).thePlantRow}（ChompRange {value}，与基类一致；组件#{GetInstanceID()}）");
		return true;
	}

	private void TickTimers(float dt)
	{
		if (_devourCd > 0f)
		{
			_devourCd -= dt;
			if (_devourCd < 0f)
			{
				_devourCd = 0f;
			}
		}
	}

	private void TickHealthCap(float dt)
	{
		if (((Plant)_plant).thePlantMaxHealth != 16000)
		{
			((Plant)_plant).thePlantMaxHealth = 16000;
		}
	}

	private void TickRage(float dt)
	{
		bool flag;
		try
		{
			flag = _plant.chomperUndead && _plant.undeadTimer > 0f;
		}
		catch
		{
			flag = false;
		}
		if (flag && !RageActive)
		{
			RageActive = true;
			ApplyRageSpeed(rage: true);
			Core.Verbose("[究极幽噬战神] 不死触发 → 进入狂暴（伤害/攻速 ×10，每秒最多受一次伤）");
		}
		else if (!flag && RageActive)
		{
			RageActive = false;
			ApplyRageSpeed(rage: false);
			Core.Verbose("[究极幽噬战神] 不死结束 → 退出狂暴");
		}
		if (_rageDamageWindowTimer > 0f)
		{
			_rageDamageWindowTimer -= dt;
		}
	}

	internal bool ShouldBlockDamageByRageWindow()
	{
		if (!RageActive)
		{
			return false;
		}
		if (_rageDamageWindowTimer > 0f)
		{
			return true;
		}
		_rageDamageWindowTimer = 1f;
		return false;
	}

	private void ArmUndead(string reason)
	{
		try
		{
			UltimateChomper plant = _plant;
			if (!((UnityEngine.Object)(object)plant == null) && !plant.chomperUndead)
			{
				plant.chomperUndead = true;
				Core.Verbose("[究极幽噬战神] 不死已武装（" + reason + "）—— 之后受到致死伤害会被拉回 1 血并进入 5 秒不死/狂暴");
			}
		}
		catch
		{
		}
	}

	private void TickUndeadArm()
	{
		try
		{
			UltimateChomper plant = _plant;
			if (!((UnityEngine.Object)(object)plant == null) && !plant.chomperUndead && plant.undeadTimer <= 0f && plant.undeadCD <= 0f)
			{
				ArmUndead("看门狗补齐");
			}
		}
		catch
		{
		}
	}

	private void TickSelfTriggerBite()
	{
		DevourCombat.TrySelfTriggerBite(this);
	}

	internal void FinishDevour()
	{
		_devourCd = 40f;
		Plant plant = (Plant)(object)_plant;
		if ((UnityEngine.Object)(object)plant == null)
		{
			return;
		}
		try
		{
			plant.AttributeCountdown = 40f;
			if (plant.attributeCount < 485)
			{
				int attributeCount = plant.attributeCount;
				plant.attributeCount = attributeCount + 1;
			}
		}
		catch
		{
		}
		try
		{
			UltimateChomper val = (UltimateChomper)(object)((plant is UltimateChomper) ? plant : null);
			if ((UnityEngine.Object)(object)val != null)
			{
				val.chomperUndead = true;
				val.undeadTimer = 0f;
			}
		}
		catch
		{
		}
	}

	internal int CalcToughnessPercentDamage(Zombie z)
	{
		if ((UnityEngine.Object)(object)z == null)
		{
			return 0;
		}
		float num = 0.05f + 0.005f * (float)DevourStacks;
		long num2 = (long)((float)z.theMaxHealth * num);
		if (num2 <= int.MaxValue)
		{
			return (int)num2;
		}
		return int.MaxValue;
	}

	internal void SpawnCraterOnDeath()
	{
		if (_crater != null)
		{
			return;
		}
		try
		{
			_crater = DevourCrater.Spawn((Plant)(object)_plant, this);
		}
		catch (Exception ex)
		{
			ManualLogSource log = Core.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(18, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[究极幽噬战神] 生成幽匿弹坑失败：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}

	internal void OnRevived()
	{
		_crater = null;
		try
		{
			((Plant)_plant).thePlantHealth = 16000;
			((Plant)_plant).thePlantMaxHealth = 16000;
			((Plant)_plant).UpdateText();
		}
		catch
		{
		}
	}

	internal void AttachCrater(DevourCrater crater)
	{
		_crater = crater;
	}
}
