using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace BambooWoodMortar.BepInEx;

public class BambooWoodMortarStiffStunState : MonoBehaviour
{
	internal bool Active;

	internal float StunEndTime;

	internal int ToughnessAtStunStart;

	internal float SavedOriginSpeed;

	internal float SavedSpeed;

	internal bool SpeedCaptured;

	public BambooWoodMortarStiffStunState()
		: base(ClassInjector.DerivedConstructorPointer<BambooWoodMortarStiffStunState>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public BambooWoodMortarStiffStunState(IntPtr pointer)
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
				BambooWoodMortarStiffStun.Tick(component, this);
			}
		}
		catch
		{
		}
	}
}
