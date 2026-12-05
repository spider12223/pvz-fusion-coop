using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace HamburgerKing.BepInEx;

public class HamburgerKingAnimBridge : MonoBehaviour
{
	private HamburgerKingBehaviour _behaviour;

	public HamburgerKingAnimBridge()
		: base(ClassInjector.DerivedConstructorPointer<HamburgerKingAnimBridge>())
	{
		ClassInjector.DerivedConstructorBody((Il2CppObjectBase)(object)this);
	}

	public HamburgerKingAnimBridge(IntPtr pointer)
		: base(pointer)
	{
	}

	internal void Bind(HamburgerKingBehaviour behaviour)
	{
		_behaviour = behaviour;
	}

	public void AnimShoot()
	{
		try
		{
			if (_behaviour == null)
			{
				_behaviour = GetComponentInParent<HamburgerKingBehaviour>();
			}
			HamburgerKingBehaviour behaviour = _behaviour;
			if (behaviour != null)
			{
				behaviour.AnimShoot();
			}
		}
		catch
		{
		}
	}
}
