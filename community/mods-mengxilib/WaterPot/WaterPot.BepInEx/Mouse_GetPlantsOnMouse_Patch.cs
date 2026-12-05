using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace WaterPot.BepInEx;

[HarmonyPatch(typeof(Mouse), "GetPlantsOnMouse")]
internal static class Mouse_GetPlantsOnMouse_Patch
{
	[HarmonyPrefix]
	public static bool Prefix(ref List<Plant> __result)
	{
		__result = BuildPlantsUnderMouse();
		return false;
	}

	private static List<Plant> BuildPlantsUnderMouse()
	{
		List<Plant> list = new List<Plant>();
		Camera main = Camera.main;
		if (main == null)
		{
			return list;
		}
		RaycastHit2D[] array = Physics2D.RaycastAll(main.ScreenToWorldPoint(Input.mousePosition), Vector2.zero);
		if (array == null || array.Length == 0)
		{
			return list;
		}
		RaycastHit2D[] array2 = array;
		foreach (RaycastHit2D raycastHit2D in array2)
		{
			Collider2D collider = raycastHit2D.collider;
			if (collider == null || !collider.TryGetComponent<Plant>(out var component) || (Object)(object)component == null)
			{
				continue;
			}
			bool flag = false;
			for (int j = 0; j < list.Count; j++)
			{
				if ((Object)(object)list[j] == (Object)(object)component)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				list.Add(component);
			}
		}
		return list;
	}
}
