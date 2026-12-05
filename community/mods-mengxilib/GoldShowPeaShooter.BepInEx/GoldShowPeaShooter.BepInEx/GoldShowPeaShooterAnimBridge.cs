using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace GoldShowPeaShooter.BepInEx;

public class GoldShowPeaShooterAnimBridge : MonoBehaviour
{
	private GoldShowPeaShooterBehaviour _behaviour;

	public GoldShowPeaShooterAnimBridge()
		: base(ClassInjector.DerivedConstructorPointer<GoldShowPeaShooterAnimBridge>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public GoldShowPeaShooterAnimBridge(IntPtr pointer)
		: base(pointer)
	{
	}

	internal void Bind(GoldShowPeaShooterBehaviour behaviour)
	{
		_behaviour = behaviour;
	}

	public void AnimShoot()
	{
		try
		{
			if (_behaviour == null)
			{
				_behaviour = GetComponentInParent<GoldShowPeaShooterBehaviour>();
			}
			GoldShowPeaShooterBehaviour behaviour = _behaviour;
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
