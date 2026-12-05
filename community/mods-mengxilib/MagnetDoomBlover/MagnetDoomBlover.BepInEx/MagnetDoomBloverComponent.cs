using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;

namespace MagnetDoomBlover.BepInEx;

public class MagnetDoomBloverComponent : DoomBloverFamilyComponentBase
{
	protected override bool PerformsSpin => false;

	public MagnetDoomBloverComponent()
		: base(ClassInjector.DerivedConstructorPointer<MagnetDoomBloverComponent>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public MagnetDoomBloverComponent(IntPtr ptr)
		: base(ptr)
	{
	}
}
