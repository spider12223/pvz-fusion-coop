using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace PlanternDoomShroom.BepInEx;

public class PlanternDoomShroomBehaviour : MonoBehaviour
{
	public DoomShroom plant => gameObject.GetComponent<DoomShroom>();

	public PlanternDoomShroomBehaviour()
		: base(ClassInjector.DerivedConstructorPointer<PlanternDoomShroomBehaviour>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public PlanternDoomShroomBehaviour(IntPtr pointer)
		: base(pointer)
	{
	}
}
