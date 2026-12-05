using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace FireflyLaserUmbrella.BepInEx;

public class FireflyLaserUmbrella : MonoBehaviour
{
	public LaserUmbrella plant => gameObject.GetComponent<LaserUmbrella>();

	public FireflyLaserUmbrella()
		: base(ClassInjector.DerivedConstructorPointer<FireflyLaserUmbrella>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public FireflyLaserUmbrella(IntPtr i)
		: base(i)
	{
	}

	public void Awake()
	{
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
