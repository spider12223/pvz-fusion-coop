using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace GiftMachine.BepInEx;

[HarmonyPatch(typeof(Mouse), "GetPlantsOnMouse")]
internal static class GiftMachineGetPlantsOnMouseIncludeParentPlantPatch
{
	[HarmonyPostfix]
	[HarmonyPriority(0)]
	public static void Postfix(ref List<Plant> __result)
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Invalid comparison between Unknown and I4
		try
		{
			if (__result == null || Camera.main == null)
			{
				return;
			}
			Vector3 vector = Camera.main.ScreenToWorldPoint(Input.mousePosition);
			RaycastHit2D[] array = Physics2D.RaycastAll(new Vector2(vector.x, vector.y), Vector2.zero);
			if (array == null || array.Length == 0)
			{
				return;
			}
			for (int i = 0; i < array.Length; i++)
			{
				Collider2D collider = array[i].collider;
				if (collider == null)
				{
					continue;
				}
				Plant val = FindPlantUpwards(collider.transform);
				if ((UnityEngine.Object)(object)val == null || val.isCrashed || (int)val.thePlantType != 5146)
				{
					continue;
				}
				bool flag = false;
				for (int j = 0; j < __result.Count; j++)
				{
					if ((UnityEngine.Object)(object)__result[j] == (UnityEngine.Object)(object)val)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					__result.Add(val);
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[GiftMachine] GetPlantsOnMouse: " + ex.Message);
		}
	}

	private static Plant FindPlantUpwards(Transform t)
	{
		while (t != null)
		{
			Plant component = t.GetComponent<Plant>();
			if ((UnityEngine.Object)(object)component != null)
			{
				return component;
			}
			t = t.parent;
		}
		return null;
	}
}
