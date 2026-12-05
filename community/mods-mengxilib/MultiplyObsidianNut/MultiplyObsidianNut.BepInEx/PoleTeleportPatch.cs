using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace MultiplyObsidianNut.BepInEx;

[HarmonyPatch]
public static class PoleTeleportPatch
{
	private static bool cachedBuff4Active = false;

	private static float cacheInvalidationTimer = 0.5f;

	private const float CACHE_INVALIDATION_INTERVAL = 0.5f;

	private static bool ShouldEnablePoleTeleport()
	{
		cacheInvalidationTimer += Time.deltaTime;
		if (cacheInvalidationTimer >= 0.5f)
		{
			cacheInvalidationTimer = 0f;
			UpdateBuff4Cache();
		}
		return cachedBuff4Active;
	}

	private static void UpdateBuff4Cache()
	{
		TravelMgrPatch.EnsureBuffIdsResolved();
		try
		{
			cachedBuff4Active = false;
			if (MultiplyObsidianNut.Buff4 != -1)
			{
				cachedBuff4Active = Lawnf.TravelAdvanced((AdvBuff)MultiplyObsidianNut.Buff4);
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("MultiplyObsidianNut PoleTeleportPatch: 更新撑杆传送状态缓存时发生错误: " + ex.Message);
			cachedBuff4Active = false;
		}
	}

	[HarmonyPatch(typeof(PolevaulterZombie), "JumpOver")]
	[HarmonyPostfix]
	public static void PolevaulterZombieJumpOverPostfix(PolevaulterZombie __instance)
	{
		try
		{
			if (!ShouldEnablePoleTeleport())
			{
				return;
			}
			int theZombieRow = ((Zombie)__instance).theZombieRow;
			float x = ((Entity)__instance).axis.position.x;
			Plant val = null;
			float num = float.MaxValue;
			List<Plant> allPlants = Lawnf.GetAllPlants();
			int count = allPlants.Count;
			for (int i = 0; i < count; i++)
			{
				Plant val2 = allPlants[i];
				if (!((UnityEngine.Object)(object)val2 != null) || val2.thePlantRow != theZombieRow)
				{
					continue;
				}
				float x2 = ((Entity)val2).axis.position.x;
				if (x2 > x)
				{
					float num2 = x2 - x;
					if (num2 < num)
					{
						num = num2;
						val = val2;
					}
				}
			}
			if ((UnityEngine.Object)(object)val != null)
			{
				Vector2 jumpPos = __instance.jumpPos2;
				jumpPos.x = ((Entity)val).axis.position.x + 9f;
				jumpPos.y = ((Entity)val).axis.position.y - 0.5f;
				((Entity)__instance).SetPosition((Vector3)jumpPos);
				Debug.Log($"MultiplyObsidianNut: 撑杆僵尸传送到植物前方9格 (行{theZombieRow}, 植物位置:{((Entity)val).axis.position.x})");
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("MultiplyObsidianNut PoleTeleportPatch: 撑杆传送补丁错误: " + ex.Message);
		}
	}
}
