using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace ReincarnateApple.BepInEx;

public class ReincarnateAppleComponent : MonoBehaviour
{
	public Apple Apple => gameObject.GetComponent<Apple>();

	public Plant Plant => gameObject.GetComponent<Plant>();

	public int ReviveCount
	{
		get
		{
			if (!((UnityEngine.Object)(object)Plant != null))
			{
				return 0;
			}
			return Plant.attributeCount;
		}
		set
		{
			if ((UnityEngine.Object)(object)Plant == null)
			{
				return;
			}
			Plant.attributeCount = Mathf.Max(0, value);
			Plant.attributeCountdown = 0f;
			try
			{
				Apple apple = Apple;
				if ((UnityEngine.Object)(object)apple != null)
				{
					((Plant)apple).UpdateText();
				}
			}
			catch
			{
			}
		}
	}

	public ReincarnateAppleComponent()
		: base(ClassInjector.DerivedConstructorPointer<ReincarnateAppleComponent>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public ReincarnateAppleComponent(IntPtr ptr)
		: base(ptr)
	{
	}
}
