using Il2Cpp;
using MelonLoader;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace MengxiLib.MelonLoader.Patch;

[HarmonyPatch(typeof(ZombieDataManager))]
public static class ZombieDataPatch
{
	[HarmonyPatch("LoadData")]
	[HarmonyPostfix]
	public static void InitZombieData()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		foreach (KeyValuePair<ZombieType, (GameObject, Sprite, ZombieDataManager.ZombieData)> customZombie in CustomCore.CustomZombies)
		{
			ZombieDataManager.zombieDataDic[customZombie.Key] = customZombie.Value.Item3;
		}
	}
}
