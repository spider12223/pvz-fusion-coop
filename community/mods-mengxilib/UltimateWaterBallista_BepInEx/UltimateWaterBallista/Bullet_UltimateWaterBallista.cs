using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace UltimateWaterBallista;

public class Bullet_UltimateWaterBallista : MonoBehaviour
{
	public static int BulletId = 20252;

	private readonly Dictionary<IntPtr, float> _hitTime = new Dictionary<IntPtr, float>();

	private readonly HashSet<IntPtr> _explodedForZombie = new HashSet<IntPtr>();

	private const float ExplosionDelay = 0.3f;

	private const float ExplosionRadius = 1f;

	private float _lifeTime = -1f;

	private float _lifeTimer;

	public Bullet Bullet => gameObject.GetComponent<Bullet>();

	public Bullet_UltimateWaterBallista()
		: base(ClassInjector.DerivedConstructorPointer<Bullet_UltimateWaterBallista>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public Bullet_UltimateWaterBallista(IntPtr ptr)
		: base(ptr)
	{
	}

	private void Start()
	{
	}

	private void Update()
	{
		if ((UnityEngine.Object)(object)Bullet == null)
		{
			return;
		}
		if (_lifeTime > 0f)
		{
			_lifeTimer += Time.deltaTime;
			if (_lifeTimer >= _lifeTime)
			{
				Bullet.Die();
				return;
			}
		}
		if (_hitTime.Count == 0)
		{
			return;
		}
		float time = Time.time;
		List<IntPtr> list = new List<IntPtr>();
		foreach (KeyValuePair<IntPtr, float> item in _hitTime)
		{
			if (time - item.Value >= 0.3f)
			{
				list.Add(item.Key);
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		foreach (IntPtr item2 in list)
		{
			_hitTime.Remove(item2);
			if (_explodedForZombie.Contains(item2))
			{
				continue;
			}
			try
			{
				Zombie val = FindZombieByPointer(item2);
				if ((UnityEngine.Object)(object)val != null && !val.isMindControlled && val.theHealth > 0)
				{
					DoExplosionAround(val);
					_explodedForZombie.Add(item2);
				}
			}
			catch (Exception ex)
			{
				ManualLogSource logger = Core.Logger;
				if (logger != null)
				{
					bool isEnabled = true;
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(18, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[终极云杉弩炮] 处理爆炸时异常: ");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					logger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
			}
		}
	}

	public void SetLifeTime(float lifeTime)
	{
		_lifeTime = lifeTime;
		_lifeTimer = 0f;
	}

	private Zombie FindZombieByPointer(IntPtr ptr)
	{
		if (Lawnf.GetAllZombies(false) == null)
		{
			return null;
		}
		foreach (Zombie allZombie in Lawnf.GetAllZombies(false))
		{
			if (!((UnityEngine.Object)(object)allZombie == null) && ((Il2CppObjectBase)(object)allZombie).Pointer == ptr)
			{
				return allZombie;
			}
		}
		return null;
	}

	private void DoExplosionAround(Zombie center)
	{
		if ((UnityEngine.Object)(object)Bullet == null || (((Entity)center).axis == null && ((Component)(object)center).transform == null))
		{
			return;
		}
		Vector3 vector = ((((Entity)center).axis != null) ? ((Entity)center).axis.position : ((Component)(object)center).transform.position);
		float num = Bullet.Damage;
		if (num <= 0f)
		{
			num = 1f;
		}
		if (Lawnf.GetAllZombies(false) == null)
		{
			return;
		}
		float num2 = 1f;
		foreach (Zombie allZombie in Lawnf.GetAllZombies(false))
		{
			if (!((UnityEngine.Object)(object)allZombie == null) && !allZombie.isMindControlled && allZombie.theHealth > 0)
			{
				Vector3 vector2 = ((((Entity)allZombie).axis != null) ? ((Entity)allZombie).axis.position : ((Component)(object)allZombie).transform.position);
				float num3 = vector2.x - vector.x;
				float num4 = vector2.y - vector.y;
				if (num3 * num3 + num4 * num4 <= num2)
				{
					allZombie.BodyTakeDamage((int)num);
				}
			}
		}
	}

	public void OnHitZombie(Zombie zombie)
	{
		if (!((UnityEngine.Object)(object)zombie == null))
		{
			IntPtr pointer = ((Il2CppObjectBase)(object)zombie).Pointer;
			if (!_hitTime.ContainsKey(pointer))
			{
				_hitTime[pointer] = Time.time;
			}
		}
	}
}
