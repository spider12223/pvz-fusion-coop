using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace LaserIceUmbrella.BepInEx;

public class LaserIceUmbrella : MonoBehaviour
{
	public LaserUmbrella plant => gameObject.GetComponent<LaserUmbrella>();

	public LaserIceUmbrella()
		: base(ClassInjector.DerivedConstructorPointer<LaserIceUmbrella>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public LaserIceUmbrella(IntPtr ptr)
		: base(ptr)
	{
	}

	public void Start()
	{
		try
		{
			LaserUmbrella val = plant;
			if (!((UnityEngine.Object)(object)val == null))
			{
				if (Core.LightBallPrefab != null)
				{
					val.ballPrefab = Core.LightBallPrefab;
				}
				if (Core.TheLightPrefab != null)
				{
					val.theLightPrefab = Core.TheLightPrefab;
				}
			}
		}
		catch
		{
		}
	}
}
