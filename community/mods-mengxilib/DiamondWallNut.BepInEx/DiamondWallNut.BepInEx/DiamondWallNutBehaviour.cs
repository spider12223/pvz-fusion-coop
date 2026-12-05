using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace DiamondWallNut.BepInEx;

public class DiamondWallNutBehaviour : MonoBehaviour
{
	public SunFlower plant => gameObject.GetComponent<SunFlower>();

	public DiamondWallNutBehaviour()
		: base(ClassInjector.DerivedConstructorPointer<DiamondWallNutBehaviour>())
	{
		ClassInjector.DerivedConstructorBody((Il2CppObjectBase)(object)this);
	}

	public DiamondWallNutBehaviour(IntPtr pointer)
		: base(pointer)
	{
	}
}
