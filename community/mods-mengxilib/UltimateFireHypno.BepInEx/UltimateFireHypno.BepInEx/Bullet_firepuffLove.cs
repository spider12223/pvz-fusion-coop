using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace UltimateFireHypno.BepInEx;

public class Bullet_firepuffLove : MonoBehaviour
{
	public Bullet_firepuffLove()
		: base(ClassInjector.DerivedConstructorPointer<Bullet_firepuffLove>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public Bullet_firepuffLove(IntPtr ptr)
		: base(ptr)
	{
	}
}
