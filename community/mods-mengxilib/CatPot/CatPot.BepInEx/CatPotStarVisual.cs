using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;

namespace CatPot.BepInEx;

internal static class CatPotStarVisual
{
	internal static void ApplyStarStateToPlant(Plant plant)
	{
		if ((UnityEngine.Object)(object)plant == null)
		{
			return;
		}
		try
		{
			try
			{
				plant.StarUp();
			}
			catch
			{
			}
			plant.starUp = true;
			Imitater val = (Imitater)(object)((plant is Imitater) ? plant : null);
			if (val != null)
			{
				val.star = true;
			}
			else
			{
				try
				{
					Imitater component = ((Component)(object)plant).GetComponent<Imitater>();
					if ((UnityEngine.Object)(object)component != null)
					{
						component.star = true;
					}
				}
				catch
				{
				}
			}
			EnableLikelyStarVisualNodes(plant);
			try
			{
				plant.UpdateStarIcon();
			}
			catch
			{
			}
			try
			{
				plant.UpdateText();
			}
			catch
			{
			}
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[CatPot] ApplyStarStateToPlant: " + ex.Message);
		}
	}

	private static bool NameLooksLikeStarFxNode(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return false;
		}
		if (name.StartsWith("Starting", StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		if (name.StartsWith("Star", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		if (name.IndexOf('星') >= 0)
		{
			return true;
		}
		return name.IndexOf("star", StringComparison.OrdinalIgnoreCase) >= 0;
	}

	private static void EnableLikelyStarVisualNodes(Plant plant)
	{
		if (((Component)(object)plant)?.transform == null)
		{
			return;
		}
		try
		{
			Il2CppArrayBase<Transform> componentsInChildren = ((Component)(object)plant).GetComponentsInChildren<Transform>(true);
			int length = componentsInChildren.Length;
			for (int i = 0; i < length; i++)
			{
				Transform transform = componentsInChildren[i];
				if (!(transform == null) && !(transform == ((Component)(object)plant).transform))
				{
					string name = transform.name;
					if (!string.IsNullOrEmpty(name) && NameLooksLikeStarFxNode(name))
					{
						transform.gameObject.SetActive(value: true);
					}
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[CatPot] EnableLikelyStarVisualNodes: " + ex.Message);
		}
	}
}
