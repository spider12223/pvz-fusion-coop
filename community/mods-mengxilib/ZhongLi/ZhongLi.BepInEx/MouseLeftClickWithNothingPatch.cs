using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using UnityEngine;

namespace ZhongLi.BepInEx;

[HarmonyPatch(typeof(Mouse), "LeftClickWithNothing")]
public static class MouseLeftClickWithNothingPatch
{
	[HarmonyPostfix]
	[HarmonyPriority(-1000)]
	public static void Postfix(Mouse __instance)
	{
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)__instance.cannonPlant != null || __instance.theItemOnMouse != null || Camera.main == null)
			{
				return;
			}
			Vector3 vector = Camera.main.ScreenToWorldPoint(Input.mousePosition);
			vector.z = 0f;
			RaycastHit2D[] array = Physics2D.RaycastAll(vector, Vector2.zero);
			for (int i = 0; i < array.Length; i++)
			{
				RaycastHit2D raycastHit2D = array[i];
				if (raycastHit2D.collider == null)
				{
					continue;
				}
				Plant component = raycastHit2D.collider.gameObject.GetComponent<Plant>();
				if ((UnityEngine.Object)(object)component != null && (int)component.thePlantType == 5081)
				{
					ZhongLiComponent component2 = ((Component)(object)component).GetComponent<ZhongLiComponent>();
					if (component2 != null && component2.OnClick(__instance))
					{
						break;
					}
				}
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine("[ZhongLi] LeftClickWithNothing补丁失败: " + ex.Message);
		}
	}
}
