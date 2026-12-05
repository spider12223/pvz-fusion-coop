using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace UltimateLunarStar.BepInEx;

public class SplitBulletCoroutineRunner : MonoBehaviour
{
	public SplitBulletCoroutineRunner()
		: base(ClassInjector.DerivedConstructorPointer<SplitBulletCoroutineRunner>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public SplitBulletCoroutineRunner(IntPtr ptr)
		: base(ptr)
	{
	}
}
