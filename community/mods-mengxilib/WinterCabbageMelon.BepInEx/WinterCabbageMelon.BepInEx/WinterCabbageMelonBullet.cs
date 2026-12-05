using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace WinterCabbageMelon.BepInEx;

public class WinterCabbageMelonBullet : MonoBehaviour
{
	public int RemainingBounces = 1;

	public float LastFrozenProcTime = -999f;

	public WinterCabbageMelonBullet()
		: base(ClassInjector.DerivedConstructorPointer<WinterCabbageMelonBullet>())
	{
		ClassInjector.DerivedConstructorBody((Il2CppObjectBase)(object)this);
	}

	public WinterCabbageMelonBullet(IntPtr i)
		: base(i)
	{
	}
}
