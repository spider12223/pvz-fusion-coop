using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using Il2CppInterop.Runtime.Injection;
using Il2CppSystem;
using UnityEngine;

namespace MagnetDoomBlover.BepInEx;

public class DoomBloverFamilyComponentBase : MonoBehaviour
{
	private Plant _plant;

	private float _timer;

	private int _ticks;

	private bool _finished;

	private int _starSpinRounds;

	internal static readonly List<DoomBloverFamilyComponentBase> ActiveSpinners = new List<DoomBloverFamilyComponentBase>();

	public Plant plant
	{
		get
		{
			if (!((UnityEngine.Object)(object)_plant != null))
			{
				return _plant = GetComponent<Plant>();
			}
			return _plant;
		}
	}

	protected virtual int VariantId => 5248;

	protected virtual bool Persists => true;

	protected virtual bool PerformsSpin => true;

	protected bool IsStarUp
	{
		get
		{
			try
			{
				Plant val = plant;
				return (UnityEngine.Object)(object)val != null && val.starUp;
			}
			catch
			{
				return false;
			}
		}
	}

	public DoomBloverFamilyComponentBase()
		: base(ClassInjector.DerivedConstructorPointer<DoomBloverFamilyComponentBase>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public DoomBloverFamilyComponentBase(System.IntPtr ptr)
		: base(ptr)
	{
	}

	protected virtual void TickStarUp(float dt)
	{
	}

	private void Start()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		_timer = 0f;
		_ticks = 0;
		_finished = false;
		try
		{
			if ((int)GameAPP.theGameStatus != 0)
			{
				enabled = false;
				return;
			}
			Core.LogV("[毁灭三叶草] 形态启动 variant=" + VariantId + " performsSpin=" + PerformsSpin + " persists=" + Persists);
			RegisterSpinner();
		}
		catch
		{
		}
	}

	private void Update()
	{
		try
		{
			TickStarUp(Time.deltaTime);
		}
		catch
		{
		}
		if (_finished || !PerformsSpin)
		{
			return;
		}
		Plant val = plant;
		if (Il2CppSystem.Object.ReferenceEquals((Il2CppSystem.Object)(object)val, null) || val.thePlantHealth <= 0)
		{
			_finished = true;
			return;
		}
		_timer += Time.deltaTime;
		if (_timer < 1f)
		{
			return;
		}
		_timer--;
		DoTick(val);
		_ticks++;
		if (_ticks < 10)
		{
			return;
		}
		if (IsStarUp)
		{
			_starSpinRounds++;
			if (_starSpinRounds == 1)
			{
				ApplySurvivorEffectsOnce();
			}
			_ticks = 0;
			Core.LogV("[毁灭三叶草] ★ 星辉：旋转继续（第 " + _starSpinRounds + " 轮）");
		}
		else
		{
			_finished = true;
			Core.LogV("[毁灭三叶草] 旋转结束 variant=" + VariantId + "（共 " + _ticks + " 跳）");
			OnSpinEnd(val);
		}
	}

	private void ApplySurvivorEffectsOnce()
	{
		try
		{
			List<Zombie> list = new List<Zombie>();
			foreach (Zombie item in FamilyConst.AllZombies())
			{
				try
				{
					if (FamilyConst.IsOperable(item) && item.theHealth > 0)
					{
						list.Add(item);
					}
				}
				catch
				{
				}
			}
			OnSpinEndSurvivors(list);
		}
		catch (System.Exception ex)
		{
			Core.Log?.LogWarning("[毁灭三叶草] 星辉存活者效果失败: " + ex.Message);
		}
	}

	private void DoTick(Plant p)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		int variantId = VariantId;
		foreach (Zombie item in FamilyConst.AllZombies())
		{
			try
			{
				if (FamilyConst.IsOperable(item))
				{
					if (ExecutesAtHalfHealth() && IsAtOrBelowHalf(item))
					{
						OnBeforeExecute(item);
						Core.LogV("[毁灭三叶草] 超时空：旋转期秒杀半血僵尸 " + ((object)item.theZombieType/*cast due to constrained. prefix*/).ToString());
						FamilyConst.Execute(item);
					}
					else
					{
						FamilyConst.DealEmberDamage(item, 180, variantId);
					}
				}
			}
			catch
			{
			}
		}
	}

	protected virtual bool ExecutesAtHalfHealth()
	{
		return false;
	}

	protected virtual void OnBeforeExecute(Zombie z)
	{
	}

	protected virtual void OnZombieKilledByThisPlant(Zombie z)
	{
	}

	protected virtual void OnSpinEndSurvivors(List<Zombie> survivors)
	{
	}

	internal void NotifyExternalKill(Zombie z)
	{
		if (_finished || !PerformsSpin)
		{
			return;
		}
		try
		{
			OnZombieKilledByThisPlant(z);
		}
		catch
		{
		}
	}

	private void RegisterSpinner()
	{
		if (PerformsSpin && !ActiveSpinners.Contains(this))
		{
			ActiveSpinners.Add(this);
		}
	}

	private void UnregisterSpinner()
	{
		ActiveSpinners.Remove(this);
	}

	private void OnDestroy()
	{
		UnregisterSpinner();
	}

	private void OnSpinEnd(Plant p)
	{
		UnregisterSpinner();
		List<Zombie> list = new List<Zombie>();
		foreach (Zombie item in FamilyConst.AllZombies())
		{
			try
			{
				if (FamilyConst.IsOperable(item) && item.theHealth > 0)
				{
					list.Add(item);
				}
			}
			catch
			{
			}
		}
		try
		{
			OnSpinEndSurvivors(list);
		}
		catch (System.Exception ex)
		{
			Core.Log?.LogWarning("[毁灭三叶草] 旋转结束处理失败: " + ex.Message);
		}
		if (Persists || IsStarUp)
		{
			try
			{
				Animator component = ((Component)(object)p).GetComponent<Animator>();
				if (component != null)
				{
					component.Play("idle");
				}
				return;
			}
			catch
			{
				return;
			}
		}
		FamilyConst.RevertToMagnet(p);
	}

	protected static bool IsAtOrBelowHalf(Zombie z)
	{
		try
		{
			long theMaxHealth = z.theMaxHealth;
			return theMaxHealth > 0 && z.theHealth > 0 && z.theHealth * 2 <= theMaxHealth;
		}
		catch
		{
			return false;
		}
	}
}
