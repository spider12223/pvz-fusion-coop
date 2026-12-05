using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace UltimateDeathObsidianFume.BepInEx;

public class DoomOnDeath : MonoBehaviour
{
	private Zombie _zombie;

	public DoomOnDeath()
		: base(ClassInjector.DerivedConstructorPointer<DoomOnDeath>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public DoomOnDeath(IntPtr ptr)
		: base(ptr)
	{
	}

	private void Awake()
	{
		_zombie = GetComponent<Zombie>();
	}

	private void OnDestroy()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		if (!((UnityEngine.Object)(object)_zombie == null) && !((UnityEngine.Object)(object)Board.Instance == null) && !(((Component)(object)Board.Instance).gameObject == null) && ((Component)(object)Board.Instance).gameObject.activeInHierarchy)
		{
			_ = GameAPP.theGameStatus;
		}
	}
}
