using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;

namespace WildUltimateChomper.BepInEx;

[HarmonyPatch]
public static class CurseImmunityPatch
{
	[HarmonyPatch(typeof(EffectManager), "SetEffect", new Type[]
	{
		typeof(Plant),
		typeof(EffectType),
		typeof(float),
		typeof(float)
	})]
	[HarmonyPrefix]
	public static bool EffectManagerSetCursePrefix(Plant plant, EffectType effectType, ref bool __result)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Invalid comparison between Unknown and I4
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and I4
		try
		{
			if ((int)effectType != 103 || (UnityEngine.Object)(object)plant == null)
			{
				return true;
			}
			if ((int)plant.thePlantType != 5187)
			{
				return true;
			}
			__result = false;
			try
			{
				if (((Entity)plant).HasBuff((EffectType)103))
				{
					((Entity)plant).RemoveBuff((EffectType)103);
				}
			}
			catch
			{
			}
			return false;
		}
		catch
		{
			return true;
		}
	}

	[HarmonyPatch(typeof(Board), "Update")]
	[HarmonyPostfix]
	public static void BoardUpdatePostfix()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Invalid comparison between Unknown and I4
		try
		{
			if (!((UnityEngine.Object)(object)Board.Instance != null) || Lawnf.GetAllPlants() == null)
			{
				return;
			}
			foreach (Plant allPlant in Lawnf.GetAllPlants())
			{
				if ((UnityEngine.Object)(object)allPlant != null && (int)allPlant.thePlantType == 5187 && allPlant.thePlantHealth > 0)
				{
					ClearPlantCurseVisual(allPlant);
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("CurseImmunityPatch BoardUpdatePostfix: 错误 - " + ex.Message);
		}
	}

	private static void ClearPlantCurseVisual(Plant plant)
	{
		try
		{
			if ((UnityEngine.Object)(object)plant == null || ((Component)(object)plant).gameObject == null)
			{
				return;
			}
			Il2CppArrayBase<SpriteRenderer> componentsInChildren = ((Component)(object)plant).GetComponentsInChildren<SpriteRenderer>();
			if (componentsInChildren == null)
			{
				return;
			}
			foreach (SpriteRenderer item in componentsInChildren)
			{
				if (item != null && item.material != null)
				{
					item.color = Color.white;
					if (item.material.HasProperty("_Color"))
					{
						item.material.SetColor("_Color", Color.white);
					}
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("ClearPlantCurseVisual: 错误 - " + ex.Message);
		}
	}
}
