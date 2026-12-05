using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace MagnetDoomBlover.BepInEx;

public class BucketDoomBloverComponent : DoomBloverFamilyComponentBase
{
	protected override int VariantId => 5249;

	protected override bool Persists => false;

	public BucketDoomBloverComponent()
		: base(ClassInjector.DerivedConstructorPointer<BucketDoomBloverComponent>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public BucketDoomBloverComponent(IntPtr ptr)
		: base(ptr)
	{
	}

	protected override void OnZombieKilledByThisPlant(Zombie z)
	{
		if (!(UnityEngine.Random.value >= 0.3f) && FamilyConst.TryDropBucket(z))
		{
			Core.LogV("[毁灭三叶草] 铁桶：击杀掉落判定命中 → 掉落 1 个铁桶");
		}
	}

	protected override void OnSpinEndSurvivors(List<Zombie> survivors)
	{
		Core.LogV("[毁灭三叶草] 铁桶：存活 " + survivors.Count + " 只 → 附加铁桶标记");
		foreach (Zombie survivor in survivors)
		{
			MarkRegistry.Add(survivor, DoomBloverMarkKind.Bucket, 0f);
		}
	}
}
