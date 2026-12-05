using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace WinterMelonPuff.BepInEx;

public class WinterMelonPuffBullet : MonoBehaviour
{
	public WinterMelonPuffBullet()
		: base(ClassInjector.DerivedConstructorPointer<WinterMelonPuffBullet>())
	{
		ClassInjector.DerivedConstructorBody((Il2CppObjectBase)(object)this);
	}

	public WinterMelonPuffBullet(IntPtr ptr)
		: base(ptr)
	{
	}
}
