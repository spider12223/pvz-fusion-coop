using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;

namespace MultiplyObsidianNut.BepInEx;

public static class PickaxeProtectionPatch
{
	[HarmonyPatch(typeof(Pickaxe_a), "ZombieUpdate")]
	public class Pickaxe_aZombieUpdatePatch
	{
		[HarmonyPrefix]
		public static bool Prefix(Pickaxe_a __instance)
		{
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Invalid comparison between Unknown and I4
			try
			{
				if ((((UnityEngine.Object)(object)__instance != null) ? ((Zombie)__instance).theAttackTarget : null) != null)
				{
					Plant val = ((Il2CppObjectBase)(object)((Zombie)__instance).theAttackTarget).TryCast<Plant>();
					if ((UnityEngine.Object)(object)val != null)
					{
						if ((int)val.thePlantType == MultiplyObsidianNut.PlantID)
						{
							return false;
						}
						if (MultiplyObsidianNut.Buff2 != -1 && GetCachedBuff2Active())
						{
							return false;
						}
					}
				}
			}
			catch (Exception ex)
			{
				Debug.LogError("MultiplyObsidianNut Pickaxe_aZombieUpdatePatch: 错误 - " + ex.Message + "\n" + ex.StackTrace);
			}
			return true;
		}
	}

	[HarmonyPatch(typeof(PickaxeZombie), "ZombieUpdate")]
	public class PickaxeZombieZombieUpdatePatch
	{
		[HarmonyPrefix]
		public static bool Prefix(PickaxeZombie __instance)
		{
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Invalid comparison between Unknown and I4
			try
			{
				if ((((UnityEngine.Object)(object)__instance != null) ? ((Zombie)__instance).theAttackTarget : null) != null)
				{
					Plant val = ((Il2CppObjectBase)(object)((Zombie)__instance).theAttackTarget).TryCast<Plant>();
					if ((UnityEngine.Object)(object)val != null)
					{
						if ((int)val.thePlantType == MultiplyObsidianNut.PlantID)
						{
							return false;
						}
						if (MultiplyObsidianNut.Buff2 != -1 && GetCachedBuff2Active())
						{
							return false;
						}
					}
				}
			}
			catch (Exception ex)
			{
				Debug.LogError("MultiplyObsidianNut PickaxeZombieZombieUpdatePatch: 错误 - " + ex.Message + "\n" + ex.StackTrace);
			}
			return true;
		}
	}

	[HarmonyPatch(typeof(HypnoJalapenoPickaxeZombie), "ZombieUpdate")]
	public class HypnoJalapenoPickaxeZombieZombieUpdatePatch
	{
		[HarmonyPrefix]
		public static bool Prefix(HypnoJalapenoPickaxeZombie __instance)
		{
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Invalid comparison between Unknown and I4
			try
			{
				if ((((UnityEngine.Object)(object)__instance != null) ? ((Zombie)__instance).theAttackTarget : null) != null)
				{
					Plant val = ((Il2CppObjectBase)(object)((Zombie)__instance).theAttackTarget).TryCast<Plant>();
					if ((UnityEngine.Object)(object)val != null)
					{
						if ((int)val.thePlantType == MultiplyObsidianNut.PlantID)
						{
							return false;
						}
						if (MultiplyObsidianNut.Buff2 != -1 && GetCachedBuff2Active())
						{
							return false;
						}
					}
				}
			}
			catch (Exception ex)
			{
				Debug.LogError("MultiplyObsidianNut HypnoJalapenoPickaxeZombieZombieUpdatePatch: 错误 - " + ex.Message + "\n" + ex.StackTrace);
			}
			return true;
		}
	}

	private static bool cachedBuff2Active;

	private static bool cachedHasPlant;

	private static float cacheInvalidationTimer;

	private const float CACHE_INVALIDATION_INTERVAL = 0.3f;

	private static bool GetCachedBuff2Active()
	{
		cacheInvalidationTimer += Time.deltaTime;
		if (cacheInvalidationTimer >= 0.3f)
		{
			cacheInvalidationTimer = 0f;
			UpdateCache();
		}
		return cachedBuff2Active;
	}

	private static void UpdateCache()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Invalid comparison between Unknown and I4
		TravelMgrPatch.EnsureBuffIdsResolved();
		try
		{
			cachedHasPlant = false;
			cachedBuff2Active = false;
			if (MultiplyObsidianNut.Buff2 == -1)
			{
				return;
			}
			if ((UnityEngine.Object)(object)Board.Instance != null)
			{
				Il2CppArrayBase<Plant> componentsInChildren = ((Component)(object)Board.Instance).GetComponentsInChildren<Plant>();
				int length = componentsInChildren.Length;
				for (int i = 0; i < length; i++)
				{
					Plant val = componentsInChildren[i];
					if ((UnityEngine.Object)(object)val != null && (int)val.thePlantType == MultiplyObsidianNut.PlantID && val.thePlantHealth > 0)
					{
						cachedHasPlant = true;
						break;
					}
				}
			}
			if (cachedHasPlant)
			{
				cachedBuff2Active = Lawnf.TravelAdvanced((AdvBuff)MultiplyObsidianNut.Buff2);
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("MultiplyObsidianNut: 更新Buff2状态缓存时发生错误: " + ex.Message);
			cachedBuff2Active = false;
			cachedHasPlant = false;
		}
	}
}
