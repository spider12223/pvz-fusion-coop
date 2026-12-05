using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace ExtremeWinterMelon.BepInEx;

public class ExtremeWinterMelonBulletTag : MonoBehaviour
{
	public ExtremeWinterMelonBulletTag()
		: base(ClassInjector.DerivedConstructorPointer<ExtremeWinterMelonBulletTag>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public ExtremeWinterMelonBulletTag(IntPtr pointer)
		: base(pointer)
	{
	}
}
