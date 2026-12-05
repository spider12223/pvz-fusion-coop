using Il2Cpp;
using MelonLoader;
using System;
using System.Reflection;
using Il2CppInterop.Runtime.Injection;
using MengxiLib.MelonLoader;
using UnityEngine;
using UnityEngine.Rendering;

namespace FireflyLaserUmbrella.BepInEx;

public class FireflyUmbrella : MonoBehaviour
{
	public FireflyUmbrella()
		: base(ClassInjector.DerivedConstructorPointer<FireflyUmbrella>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public FireflyUmbrella(IntPtr i)
		: base(i)
	{
	}

	public void Awake()
	{
		try
		{
			Umbrellaleaf component = gameObject.GetComponent<Umbrellaleaf>();
			if (!((UnityEngine.Object)(object)component != null))
			{
				return;
			}
			try
			{
				((Plant)(object)component).DisableDisMix();
			}
			catch
			{
			}
			FieldInfo field = typeof(Umbrellaleaf).GetField("sortingGroup", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (!(field != null) || field.GetValue(component) is SortingGroup)
			{
				return;
			}
			SortingGroup sortingGroup = gameObject.GetComponent<SortingGroup>();
			if (sortingGroup == null)
			{
				sortingGroup = gameObject.AddComponent<SortingGroup>();
			}
			if (sortingGroup != null)
			{
				try
				{
					field.SetValue(component, sortingGroup);
					return;
				}
				catch
				{
					return;
				}
			}
		}
		catch
		{
		}
	}

	public void Start()
	{
		try
		{
			Core.TryAttachRedLightBall(transform);
		}
		catch
		{
		}
		try
		{
			Umbrellaleaf component = gameObject.GetComponent<Umbrellaleaf>();
			if (!((UnityEngine.Object)(object)component != null))
			{
				return;
			}
			FieldInfo field = typeof(Umbrellaleaf).GetField("sortingGroup", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (!(field != null) || field.GetValue(component) is SortingGroup)
			{
				return;
			}
			SortingGroup sortingGroup = gameObject.GetComponent<SortingGroup>();
			if (sortingGroup == null)
			{
				sortingGroup = gameObject.AddComponent<SortingGroup>();
			}
			if (sortingGroup != null)
			{
				try
				{
					field.SetValue(component, sortingGroup);
					return;
				}
				catch
				{
					return;
				}
			}
		}
		catch
		{
		}
	}

	public void OnDestroy()
	{
		try
		{
			Plant val = ((gameObject != null) ? gameObject.GetComponent<Plant>() : null);
			if ((UnityEngine.Object)(object)val != null)
			{
				Core.ClearTrackedRedLines(val);
			}
		}
		catch
		{
		}
	}

	public void AnimIdle()
	{
	}

	public void AnimBlock()
	{
	}

	public void AnimConnect()
	{
	}

	public void AnimShoot()
	{
	}
}
