using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace TabooIceShroom.BepInEx;

public class TabooIceGraveMarker : MonoBehaviour
{
	public TabooIceGraveMarker()
		: base(ClassInjector.DerivedConstructorPointer<TabooIceGraveMarker>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public TabooIceGraveMarker(IntPtr pointer)
		: base(pointer)
	{
	}
}
