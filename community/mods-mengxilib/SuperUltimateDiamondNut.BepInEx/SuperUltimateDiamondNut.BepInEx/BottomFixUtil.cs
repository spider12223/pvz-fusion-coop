using Il2Cpp;
using MelonLoader;
using System.Collections.Generic;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;

namespace SuperUltimateDiamondNut.BepInEx;

public static class BottomFixUtil
{
	public static void KeepBottomFixed(BigSunNut ball)
	{
		if ((Object)(object)ball == null || ((Entity)ball).axis == null)
		{
			return;
		}
		GameObject gameObject = ((Component)(object)ball).gameObject;
		if (gameObject == null)
		{
			return;
		}
		float? num = null;
		Transform transform = null;
		try
		{
			Il2CppArrayBase<Transform> componentsInChildren = gameObject.GetComponentsInChildren<Transform>(includeInactive: true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				if (componentsInChildren[i] != null && componentsInChildren[i].name == "Shadow")
				{
					transform = componentsInChildren[i];
					break;
				}
			}
			if (transform != null)
			{
				num = transform.position.y;
			}
		}
		catch
		{
		}
		float? num2 = null;
		try
		{
			Renderer[] array = null;
			Il2CppArrayBase<Transform> componentsInChildren2 = gameObject.GetComponentsInChildren<Transform>(includeInactive: true);
			Transform transform2 = null;
			for (int j = 0; j < componentsInChildren2.Length; j++)
			{
				if (componentsInChildren2[j] != null && componentsInChildren2[j].name == "Wallnut_body")
				{
					transform2 = componentsInChildren2[j];
					break;
				}
			}
			if (transform2 != null)
			{
				array = transform2.GetComponentsInChildren<Renderer>(includeInactive: true);
			}
			if (array == null || array.Length == 0)
			{
				Il2CppArrayBase<Renderer> componentsInChildren3 = gameObject.GetComponentsInChildren<Renderer>(includeInactive: true);
				List<Renderer> list = new List<Renderer>();
				for (int k = 0; k < componentsInChildren3.Length; k++)
				{
					if (componentsInChildren3[k] != null && componentsInChildren3[k].transform != transform)
					{
						list.Add(componentsInChildren3[k]);
					}
				}
				array = list.ToArray();
			}
			if (array != null && array.Length != 0)
			{
				Bounds bounds = new Bounds(array[0].bounds.center, array[0].bounds.size);
				for (int l = 1; l < array.Length; l++)
				{
					bounds.Encapsulate(array[l].bounds);
				}
				num2 = bounds.min.y;
			}
		}
		catch
		{
		}
		BottomFixMarker bottomFixMarker = gameObject.GetComponent<BottomFixMarker>();
		if (bottomFixMarker == null)
		{
			bottomFixMarker = gameObject.AddComponent<BottomFixMarker>();
		}
		if (num.HasValue && num2.HasValue)
		{
			if (!bottomFixMarker.inited)
			{
				bottomFixMarker.inited = true;
				bottomFixMarker.baselineShadowY = num.Value;
				bottomFixMarker.baselineBodyOffset = num2.Value - num.Value;
				return;
			}
			float num3 = bottomFixMarker.baselineShadowY + bottomFixMarker.baselineBodyOffset - num2.Value;
			if (Mathf.Abs(num3) > 0.0001f)
			{
				Vector3 position = ((Entity)ball).axis.position;
				position.y += num3;
				((Entity)ball).axis.position = position;
			}
			return;
		}
		Il2CppArrayBase<Renderer> componentsInChildren4 = gameObject.GetComponentsInChildren<Renderer>();
		if (componentsInChildren4 == null || componentsInChildren4.Length == 0)
		{
			return;
		}
		Bounds bounds2 = new Bounds(componentsInChildren4[0].bounds.center, componentsInChildren4[0].bounds.size);
		for (int m = 1; m < componentsInChildren4.Length; m++)
		{
			bounds2.Encapsulate(componentsInChildren4[m].bounds);
		}
		float y = bounds2.min.y;
		if (!bottomFixMarker.inited)
		{
			bottomFixMarker.inited = true;
			bottomFixMarker.baselineShadowY = y;
			return;
		}
		float num4 = bottomFixMarker.baselineShadowY - y;
		if (Mathf.Abs(num4) > 0.0001f)
		{
			Vector3 position2 = ((Entity)ball).axis.position;
			position2.y += num4;
			((Entity)ball).axis.position = position2;
		}
	}

	public static void OffsetShadowLocalY(GameObject go, float worldYOffset)
	{
		if (go == null)
		{
			return;
		}
		try
		{
			Transform transform = null;
			Il2CppArrayBase<Transform> componentsInChildren = go.GetComponentsInChildren<Transform>(includeInactive: true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				if (componentsInChildren[i] != null && componentsInChildren[i].name == "Shadow")
				{
					transform = componentsInChildren[i];
					break;
				}
			}
			if (!(transform == null))
			{
				Vector3 localPosition = transform.localPosition;
				localPosition.y -= worldYOffset;
				transform.localPosition = localPosition;
			}
		}
		catch
		{
		}
	}

	public static void AlignShadowToRowGround(GameObject go, int row)
	{
		if (go == null)
		{
			return;
		}
		try
		{
			Mouse val = Mouse.Instance ?? Object.FindObjectOfType<Mouse>();
			if ((Object)(object)val == null)
			{
				return;
			}
			Transform transform = null;
			Il2CppArrayBase<Transform> componentsInChildren = go.GetComponentsInChildren<Transform>(includeInactive: true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				if (componentsInChildren[i] != null && componentsInChildren[i].name == "Shadow")
				{
					transform = componentsInChildren[i];
					break;
				}
			}
			if (!(transform == null))
			{
				Vector3 position = transform.position;
				float landY = val.GetLandY(position.x, row);
				position.y = landY + 0.6f;
				transform.position = position;
			}
		}
		catch
		{
		}
	}

	public static void AlignShadowToRowGround(GameObject go, int row, float extraUpOffset)
	{
		if (go == null)
		{
			return;
		}
		try
		{
			Mouse val = Mouse.Instance ?? Object.FindObjectOfType<Mouse>();
			if ((Object)(object)val == null)
			{
				return;
			}
			Transform transform = null;
			Il2CppArrayBase<Transform> componentsInChildren = go.GetComponentsInChildren<Transform>(includeInactive: true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				if (componentsInChildren[i] != null && componentsInChildren[i].name == "Shadow")
				{
					transform = componentsInChildren[i];
					break;
				}
			}
			if (!(transform == null))
			{
				Vector3 position = transform.position;
				float landY = val.GetLandY(position.x, row);
				position.y = landY + 0.6f + extraUpOffset;
				transform.position = position;
			}
		}
		catch
		{
		}
	}
}
