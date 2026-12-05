using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;

namespace BonkChoy2.BepInEx;

internal static class BonkChoyPlantSetup
{
	internal static void PreparePrefab(GameObject prefab, GameObject preview)
	{
		if (prefab != null)
		{
			prefab.tag = "Plant";
			EnsureColliderOnRoot(prefab);
		}
		if (preview != null)
		{
			preview.tag = "Preview";
		}
	}

	internal static void EnsureTargetable(Plant plant)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)plant == null)
		{
			return;
		}
		try
		{
			((Component)(object)plant).gameObject.tag = "Plant";
			EnsureAxis(plant);
			EnsureColliderOnRoot(((Component)(object)plant).gameObject);
			ApplyPlantLayer(((Component)(object)plant).gameObject);
			Plant.PlantTag plantTag = plant.plantTag;
			plantTag.flyingPlant = false;
			plant.plantTag = plantTag;
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLogger = Core.PluginLogger;
			if (pluginLogger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(29, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[BonkChoy2] EnsureTargetable：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}

	private static void EnsureAxis(Plant plant)
	{
		if (!(((Entity)plant).axis != null))
		{
			Transform transform = ((Component)(object)plant).transform;
			Transform axis;
			if ((axis = transform.Find("axis")) == null && (axis = transform.Find("Axis")) == null && (axis = transform.Find("body")) == null)
			{
				axis = transform.Find("Body") ?? transform;
			}
			((Entity)plant).axis = axis;
		}
	}

	private static void EnsureColliderOnRoot(GameObject go)
	{
		if (!(go == null))
		{
			Collider2D component = go.GetComponent<Collider2D>();
			if (component == null)
			{
				BoxCollider2D boxCollider2D = go.AddComponent<BoxCollider2D>();
				boxCollider2D.isTrigger = true;
				boxCollider2D.offset = Vector2.zero;
				boxCollider2D.size = new Vector2(0.75f, 1.2f);
			}
			else
			{
				component.enabled = true;
			}
			if (go.GetComponent<Rigidbody2D>() == null)
			{
				Rigidbody2D rigidbody2D = go.AddComponent<Rigidbody2D>();
				rigidbody2D.bodyType = RigidbodyType2D.Kinematic;
				rigidbody2D.gravityScale = 0f;
				rigidbody2D.simulated = true;
			}
		}
	}

	private static void ApplyPlantLayer(GameObject go)
	{
		int num = LayerMask.NameToLayer("Plant");
		if (num < 0)
		{
			num = LayerMask.NameToLayer("Default");
		}
		if (num < 0)
		{
			return;
		}
		go.layer = num;
		Il2CppArrayBase<Collider2D> componentsInChildren = go.GetComponentsInChildren<Collider2D>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			Collider2D collider2D = componentsInChildren[i];
			if (collider2D != null)
			{
				collider2D.gameObject.layer = num;
			}
		}
	}
}
