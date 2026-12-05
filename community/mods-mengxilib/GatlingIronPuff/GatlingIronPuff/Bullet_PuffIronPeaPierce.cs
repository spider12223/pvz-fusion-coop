using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace GatlingIronPuff;

public class Bullet_PuffIronPeaPierce : MonoBehaviour
{
	public Bullet_firePea_super Bullet => gameObject.GetComponent<Bullet_firePea_super>();

	public Bullet_PuffIronPeaPierce()
		: base(ClassInjector.DerivedConstructorPointer<Bullet_PuffIronPeaPierce>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public Bullet_PuffIronPeaPierce(IntPtr pointer)
		: base(pointer)
	{
	}
}
