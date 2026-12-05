using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using Il2CppInterop.Runtime.Injection;

namespace MagnetDoomBlover.BepInEx;

public class PortalDoomBloverComponent : DoomBloverFamilyComponentBase
{
	protected override int VariantId => 5251;

	protected override bool Persists => false;

	public PortalDoomBloverComponent()
		: base(ClassInjector.DerivedConstructorPointer<PortalDoomBloverComponent>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public PortalDoomBloverComponent(IntPtr ptr)
		: base(ptr)
	{
	}

	protected override bool ExecutesAtHalfHealth()
	{
		return true;
	}

	protected override void OnSpinEndSurvivors(List<Zombie> survivors)
	{
		Core.LogV("[毁灭三叶草] 超时空：存活 " + survivors.Count + " 只 → 附加传送标记");
		foreach (Zombie survivor in survivors)
		{
			MarkRegistry.Add(survivor, DoomBloverMarkKind.Portal, 0f);
		}
	}
}
