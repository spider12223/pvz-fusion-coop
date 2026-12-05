using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace TabooIceShroom.BepInEx;

public class TabooIceShroomBehaviour : MonoBehaviour
{
	public IceShroom plant => gameObject.GetComponent<IceShroom>();

	public TabooIceShroomBehaviour()
		: base(ClassInjector.DerivedConstructorPointer<TabooIceShroomBehaviour>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public TabooIceShroomBehaviour(IntPtr pointer)
		: base(pointer)
	{
	}
}
