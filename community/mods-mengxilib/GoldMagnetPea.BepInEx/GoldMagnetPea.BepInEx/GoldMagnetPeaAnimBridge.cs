using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace GoldMagnetPea.BepInEx;

public class GoldMagnetPeaAnimBridge : MonoBehaviour
{
	private GoldMagnetPeaBehaviour _behaviour;

	public GoldMagnetPeaAnimBridge()
		: base(ClassInjector.DerivedConstructorPointer<GoldMagnetPeaAnimBridge>())
	{
		ClassInjector.DerivedConstructorBody((Il2CppObjectBase)(object)this);
	}

	public GoldMagnetPeaAnimBridge(IntPtr pointer)
		: base(pointer)
	{
	}

	internal void Bind(GoldMagnetPeaBehaviour behaviour)
	{
		_behaviour = behaviour;
	}

	public void AnimShoot()
	{
		try
		{
			if (_behaviour == null)
			{
				_behaviour = GetComponentInParent<GoldMagnetPeaBehaviour>();
			}
			GoldMagnetPeaBehaviour behaviour = _behaviour;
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
