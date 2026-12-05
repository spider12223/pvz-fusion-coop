using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace MengxiLib.MelonLoader.Patch;

[HarmonyPatch(typeof(Mouse))]
public static class MousePatch
{
	[HarmonyPostfix]
	[HarmonyPatch("GetPlantsOnMouse")]
	public static void PostGetPlantsOnMouse(Mouse __instance, ref Il2CppSystem.Collections.Generic.List<Plant> __result)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (!((UnityEngine.Object)(object)__instance.board != null) || !__instance.board.boardTag.isIZ)
		{
			PostGetPlantsOnMouseCore(ref __result);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void PostGetPlantsOnMouseCore(ref Il2CppSystem.Collections.Generic.List<Plant> result)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		for (int num = result.Count - 1; num >= 0; num--)
		{
			if ((UnityEngine.Object)(object)result.ToArray()[num] != null && TypeMgr.BigNut(result.ToArray()[num].thePlantType))
			{
				result.RemoveAt(num);
			}
		}
	}

	[HarmonyPatch("Update")]
	[HarmonyPrefix]
	public static bool PreMouseClick(Mouse __instance)
	{
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0390: Unknown result type (might be due to invalid IL or missing references)
		//IL_039d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b7: Unknown result type (might be due to invalid IL or missing references)
		if (!Input.GetMouseButtonDown(0))
		{
			return true;
		}
		if (__instance.theItemOnMouse == null)
		{
			return true;
		}
		System.Collections.Generic.List<Plant> list = new System.Collections.Generic.List<Plant>();
		Vector3 vector = Camera.main.ScreenToWorldPoint(Input.mousePosition);
		foreach (RaycastHit2D item in Physics2D.RaycastAll(new Vector2(vector.x, vector.y), Vector2.zero))
		{
			if (!(item.collider == null) && !(item.collider.gameObject == null) && !item.collider.gameObject.IsDestroyed() && item.collider.gameObject.TryGetComponent<Plant>(out var component) && !((UnityEngine.Object)(object)component == null))
			{
				list.Add(component);
			}
		}
		if (list.Count <= 0)
		{
			return true;
		}
		bool flag = false;
		bool flag2 = false;
		System.Collections.Generic.List<Action<Plant>> list2 = new System.Collections.Generic.List<Action<Plant>>();
		foreach (Plant item2 in list)
		{
			if ((UnityEngine.Object)(object)item2 == null || ((UnityEngine.Object)(object)__instance.thePlantOnGlove != null && (UnityEngine.Object)(object)item2 == (UnityEngine.Object)(object)__instance.thePlantOnGlove) || !CustomCore.CustomClickCardOnPlantEvents.ContainsKey((item2.thePlantType, __instance.thePlantTypeOnMouse)))
			{
				continue;
			}
			bool flag3 = false;
			bool flag4 = false;
			foreach (var (action, func, customClickCardOnPlant) in CustomCore.CustomClickCardOnPlantEvents[(item2.thePlantType, __instance.thePlantTypeOnMouse)])
			{
				if (!list2.Contains(action) && (func == null || func(item2)) && (customClickCardOnPlant.Trigger != CustomClickCardOnPlant.TriggerType.CardOnly || !((UnityEngine.Object)(object)__instance.thePlantOnGlove != null)) && (customClickCardOnPlant.Trigger != CustomClickCardOnPlant.TriggerType.GloveOnly || !((UnityEngine.Object)(object)__instance.thePlantOnGlove == null)))
				{
					action(item2);
					list2.Add(action);
					if (customClickCardOnPlant.BlockFusion)
					{
						flag3 = true;
					}
					if (!customClickCardOnPlant.SaveOrigin)
					{
						flag4 = true;
					}
					flag = true;
				}
			}
			if (flag3)
			{
				return false;
			}
			if (flag4)
			{
				flag2 = true;
			}
		}
		if (flag & flag2)
		{
			if ((UnityEngine.Object)(object)__instance.theCardOnMouse != null)
			{
				if (((Component)(object)__instance.theCardOnMouse).TryGetComponent(out DroppedCard component2) && (UnityEngine.Object)(object)component2 != null)
				{
					DroppedCard val = component2;
					int usedTimes = ((CardUI)val).usedTimes;
					((CardUI)val).usedTimes = usedTimes + 1;
					if ((UnityEngine.Object)(object)Board.Instance != null)
					{
						Board.Instance.UseSun((float)((CardUI)component2).theSeedCost);
						if (Lawnf.TravelAdvanced((AdvBuff)5004))
						{
							Board.Instance.UseSun((float)(Board.Instance.theSun / 2));
						}
					}
				}
				else
				{
					__instance.theCardOnMouse.CD = 0f;
					__instance.theCardOnMouse.isPickUp = false;
					if ((UnityEngine.Object)(object)Board.Instance != null)
					{
						Board.Instance.UseSun((float)__instance.theCardOnMouse.theSeedCost);
						if (Lawnf.TravelAdvanced((AdvBuff)5004))
						{
							Board.Instance.UseSun((float)(Board.Instance.theSun / 2));
						}
					}
				}
			}
			if ((UnityEngine.Object)(object)__instance.thePlantOnGlove != null)
			{
				__instance.thePlantOnGlove.Die((Plant.DieReason)7);
				Glove instance = Glove.Instance;
				if ((UnityEngine.Object)(object)instance != null)
				{
					float gloveCD = Lawnf.GetGloveCD();
					((InGameTool)instance).fullCD = gloveCD;
					((InGameTool)instance).CD = 0f;
					if (TypeMgr.IsPuff(__instance.thePlantTypeOnMouse) || TypeMgr.IsPot(__instance.thePlantTypeOnMouse) || TypeMgr.IsLily(__instance.thePlantTypeOnMouse) || TypeMgr.FlyingPlants(__instance.thePlantTypeOnMouse))
					{
						((InGameTool)instance).CD = (((InGameTool)instance).fullCD + ((InGameTool)instance).fullCD) / 3f;
					}
				}
			}
			UnityEngine.Object.Destroy(__instance.theItemOnMouse);
			__instance.ClearItemOnMouse(false);
		}
		if (!flag2)
		{
			return true;
		}
		return !flag;
	}

	[HarmonyPostfix]
	[HarmonyPatch("LeftClickWithNothing")]
	public static void PostLeftClickWithNothing(Mouse __instance)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (!((UnityEngine.Object)(object)__instance.board != null) || !__instance.board.boardTag.isIZ)
		{
			PostLeftClickWithNothingCore();
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void PostLeftClickWithNothingCore()
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		foreach (GameObject item in ((RaycastHit2D[]?)Physics2D.RaycastAll(Camera.main.ScreenToWorldPoint(Input.mousePosition), Vector2.zero)).Cast<RaycastHit2D>().Select((RaycastHit2D raycastHit2D) =>
		{
			RaycastHit2D raycastHit2D2 = raycastHit2D;
			return raycastHit2D2.collider.gameObject;
		}).ToList())
		{
			if (item.TryGetComponent<Plant>(out var component) && CustomCore.CustomPlantClicks.ContainsKey(component.thePlantType))
			{
				CustomCore.CustomPlantClicks[component.thePlantType](component);
				break;
			}
		}
	}
}
