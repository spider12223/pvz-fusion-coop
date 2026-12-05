using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace GarlicBoom.BepInEx;

public class GarlicBoomBehaviour : MonoBehaviour
{
	public CherryBomb plant => gameObject.GetComponent<CherryBomb>();

	public GarlicBoomBehaviour()
		: base(ClassInjector.DerivedConstructorPointer<GarlicBoomBehaviour>())
	{
		ClassInjector.DerivedConstructorBody((Il2CppObjectBase)(object)this);
	}

	public GarlicBoomBehaviour(IntPtr pointer)
		: base(pointer)
	{
	}
}
