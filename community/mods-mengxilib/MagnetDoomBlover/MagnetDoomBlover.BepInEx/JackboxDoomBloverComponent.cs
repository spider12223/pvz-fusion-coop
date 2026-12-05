using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace MagnetDoomBlover.BepInEx;

public class JackboxDoomBloverComponent : DoomBloverFamilyComponentBase
{
	private float _starProduceTimer;

	private bool _starTimerArmed;

	protected override int VariantId => 5250;

	protected override bool Persists => false;

	public JackboxDoomBloverComponent()
		: base(ClassInjector.DerivedConstructorPointer<JackboxDoomBloverComponent>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public JackboxDoomBloverComponent(IntPtr ptr)
		: base(ptr)
	{
	}

	protected override void TickStarUp(float dt)
	{
		if (IsStarUp)
		{
			if (!_starTimerArmed)
			{
				_starTimerArmed = true;
				_starProduceTimer = 10f;
			}
			_starProduceTimer -= dt;
			if (!(_starProduceTimer > 0f))
			{
				_starProduceTimer = 10f;
				ProduceOrbitingJackbox();
			}
		}
	}

	private void ProduceOrbitingJackbox()
	{
		try
		{
			Plant val = plant;
			if ((UnityEngine.Object)(object)val == null)
			{
				return;
			}
			Vector3 position = ((Component)(object)val).transform.position;
			GameObject gameObject = (((UnityEngine.Object)(object)CreateItem.Instance != null) ? CreateItem.Instance.SetCoin(0, 0, 7, 0, position, false) : null);
			if (gameObject == null)
			{
				Core.LogV("[毁灭三叶草] 星辉：小丑盒子物品创建失败");
				return;
			}
			JackboxOrbitDriver jackboxOrbitDriver = gameObject.AddComponent<JackboxOrbitDriver>();
			if (jackboxOrbitDriver != null)
			{
				jackboxOrbitDriver.Bind(val);
			}
			Core.LogV("[毁灭三叶草] ★ 星辉产出小丑盒子 → 环绕中");
		}
		catch (Exception ex)
		{
			Core.Log?.LogWarning("[毁灭三叶草] 星辉产出小丑盒子失败: " + ex.Message);
		}
	}

	protected override void OnZombieKilledByThisPlant(Zombie z)
	{
		if (!(UnityEngine.Random.value >= 0.2f) && FamilyConst.TryJackboxExplodeOnDeath(z))
		{
			Core.LogV("[毁灭三叶草] 玩偶：击杀爆炸判定命中 → 3×3 爆炸");
		}
	}

	protected override void OnSpinEndSurvivors(List<Zombie> survivors)
	{
		Core.LogV("[毁灭三叶草] 玩偶：存活 " + survivors.Count + " 只 → 附加玩偶标记");
		foreach (Zombie survivor in survivors)
		{
			MarkRegistry.Add(survivor, DoomBloverMarkKind.Jackbox, 0f);
		}
	}
}
