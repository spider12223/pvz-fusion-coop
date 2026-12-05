using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using UnityEngine;

namespace ZhongLi.BepInEx;

[HarmonyPatch(typeof(Mouse), "LeftClickWithSomeThing")]
public static class MouseLeftClickPatch
{
	[HarmonyPrefix]
	[HarmonyPriority(1000)]
	public static bool Prefix(Mouse __instance)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Invalid comparison between Unknown and I4
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Invalid comparison between Unknown and I4
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)__instance.cannonPlant != null)
			{
				Plant component = ((Component)(object)__instance.cannonPlant).GetComponent<Plant>();
				if ((UnityEngine.Object)(object)component != null && (int)component.thePlantType == 5081)
				{
					ZhongLiComponent component2 = ((Component)(object)component).GetComponent<ZhongLiComponent>();
					if (component2 != null)
					{
						component2.ReleaseClick(__instance);
						__instance.cannonPlant = null;
						if (__instance.theItemOnMouse != null)
						{
							UnityEngine.Object.Destroy(__instance.theItemOnMouse);
							__instance.theItemOnMouse = null;
						}
						return false;
					}
				}
			}
			if (__instance.theItemOnMouse != null && __instance.theItemOnMouse.name == "ZhongLiTargetFire")
			{
				return true;
			}
			if ((UnityEngine.Object)(object)__instance.theCardOnMouse != null)
			{
				return true;
			}
			if (__instance.theItemOnMouse != null)
			{
				return true;
			}
			if ((int)__instance.thePlantTypeOnMouse >= 0)
			{
				return true;
			}
			if (Camera.main == null)
			{
				return true;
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
				Plant component3 = raycastHit2D.collider.gameObject.GetComponent<Plant>();
				if ((UnityEngine.Object)(object)component3 != null && (int)component3.thePlantType == 5081)
				{
					ZhongLiComponent component4 = ((Component)(object)component3).GetComponent<ZhongLiComponent>();
					if (component4 != null && component4.OnClick(__instance))
					{
						return false;
					}
				}
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine("[ZhongLi] LeftClick补丁失败: " + ex.Message);
		}
		return true;
	}
}
