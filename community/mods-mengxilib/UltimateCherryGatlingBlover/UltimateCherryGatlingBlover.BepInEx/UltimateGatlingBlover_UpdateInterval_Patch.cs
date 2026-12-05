using Il2Cpp;
using MelonLoader;
using System;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace UltimateCherryGatlingBlover.BepInEx;

[HarmonyPatch(typeof(UltimateGatlingBlover), "UpdateInterval")]
public static class UltimateGatlingBlover_UpdateInterval_Patch
{
	private static FieldInfo cachedAnimField;

	private static MethodInfo cachedSetFloatMethod;

	[HarmonyPostfix]
	public static void Postfix(UltimateGatlingBlover __instance)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		if (!((UnityEngine.Object)(object)__instance != null) || (int)((Plant)__instance).thePlantType != 1722)
		{
			return;
		}
		((Plant)__instance).thePlantAttackInterval = 0.1f;
		try
		{
			if (cachedAnimField == null)
			{
				cachedAnimField = typeof(UltimateGatlingBlover).GetField("anim", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			}
			if (!(cachedAnimField != null))
			{
				return;
			}
			object value = cachedAnimField.GetValue(__instance);
			if (value != null)
			{
				if (cachedSetFloatMethod == null)
				{
					cachedSetFloatMethod = value.GetType().GetMethod("SetFloat", new Type[2]
					{
						typeof(string),
						typeof(float)
					});
				}
				if (cachedSetFloatMethod != null)
				{
					cachedSetFloatMethod.Invoke(value, new object[2] { "shootSpeed", 10f });
				}
			}
		}
		catch
		{
		}
	}
}
