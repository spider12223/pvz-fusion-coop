using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using Unity.VisualScripting;
using UnityEngine;

namespace SuperDoomSqualour.BepInEx;

public class SuperHypnoDoomCattailLour_fly : MonoBehaviour
{
	public SuperHypnoDoomCattailLour_fly()
		: base(ClassInjector.DerivedConstructorPointer<SuperHypnoDoomCattailLour_fly>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public SuperHypnoDoomCattailLour_fly(IntPtr i)
		: base(i)
	{
	}

	public void OnDestroy()
	{
		if ((object)gameObject != null && !gameObject.IsDestroyed() && gameObject.TryGetComponent<LourFly>(out var component) && (object)component != null && component.lour != null && !((UnityEngine.Object)(object)component.lour).IsDestroyed() && ((Component)(object)component.lour).TryGetComponent(out SuperHypnoDoomCattailLour component2))
		{
			component2.LourFlies.Pop();
		}
	}
}
