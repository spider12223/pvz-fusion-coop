using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using UnityEngine;

namespace GoldApple.BepInEx;

[HarmonyPatch(typeof(Money), "ReinforcePlant", new Type[] { typeof(Plant) })]
public static class MoneyReinforceEnchantmentGoldApplePatch
{
	private const int MONEY_COST = 10000;

	private const int ENERGY_GAIN = 50000;

	[HarmonyPrefix]
	[HarmonyPriority(800)]
	public static bool Prefix(Plant plant)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)plant == null || (int)plant.thePlantType != 4035 || !StarUpHelper.HasStarUp(plant))
		{
			return true;
		}
		try
		{
			if (Board.Instance.theMoney < 10000)
			{
				return false;
			}
			if (Board.Instance.theMoney < 10000)
			{
				return false;
			}
			Apple component = ((Component)(object)plant).GetComponent<Apple>();
			if ((UnityEngine.Object)(object)component == null)
			{
				return false;
			}
			Board instance = Board.Instance;
			instance.theMoney -= 10000;
			if (Board.Instance.theMoney < 0)
			{
				Board instance2 = Board.Instance;
				instance2.theMoney += 10000;
				return false;
			}
			plant.attributeCount += 50000;
			plant.attributeCountdown = 0f;
			((Plant)component).UpdateText();
			if (plant.shoot != null)
			{
				global::MengxiLib.MelonLoader.ParticleBridge.SpawnLegacy(69, plant.shoot.position, plant.thePlantRow, true);
			}
			GameAPP.PlaySound(66, 0.5f, 1f);
			if (Core.EnchantmentShieldPrefab != null)
			{
				PlantTakeDamagePatch.AddEnchantmentShieldEffect(plant);
			}
			StarUpHelper.ApplyStarUpTo3x3Range(plant);
			return false;
		}
		catch (Exception ex)
		{
			Debug.LogError("GoldApple MoneyReinforceEnchantmentGoldApplePatch: 错误: " + ex.Message);
			return false;
		}
	}
}
