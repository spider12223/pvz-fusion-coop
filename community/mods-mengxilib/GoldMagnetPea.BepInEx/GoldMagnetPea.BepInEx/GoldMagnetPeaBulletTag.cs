using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace GoldMagnetPea.BepInEx;

public class GoldMagnetPeaBulletTag : MonoBehaviour
{
	public int BaseDamage = 200;

	public GoldMagnetPeaBulletTag()
		: base(ClassInjector.DerivedConstructorPointer<GoldMagnetPeaBulletTag>())
	{
		ClassInjector.DerivedConstructorBody((Il2CppObjectBase)(object)this);
	}

	public GoldMagnetPeaBulletTag(IntPtr pointer)
		: base(pointer)
	{
	}
}
