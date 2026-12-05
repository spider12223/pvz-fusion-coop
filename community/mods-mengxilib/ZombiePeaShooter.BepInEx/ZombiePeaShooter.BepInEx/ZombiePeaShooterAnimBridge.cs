using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace ZombiePeaShooter.BepInEx;

public class ZombiePeaShooterAnimBridge : MonoBehaviour
{
	private ZombiePeaShooterBehaviour _behaviour;

	public ZombiePeaShooterAnimBridge()
		: base(ClassInjector.DerivedConstructorPointer<ZombiePeaShooterAnimBridge>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public ZombiePeaShooterAnimBridge(IntPtr pointer)
		: base(pointer)
	{
	}

	internal void Bind(ZombiePeaShooterBehaviour behaviour)
	{
		_behaviour = behaviour;
	}

	public void AnimShoot()
	{
		try
		{
			if (_behaviour == null)
			{
				_behaviour = GetComponentInParent<ZombiePeaShooterBehaviour>();
			}
			ZombiePeaShooterBehaviour behaviour = _behaviour;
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
