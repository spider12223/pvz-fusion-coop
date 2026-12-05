using Il2Cpp;
using MelonLoader;
using System;
using UnityEngine;

namespace CatPot.BepInEx;

public class CatPotAnimBridge : MonoBehaviour
{
	private CatPotComponent _owner;

	public CatPotAnimBridge(IntPtr ptr)
		: base(ptr)
	{
	}

	internal void SetOwner(CatPotComponent owner)
	{
		_owner = owner;
	}

	public void AnimShoot()
	{
		_owner?.AnimShoot();
	}
}
