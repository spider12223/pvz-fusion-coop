using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace SichuanCabbagePult.BepInEx;

public class SichuanCabbagePultBulletTag : MonoBehaviour
{
	public SichuanCabbagePultBulletTag()
		: base(ClassInjector.DerivedConstructorPointer<SichuanCabbagePultBulletTag>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public SichuanCabbagePultBulletTag(IntPtr pointer)
		: base(pointer)
	{
	}
}
