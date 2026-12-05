using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;
using UnityEngine.Rendering;

namespace GoldApple.BepInEx;

[HarmonyPatch(typeof(Plant), "TakeDamage")]
public static class PlantTakeDamagePatch
{
	internal static bool isProcessingDamage = false;

	internal static HashSet<IntPtr> processingPlants = new HashSet<IntPtr>();

	private static Dictionary<IntPtr, GameObject> plantShieldEffects = new Dictionary<IntPtr, GameObject>();

	public static Dictionary<IntPtr, (float, int)> plantDamagePerSecond = new Dictionary<IntPtr, (float, int)>();

	private const int DAMAGE_CAP_PER_SECOND = 10000;

	public static void AddShieldEffect(Plant plant)
	{
		if ((UnityEngine.Object)(object)plant == null || Core.ShieldPrefab == null)
		{
			return;
		}
		try
		{
			IntPtr pointer = ((Il2CppObjectBase)(object)plant).Pointer;
			if (plantShieldEffects.ContainsKey(pointer))
			{
				GameObject gameObject = plantShieldEffects[pointer];
				if (gameObject != null && gameObject.activeSelf)
				{
					return;
				}
				plantShieldEffects.Remove(pointer);
			}
			Vector3 position = ((((Entity)plant).axis != null) ? ((Entity)plant).axis.position : ((Component)(object)plant).transform.position);
			position.y += 0.5f;
			GameObject gameObject2 = UnityEngine.Object.Instantiate(Core.ShieldPrefab, position, Quaternion.identity, ((Component)(object)plant).transform);
			if (!(gameObject2 != null))
			{
				return;
			}
			gameObject2.transform.SetParent(((Component)(object)plant).transform, worldPositionStays: false);
			gameObject2.transform.localScale = new Vector3(0.5f, 0.5f, 1f);
			SortingGroup component = ((Component)(object)plant).GetComponent<SortingGroup>();
			if (component != null)
			{
				SortingGroup sortingGroup = gameObject2.GetComponent<SortingGroup>();
				if (sortingGroup == null)
				{
					sortingGroup = gameObject2.AddComponent<SortingGroup>();
				}
				sortingGroup.sortingLayerID = component.sortingLayerID;
				sortingGroup.sortingOrder = component.sortingOrder + 1;
			}
			plantShieldEffects[pointer] = gameObject2;
		}
		catch
		{
		}
	}

	public static void AddEnchantmentShieldEffect(Plant plant)
	{
		if ((UnityEngine.Object)(object)plant == null || Core.EnchantmentShieldPrefab == null)
		{
			return;
		}
		try
		{
			IntPtr pointer = ((Il2CppObjectBase)(object)plant).Pointer;
			if (plantShieldEffects.ContainsKey(pointer))
			{
				GameObject gameObject = plantShieldEffects[pointer];
				if (gameObject != null && gameObject.activeSelf)
				{
					return;
				}
				plantShieldEffects.Remove(pointer);
			}
			Vector3 position = ((((Entity)plant).axis != null) ? ((Entity)plant).axis.position : ((Component)(object)plant).transform.position);
			position.y += 0.5f;
			GameObject gameObject2 = UnityEngine.Object.Instantiate(Core.EnchantmentShieldPrefab, position, Quaternion.identity, ((Component)(object)plant).transform);
			if (!(gameObject2 != null))
			{
				return;
			}
			gameObject2.transform.SetParent(((Component)(object)plant).transform, worldPositionStays: false);
			gameObject2.transform.localScale = new Vector3(0.5f, 0.5f, 1f);
			SortingGroup component = ((Component)(object)plant).GetComponent<SortingGroup>();
			if (component != null)
			{
				SortingGroup sortingGroup = gameObject2.GetComponent<SortingGroup>();
				if (sortingGroup == null)
				{
					sortingGroup = gameObject2.AddComponent<SortingGroup>();
				}
				sortingGroup.sortingLayerID = component.sortingLayerID;
				sortingGroup.sortingOrder = component.sortingOrder + 1;
			}
			plantShieldEffects[pointer] = gameObject2;
		}
		catch
		{
		}
	}

	private static void CleanupDestroyedShields()
	{
		List<IntPtr> list = new List<IntPtr>();
		foreach (KeyValuePair<IntPtr, GameObject> plantShieldEffect in plantShieldEffects)
		{
			if (plantShieldEffect.Value == null || !plantShieldEffect.Value.activeSelf)
			{
				list.Add(plantShieldEffect.Key);
			}
		}
		foreach (IntPtr item in list)
		{
			plantShieldEffects.Remove(item);
			if (plantDamagePerSecond.ContainsKey(item))
			{
				plantDamagePerSecond.Remove(item);
			}
		}
		float time = Time.time;
		List<IntPtr> list2 = new List<IntPtr>();
		foreach (KeyValuePair<IntPtr, (float, int)> item2 in plantDamagePerSecond)
		{
			if (time - item2.Value.Item1 > 2f)
			{
				list2.Add(item2.Key);
			}
		}
		foreach (IntPtr item3 in list2)
		{
			plantDamagePerSecond.Remove(item3);
		}
	}

	public static bool ApplyDamageCapPerSecond(Plant plant, ref int damage)
	{
		if ((UnityEngine.Object)(object)plant == null)
		{
			return true;
		}
		IntPtr pointer = ((Il2CppObjectBase)(object)plant).Pointer;
		float time = Time.time;
		int num = Mathf.FloorToInt(time);
		if (!plantDamagePerSecond.ContainsKey(pointer))
		{
			plantDamagePerSecond[pointer] = (time, 0);
		}
		else if (Mathf.FloorToInt(plantDamagePerSecond[pointer].Item1) != num)
		{
			plantDamagePerSecond[pointer] = (time, 0);
		}
		(float, int) tuple = plantDamagePerSecond[pointer];
		int item = tuple.Item2;
		int num2 = item + damage;
		if (num2 > 10000)
		{
			int num3 = 10000 - item;
			if (num3 <= 0)
			{
				damage = 0;
				return false;
			}
			damage = num3;
			plantDamagePerSecond[pointer] = (tuple.Item1, 10000);
		}
		else
		{
			plantDamagePerSecond[pointer] = (tuple.Item1, num2);
		}
		return true;
	}

	[HarmonyPrefix]
	public static bool Prefix(Plant __instance, ref int damage, DamageType damageType)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Invalid comparison between Unknown and I4
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Invalid comparison between Unknown and I4
		try
		{
			if (isProcessingDamage)
			{
				return true;
			}
			IntPtr pointer = ((Il2CppObjectBase)(object)__instance).Pointer;
			if (processingPlants.Contains(pointer))
			{
				return true;
			}
			if ((int)__instance.thePlantType == 4035)
			{
				if (!ApplyDamageCapPerSecond(__instance, ref damage) || damage <= 0)
				{
					return false;
				}
				AddShieldEffect(__instance);
				return true;
			}
			if ((int)__instance.thePlantType == 4035 && StarUpHelper.HasStarUp(__instance))
			{
				if (!ApplyDamageCapPerSecond(__instance, ref damage) || damage <= 0)
				{
					return false;
				}
				AddEnchantmentShieldEffect(__instance);
				return true;
			}
			Plant val = PlantHelper.FindGoldAppleIn3x3Range(__instance);
			if ((UnityEngine.Object)(object)val != null && (UnityEngine.Object)(object)val != (UnityEngine.Object)(object)__instance && val.thePlantHealth > 0 && !val.isCrashed)
			{
				IntPtr pointer2 = ((Il2CppObjectBase)(object)val).Pointer;
				if (processingPlants.Contains(pointer2))
				{
					return true;
				}
				Apple component = ((Component)(object)val).GetComponent<Apple>();
				if ((UnityEngine.Object)(object)component == null)
				{
					return true;
				}
				int attributeCount = val.attributeCount;
				if (attributeCount > 0)
				{
					int damage2 = damage;
					int num;
					if (!ApplyDamageCapPerSecond(val, ref damage2) || damage2 <= 0)
					{
						damage2 = 0;
						num = 0;
					}
					else
					{
						damage2 = Mathf.Min(damage2, attributeCount);
						num = damage2;
						if (num < damage2)
						{
							IntPtr pointer3 = ((Il2CppObjectBase)(object)val).Pointer;
							if (plantDamagePerSecond.ContainsKey(pointer3))
							{
								(float, int) tuple = plantDamagePerSecond[pointer3];
								int item = tuple.Item2 - damage2 + num;
								plantDamagePerSecond[pointer3] = (tuple.Item1, item);
							}
						}
					}
					int attributeCount2 = attributeCount - num;
					damage = 0;
					val.attributeCount = attributeCount2;
					val.attributeCountdown = 0f;
					((Plant)component).UpdateText();
					AddShieldEffect(__instance);
					if (UnityEngine.Random.Range(0, 100) < 5)
					{
						CleanupDestroyedShields();
					}
					isProcessingDamage = true;
					processingPlants.Add(pointer2);
					try
					{
						if (damage <= 0)
						{
							return false;
						}
						return true;
					}
					finally
					{
						isProcessingDamage = false;
						processingPlants.Remove(pointer2);
					}
				}
			}
			return true;
		}
		catch
		{
			return true;
		}
	}
}
