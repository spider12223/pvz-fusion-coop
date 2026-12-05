using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace MagicWoodMortar.BepInEx;

public class MagicWoodMortarAnimBridge : MonoBehaviour
{
	private MagicWoodMortarBehaviour? _owner;

	public MagicWoodMortarAnimBridge()
		: base(ClassInjector.DerivedConstructorPointer<MagicWoodMortarAnimBridge>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public MagicWoodMortarAnimBridge(IntPtr pointer)
		: base(pointer)
	{
	}

	internal void Bind(MagicWoodMortarBehaviour owner)
	{
		_owner = owner;
	}

	public void AnimShoot()
	{
		_owner?.OnAnimShoot();
	}
}
