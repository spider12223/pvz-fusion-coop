using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace CherryTallNut;

[HarmonyPatch(typeof(BombCherry), "ZombieExplode", new Type[]
{
	typeof(Vector2),
	typeof(float)
})]
public static class BombCherry_ZombieExplode_Patch
{
	[HarmonyPrefix]
	private static void Prefix(BombCherry __instance, Vector2 explosionPosition, float explosionRadius)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		try
		{
			if (__instance == null || (int)__instance.fromType != CherryTallNut.PlantID)
			{
				return;
			}
			int num = 0;
			try
			{
				List<Zombie> allZombies = Lawnf.GetAllZombies(false);
				if (allZombies != null)
				{
					foreach (Zombie item in allZombies)
					{
						if (!((UnityEngine.Object)(object)item == null) && item.Alive && !item.beforeDying)
						{
							num++;
						}
					}
				}
			}
			catch
			{
			}
			int num2 = num * 10;
			if (num2 > 340)
			{
				num2 = 340;
			}
			if (num2 <= 0)
			{
				num2 = 10;
			}
			__instance.damageToZombie = num2;
		}
		catch
		{
		}
	}
}
