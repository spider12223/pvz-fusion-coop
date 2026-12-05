using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace MultiplyObsidianNut.BepInEx;

[HarmonyPatch]
public static class CurseImmunityPatch
{
	private static FieldInfo _cachedCursedPlantsField = null;

	private static float _curseClearTimer = 0f;

	private const float _curseClearInterval = 1f;

	private static Dictionary<Plant, SpriteRenderer[]> _cachedSpriteRenderers = new Dictionary<Plant, SpriteRenderer[]>();

	private static bool ShouldImmuneCurse()
	{
		try
		{
			return (UnityEngine.Object)(object)Board.Instance != null && Board.Instance.ObjectExist<MultiplyObsidianNut>();
		}
		catch (Exception ex)
		{
			Debug.LogError("MultiplyObsidianNut CurseImmunityPatch: 检查诅咒免疫状态时发生错误: " + ex.Message);
			return false;
		}
	}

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
		try
		{
			if ((int)effectType != 103 || (UnityEngine.Object)(object)plant == null)
			{
				return true;
			}
			if (!ShouldImmuneCurse())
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

	[HarmonyPatch(typeof(Zombie), "TakeDamage")]
	[HarmonyPrefix]
	public static bool ZombieTakeDamagePrefix(Zombie __instance, DamageType theDamageType, ref int theDamage, bool fix)
	{
		try
		{
			if (ShouldImmuneCurse())
			{
				if (_cachedCursedPlantsField == null)
				{
					_cachedCursedPlantsField = typeof(Zombie).GetField("cursedPlants", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				}
				if (_cachedCursedPlantsField != null && _cachedCursedPlantsField.GetValue(__instance) is List<Plant> { Count: >0 } list)
				{
					list.Clear();
				}
			}
			return true;
		}
		catch (Exception ex)
		{
			Debug.LogError("MultiplyObsidianNut ZombieTakeDamagePrefix: 错误 - " + ex.Message);
			return true;
		}
	}

	[HarmonyPatch(typeof(Board), "Update")]
	[HarmonyPostfix]
	public static void BoardUpdatePostfix()
	{
		try
		{
			if (_curseClearTimer >= 1f)
			{
				_curseClearTimer = 0f;
				if (!ShouldImmuneCurse() || !((UnityEngine.Object)(object)Board.Instance != null))
				{
					return;
				}
				Il2CppArrayBase<Plant> componentsInChildren = ((Component)(object)Board.Instance).GetComponentsInChildren<Plant>();
				int length = componentsInChildren.Length;
				for (int i = 0; i < length; i++)
				{
					Plant val = componentsInChildren[i];
					if ((UnityEngine.Object)(object)val != null && val.thePlantHealth > 0)
					{
						ClearPlantCurseVisual(val);
					}
				}
			}
			else
			{
				_curseClearTimer += Time.deltaTime;
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("MultiplyObsidianNut BoardUpdatePostfix: 错误 - " + ex.Message);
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
			if (!_cachedSpriteRenderers.TryGetValue(plant, out var value) || value == null)
			{
				value = ((Component)(object)plant).GetComponentsInChildren<SpriteRenderer>();
				if (value == null)
				{
					return;
				}
				_cachedSpriteRenderers[plant] = value;
			}
			if (value == null)
			{
				return;
			}
			int num = value.Length;
			for (int i = 0; i < num; i++)
			{
				SpriteRenderer spriteRenderer = value[i];
				if (spriteRenderer != null && spriteRenderer.material != null)
				{
					spriteRenderer.color = Color.white;
					Material material = spriteRenderer.material;
					if (material.shader != null)
					{
						material.HasProperty("_Color");
					}
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("MultiplyObsidianNut ClearPlantCurseVisual: 错误 - " + ex.Message);
			_cachedSpriteRenderers.Remove(plant);
		}
	}

	private static void ClearPlantCache(Plant plant)
	{
		if ((UnityEngine.Object)(object)plant != null)
		{
			_cachedSpriteRenderers.Remove(plant);
		}
	}
}
