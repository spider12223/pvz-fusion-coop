using Il2Cpp;
using MelonLoader;
using UnityEngine;

namespace GalaxyUltimateSunflower.BepInEx;

internal static class PatchHelpers
{
	public static Transform FindTransformRecursive(Transform parent, string name)
	{
		if (parent.name == name)
		{
			return parent;
		}
		for (int i = 0; i < parent.childCount; i++)
		{
			Transform transform = FindTransformRecursive(parent.GetChild(i), name);
			if (transform != null)
			{
				return transform;
			}
		}
		return null;
	}
}
