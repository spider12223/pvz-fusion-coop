using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Attributes;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace VolcanicRockFume.BepInEx;

public class LavaSporeDebuff : MonoBehaviour
{
	private Zombie _zombie;

	private Plant _sourcePlant;

	private float _duration;

	private float _tickInterval;

	private float _tickTimer;

	private int _damagePerTick;

	public LavaSporeDebuff(IntPtr ptr)
		: base(ptr)
	{
	}

	public void ResetDebuff(Zombie zombie, Plant sourcePlant, int damagePerSecond, float duration)
	{
		_zombie = zombie;
		_sourcePlant = sourcePlant;
		_duration = duration;
		_tickInterval = 1f;
		_tickTimer = 0f;
		_damagePerTick = damagePerSecond;
	}

	private void Update()
	{
		if ((UnityEngine.Object)(object)_zombie == null || ((Component)(object)_zombie).gameObject == null || !((Component)(object)_zombie).gameObject.activeInHierarchy)
		{
			DestroySelf();
			return;
		}
		if (_zombie.beforeDying)
		{
			DestroySelf();
			return;
		}
		try
		{
			if (_zombie.GetAttrTimers().coldTimer > 0f)
			{
				DestroySelf();
				return;
			}
		}
		catch
		{
		}
		_duration -= Time.deltaTime;
		if (_duration <= 0f)
		{
			DestroySelf();
			return;
		}
		_tickTimer += Time.deltaTime;
		if (_tickTimer >= _tickInterval)
		{
			_tickTimer -= _tickInterval;
			ApplyTickDamage();
		}
	}

	[HideFromIl2Cpp]
	private void ApplyTickDamage()
	{
		if (!((UnityEngine.Object)(object)_zombie == null))
		{
			_zombie.BodyTakeDamage(_damagePerTick);
		}
	}

	private void DestroySelf()
	{
		try
		{
			UnityEngine.Object.Destroy(this);
		}
		catch
		{
		}
	}
}
