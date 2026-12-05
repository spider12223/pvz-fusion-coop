using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace SuccubusStarHypno.BepInEx;

public class SuccubusMinionShooter : MonoBehaviour
{
	public Zombie zombie;

	public float fireInterval = 0.1f;

	public float remainingTime;

	public bool permanent;

	public bool requireSuccubusPresence;

	public float damageMultiplier = 1f;

	private float _timer;

	private int _k;

	public SuccubusMinionShooter()
		: base(ClassInjector.DerivedConstructorPointer<SuccubusMinionShooter>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public SuccubusMinionShooter(IntPtr i)
		: base(i)
	{
	}

	public void Awake()
	{
		zombie = gameObject.GetComponent<Zombie>();
		_timer = 0f;
		_k = 0;
	}

	public void StartBarrage(float durationSeconds, float multiplier, bool isPermanent, bool requirePlantPresence)
	{
		remainingTime = Mathf.Max(remainingTime, durationSeconds);
		damageMultiplier = Mathf.Max(damageMultiplier, multiplier);
		permanent |= isPermanent;
		requireSuccubusPresence |= requirePlantPresence;
	}

	public void Update()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)zombie == null)
		{
			zombie = gameObject.GetComponent<Zombie>();
		}
		if (!((UnityEngine.Object)(object)zombie == null) && !((UnityEngine.Object)(object)Board.Instance == null) && !((UnityEngine.Object)(object)CreateBullet.Instance == null))
		{
			_ = GameAPP.theGameStatus;
		}
	}

	private void FireBurst()
	{
		try
		{
			Collider2D component = gameObject.GetComponent<Collider2D>();
			if (component == null)
			{
				return;
			}
			Vector3 center = component.bounds.center;
			int num = 60;
			int succubusPlantCount = SuccubusStarHypnoHelper.GetSuccubusPlantCount();
			int damage = Mathf.Max(1, (int)((float)num * damageMultiplier * (float)succubusPlantCount));
			int num2 = 41;
			int theZombieRow = zombie.theZombieRow;
			for (int i = 0; i < 15; i += 3)
			{
				Bullet val = CreateBullet.Instance.SetBullet(center.x, center.y, theZombieRow, (BulletType)num2, (BulletMoveWay)5, false);
				if (!((UnityEngine.Object)(object)val == null))
				{
					val.fromType = (PlantType)4058;
					val.Damage = damage;
					float zAngle = 20f * (float)(i + _k);
					((Component)(object)val).transform.Rotate(0f, 0f, zAngle);
					SuccubusStarHypnoHelper.SafeInitBullet(val);
				}
			}
			_k = (_k + 1) % 18;
		}
		catch (Exception)
		{
		}
	}
}
