using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace GoldApple.BepInEx;

[HarmonyPatch(typeof(Money), "ReinforcePlant", new Type[] { typeof(Plant) })]
public static class MoneyReinforcePlantPatch
{
	private const int MONEY_COST = 1000;

	private const int ENERGY_GAIN = 5000;

	[HarmonyPrefix]
	public static bool Prefix(Plant plant)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)plant == null || (int)plant.thePlantType != 4035)
		{
			return true;
		}
		try
		{
			if (Board.Instance.theMoney < 1000)
			{
				return false;
			}
			Apple component = ((Component)(object)plant).GetComponent<Apple>();
			if ((UnityEngine.Object)(object)component == null)
			{
				return false;
			}
			int attributeCount = plant.attributeCount + 5000;
			plant.attributeCount = attributeCount;
			plant.attributeCountdown = 0f;
			((Plant)component).UpdateText();
			Board instance = Board.Instance;
			instance.theMoney -= 1000;
			if (plant.shoot != null)
			{
				global::MengxiLib.MelonLoader.ParticleBridge.SpawnLegacy(69, plant.shoot.position, plant.thePlantRow, true);
			}
			GameAPP.PlaySound(66, 0.5f, 1f);
			PlantTakeDamagePatch.AddShieldEffect(plant);
			if (UnityEngine.Random.Range(0, 100) < 10)
			{
				try
				{
					if (!StarUpHelper.HasStarUp(plant) && StarUpHelper.ApplyStarUp(plant))
					{
						ManualLogSource logger = Core.Logger;
						if (logger != null)
						{
							bool isEnabled = true;
							BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(38, 0, ref isEnabled);
							if (isEnabled)
							{
								bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[GoldApple] ✓ 10%概率触发！金苹果获得星辉属性（附魔金苹果）");
							}
							logger.LogInfo(bepInExInfoLogInterpolatedStringHandler);
						}
						if (plant.shoot != null)
						{
							global::MengxiLib.MelonLoader.ParticleBridge.SpawnLegacy(98, plant.shoot.position, plant.thePlantRow, true);
						}
						GameAPP.PlaySound(41, 1.8f, 1f);
					}
				}
				catch (Exception ex)
				{
					Debug.LogError("[GoldApple] 给金苹果上星辉时发生错误: " + ex.Message + "\n" + ex.StackTrace);
				}
			}
			return false;
		}
		catch (Exception ex2)
		{
			Debug.LogError("GoldApple MoneyReinforcePlantPatch: 错误: " + ex2.Message);
			return false;
		}
	}
}
