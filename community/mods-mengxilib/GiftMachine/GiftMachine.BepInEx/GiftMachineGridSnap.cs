using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace GiftMachine.BepInEx;

internal static class GiftMachineGridSnap
{
	private static readonly string[] AlmanacPreviewAnchorNameHints = new string[8] { "preview", "almanac", "plantwindow", "plantinfo", "viewer", "display", "portrait", "model" };

	internal static void TrySnap(Plant plant)
	{
		try
		{
			if (TryGetSnapTargets(plant, out var tr, out var gx, out var gy))
			{
				ApplyShadowDelta(tr, gx, gy);
				Rigidbody2D component = ((Component)(object)plant).GetComponent<Rigidbody2D>();
				if (component != null)
				{
					component.position = new Vector2(tr.position.x, tr.position.y);
				}
				Core.ApplyInstanceRootTilt(tr, component);
			}
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[GiftMachine] GridSnap: " + ex.Message);
		}
	}

	internal static void TrySnapPositionOnly(Plant plant)
	{
		try
		{
			if (TryGetSnapTargets(plant, out var tr, out var gx, out var gy))
			{
				ApplyShadowDelta(tr, gx, gy);
				Rigidbody2D component = ((Component)(object)plant).GetComponent<Rigidbody2D>();
				if (component != null)
				{
					component.position = new Vector2(tr.position.x, tr.position.y);
				}
				Core.ApplyInstanceRootTilt(tr, component);
			}
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[GiftMachine] GridSnapPositionOnly: " + ex.Message);
		}
	}

	internal static void TrySnapAlmanacPreviewOnly(Plant plant)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Invalid comparison between Unknown and I4
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)plant == null || ((Il2CppObjectBase)(object)plant).Pointer == IntPtr.Zero || plant.isCrashed || (int)plant.thePlantType != 5146 || (int)GameAPP.theGameStatus != 4)
			{
				return;
			}
			Transform transform = ((Component)(object)plant).transform;
			Transform transform2 = FindShadowTransform(transform);
			if (!(transform2 == null))
			{
				if (!TryResolveAlmanacPreviewAnchorWorld(transform, out var ax, out var ay))
				{
					ax = transform.position.x;
					ay = transform.position.y;
				}
				Vector3 position = transform2.position;
				transform.position += new Vector3(ax - position.x, ay - position.y, 0f);
				Rigidbody2D component = ((Component)(object)plant).GetComponent<Rigidbody2D>();
				if (component != null)
				{
					component.position = new Vector2(transform.position.x, transform.position.y);
				}
				Core.ApplyInstanceRootTilt(transform, component);
			}
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[GiftMachine] AlmanacSnap: " + ex.Message);
		}
	}

	private static bool AlmanacAnchorNameLooksLikePreview(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return false;
		}
		for (int i = 0; i < AlmanacPreviewAnchorNameHints.Length; i++)
		{
			if (name.IndexOf(AlmanacPreviewAnchorNameHints[i], StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return true;
			}
		}
		return false;
	}

	private static bool TryGetRectTransformWorldCenter(Transform t, out Vector2 centerWorld)
	{
		centerWorld = default;
		try
		{
			RectTransform component = t.GetComponent<RectTransform>();
			if (component == null)
			{
				return false;
			}
			Vector3[] array = new Vector3[4];
			component.GetWorldCorners(array);
			float num = 0f;
			float num2 = 0f;
			for (int i = 0; i < 4; i++)
			{
				num += array[i].x;
				num2 += array[i].y;
			}
			centerWorld = new Vector2(num * 0.25f, num2 * 0.25f);
			return true;
		}
		catch
		{
			return false;
		}
	}

	private static bool TryGetRectTransformWorldSize(Transform t, out float width, out float height)
	{
		width = (height = 0f);
		try
		{
			RectTransform component = t.GetComponent<RectTransform>();
			if (component == null)
			{
				return false;
			}
			Vector3[] array = new Vector3[4];
			component.GetWorldCorners(array);
			width = Mathf.Abs(array[2].x - array[0].x);
			height = Mathf.Abs(array[2].y - array[0].y);
			return width > 0.0001f && height > 0.0001f;
		}
		catch
		{
			return false;
		}
	}

	private static bool TryResolveAlmanacPreviewAnchorWorld(Transform plantRoot, out float ax, out float ay)
	{
		ax = (ay = 0f);
		if (plantRoot == null)
		{
			return false;
		}
		Transform parent = plantRoot.parent;
		while (parent != null)
		{
			if (AlmanacAnchorNameLooksLikePreview(parent.name) && TryGetRectTransformWorldCenter(parent, out var centerWorld))
			{
				ax = centerWorld.x;
				ay = centerWorld.y;
				return true;
			}
			parent = parent.parent;
		}
		Transform transform = null;
		float num = float.MaxValue;
		Transform parent2 = plantRoot.parent;
		while (parent2 != null)
		{
			if (!string.Equals(parent2.name, "Canvas", StringComparison.OrdinalIgnoreCase) && TryGetRectTransformWorldSize(parent2, out var width, out var height))
			{
				float num2 = width * height;
				if (!(num2 < 0.05f) && !(num2 > 1200f) && num2 < num)
				{
					num = num2;
					transform = parent2;
				}
			}
			parent2 = parent2.parent;
		}
		if (transform != null && TryGetRectTransformWorldCenter(transform, out var centerWorld2))
		{
			ax = centerWorld2.x;
			ay = centerWorld2.y;
			return true;
		}
		Transform parent3 = plantRoot.parent;
		while (parent3 != null)
		{
			if (!string.Equals(parent3.name, "Canvas", StringComparison.OrdinalIgnoreCase) && TryGetRectTransformWorldCenter(parent3, out var centerWorld3))
			{
				ax = centerWorld3.x;
				ay = centerWorld3.y;
				return true;
			}
			parent3 = parent3.parent;
		}
		if (plantRoot.parent != null)
		{
			ax = plantRoot.parent.position.x;
			ay = plantRoot.parent.position.y;
			return true;
		}
		return false;
	}

	private static bool TryGetSnapTargets(Plant plant, out Transform tr, out float gx, out float gy)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Invalid comparison between Unknown and I4
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		tr = null;
		gx = (gy = 0f);
		if ((UnityEngine.Object)(object)plant == null || ((Il2CppObjectBase)(object)plant).Pointer == IntPtr.Zero)
		{
			return false;
		}
		if (plant.isCrashed)
		{
			return false;
		}
		if ((int)plant.thePlantType != 5146)
		{
			return false;
		}
		if ((int)GameAPP.theGameStatus != 0)
		{
			return false;
		}
		if ((UnityEngine.Object)(object)Board.Instance == null)
		{
			return false;
		}
		int num = ((Board.Instance.rowNum > 0) ? Board.Instance.rowNum : 5);
		gx = Lawnf.GetBoxXFromColumn(plant.thePlantColumn);
		gy = Lawnf.GetBoxYFromRow(plant.thePlantRow, num);
		tr = ((Component)(object)plant).transform;
		return true;
	}

	private static void ApplyShadowDelta(Transform tr, float gx, float gy)
	{
		Transform transform = FindShadowTransform(tr);
		if (transform != null)
		{
			Vector3 position = transform.position;
			tr.position += new Vector3(gx - position.x, gy - position.y, 0f);
		}
		else
		{
			float z = tr.position.z;
			tr.position = new Vector3(gx, gy, z);
		}
	}

	private static Transform FindShadowTransform(Transform root)
	{
		if (root == null)
		{
			return null;
		}
		Transform transform = root.Find("Shadow");
		if (transform != null)
		{
			return transform;
		}
		Transform[] array = root.GetComponentsInChildren<Transform>(includeInactive: true);
		foreach (Transform transform2 in array)
		{
			if (transform2 != null && string.Equals(transform2.name, "Shadow", StringComparison.OrdinalIgnoreCase))
			{
				return transform2;
			}
		}
		return null;
	}
}
