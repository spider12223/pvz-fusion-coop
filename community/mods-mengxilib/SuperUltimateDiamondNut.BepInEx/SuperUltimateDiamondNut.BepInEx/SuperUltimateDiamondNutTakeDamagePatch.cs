using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace SuperUltimateDiamondNut.BepInEx;

[HarmonyPatch(typeof(SuperSunNut), "TakeDamage")]
public static class SuperUltimateDiamondNutTakeDamagePatch
{
	private static readonly HashSet<IntPtr> Processing = new HashSet<IntPtr>();

	[HarmonyPrefix]
	public static bool PreTakeDamage(SuperSunNut __instance, int damage, DamageType damageType)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		PlantType thePlantType = ((Plant)__instance).thePlantType;
		if ((int)thePlantType != 5126 && (int)thePlantType != 5128)
		{
			return true;
		}
		if (Processing.Contains(((Il2CppObjectBase)(object)__instance).Pointer))
		{
			return true;
		}
		Processing.Add(((Il2CppObjectBase)(object)__instance).Pointer);
		try
		{
			int num = (Lawnf.TravelAdvanced((AdvBuff)5) ? 10 : 50);
			CreateItem.Instance.SetCoin(((Plant)__instance).thePlantColumn, ((Plant)__instance).thePlantRow, 34, 0, default(Vector3), false);
			((Entity)__instance).TakeDamage(num, (IDamageMaker)null, damageType, thePlantType, false);
			((Plant)__instance).ReplaceSprite();
		}
		finally
		{
			Processing.Remove(((Il2CppObjectBase)(object)__instance).Pointer);
		}
		return false;
	}
}
