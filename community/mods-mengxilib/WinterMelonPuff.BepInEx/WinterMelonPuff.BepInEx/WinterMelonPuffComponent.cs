using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace WinterMelonPuff.BepInEx;

public class WinterMelonPuffComponent : MonoBehaviour
{
	private MelonPuff _plant;

	private MelonPuff Plant
	{
		get
		{
			MelonPuff result;
			if ((UnityEngine.Object)(object)(result = _plant) == null)
			{
				result = (_plant = gameObject.GetComponent<MelonPuff>());
			}
			return result;
		}
	}

	public WinterMelonPuffComponent()
		: base(ClassInjector.DerivedConstructorPointer<WinterMelonPuffComponent>())
	{
		ClassInjector.DerivedConstructorBody((Il2CppObjectBase)(object)this);
	}

	public WinterMelonPuffComponent(IntPtr ptr)
		: base(ptr)
	{
	}

	private void Awake()
	{
		TryInitialize();
	}

	private void Start()
	{
		TryInitialize();
	}

	private void TryInitialize()
	{
		try
		{
			MelonPuff plant = Plant;
			if (!((UnityEngine.Object)(object)plant == null))
			{
				((Plant)plant).thePlantType = (PlantType)5112;
				try
				{
					((Plant)plant).isShort = true;
				}
				catch
				{
				}
				if (((Plant)plant).shoot == null && ((Component)(object)plant).transform != null)
				{
					Transform transform = FindChildIgnoreCase(((Component)(object)plant).transform, "Shoot") ?? FindChildIgnoreCase(((Component)(object)plant).transform, "shoot");
					((Plant)plant).shoot = ((transform != null) ? transform : ((Component)(object)plant).transform);
				}
			}
		}
		catch
		{
		}
	}

	private static Transform FindChildIgnoreCase(Transform parent, string name)
	{
		if (parent == null)
		{
			return null;
		}
		try
		{
			for (int i = 0; i < parent.childCount; i++)
			{
				Transform child = parent.GetChild(i);
				if (child != null && string.Equals(child.name, name, StringComparison.OrdinalIgnoreCase))
				{
					return child;
				}
				Transform transform = ((child != null) ? FindChildIgnoreCase(child, name) : null);
				if (transform != null)
				{
					return transform;
				}
			}
		}
		catch
		{
		}
		return null;
	}
}
