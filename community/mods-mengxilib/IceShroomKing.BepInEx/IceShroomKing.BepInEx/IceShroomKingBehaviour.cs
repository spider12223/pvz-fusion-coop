using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace IceShroomKing.BepInEx;

public class IceShroomKingBehaviour : MonoBehaviour
{
	public IceShroom plant => gameObject.GetComponent<IceShroom>();

	public IceShroomKingBehaviour()
		: base(ClassInjector.DerivedConstructorPointer<IceShroomKingBehaviour>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public IceShroomKingBehaviour(IntPtr pointer)
		: base(pointer)
	{
	}
}
