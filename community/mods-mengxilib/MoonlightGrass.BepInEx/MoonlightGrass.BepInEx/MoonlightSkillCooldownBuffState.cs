using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace MoonlightGrass.BepInEx;

public class MoonlightSkillCooldownBuffState : MonoBehaviour
{
	internal float EndTime;

	internal bool Active;

	internal int StackCount;

	internal float PrevFlashCountDown;

	internal float PrevAttributeCountdown;

	public MoonlightSkillCooldownBuffState()
		: base(ClassInjector.DerivedConstructorPointer<MoonlightSkillCooldownBuffState>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public MoonlightSkillCooldownBuffState(IntPtr pointer)
		: base(pointer)
	{
	}

	internal void Release()
	{
		Active = false;
		EndTime = 0f;
		StackCount = 0;
		PrevFlashCountDown = 0f;
		PrevAttributeCountdown = 0f;
		try
		{
			UnityEngine.Object.Destroy(this);
		}
		catch
		{
		}
	}
}
