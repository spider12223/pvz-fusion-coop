using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;
using UnityEngine.Rendering;

namespace ZhongLi.BepInEx;

[HarmonyPatch(typeof(Plant), "TakeDamage")]
public static class PlantTakeDamagePatch
{
	[HarmonyPostfix]
	public static void Postfix(Plant __instance, int damage, DamageType damageType)
	{
		try
		{
			if ((UnityEngine.Object)(object)__instance == null)
			{
				return;
			}
			if (!ZhongLiComponent.HasZhongLiOnField())
			{
				IntPtr pointer = ((Il2CppObjectBase)(object)__instance).Pointer;
				if (ZhongLiComponent._plantShieldEffects != null && ZhongLiComponent._plantShieldEffects.ContainsKey(pointer))
				{
					GameObject gameObject = ZhongLiComponent._plantShieldEffects[pointer];
					if (gameObject != null && gameObject.activeSelf)
					{
						gameObject.SetActive(value: false);
					}
				}
			}
			else if (__instance.theShieldHealth > 0)
			{
				AddShieldEffect(__instance);
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine("[ZhongLi] TakeDamage补丁失败: " + ex.Message);
		}
	}

	private static void AddShieldEffect(Plant plant)
	{
		if ((UnityEngine.Object)(object)plant == null || Core.ZhongLiShieldPrefab == null)
		{
			return;
		}
		if (!ZhongLiComponent.HasZhongLiOnField())
		{
			IntPtr pointer = ((Il2CppObjectBase)(object)plant).Pointer;
			if (ZhongLiComponent._plantShieldEffects != null && ZhongLiComponent._plantShieldEffects.ContainsKey(pointer))
			{
				GameObject gameObject = ZhongLiComponent._plantShieldEffects[pointer];
				if (gameObject != null && gameObject.activeSelf)
				{
					gameObject.SetActive(value: false);
				}
			}
			return;
		}
		try
		{
			IntPtr pointer2 = ((Il2CppObjectBase)(object)plant).Pointer;
			if (ZhongLiComponent._plantShieldEffects != null && ZhongLiComponent._plantShieldEffects.ContainsKey(pointer2))
			{
				GameObject gameObject2 = ZhongLiComponent._plantShieldEffects[pointer2];
				if (gameObject2 != null && gameObject2.activeSelf)
				{
					return;
				}
				ZhongLiComponent._plantShieldEffects.Remove(pointer2);
			}
			Vector3 position = ((((Entity)plant).axis != null) ? ((Entity)plant).axis.position : ((Component)(object)plant).transform.position);
			position.y += 0.5f;
			GameObject gameObject3 = UnityEngine.Object.Instantiate(Core.ZhongLiShieldPrefab, position, Quaternion.identity, ((Component)(object)plant).transform);
			if (!(gameObject3 != null))
			{
				return;
			}
			gameObject3.transform.SetParent(((Component)(object)plant).transform, worldPositionStays: false);
			gameObject3.transform.localScale = new Vector3(0.85f, 0.85f, 1f);
			SortingGroup component = ((Component)(object)plant).GetComponent<SortingGroup>();
			if (component != null)
			{
				SortingGroup sortingGroup = gameObject3.GetComponent<SortingGroup>();
				if (sortingGroup == null)
				{
					sortingGroup = gameObject3.AddComponent<SortingGroup>();
				}
				sortingGroup.sortingLayerID = component.sortingLayerID;
				sortingGroup.sortingOrder = component.sortingOrder + 1;
			}
			if (ZhongLiComponent._plantShieldEffects != null)
			{
				ZhongLiComponent._plantShieldEffects[pointer2] = gameObject3;
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine("[ZhongLi] 添加护盾特效失败: " + ex.Message);
		}
	}
}
