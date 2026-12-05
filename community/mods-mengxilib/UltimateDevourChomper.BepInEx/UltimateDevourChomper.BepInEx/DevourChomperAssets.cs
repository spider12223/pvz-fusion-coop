using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using UnityEngine;

namespace UltimateDevourChomper.BepInEx;

internal static class DevourChomperAssets
{
	internal static GameObject Prefab;

	internal static GameObject Preview;

	internal static GameObject LaserPrefab;

	internal static Material LaserMaterial;

	internal static void EnsureAxis(GameObject prefab)
	{
		if (prefab == null)
		{
			return;
		}
		try
		{
			if (!(prefab.transform.Find("axis") != null))
			{
				GameObject gameObject = new GameObject("axis");
				gameObject.transform.SetParent(prefab.transform, worldPositionStays: false);
				gameObject.transform.localPosition = Vector3.zero;
				gameObject.transform.localRotation = Quaternion.identity;
				gameObject.transform.localScale = Vector3.one;
				Core.Verbose("[究极幽噬战神] 已为预制体补建 axis 节点（原资源包缺失）");
			}
		}
		catch (Exception ex)
		{
			ManualLogSource log = Core.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(20, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[究极幽噬战神] 补建 axis 失败：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}

	internal static void WireShootPoints(GameObject prefab)
	{
		if (prefab == null)
		{
			return;
		}
		try
		{
			Plant component = prefab.GetComponent<Plant>();
			if ((UnityEngine.Object)(object)component == null)
			{
				return;
			}
			if (component.shoot == null)
			{
				Transform transform = FindDeep(prefab.transform, "Shoot");
				if (transform != null)
				{
					component.shoot = transform;
					Core.Verbose("[究极幽噬战神] 已接线 Plant.shoot → Chomper_inside/Shoot");
				}
			}
			if (component.shoot2 == null)
			{
				Transform transform2 = FindDeep(prefab.transform, "Shoot2");
				if (transform2 != null)
				{
					component.shoot2 = transform2;
					Core.Verbose("[究极幽噬战神] 已接线 Plant.shoot2 → Shoot2（音波发射点）");
				}
			}
		}
		catch (Exception ex)
		{
			ManualLogSource log = Core.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(28, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[究极幽噬战神] 接线 shoot/shoot2 失败：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}

	internal static Transform FindDeep(Transform root, string name)
	{
		if (root == null)
		{
			return null;
		}
		if (root.name == name)
		{
			return root;
		}
		int childCount = root.childCount;
		for (int i = 0; i < childCount; i++)
		{
			Transform transform = FindDeep(root.GetChild(i), name);
			if (transform != null)
			{
				return transform;
			}
		}
		return null;
	}
}
