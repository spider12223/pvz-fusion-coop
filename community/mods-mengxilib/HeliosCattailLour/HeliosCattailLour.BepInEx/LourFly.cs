using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace HeliosCattailLour.BepInEx;

public class LourFly : MonoBehaviour
{
	public float timer;

	public int shootCount;

	public Transform shootPos;

	public int theRow;

	public CattailLour lour;

	public Vector3 targetPosition;

	public bool arrived;

	public LourFly()
		: base(ClassInjector.DerivedConstructorPointer<LourFly>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public LourFly(IntPtr i)
		: base(i)
	{
	}

	public void ShootUpdate()
	{
	}
}
