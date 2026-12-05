using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace WinterMelonPeaShooter;

public class Bullet_WinterMelon : Bullet_melon
{
	public Bullet_WinterMelon()
		: base(ClassInjector.DerivedConstructorPointer<Bullet_WinterMelon>())
	{
		ClassInjector.DerivedConstructorBody((Il2CppObjectBase)(object)this);
	}

	public Bullet_WinterMelon(IntPtr i)
		: base(i)
	{
	}

	public override void HitZombie(Zombie zombie)
	{
		try
		{
			Debug.Log("Bullet_WinterMelon: 冰瓜子弹击中僵尸 " + ((UnityEngine.Object)(object)zombie).name);
			((Bullet_melon)this).HitZombie(zombie);
			Debug.Log("Bullet_WinterMelon: 冰瓜子弹击中处理完成");
		}
		catch (Exception ex)
		{
			Debug.LogError("Bullet_WinterMelon HitZombie error: " + ex.Message);
		}
	}

	public void Update()
	{
		try
		{
		}
		catch (Exception ex)
		{
			Debug.LogError("Bullet_WinterMelon Update error: " + ex.Message);
		}
	}
}
