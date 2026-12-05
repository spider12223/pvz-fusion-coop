using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace CherryHypnoGatlingBlover.BepInEx;

public class Bullet_HypnoCherry : MonoBehaviour
{
	public Bullet_HypnoCherry()
		: base(ClassInjector.DerivedConstructorPointer<Bullet_HypnoCherry>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public Bullet_HypnoCherry(IntPtr ptr)
		: base(ptr)
	{
	}
}
