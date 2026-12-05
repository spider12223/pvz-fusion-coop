using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace GloomShroomPult.BepInEx;

public class GloomShroomPultBulletTag : MonoBehaviour
{
	public GloomShroomPultBulletTag()
		: base(ClassInjector.DerivedConstructorPointer<GloomShroomPultBulletTag>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public GloomShroomPultBulletTag(IntPtr pointer)
		: base(pointer)
	{
	}
}
