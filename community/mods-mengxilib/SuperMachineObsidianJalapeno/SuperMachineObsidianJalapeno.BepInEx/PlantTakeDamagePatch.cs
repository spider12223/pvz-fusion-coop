using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace SuperMachineObsidianJalapeno.BepInEx;

[HarmonyPatch(typeof(Plant), "TakeDamage")]
public static class PlantTakeDamagePatch
{
	private static bool _isProcessing;

	private static readonly System.Collections.Generic.HashSet<IntPtr> ProcessingSet = new System.Collections.Generic.HashSet<IntPtr>();

	[HarmonyPrefix]
	public static bool Prefix(Plant __instance, ref int damage, DamageType damageType)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between Unknown and I4
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)__instance == null || __instance.isCrashed)
		{
			return true;
		}
		if ((int)__instance.thePlantType == 5120)
		{
			if (damage > 500)
			{
				damage = 500;
			}
			return true;
		}
		if (_isProcessing)
		{
			return true;
		}
		Plant val = FindProtector();
		if ((UnityEngine.Object)(object)val == null || (UnityEngine.Object)(object)val == (UnityEngine.Object)(object)__instance || val.isCrashed || val.thePlantHealth <= 0)
		{
			return true;
		}
		if (ProcessingSet.Contains(((Il2CppObjectBase)(object)val).Pointer))
		{
			return true;
		}
		_isProcessing = true;
		ProcessingSet.Add(((Il2CppObjectBase)(object)val).Pointer);
		try
		{
			int num = ((damage > 500) ? 500 : damage);
			((Entity)val).TakeDamage(num, (IDamageMaker)null, damageType, (PlantType)5120, false);
			val.UpdateText();
		}
		finally
		{
			_isProcessing = false;
			ProcessingSet.Remove(((Il2CppObjectBase)(object)val).Pointer);
		}
		return false;
	}

	private static Plant FindProtector()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Invalid comparison between Unknown and I4
		Il2CppSystem.Collections.Generic.List<Plant> allPlants = Lawnf.GetAllPlants();
		if (allPlants == null)
		{
			return null;
		}
		foreach (Plant item in allPlants)
		{
			if (!((UnityEngine.Object)(object)item == null) && !item.isCrashed && (int)item.thePlantType == 5120)
			{
				return item;
			}
		}
		return null;
	}
}
