using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace BonkChoy2.BepInEx;

public class BonkChoyAnimBridge : MonoBehaviour
{
	private BonkChoyComponent _owner;

	public BonkChoyAnimBridge()
		: base(ClassInjector.DerivedConstructorPointer<BonkChoyAnimBridge>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public BonkChoyAnimBridge(IntPtr ptr)
		: base(ptr)
	{
	}

	internal void Bind(BonkChoyComponent owner)
	{
		_owner = owner;
	}

	public void AnimShoot()
	{
		BonkChoyComponent owner = _owner;
		if (!(owner == null))
		{
			owner.AnimShoot();
		}
	}
}
