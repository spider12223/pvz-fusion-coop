using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace UltimatePortalTallNut.BepInEx;

public class UltimatePortalTallNutComponent(nint ptr) : MonoBehaviour(ptr)
{
	private struct HealthSnapshot
	{
		public float Time;

		public int Health;
	}

	private const float VisualScaleMultiplier = 1.2f;

	private UltimatePortalNut _plant;

	private readonly Queue<HealthSnapshot> _healthSnapshots = new Queue<HealthSnapshot>();

	private float _lastSnapshotTime;

	private int _accDamage;

	private float _invincibleUntil;

	private float _lastDamageTime;

	private void Awake()
	{
		_plant = GetComponent<UltimatePortalNut>();
		_lastDamageTime = Time.time;
		ApplyLargerVisualScale();
	}

	private void Update()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (!((UnityEngine.Object)(object)_plant == null) && !((Plant)_plant).isCrashed && !((UnityEngine.Object)(object)((Entity)_plant).board == null))
		{
			_ = GameAPP.theGameStatus;
		}
	}

	private void ApplyLargerVisualScale()
	{
		try
		{
			if (transform != null)
			{
				Vector3 localScale = transform.localScale;
				transform.localScale = new Vector3(localScale.x * 1.2f, localScale.y * 1.2f, localScale.z);
			}
		}
		catch
		{
		}
	}

	private void CaptureHealthSnapshots()
	{
		float time = Time.time;
		if (time - _lastSnapshotTime >= 0.2f)
		{
			_lastSnapshotTime = time;
			_healthSnapshots.Enqueue(new HealthSnapshot
			{
				Time = time,
				Health = ((Plant)_plant).thePlantHealth
			});
		}
		while (_healthSnapshots.Count > 0 && time - _healthSnapshots.Peek().Time > 3.5f)
		{
			_healthSnapshots.Dequeue();
		}
	}

	private void TryAutoFullHeal()
	{
		if (((Plant)_plant).thePlantHealth < ((Plant)_plant).thePlantMaxHealth && Time.time - _lastDamageTime >= 30f)
		{
			((Plant)_plant).Recover((float)((Plant)_plant).thePlantMaxHealth, (DamageType)0, true, false);
			((Plant)_plant).UpdateText();
			_lastDamageTime = Time.time;
		}
	}

	internal bool ShouldIgnoreDamage()
	{
		if (!((UnityEngine.Object)(object)_plant == null) && !((Plant)_plant).isCrashed)
		{
			if (!(Time.time < _invincibleUntil))
			{
				return UnityEngine.Random.Range(0, 3) == 0;
			}
			return true;
		}
		return false;
	}

	internal void OnDamageApplied(int actualDamage)
	{
		if (!((UnityEngine.Object)(object)_plant == null) && actualDamage > 0)
		{
			_lastDamageTime = Time.time;
			_accDamage += actualDamage;
			if (_accDamage >= 2000)
			{
				_accDamage = 0;
				RewindHealth();
				_invincibleUntil = Time.time + 1f;
			}
		}
	}

	private void RewindHealth()
	{
		float num = Time.time - 3f;
		int num2 = ((Plant)_plant).thePlantHealth;
		foreach (HealthSnapshot healthSnapshot in _healthSnapshots)
		{
			if (healthSnapshot.Time > num)
			{
				break;
			}
			num2 = healthSnapshot.Health;
		}
		if (num2 > ((Plant)_plant).thePlantHealth)
		{
			((Plant)_plant).thePlantHealth = Math.Min(num2, ((Plant)_plant).thePlantMaxHealth);
			((Plant)_plant).UpdateText();
			((Plant)_plant).ReplaceSprite();
		}
	}
}
