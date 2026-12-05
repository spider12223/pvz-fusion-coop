using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace ChaosDoom.BepInEx;

[HarmonyPatch]
public static class ChaosDoomPatches
{
	[HarmonyPatch(typeof(TypeMgr), "UncrashablePlant")]
	public static class TypeMgrUncrashablePlantPatch
	{
		[HarmonyPrefix]
		public static bool Prefix(ref Plant plant, ref bool __result)
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Invalid comparison between Unknown and I4
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Invalid comparison between Unknown and I4
			try
			{
				if ((UnityEngine.Object)(object)plant != null && ((int)plant.thePlantType == 1733 || (int)plant.thePlantType == 1734))
				{
					__result = true;
					return false;
				}
			}
			catch (Exception ex)
			{
				Debug.LogError("[ChaosDoom] TypeMgrUncrashablePlantPatch错误: " + ex.Message);
			}
			return true;
		}
	}

	[HarmonyPatch(typeof(Plant), "Crashed")]
	public static class PlantCrashedPatch
	{
		[HarmonyPrefix]
		public static bool Prefix(Plant __instance, int level, int soundID, Zombie zombie)
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Invalid comparison between Unknown and I4
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Invalid comparison between Unknown and I4
			try
			{
				if ((UnityEngine.Object)(object)__instance == null || __instance.isCrashed)
				{
					return true;
				}
				if (((int)__instance.thePlantType == 1733 || (int)__instance.thePlantType == 1734) && (UnityEngine.Object)(object)zombie != null)
				{
					try
					{
						zombie.KnockBack(2f, (Zombie.KnockBackReason)2);
					}
					catch
					{
					}
					return false;
				}
			}
			catch (Exception ex)
			{
				Debug.LogError("[ChaosDoom] PlantCrashedPatch错误: " + ex.Message);
			}
			return true;
		}
	}

	[HarmonyPatch(typeof(UltimateFootballZombie), "AttackEffect")]
	public static class UltimateFootballZombieAttackEffectPatch
	{
		[HarmonyPrefix]
		public static bool Prefix(UltimateFootballZombie __instance, Plant plant)
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Invalid comparison between Unknown and I4
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Invalid comparison between Unknown and I4
			try
			{
				if ((UnityEngine.Object)(object)plant != null && ((int)plant.thePlantType == 1733 || (int)plant.thePlantType == 1734))
				{
					return false;
				}
			}
			catch (Exception ex)
			{
				Debug.LogError("[ChaosDoom] UltimateFootballZombieAttackEffectPatch错误: " + ex.Message);
			}
			return true;
		}
	}

	private const int PLANT_ID = 1733;

	private const int THEFT_FIRE_DOOM_ID = 1734;

	private const int DAMAGE_LIMIT = 12;

	private static bool isProcessingDamage;

	private static Plant cachedChaosDoomPlant;

	private static float lastCacheCheckTime;

	private const float CACHE_INVALIDATION_INTERVAL = 0.2f;

	private static bool? cachedBuffState;

	private static float lastBuffCheckTime;

	private const float BUFF_CACHE_INTERVAL = 0.5f;

	private static int? cachedBuffId;

	[HarmonyPatch(typeof(Plant), "TakeDamage")]
	[HarmonyPrefix]
	public static bool PlantTakeDamage_Prefix(Plant __instance, ref int damage, DamageType damageType)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Invalid comparison between Unknown and I4
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Expected I4, but got Unknown
		try
		{
			if (isProcessingDamage)
			{
				return true;
			}
			if ((int)__instance.thePlantType == 1733)
			{
				ChaosDoomComponent component = ((Component)(object)__instance).gameObject.GetComponent<ChaosDoomComponent>();
				if (component != null)
				{
					int actualDamage = damage;
					if (damage > 12)
					{
						damage = 12;
					}
					component.StartDamageCounting(actualDamage, 1);
				}
				return true;
			}
			if ((int)__instance.thePlantType == 1734)
			{
				if (damage > 12)
				{
					damage = 12;
				}
				return true;
			}
			if ((UnityEngine.Object)(object)Board.Instance == null)
			{
				return true;
			}
			if (!HasNegativeWorldBuffCached())
			{
				return true;
			}
			isProcessingDamage = true;
			try
			{
				Plant val = GetCachedChaosDoomPlant();
				if ((UnityEngine.Object)(object)val == null || (UnityEngine.Object)(object)val == (UnityEngine.Object)(object)__instance || val.thePlantHealth <= 0)
				{
					return true;
				}
				ChaosDoomComponent component2 = ((Component)(object)val).gameObject.GetComponent<ChaosDoomComponent>();
				if (component2 == null)
				{
					return true;
				}
				component2.StartDamageCounting(damage, 1);
				int damage2 = ((damage > 12) ? 12 : damage);
				val.TakeDamage(damage2, (int)damageType);
				return false;
			}
			finally
			{
				isProcessingDamage = false;
			}
		}
		catch
		{
			isProcessingDamage = false;
			return true;
		}
	}

	[HarmonyPatch(typeof(GoldDoom), "SuperSkill")]
	[HarmonyPrefix]
	public static bool GoldDoomSuperSkill_Prefix(GoldDoom __instance, ref bool __result)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		try
		{
			if ((int)((Plant)__instance).thePlantType != 1733)
			{
				return true;
			}
			ChaosDoomComponent component = ((Component)(object)__instance).gameObject.GetComponent<ChaosDoomComponent>();
			if (component == null)
			{
				return true;
			}
			component.ActivateSuperSkill();
			PropertyInfo property = ((object)__instance).GetType().GetProperty("flashCountDown");
			if (property != null)
			{
				property.SetValue(__instance, 10f);
			}
			__result = true;
			return false;
		}
		catch
		{
			return true;
		}
	}

	private static Plant GetCachedChaosDoomPlant()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Invalid comparison between Unknown and I4
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Invalid comparison between Unknown and I4
		float time = Time.time;
		if (time - lastCacheCheckTime >= 0.2f || (UnityEngine.Object)(object)cachedChaosDoomPlant == null)
		{
			lastCacheCheckTime = time;
			if ((UnityEngine.Object)(object)cachedChaosDoomPlant == null || cachedChaosDoomPlant.thePlantHealth <= 0 || (int)cachedChaosDoomPlant.thePlantType != 1733 || cachedChaosDoomPlant.isCrashed)
			{
				cachedChaosDoomPlant = null;
				if ((UnityEngine.Object)(object)Board.Instance != null)
				{
					Plant[] allPlantsSafe = PlantHelper.GetAllPlantsSafe();
					if (allPlantsSafe != null)
					{
						Plant[] array = allPlantsSafe;
						foreach (Plant val in array)
						{
							if ((UnityEngine.Object)(object)val != null && (int)val.thePlantType == 1733 && val.thePlantHealth > 0 && !val.isCrashed)
							{
								cachedChaosDoomPlant = val;
								break;
							}
						}
					}
				}
			}
		}
		return cachedChaosDoomPlant;
	}

	private static bool HasNegativeWorldBuffCached()
	{
		float time = Time.time;
		if (time - lastBuffCheckTime >= 0.5f || !cachedBuffState.HasValue)
		{
			lastBuffCheckTime = time;
			cachedBuffState = HasNegativeWorldBuff();
		}
		return cachedBuffState == true;
	}

	private static int GetBuffNegativeWorldId()
	{
		if (cachedBuffId.HasValue && cachedBuffId.Value >= 0)
		{
			return cachedBuffId.Value;
		}
		try
		{
			if (CustomCore.CustomAdvancedBuffs != null)
			{
				foreach (KeyValuePair<int, (PlantType, string, Func<bool>, int)> customAdvancedBuff in CustomCore.CustomAdvancedBuffs)
				{
					if (customAdvancedBuff.Value.Item2 == "Negative Era: can take damage for all plants on the field.")
					{
						cachedBuffId = customAdvancedBuff.Key;
						return customAdvancedBuff.Key;
					}
				}
			}
			cachedBuffId = -1;
			return -1;
		}
		catch
		{
			cachedBuffId = -1;
			return -1;
		}
	}

	private static bool HasNegativeWorldBuff()
	{
		try
		{
			int buffNegativeWorldId = GetBuffNegativeWorldId();
			if (buffNegativeWorldId < 0)
			{
				return false;
			}
			try
			{
				if (Lawnf.TravelAdvanced((AdvBuff)buffNegativeWorldId))
				{
					return true;
				}
			}
			catch
			{
			}
			return false;
		}
		catch
		{
			return false;
		}
	}
}
