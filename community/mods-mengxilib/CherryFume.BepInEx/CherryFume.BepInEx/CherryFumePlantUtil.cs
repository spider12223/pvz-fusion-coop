using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;

namespace CherryFume.BepInEx;

internal static class CherryFumePlantUtil
{
	private static readonly string[] ShootChildNames = new string[4] { "Shoot", "shoot", "ShootPoint", "shootPoint" };

	internal static float GetCellWidth()
	{
		try
		{
			float num = Lawnf.GetBoxXFromColumn(1) - Lawnf.GetBoxXFromColumn(0);
			if (num > 0.01f)
			{
				return num;
			}
		}
		catch
		{
		}
		return 1.75f;
	}

	internal static Vector3 GetSprayEndWorldPosition(Plant plant, Vector3 shootWorldPos)
	{
		if ((UnityEngine.Object)(object)plant == null)
		{
			return shootWorldPos + Vector3.right * 7f;
		}
		try
		{
			Board board = ((Entity)plant).board;
			int max = (((UnityEngine.Object)(object)board != null) ? (board.columnNum - 1) : 8);
			return new Vector3(Lawnf.GetBoxXFromColumn(Mathf.Clamp(plant.thePlantColumn + 6 - 1, 0, max)), shootWorldPos.y, shootWorldPos.z);
		}
		catch
		{
			return shootWorldPos + Vector3.right * (GetCellWidth() * 5f);
		}
	}

	internal static float GetSprayTravelDuration()
	{
		return 0.6f;
	}

	internal static Transform ResolveShootTransform(Plant plant)
	{
		if ((UnityEngine.Object)(object)plant == null)
		{
			return null;
		}
		try
		{
			if (plant.shoot != null)
			{
				return plant.shoot;
			}
			string[] shootChildNames = ShootChildNames;
			foreach (string n in shootChildNames)
			{
				Transform transform = ((Component)(object)plant).transform.Find(n);
				if (transform != null)
				{
					plant.shoot = transform;
					return transform;
				}
			}
			Il2CppArrayBase<Transform> componentsInChildren = ((Component)(object)plant).GetComponentsInChildren<Transform>(true);
			for (int j = 0; j < componentsInChildren.Length; j++)
			{
				Transform transform2 = componentsInChildren[j];
				if (transform2 == null || transform2 == ((Component)(object)plant).transform)
				{
					continue;
				}
				string name = transform2.name;
				for (int k = 0; k < ShootChildNames.Length; k++)
				{
					if (string.Equals(name, ShootChildNames[k], StringComparison.OrdinalIgnoreCase))
					{
						plant.shoot = transform2;
						return transform2;
					}
				}
			}
			if (((Entity)plant).axis != null)
			{
				plant.shoot = ((Entity)plant).axis;
				return ((Entity)plant).axis;
			}
		}
		catch
		{
		}
		return ((Component)(object)plant).transform;
	}
}
