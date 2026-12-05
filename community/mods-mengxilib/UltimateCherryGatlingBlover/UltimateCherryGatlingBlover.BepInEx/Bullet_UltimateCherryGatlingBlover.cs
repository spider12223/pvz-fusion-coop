using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace UltimateCherryGatlingBlover.BepInEx;

public class Bullet_UltimateCherryGatlingBlover : MonoBehaviour
{
	public static readonly BulletType BulletID = (BulletType)2000;

	public Bullet_superCherry bullet => gameObject.GetComponent<Bullet_superCherry>();

	public Bullet_UltimateCherryGatlingBlover()
		: base(ClassInjector.DerivedConstructorPointer<Bullet_UltimateCherryGatlingBlover>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public Bullet_UltimateCherryGatlingBlover(IntPtr ptr)
		: base(ptr)
	{
	}

	static Bullet_UltimateCherryGatlingBlover()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
	}
}
