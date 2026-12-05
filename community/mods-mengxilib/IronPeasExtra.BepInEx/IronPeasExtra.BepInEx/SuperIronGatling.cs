using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace IronPeasExtra.BepInEx;

public class SuperIronGatling : MonoBehaviour
{
	public SuperSnowGatling plant => gameObject.GetComponent<SuperSnowGatling>();

	public SuperIronGatling()
		: base(ClassInjector.DerivedConstructorPointer<SuperIronGatling>())
	{
		ClassInjector.DerivedConstructorBody((Il2CppObjectBase)(object)this);
	}

	public SuperIronGatling(IntPtr i)
		: base(i)
	{
	}

	public void Awake()
	{
		((Plant)plant).shoot = ((Component)(object)plant).gameObject.transform.GetChild(0).GetChild(0);
	}
}
