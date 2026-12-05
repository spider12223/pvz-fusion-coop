using Il2Cpp;
using MelonLoader;
using System;
using UnityEngine;

namespace HeliosCattailLour.BepInEx;

public class HeliosCattailLour_fly : MonoBehaviour
{
	public HeliosCattailLour_fly(IntPtr i)
		: base(i)
	{
	}

	public void OnDestroy()
	{
		if (gameObject != null && gameObject.TryGetComponent<LourFly>(out var component) && component != null && (UnityEngine.Object)(object)component.lour != null && ((Component)(object)component.lour).TryGetComponent(out HeliosCattailLour component2))
		{
			component2.TryPopLourFly();
		}
	}
}
