using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.Injection;
using Il2CppSystem;
using UnityEngine;

namespace IceDoomCherryJalapeno.BepInEx;

public class IceDoomCherryJalapeno : MonoBehaviour
{
	public CherryJalapeno plant => gameObject.GetComponent<CherryJalapeno>();

	public List<int> ZombiesHash
	{
		[HideFromIl2Cpp]
		get;
		[HideFromIl2Cpp]
		set;
	} = new List<int>();

	public IceDoomCherryJalapeno()
		: base(ClassInjector.DerivedConstructorPointer<IceDoomCherryJalapeno>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public IceDoomCherryJalapeno(System.IntPtr i)
		: base(i)
	{
	}

	public void OnDestroy()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		if ((int)GameAPP.theGameStatus == 0)
		{
			Board.Instance.boardAction.SetDoom(Mouse.Instance.GetColumnFromX(transform.position.x), ((Plant)plant).thePlantRow, false, default(Vector2), 1800, DoomCompat.Effects(true, null), true, (PlantType)(-1), (ParticleType)(25));
		}
	}
}
