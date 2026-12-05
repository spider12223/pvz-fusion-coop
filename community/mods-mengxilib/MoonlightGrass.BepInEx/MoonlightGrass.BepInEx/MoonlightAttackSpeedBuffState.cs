using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace MoonlightGrass.BepInEx;

public class MoonlightAttackSpeedBuffState : MonoBehaviour
{
	internal float EndTime;

	internal bool Active;

	internal bool HeiTaStyleApplied;

	internal int StackCount;

	internal float AppliedSpeedMul;

	internal float AttackSpeedAdderDelta;

	private Plant _cachedPlant;

	private Plant CachedPlant
	{
		get
		{
			if ((UnityEngine.Object)(object)_cachedPlant == null)
			{
				try
				{
					_cachedPlant = gameObject.GetComponent<Plant>();
				}
				catch
				{
					_cachedPlant = null;
				}
			}
			return _cachedPlant;
		}
	}

	public MoonlightAttackSpeedBuffState()
		: base(ClassInjector.DerivedConstructorPointer<MoonlightAttackSpeedBuffState>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public MoonlightAttackSpeedBuffState(IntPtr pointer)
		: base(pointer)
	{
	}

	internal void Release()
	{
		if (HeiTaStyleApplied)
		{
			MoonlightHeiTaStyleModifiers.RevertAttackSpeedBoost(CachedPlant, AppliedSpeedMul, AttackSpeedAdderDelta);
		}
		Active = false;
		EndTime = 0f;
		HeiTaStyleApplied = false;
		StackCount = 0;
		AppliedSpeedMul = 0f;
		AttackSpeedAdderDelta = 0f;
		try
		{
			UnityEngine.Object.Destroy(this);
		}
		catch
		{
		}
	}
}
