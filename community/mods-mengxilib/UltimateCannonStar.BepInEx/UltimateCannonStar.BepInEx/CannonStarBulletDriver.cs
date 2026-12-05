using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace UltimateCannonStar.BepInEx;

public class CannonStarBulletDriver : MonoBehaviour
{
	public const float RotateSpeed = 720f;

	private Bullet _bullet;

	public CannonStarBulletDriver()
		: base(ClassInjector.DerivedConstructorPointer<CannonStarBulletDriver>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public CannonStarBulletDriver(IntPtr ptr)
		: base(ptr)
	{
	}

	public void Bind(Bullet bullet)
	{
		_bullet = bullet;
	}

	private void Update()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)_bullet == null || ((Component)(object)_bullet).gameObject == null)
		{
			return;
		}
		try
		{
			if ((int)_bullet.theBulletType != 51601)
			{
				return;
			}
		}
		catch
		{
			return;
		}
		try
		{
			transform.Rotate(0f, 0f, 720f * Time.deltaTime);
		}
		catch
		{
		}
	}
}
