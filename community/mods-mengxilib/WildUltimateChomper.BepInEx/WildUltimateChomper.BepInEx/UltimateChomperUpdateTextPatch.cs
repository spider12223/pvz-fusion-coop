using Il2Cpp;
using MelonLoader;
using System;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace WildUltimateChomper.BepInEx;

[HarmonyPatch(typeof(Plant), "UpdateText")]
public static class UltimateChomperUpdateTextPatch
{
	[HarmonyPostfix]
	public static void Postfix(Plant __instance)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (!((UnityEngine.Object)(object)__instance != null) || (int)__instance.thePlantType != 5187 || (int)GameAPP.theGameStatus == 0)
		{
			return;
		}
		try
		{
			FieldInfo field = typeof(Plant).GetField("killingText", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			FieldInfo field2 = typeof(Plant).GetField("killingTextShadow", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (field != null && field2 != null)
			{
				MonoBehaviour monoBehaviour = field.GetValue(__instance) as MonoBehaviour;
				MonoBehaviour monoBehaviour2 = field2.GetValue(__instance) as MonoBehaviour;
				if (monoBehaviour != null && monoBehaviour2 != null)
				{
					monoBehaviour.gameObject.SetActive(value: false);
					monoBehaviour2.gameObject.SetActive(value: false);
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[巨型樱桃战神] UpdateText 补丁错误: " + ex.Message);
		}
	}
}
