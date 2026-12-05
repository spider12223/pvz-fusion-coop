using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace UltimateJalapenoTallNut.BepInEx;

[HarmonyPatch(typeof(BoardAction), "CreateFireLine")]
public static class BoardCreateFireLinePatch
{
	public static bool _isProcessingFireLine;

	private const float ProcessCooldownSeconds = 0.15f;

	private static float _nextProcessAllowedTime;

	[HarmonyPostfix]
	public static void Postfix(BoardAction __instance, int theFireRow, int damage, bool fromZombie, bool fix, bool shake, Il2CppSystem.Action<Zombie> action, PlantType fromType)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Invalid comparison between Unknown and I4
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Invalid comparison between Unknown and I4
		try
		{
			if (_isProcessingFireLine)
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
				int amount = 5;
				if ((int)fromType == 977)
				{
					amount = 10;
				}
				component.GetEnergyCount();
				component.AddEnergy(amount);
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
				_isProcessingFireLine = true;
				try
				{
					for (int i = 0; i < instance.rowNum; i++)
					{
						BoardEffectCompat.TryCreateFireLine(instance, i, num2, fromZombie: false, fix: false, shake: false, null, (PlantType)977);
					}
				}
				finally
				{
					_isProcessingFireLine = false;
				}
			}
		}
		catch (System.Exception ex)
		{
			Debug.LogError("[UltimateJalapenoTallNut] BoardCreateFireLinePatch错误: " + ex.Message);
			_isProcessingFireLine = false;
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
		catch (System.Exception ex)
		{
			Debug.LogError("[UltimateJalapenoTallNut] DamageAllZombies错误: " + ex.Message);
		}
	}
}
