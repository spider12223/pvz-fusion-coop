using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace GloomPumpkin.BepInEx;

public class GloomPumpkinAnimBridge : MonoBehaviour
{
	private GloomShroom _plant;

	public GloomPumpkinAnimBridge()
		: base(ClassInjector.DerivedConstructorPointer<GloomPumpkinAnimBridge>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public GloomPumpkinAnimBridge(IntPtr pointer)
		: base(pointer)
	{
	}

	internal void Bind(GloomShroom plant)
	{
		_plant = plant;
	}

	public void AnimShoot()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		try
		{
			GloomShroom val = ResolvePlant();
			if (!((UnityEngine.Object)(object)val == null) && (int)((Plant)val).thePlantType == 5165)
			{
				((Shooter)val).AnimShoot();
			}
		}
		catch
		{
		}
	}

	private GloomShroom ResolvePlant()
	{
		if ((UnityEngine.Object)(object)_plant != null && !((Plant)_plant).isCrashed)
		{
			return _plant;
		}
		try
		{
			_plant = GetComponentInParent<GloomShroom>();
		}
		catch
		{
			_plant = null;
		}
		return _plant;
	}
}
