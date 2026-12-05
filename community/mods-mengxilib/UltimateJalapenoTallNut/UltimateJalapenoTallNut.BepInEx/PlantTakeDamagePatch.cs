using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace UltimateJalapenoTallNut.BepInEx;

[HarmonyPatch(typeof(Plant), "TakeDamage")]
public static class PlantTakeDamagePatch
{
	private const float FireLineCooldownSeconds = 1f;

	private const float FreezeCooldownSeconds = 1f;

	private static float _nextFireLineAllowedTime;

	private static float _nextFreezeAllowedTime;

	private static bool isProcessingDamage = false;

	private static readonly System.Collections.Generic.HashSet<IntPtr> _processingPlants = new System.Collections.Generic.HashSet<IntPtr>();

	[HarmonyPrefix]
	public static bool Prefix(Plant __instance, ref int damage, DamageType damageType)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Invalid comparison between Unknown and I4
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected I4, but got Unknown
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Expected I4, but got Unknown
		try
		{
			if (isProcessingDamage || _processingPlants.Contains(((Il2CppObjectBase)(object)__instance).Pointer))
			{
				return true;
			}
			if ((UnityEngine.Object)(object)__instance == null || __instance.isCrashed)
			{
				return true;
			}
			if ((int)__instance.thePlantType == 5111)
			{
				UltimateJalapenoTallNutComponent component = ((Component)(object)__instance).GetComponent<UltimateJalapenoTallNutComponent>();
				if (component == null)
				{
					return true;
				}
				float damageReductionByEnergy = component.GetDamageReductionByEnergy();
				if (damageReductionByEnergy > 0f)
				{
					damage = (int)((float)damage * (1f - damageReductionByEnergy));
				}
				if (Core.Trait1ID >= 0 && Lawnf.TravelUltimate((UltiBuff)Core.Trait1ID) && AreAllInSameColumn())
				{
					damage = (int)((float)damage * 0.1f);
				}
				if (damage > 0)
				{
					component.AddEnergy(1);
				}
				if (damage > 100)
				{
					damage = 100;
				}
				int thePlantHealth = __instance.thePlantHealth;
				if (component.ShouldShareDamageUntilFull() || thePlantHealth <= 3000)
				{
					if (thePlantHealth <= 3000)
					{
						component.EnterShareDamageUntilFull();
					}
					if (damage > 0)
					{
						DistributeDamageToOthers(__instance, damage, (int)damageType);
						damage = 0;
					}
				}
				else if (damage > 0 && thePlantHealth - damage < 3000)
				{
					int num = thePlantHealth - 3000;
					int num2 = damage - num;
					if (num2 > 0)
					{
						DistributeDamageToOthers(__instance, num2, (int)damageType);
					}
					damage = Math.Max(0, num);
					component.EnterShareDamageUntilFull();
				}
				return true;
			}
			if (__instance.thePlantHealth - damage <= 0)
			{
				int thePlantHealth2 = __instance.thePlantHealth;
				int thePlantMaxHealth = __instance.thePlantMaxHealth;
				if (TryProtectPlantFromDeath(__instance, thePlantHealth2, thePlantMaxHealth))
				{
					return false;
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[UltimateJalapenoTallNut] PlantTakeDamagePatch错误: " + ex.Message + "\n" + ex.StackTrace);
			isProcessingDamage = false;
			_processingPlants.Clear();
		}
		return true;
	}

	[HarmonyPostfix]
	public static void Postfix(Plant __instance, int damage, DamageType damageType)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)__instance != null && (int)__instance.thePlantType == 5111 && !__instance.isCrashed && __instance.thePlantHealth > 96000)
			{
				__instance.thePlantHealth = 96000;
				__instance.UpdateText();
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[UltimateJalapenoTallNut] PlantTakeDamagePatch Postfix错误: " + ex.Message);
		}
	}

	private static void ShareDamageToOthers(Plant sourcePlant, int damage, int damageType)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Invalid comparison between Unknown and I4
		try
		{
			if (damage <= 0)
			{
				return;
			}
			Il2CppSystem.Collections.Generic.List<Plant> allPlants = Lawnf.GetAllPlants();
			if (allPlants == null)
			{
				return;
			}
			foreach (Plant item in allPlants)
			{
				if (!((UnityEngine.Object)(object)item == null) && !((UnityEngine.Object)(object)item == (UnityEngine.Object)(object)sourcePlant) && !item.isCrashed && (int)item.thePlantType == 5111 && !_processingPlants.Contains(((Il2CppObjectBase)(object)item).Pointer))
				{
					isProcessingDamage = true;
					_processingPlants.Add(((Il2CppObjectBase)(object)item).Pointer);
					try
					{
						((Entity)item).TakeDamage(damage, (IDamageMaker)null, (DamageType)damageType, (PlantType)(-1), false);
						item.UpdateText();
					}
					finally
					{
						isProcessingDamage = false;
						_processingPlants.Remove(((Il2CppObjectBase)(object)item).Pointer);
					}
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[UltimateJalapenoTallNut] ShareDamageToOthers错误: " + ex.Message);
		}
	}

	private static void DistributeDamageToOthers(Plant sourcePlant, int excessDamage, int damageType)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Invalid comparison between Unknown and I4
		try
		{
			if (excessDamage <= 0)
			{
				return;
			}
			Il2CppSystem.Collections.Generic.List<Plant> allPlants = Lawnf.GetAllPlants();
			if (allPlants == null)
			{
				return;
			}
			System.Collections.Generic.List<Plant> list = new System.Collections.Generic.List<Plant>();
			foreach (Plant item in allPlants)
			{
				if (!((UnityEngine.Object)(object)item == null) && !((UnityEngine.Object)(object)item == (UnityEngine.Object)(object)sourcePlant) && !item.isCrashed && (int)item.thePlantType == 5111)
				{
					list.Add(item);
				}
			}
			if (list.Count == 0)
			{
				return;
			}
			int num = excessDamage / list.Count;
			int num2 = excessDamage % list.Count;
			foreach (Plant item2 in list)
			{
				if (!_processingPlants.Contains(((Il2CppObjectBase)(object)item2).Pointer))
				{
					int num3 = num + ((num2 > 0) ? 1 : 0);
					if (num2 > 0)
					{
						num2--;
					}
					isProcessingDamage = true;
					_processingPlants.Add(((Il2CppObjectBase)(object)item2).Pointer);
					try
					{
						((Entity)item2).TakeDamage(num3, (IDamageMaker)null, (DamageType)damageType, (PlantType)(-1), false);
						item2.UpdateText();
					}
					finally
					{
						isProcessingDamage = false;
						_processingPlants.Remove(((Il2CppObjectBase)(object)item2).Pointer);
					}
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[UltimateJalapenoTallNut] DistributeDamageToOthers错误: " + ex.Message);
		}
	}

	private static bool AreAllInSameColumn()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Invalid comparison between Unknown and I4
		try
		{
			Il2CppSystem.Collections.Generic.List<Plant> allPlants = Lawnf.GetAllPlants();
			if (allPlants == null)
			{
				return false;
			}
			int? num = null;
			foreach (Plant item in allPlants)
			{
				if (!((UnityEngine.Object)(object)item == null) && !item.isCrashed && (int)item.thePlantType == 5111)
				{
					if (!num.HasValue)
					{
						num = item.thePlantColumn;
					}
					else if (item.thePlantColumn != num.Value)
					{
						return false;
					}
				}
			}
			return num.HasValue;
		}
		catch
		{
			return false;
		}
	}

	private static bool TryProtectPlantFromDeath(Plant targetPlant, int fatalDamage, int originalMaxHealth)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)targetPlant == null || (int)targetPlant.thePlantType == 5111)
			{
				return false;
			}
			Il2CppSystem.Collections.Generic.List<Plant> allPlants = Lawnf.GetAllPlants();
			if (allPlants == null)
			{
				return false;
			}
			int num = originalMaxHealth / 100;
			if (num <= 0)
			{
				num = 1;
			}
			foreach (Plant item in allPlants)
			{
				if ((UnityEngine.Object)(object)item == null || item.isCrashed || (int)item.thePlantType != 5111)
				{
					continue;
				}
				UltimateJalapenoTallNutComponent component = ((Component)(object)item).GetComponent<UltimateJalapenoTallNutComponent>();
				if (component == null || component.GetEnergyCount() < num || !component.ConsumeEnergy(num))
				{
					continue;
				}
				targetPlant.thePlantHealth = targetPlant.thePlantMaxHealth;
				try
				{
					targetPlant.UpdateText();
				}
				catch
				{
				}
				isProcessingDamage = true;
				_processingPlants.Add(((Il2CppObjectBase)(object)item).Pointer);
				try
				{
					((Entity)item).TakeDamage(fatalDamage, (IDamageMaker)null, (DamageType)0, (PlantType)(-1), false);
					try
					{
						item.UpdateText();
					}
					catch
					{
					}
				}
				finally
				{
					isProcessingDamage = false;
					_processingPlants.Remove(((Il2CppObjectBase)(object)item).Pointer);
				}
				TriggerProtectionEffect(item);
				return true;
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[UltimateJalapenoTallNut] 保护植物失败: " + ex.Message);
		}
		return false;
	}

	private static void TriggerProtectionEffect(Plant protector)
	{
		try
		{
			if ((UnityEngine.Object)(object)protector == null || protector.isCrashed || (UnityEngine.Object)(object)((Entity)protector).board == null)
			{
				return;
			}
			Board board = ((Entity)protector).board;
			int num = 48000;
			Il2CppSystem.Collections.Generic.List<Plant> allPlants = Lawnf.GetAllPlants();
			if (allPlants != null)
			{
				foreach (Plant item in allPlants)
				{
					if (!((UnityEngine.Object)(object)item == null) && !item.isCrashed && !((UnityEngine.Object)(object)item == (UnityEngine.Object)(object)protector))
					{
						item.Recover((float)num, (DamageType)0, true, false);
						item.UpdateText();
					}
				}
			}
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			if (realtimeSinceStartup >= _nextFireLineAllowedTime)
			{
				_nextFireLineAllowedTime = realtimeSinceStartup + 1f;
				int num2 = protector.attackDamage;
				if (num2 <= 0)
				{
					num2 = 3600;
				}
				for (int i = 0; i < board.rowNum; i++)
				{
					BoardEffectCompat.TryCreateFireLine(board, i, num2);
				}
			}
			if (((Entity)protector).axis != null && realtimeSinceStartup >= _nextFreezeAllowedTime)
			{
				_nextFreezeAllowedTime = realtimeSinceStartup + 1f;
				Vector3 position = ((Entity)protector).axis.position;
				BoardEffectCompat.TryCreateFreeze(board, new Vector2(position.x, position.y), 4f);
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[UltimateJalapenoTallNut] 触发保护效果失败: " + ex.Message);
		}
	}
}
