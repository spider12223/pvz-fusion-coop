using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace UltimateHypnoMagnet_BepInEx;

internal class Ulthypnet : MonoBehaviour
{
	public Shooter plant => gameObject.GetComponent<Shooter>();

	public Ulthypnet()
		: base(ClassInjector.DerivedConstructorPointer<Ulthypnet>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public Ulthypnet(IntPtr ptr)
		: base(ptr)
	{
	}
}
