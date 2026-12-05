using Il2Cpp;
using MelonLoader;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace WaterPot.BepInEx;

[HarmonyPatch(typeof(Mouse), "LeftClickWithSomeThing")]
internal static class Mouse_LeftClickWithSomeThing_Patch
{
	[HarmonyPrefix]
	public static void Prefix(Mouse __instance, ref bool __state)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Invalid comparison between Unknown and I4
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		__state = false;
		if ((Object)(object)__instance == null)
		{
			return;
		}
		PlantType thePlantTypeOnMouse = __instance.thePlantTypeOnMouse;
		if ((int)thePlantTypeOnMouse < 0 || !TypeMgr.IsWaterPlant(thePlantTypeOnMouse))
		{
			return;
		}
		Camera main = Camera.main;
		if (main == null)
		{
			return;
		}
		RaycastHit2D[] array = Physics2D.RaycastAll(main.ScreenToWorldPoint(Input.mousePosition), Vector2.zero);
		if (array == null || array.Length == 0)
		{
			return;
		}
		bool flag = false;
		HashSet<Plant> hashSet = new HashSet<Plant>();
		RaycastHit2D[] array2 = array;
		foreach (RaycastHit2D raycastHit2D in array2)
		{
			Collider2D collider = raycastHit2D.collider;
			if (!(collider == null) && collider.TryGetComponent<Plant>(out var component) && hashSet.Add(component))
			{
				if ((int)component.thePlantType == 2012)
				{
					flag = true;
				}
				else if (!component.plantTag.pumpkinPlant)
				{
					return;
				}
			}
		}
		if (flag)
		{
			WaterPotPlacementBypass.Begin(thePlantTypeOnMouse);
			__state = true;
		}
	}

	[HarmonyPostfix]
	public static void Postfix(bool __state)
	{
		if (__state)
		{
			WaterPotPlacementBypass.End();
		}
	}
}
