using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace RedWoodMortar.BepInEx;

public class RedWoodMortarStiffStunState : MonoBehaviour
{
	internal bool Active;

	internal float StunEndTime;

	internal int ToughnessAtStunStart;

	internal float SavedOriginSpeed;

	internal float SavedSpeed;

	internal bool SpeedCaptured;

	public RedWoodMortarStiffStunState()
		: base(ClassInjector.DerivedConstructorPointer<RedWoodMortarStiffStunState>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public RedWoodMortarStiffStunState(IntPtr pointer)
		: base(pointer)
	{
	}

	private void Update()
	{
		if (!Active)
		{
			return;
		}
		try
		{
			Zombie component = GetComponent<Zombie>();
			if ((UnityEngine.Object)(object)component == null)
			{
				Active = false;
			}
			else
			{
				RedWoodMortarStiffStun.Tick(component, this);
			}
		}
		catch
		{
		}
	}
}
