using Il2Cpp;
using MelonLoader;
using UnityEngine;
using UnityEngine.Rendering;

namespace GloomPumpkin.BepInEx;

internal static class GloomPumpkinPrefabSetup
{
	private const string LegacyShellLayerName = "图层 2";

	private const string PumpkinBackName = "pumpkin_back";

	internal static void PreparePrefab(GameObject prefab)
	{
		if (!(prefab == null))
		{
			RemoveEmptyRootPumpkinBack(prefab.transform);
			EnsurePumpkinBackNode(prefab.transform);
			Plant val = (Plant)(((object)prefab.GetComponent<GloomShroom>()) ?? ((object)prefab.GetComponent<Plant>()));
			if ((Object)(object)val != null)
			{
				EnsurePlantFields(val);
				GloomPumpkinStats.ApplySpawnHealth(val, refreshText: false);
				GloomPumpkinSorting.ConfigureShell(val);
			}
		}
	}

	internal static void EnsurePlantFields(Plant plant)
	{
		if (!((Object)(object)plant == null))
		{
			EnsureAxis(plant);
			RemoveEmptyRootPumpkinBack(((Component)(object)plant).transform);
			EnsurePumpkinBackNode(((Component)(object)plant).transform);
		}
	}

	private static void EnsureAxis(Plant plant)
	{
		if (!(((Entity)plant).axis != null))
		{
			Transform transform = ((Component)(object)plant).transform;
			Transform axis;
			if ((axis = FindTransform(transform, "axis")) == null && (axis = FindTransform(transform, "Axis")) == null && (axis = FindTransform(transform, "GloomShroom_base")) == null)
			{
				axis = FindTransform(transform, "body") ?? transform;
			}
			((Entity)plant).axis = axis;
		}
	}

	private static void EnsurePumpkinBackNode(Transform root)
	{
		if (root == null || root.Find("pumpkin_back") != null)
		{
			return;
		}
		Transform transform = FindDeepChild(root, "图层 2") ?? FindDeepChild(root, "pumpkin_back");
		if (transform == null)
		{
			CreateEmptyPumpkinBack(root);
			return;
		}
		if (transform.name != "pumpkin_back")
		{
			transform.name = "pumpkin_back";
		}
		if (transform.parent != root)
		{
			transform.SetParent(root, worldPositionStays: true);
		}
	}

	private static void RemoveEmptyRootPumpkinBack(Transform root)
	{
		if (root == null)
		{
			return;
		}
		try
		{
			Transform transform = root.Find("pumpkin_back");
			if (!(transform == null) && !(transform.GetComponent<SpriteRenderer>() != null) && !(transform.GetComponent<SortingGroup>() != null) && transform.childCount <= 0)
			{
				Object.Destroy(transform.gameObject);
			}
		}
		catch
		{
		}
	}

	private static void CreateEmptyPumpkinBack(Transform root)
	{
		GameObject gameObject = new GameObject("pumpkin_back");
		gameObject.transform.SetParent(root, worldPositionStays: false);
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localScale = Vector3.one;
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

	private static Transform FindTransform(Transform root, string name)
	{
		if (root == null)
		{
			return null;
		}
		try
		{
			return root.Find(name);
		}
		catch
		{
			return null;
		}
	}
}
