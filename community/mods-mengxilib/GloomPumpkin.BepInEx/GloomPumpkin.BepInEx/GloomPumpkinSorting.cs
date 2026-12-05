using Il2Cpp;
using MelonLoader;
using UnityEngine;
using UnityEngine.Rendering;

namespace GloomPumpkin.BepInEx;

internal static class GloomPumpkinSorting
{
	public const int ShellFrontSortingOrder = 9;

	private const string PumpkinBackName = "pumpkin_back";

	private const string LegacyShellLayerName = "图层 2";

	internal static void ConfigureShell(Plant pumpkin)
	{
		if (!((Object)(object)pumpkin == null))
		{
			Transform transform = FindShellFrontTransform(((Component)(object)pumpkin).transform);
			if (transform != null)
			{
				SetTransformSortingOrder(transform, 9);
			}
		}
	}

	private static Transform FindShellFrontTransform(Transform root)
	{
		if (root == null)
		{
			return null;
		}
		try
		{
			Transform transform = root.Find("pumpkin_back");
			if (transform != null)
			{
				return transform;
			}
		}
		catch
		{
		}
		return FindDeepChild(root, "pumpkin_back") ?? FindDeepChild(root, "图层 2");
	}

	private static Transform FindDeepChild(Transform parent, string name)
	{
		if (parent == null)
		{
			return null;
		}
		try
		{
			if (parent.name == name)
			{
				return parent;
			}
			for (int i = 0; i < parent.childCount; i++)
			{
				Transform transform = FindDeepChild(parent.GetChild(i), name);
				if (transform != null)
				{
					return transform;
				}
			}
		}
		catch
		{
		}
		return null;
	}

	private static void SetTransformSortingOrder(Transform target, int order)
	{
		if (target == null)
		{
			return;
		}
		try
		{
			SpriteRenderer component = target.GetComponent<SpriteRenderer>();
			if (component != null)
			{
				component.sortingOrder = order;
			}
		}
		catch
		{
		}
		try
		{
			SortingGroup component2 = target.GetComponent<SortingGroup>();
			if (component2 != null)
			{
				component2.sortingOrder = order;
			}
		}
		catch
		{
		}
	}
}
