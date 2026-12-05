using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace UltimateJalapenoTallNut.BepInEx;

[HarmonyPatch(typeof(BoardAction), "CreateFreeze")]
public static class BoardCreateFreezePatch
{
	private const float ProcessCooldownSeconds = 0.15f;

	private static float _nextProcessAllowedTime;

	[HarmonyPostfix]
	public static void Postfix(BoardAction __instance, Vector2 pos, float timer)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Invalid comparison between Unknown and I4
		try
		{
			if (BoardCreateFireLinePatch._isProcessingFireLine)
			{
				return;
			}
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			if (!(realtimeSinceStartup >= _nextProcessAllowedTime))
			{
				return;
			}
			_nextProcessAllowedTime = realtimeSinceStartup + 0.15f;
			Board instance = Board.Instance;
			if ((UnityEngine.Object)(object)instance == null)
			{
				return;
			}
			List<Plant> allPlants = Lawnf.GetAllPlants();
			if (allPlants == null)
			{
				return;
			}
			foreach (Plant item in allPlants)
			{
				if ((UnityEngine.Object)(object)item == null || item.isCrashed || (int)item.thePlantType != 5111)
				{
					continue;
				}
				UltimateJalapenoTallNutComponent component = ((Component)(object)item).GetComponent<UltimateJalapenoTallNutComponent>();
				if (component == null)
				{
					continue;
				}
				component.AddEnergy(2);
				int num = component.GetEnergyCount() / 4;
				if (num <= 0)
				{
					continue;
				}
				component.ConsumeEnergy(num);
				int energyCount = component.GetEnergyCount();
				if (energyCount <= 0 || item.thePlantHealth <= 0)
				{
					continue;
				}
				int num2 = (int)((float)(energyCount * item.thePlantHealth) * 0.01f);
				if (num2 <= 0)
				{
					continue;
				}
				DamageAllZombies(instance, num2);
				BoardCreateFireLinePatch._isProcessingFireLine = true;
				try
				{
					for (int i = 0; i < instance.rowNum; i++)
					{
						BoardEffectCompat.TryCreateFireLine(instance, i, num2, fromZombie: false, fix: false, shake: false, null, (PlantType)977);
					}
				}
				finally
				{
					BoardCreateFireLinePatch._isProcessingFireLine = false;
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[UltimateJalapenoTallNut] BoardCreateFreezePatch错误: " + ex.Message);
			BoardCreateFireLinePatch._isProcessingFireLine = false;
		}
	}

	private static void DamageAllZombies(Board board, int damage)
	{
		try
		{
			if ((UnityEngine.Object)(object)board == null || board.zombieArray == null)
			{
				return;
			}
			foreach (Zombie item in board.zombieArray)
			{
				if (!((UnityEngine.Object)(object)item == null) && !item.beforeDying && !item.isMindControlled)
				{
					item.BodyTakeDamage(damage);
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[UltimateJalapenoTallNut] DamageAllZombies错误: " + ex.Message);
		}
	}
}
