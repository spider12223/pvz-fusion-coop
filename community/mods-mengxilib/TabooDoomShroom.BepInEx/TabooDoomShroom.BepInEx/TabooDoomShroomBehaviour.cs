using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace TabooDoomShroom.BepInEx;

public class TabooDoomShroomBehaviour : MonoBehaviour
{
	public DoomShroom plant => gameObject.GetComponent<DoomShroom>();

	public TabooDoomShroomBehaviour()
		: base(ClassInjector.DerivedConstructorPointer<TabooDoomShroomBehaviour>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public TabooDoomShroomBehaviour(IntPtr pointer)
		: base(pointer)
	{
	}
}
