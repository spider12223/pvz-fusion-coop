using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace GoldShowPeaShooter.BepInEx;

public class GoldGodSnowPeaBulletDriver : MonoBehaviour
{
	private Bullet _bullet;

	public GoldGodSnowPeaBulletDriver()
		: base(ClassInjector.DerivedConstructorPointer<GoldGodSnowPeaBulletDriver>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public GoldGodSnowPeaBulletDriver(IntPtr pointer)
		: base(pointer)
	{
	}

	internal void Bind(Bullet bullet)
	{
		_bullet = bullet;
		ApplySettings();
	}

	private void OnEnable()
	{
		if ((UnityEngine.Object)(object)_bullet == null)
		{
			try
			{
				_bullet = GetComponent<Bullet>();
			}
			catch
			{
				_bullet = null;
			}
		}
		ApplySettings();
	}

	private void ApplySettings()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)_bullet == null)
		{
			return;
		}
		try
		{
			if (_bullet.theBulletType != Core.BulletTypeId)
			{
				return;
			}
		}
		catch
		{
			return;
		}
		GoldShowPeaShooterCombat.ConfigureGodBullet(_bullet, null);
	}
}
