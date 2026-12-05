using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace IceSunShroom.BepInEx;

public class IceSunShroomBehaviour : MonoBehaviour
{
	public IceShroom plant => gameObject.GetComponent<IceShroom>();

	public IceSunShroomBehaviour()
		: base(ClassInjector.DerivedConstructorPointer<IceSunShroomBehaviour>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public IceSunShroomBehaviour(IntPtr pointer)
		: base(pointer)
	{
	}
}
