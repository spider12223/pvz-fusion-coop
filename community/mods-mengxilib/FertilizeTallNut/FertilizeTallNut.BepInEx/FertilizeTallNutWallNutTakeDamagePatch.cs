using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace FertilizeTallNut.BepInEx;

[HarmonyPatch(typeof(WallNut), "TakeDamage")]
internal static class FertilizeTallNutWallNutTakeDamagePatch
{
	private static readonly Dictionary<IntPtr, int> AccDamageByPlant = new Dictionary<IntPtr, int>();

	[HarmonyPrefix]
	public static void Prefix(WallNut __instance, ref int damage, DamageType damageType, ref int __state)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Invalid comparison between Unknown and I4
		__state = -1;
		try
		{
			if (!((UnityEngine.Object)(object)__instance == null) && !((Plant)__instance).isCrashed && (int)((Plant)__instance).thePlantType == 5144)
			{
				__state = ((Plant)__instance).thePlantHealth;
			}
		}
		catch
		{
			__state = -1;
		}
	}

	[HarmonyPostfix]
	public static void Postfix(WallNut __instance, int __state)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Invalid comparison between Unknown and I4
		try
		{
			if (__state < 0 || (UnityEngine.Object)(object)__instance == null || ((Plant)__instance).isCrashed || (int)((Plant)__instance).thePlantType != 5144)
			{
				return;
			}
			int num = __state - ((Plant)__instance).thePlantHealth;
			if (num > 0)
			{
				IntPtr pointer = ((Il2CppObjectBase)(object)__instance).Pointer;
				AccDamageByPlant.TryGetValue(pointer, out var value);
				value += num;
				int num2 = 3000;
				while (value >= num2)
				{
					value -= num2;
					Vector3 vector = ((((Component)(object)__instance).transform != null) ? ((Component)(object)__instance).transform.position : Vector3.zero);
					FertilizeDropUtil.TrySpawnAt(new Vector2(vector.x, vector.y));
				}
				AccDamageByPlant[pointer] = value;
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[FertilizeTallNut] WallNut.TakeDamage 补丁: " + ex.Message);
		}
	}

	internal static void ClearAcc(Plant plant)
	{
		if (!((UnityEngine.Object)(object)plant == null))
		{
			AccDamageByPlant.Remove(((Il2CppObjectBase)(object)plant).Pointer);
		}
	}
}
