using Il2Cpp;
using MelonLoader;
using UnityEngine;

namespace AngelBlover;

public static class AngelBloverDestroyHelper
{
	public static bool ShouldAllowDestroy(Object obj)
	{
		if (obj == null)
		{
			return true;
		}
		GameObject gameObject = obj as GameObject;
		if (gameObject == null)
		{
			Component component = obj as Component;
			if (component != null)
			{
				gameObject = component.gameObject;
			}
		}
		if (gameObject != null && gameObject.TryGetComponent<AngelBloverComponent>(out var component2) && component2.ShouldPreventDeath())
		{
			component2.ClearDeathPrevention();
			return false;
		}
		return true;
	}
}
