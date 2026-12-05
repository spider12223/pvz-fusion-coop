using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using Il2CppSystem.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace IFVPotatoPumpkin.BepInEx;

internal static class IFVPotatoPumpkinVisualHelper
{
	internal sealed class VisualCache
	{
		internal GameObject Damage0;

		internal GameObject Damage1;

		internal GameObject Damage2;

		internal GameObject ShellFront;

		internal GameObject Head1;

		internal GameObject Head2;

		internal GameObject BackOverlay;

		internal GameObject[] FrontLayers = Array.Empty<GameObject>();
	}

	internal const int ShellFrontSortingOrder = 9;

	private const string PumpkinBackName = "pumpkin_back";

	private const string LegacyShellLayerName = "图层 2";

	private static readonly string[] FrontExactNames = new string[9] { "head1", "head2", "back", "mush0", "mush1", "mush2", "pumpkin_front0", "pumpkin_front1", "pumpkin_front2" };

	internal static bool IsInGame()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		try
		{
			return (int)GameAPP.theGameStatus == 0;
		}
		catch
		{
			return false;
		}
	}

	internal static void PreparePrefab(GameObject prefab)
	{
		if (!(prefab == null))
		{
			EnsurePumpkinBackNode(prefab.transform);
			IFVPumpkin component = prefab.GetComponent<IFVPumpkin>();
			if ((UnityEngine.Object)(object)component != null)
			{
				ConfigureShell(component);
			}
			VisualCache visualCache = BuildCache(prefab.transform);
			ApplyDamageShellLayer(visualCache.Damage0, active: true);
			ApplyDamageShellLayer(visualCache.Damage1, active: false);
			ApplyDamageShellLayer(visualCache.Damage2, active: false);
		}
	}

	internal static VisualCache BuildCache(Transform root)
	{
		VisualCache visualCache = new VisualCache();
		if (root == null)
		{
			return visualCache;
		}
		EnsurePumpkinBackNode(root);
		visualCache.Damage0 = ResolveDamageShell(root, "pumpkin_damage0", 0);
		visualCache.Damage1 = ResolveDamageShell(root, "pumpkin_damage1", 1);
		visualCache.Damage2 = ResolveDamageShell(root, "pumpkin_damage2", 2);
		Transform transform = FindShellFrontTransform(root);
		visualCache.ShellFront = ((transform != null) ? transform.gameObject : null);
		visualCache.Head1 = FindObject(root, "head1");
		visualCache.Head2 = FindObject(root, "head2");
		visualCache.BackOverlay = FindObject(root, "back");
		visualCache.FrontLayers = CollectFrontLayers(root, visualCache);
		return visualCache;
	}

	internal static void Refresh(IFVPumpkin pumpkin, VisualCache cache)
	{
		if (!((UnityEngine.Object)(object)pumpkin == null) && cache != null)
		{
			int num = ((Plant)pumpkin).thePlantHealth;
			if (num < 0)
			{
				num = 0;
			}
			int num2 = ((Plant)pumpkin).thePlantMaxHealth;
			if (num2 <= 0)
			{
				num2 = 8000;
			}
			try
			{
				((Plant)pumpkin).ReplaceSprite();
			}
			catch
			{
			}
			RefreshDamageShell(pumpkin, cache, num, num2);
			RefreshShellFront(pumpkin, cache, num, num2);
			RefreshHypnoFrontLayers(cache, num, num2);
			RefreshPuffHeadLayers(cache, num, num2);
			RefreshBackOverlay(cache, num, num2);
		}
	}

	internal static void ConfigureShell(IFVPumpkin pumpkin)
	{
		if (!((UnityEngine.Object)(object)pumpkin == null))
		{
			Transform transform = FindShellFrontTransform(((Component)(object)pumpkin).transform);
			if (transform != null)
			{
				SetTransformSortingOrder(transform, 9);
			}
		}
	}

	internal static void RefreshPumpkinsInCell(int col, int row)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Invalid comparison between Unknown and I4
		try
		{
			Il2CppSystem.Collections.Generic.List<Plant> list = Lawnf.Get1x1Plants(col, row);
			if (list == null)
			{
				return;
			}
			foreach (Plant item in list)
			{
				if (!((UnityEngine.Object)(object)item == null) && !item.isCrashed && (int)item.thePlantType == 1791)
				{
					RefreshPlantVisual(item);
				}
			}
		}
		catch
		{
		}
	}

	internal static void RefreshPlantVisual(Plant plant)
	{
		if ((UnityEngine.Object)(object)plant == null)
		{
			return;
		}
		IFVPumpkin component = ((Component)(object)plant).GetComponent<IFVPumpkin>();
		if (!((UnityEngine.Object)(object)component == null))
		{
			IFVPotatoPumpkinComponent component2 = ((Component)(object)plant).gameObject.GetComponent<IFVPotatoPumpkinComponent>();
			if (component2 != null)
			{
				component2.RefreshVisualImmediate();
				return;
			}
			VisualCache cache = BuildCache(((Component)(object)component).transform);
			Refresh(component, cache);
		}
	}

	private static void RefreshDamageShell(IFVPumpkin pumpkin, VisualCache cache, int health, int maxHealth)
	{
		if (cache.Damage0 == null && (UnityEngine.Object)(object)pumpkin != null && ((Component)(object)pumpkin).transform != null)
		{
			cache.Damage0 = ResolveDamageShell(((Component)(object)pumpkin).transform, "pumpkin_damage0", 0);
			cache.Damage1 = ResolveDamageShell(((Component)(object)pumpkin).transform, "pumpkin_damage1", 1);
			cache.Damage2 = ResolveDamageShell(((Component)(object)pumpkin).transform, "pumpkin_damage2", 2);
		}
		bool active;
		bool active2;
		bool active3;
		if (health > maxHealth * 2 / 3)
		{
			active = true;
			active2 = false;
			active3 = false;
		}
		else if (health > maxHealth / 3)
		{
			active = false;
			active2 = true;
			active3 = false;
		}
		else
		{
			active = false;
			active2 = false;
			active3 = true;
		}
		ApplyDamageShellLayer(cache.Damage0, active);
		ApplyDamageShellLayer(cache.Damage1, active2);
		ApplyDamageShellLayer(cache.Damage2, active3);
	}

	private static void ApplyDamageShellLayer(GameObject layer, bool active)
	{
		SafeSetActive(layer, active);
		if (active)
		{
			EnsureRenderersEnabled(layer);
			SetTransformSortingOrder(layer.transform, 0);
		}
	}

	private static GameObject ResolveDamageShell(Transform root, string nodeName, int childIndex)
	{
		GameObject gameObject = FindObject(root, nodeName);
		if (gameObject != null)
		{
			return gameObject;
		}
		return GetChildObject(root, childIndex);
	}

	private static GameObject GetChildObject(Transform root, int childIndex)
	{
		if (root == null || childIndex < 0 || childIndex >= root.childCount)
		{
			return null;
		}
		try
		{
			return root.GetChild(childIndex).gameObject;
		}
		catch
		{
			return null;
		}
	}

	private static void RefreshShellFront(IFVPumpkin pumpkin, VisualCache cache, int health, int maxHealth)
	{
		GameObject gameObject = cache.ShellFront;
		if (gameObject == null)
		{
			Transform transform = FindShellFrontTransform(((Component)(object)pumpkin).transform);
			if (transform != null)
			{
				gameObject = (cache.ShellFront = transform.gameObject);
			}
		}
		if (gameObject == null)
		{
			return;
		}
		SafeSetActive(gameObject, active: true);
		EnsureRenderersEnabled(gameObject);
		SetTransformSortingOrder(gameObject.transform, 9);
		try
		{
			Lawnf.ChangeSprite((float)health, (float)maxHealth, gameObject);
		}
		catch
		{
		}
	}

	private static void RefreshHypnoFrontLayers(VisualCache cache, int health, int maxHealth)
	{
		GameObject[] frontLayers = cache.FrontLayers;
		if (frontLayers != null && frontLayers.Length >= 3)
		{
			bool active;
			bool active2;
			bool active3;
			if (health > maxHealth * 2 / 3)
			{
				active = true;
				active2 = true;
				active3 = true;
			}
			else if (health > maxHealth / 3)
			{
				active = false;
				active2 = true;
				active3 = true;
			}
			else
			{
				active = false;
				active2 = false;
				active3 = true;
			}
			SafeSetActive(frontLayers[0], active);
			SafeSetActive(frontLayers[1], active2);
			SafeSetActive(frontLayers[2], active3);
			EnsureRenderersEnabled(frontLayers[0]);
			EnsureRenderersEnabled(frontLayers[1]);
			EnsureRenderersEnabled(frontLayers[2]);
		}
	}

	private static void RefreshPuffHeadLayers(VisualCache cache, int health, int maxHealth)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Invalid comparison between Unknown and I4
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Invalid comparison between Unknown and I4
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if (!(cache.Head1 == null) || !(cache.Head2 == null))
		{
			CrackStatus val;
			try
			{
				val = Lawnf.GetCrackStatus((float)health, (float)maxHealth);
			}
			catch
			{
				val = (CrackStatus)0;
			}
			SafeSetActive(cache.Head1, (int)val == 0);
			SafeSetActive(cache.Head2, (int)val > 0);
			EnsureRenderersEnabled(cache.Head1);
			EnsureRenderersEnabled(cache.Head2);
		}
	}

	private static void RefreshBackOverlay(VisualCache cache, int health, int maxHealth)
	{
		if (cache.BackOverlay == null)
		{
			return;
		}
		SafeSetActive(cache.BackOverlay, active: true);
		EnsureRenderersEnabled(cache.BackOverlay);
		try
		{
			Lawnf.ChangeSprite((float)health, (float)maxHealth, cache.BackOverlay);
		}
		catch
		{
		}
	}

	private static GameObject[] CollectFrontLayers(Transform root, VisualCache cache)
	{
		System.Collections.Generic.List<GameObject> list = new System.Collections.Generic.List<GameObject>();
		for (int i = 0; i < FrontExactNames.Length; i++)
		{
			string text = FrontExactNames[i];
			switch (text)
			{
			case "head1":
			case "head2":
			case "back":
				continue;
			}
			GameObject gameObject = FindObject(root, text);
			if (gameObject != null && !list.Contains(gameObject))
			{
				list.Add(gameObject);
			}
		}
		CollectNamedFrontLayers(root, list, "mush");
		CollectNamedFrontLayers(root, list, "front");
		if (list.Count >= 3)
		{
			list.Sort((GameObject a, GameObject b) => string.Compare(a.name, b.name, StringComparison.OrdinalIgnoreCase));
			return list.GetRange(0, 3).ToArray();
		}
		return list.ToArray();
	}

	private static void CollectNamedFrontLayers(Transform root, System.Collections.Generic.List<GameObject> list, string token)
	{
		if (root == null || list == null)
		{
			return;
		}
		try
		{
			if (IsFrontLayerName(root.name, token) && !list.Contains(root.gameObject))
			{
				list.Add(root.gameObject);
			}
			for (int i = 0; i < root.childCount; i++)
			{
				CollectNamedFrontLayers(root.GetChild(i), list, token);
			}
		}
		catch
		{
		}
	}

	private static bool IsFrontLayerName(string name, string token)
	{
		if (string.IsNullOrEmpty(name))
		{
			return false;
		}
		string text = name.ToLowerInvariant();
		if (text.Contains("damage"))
		{
			return false;
		}
		if (text == "pumpkin_back")
		{
			return false;
		}
		return text.Contains(token);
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

	private static void EnsurePumpkinBackNode(Transform root)
	{
		if (root == null)
		{
			return;
		}
		try
		{
			if (root.Find("pumpkin_back") != null)
			{
				return;
			}
			Transform transform = FindDeepChild(root, "图层 2") ?? FindDeepChild(root, "pumpkin_back");
			if (!(transform == null))
			{
				if (transform.name != "pumpkin_back")
				{
					transform.name = "pumpkin_back";
				}
				if (transform.parent != root)
				{
					transform.SetParent(root, worldPositionStays: true);
				}
			}
		}
		catch
		{
		}
	}

	private static GameObject FindObject(Transform root, string name)
	{
		Transform transform = FindDeepChild(root, name);
		if (!(transform != null))
		{
			return null;
		}
		return transform.gameObject;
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
		try
		{
			for (int i = 0; i < target.childCount; i++)
			{
				SetTransformSortingOrder(target.GetChild(i), order);
			}
		}
		catch
		{
		}
	}

	private static void EnsureRenderersEnabled(GameObject obj)
	{
		if (obj == null)
		{
			return;
		}
		try
		{
			SpriteRenderer[] array = obj.GetComponentsInChildren<SpriteRenderer>(includeInactive: true);
			for (int i = 0; i < array.Length; i++)
			{
				array[i].enabled = true;
			}
		}
		catch
		{
		}
	}

	private static void SafeSetActive(GameObject obj, bool active)
	{
		if (obj == null)
		{
			return;
		}
		try
		{
			obj.SetActive(active);
		}
		catch
		{
		}
	}
}
