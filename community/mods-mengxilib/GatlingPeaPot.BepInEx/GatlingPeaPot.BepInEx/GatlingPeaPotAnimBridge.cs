using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace GatlingPeaPot.BepInEx;

public class GatlingPeaPotAnimBridge : MonoBehaviour
{
	private GatlingPeaPotComponent _owner;

	public GatlingPeaPotAnimBridge()
		: base(ClassInjector.DerivedConstructorPointer<GatlingPeaPotAnimBridge>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public GatlingPeaPotAnimBridge(IntPtr ptr)
		: base(ptr)
	{
	}

	internal void SetOwner(GatlingPeaPotComponent owner)
	{
		_owner = owner;
	}

	public void AnimShoot()
	{
		GatlingPeaPotComponent owner = _owner;
		if (!(owner == null))
		{
			owner.AnimShoot();
		}
	}
}
