using Il2Cpp;
using MelonLoader;
using System;
using UnityEngine;

namespace RedStoneUmbrella.BepInEx;

internal static class StarUpSupport
{
	public const int StarUpChancePercent = 10;

	private const int RollMaxExclusive = 101;

	public static bool RollStarUp()
	{
		try
		{
			return UnityEngine.Random.Range(1, 101) <= 10;
		}
		catch
		{
			return false;
		}
	}

	public static bool IsStarUp(Plant plant)
	{
		try
		{
			return (UnityEngine.Object)(object)plant != null && plant.starUp;
		}
		catch
		{
			return false;
		}
	}

	public static void ApplyStarUp(Plant plant)
	{
		if ((UnityEngine.Object)(object)plant == null)
		{
			return;
		}
		try
		{
			if (IsStarUp(plant))
			{
				return;
			}
			try
			{
				plant.StarUp();
			}
			catch (Exception)
			{
			}
			plant.starUp = true;
			EnableStarVisualNodes(plant);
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
		catch (Exception ex2)
		{
			Core.Log?.LogWarning("[红石伞] 施加星辉状态失败: " + ex2.Message);
		}
	}

	private static void EnableStarVisualNodes(Plant plant)
	{
		try
		{
			Transform transform = ((Component)(object)plant).transform;
			if (transform == null)
			{
				return;
			}
			int childCount = transform.childCount;
			for (int i = 0; i < childCount; i++)
			{
				Transform child = transform.GetChild(i);
				if (child == null)
				{
					continue;
				}
				string name = child.name;
				if (!string.IsNullOrEmpty(name) && (name.StartsWith("Star", StringComparison.OrdinalIgnoreCase) || name.IndexOf("星辉", StringComparison.Ordinal) >= 0))
				{
					try
					{
						child.gameObject.SetActive(value: true);
					}
					catch
					{
					}
				}
			}
		}
		catch
		{
		}
	}
}
