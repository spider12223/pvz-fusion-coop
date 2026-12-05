using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace MagicWoodMortar.BepInEx;

public class MagicWoodMortarStiffStunState : MonoBehaviour
{
	internal bool Active;

	internal float StunEndTime;

	internal int ToughnessAtStunStart;

	internal float SavedOriginSpeed;

	internal float SavedSpeed;

	internal bool SpeedCaptured;

	public MagicWoodMortarStiffStunState()
		: base(ClassInjector.DerivedConstructorPointer<MagicWoodMortarStiffStunState>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public MagicWoodMortarStiffStunState(IntPtr pointer)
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
				MagicWoodMortarStiffStun.Tick(component, this);
			}
		}
		catch
		{
		}
	}
}
