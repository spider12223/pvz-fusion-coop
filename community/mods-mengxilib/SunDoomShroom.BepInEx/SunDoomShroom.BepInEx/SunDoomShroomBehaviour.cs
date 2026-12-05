using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace SunDoomShroom.BepInEx;

public class SunDoomShroomBehaviour : MonoBehaviour
{
	public DoomShroom plant => gameObject.GetComponent<DoomShroom>();

	public SunDoomShroomBehaviour()
		: base(ClassInjector.DerivedConstructorPointer<SunDoomShroomBehaviour>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public SunDoomShroomBehaviour(IntPtr pointer)
		: base(pointer)
	{
	}
}
