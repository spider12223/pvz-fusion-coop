using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace UltimateLunarStar.BepInEx;

public class SmallMeteorCoroutineRunner : MonoBehaviour
{
	public SmallMeteorCoroutineRunner()
		: base(ClassInjector.DerivedConstructorPointer<SmallMeteorCoroutineRunner>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public SmallMeteorCoroutineRunner(IntPtr ptr)
		: base(ptr)
	{
	}
}
