using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using UnityEngine;

namespace Emerald.BepInEx;

internal static class EmeraldGameplay
{
	internal const int EnergyCap = 100;

	internal const int SunCostClick = 5000;

	internal const int SunGateExclusive = 5000;

	internal const int MoneyGainBaseClick = 2500;

	internal const int MoneyCostSkill = 5000;

	internal const int SunGainBaseSkill = 10000;

	internal const int MitigateMoneyChunk = 1000;

	internal const int MitigateSunChunk = 1000;

	internal static int ApplyEnergyTick(Plant plant, Apple apple, out bool droppedMimic)
	{
		droppedMimic = false;
		int num = Mathf.Clamp(plant.attributeCount, 0, 100) + 1;
		int result = Mathf.Min(num, 100);
		if (num >= 100)
		{
			plant.attributeCount = 0;
			droppedMimic = true;
			TryDropMimic(plant);
		}
		else
		{
			plant.attributeCount = num;
		}
		plant.attributeCountdown = 0f;
		try
		{
			if ((UnityEngine.Object)(object)apple != null)
			{
				((Plant)apple).UpdateText();
			}
		}
		catch
		{
		}
		return result;
	}

	internal static int BonusAmount(int baseAmount, int multTier)
	{
		float num = 1f + (float)multTier * 0.05f;
		return Mathf.RoundToInt((float)baseAmount * num);
	}

	internal static void TrySunClickExchange(Plant plant, Apple apple)
	{
		Board board = ((Entity)plant).board;
		if (!((UnityEngine.Object)(object)board == null))
		{
			if (board.theSun <= 5000)
			{
				TryShowText("Sun must be over 5000 to use click exchange");
				return;
			}
			if (board.theSun < 5000)
			{
				TryShowText($"Not enough sun (need {5000})");
				return;
			}
			int multTier = ApplyEnergyTick(plant, apple, out var _);
			board.UseSun(5000f);
			int num = BonusAmount(2500, multTier);
			board.GetMoney((float)num);
			PlayFx(plant);
			TryShowText($"Gained money {num}");
		}
	}

	internal static bool TryMoneySkillExchange(Plant plant, Apple apple)
	{
		Board val = Board.Instance ?? ((Entity)plant).board;
		if ((UnityEngine.Object)(object)val == null)
		{
			return false;
		}
		if (val.theMoney < 5000)
		{
			TryShowText($"Not enough money (need {5000})");
			return false;
		}
		int multTier = ApplyEnergyTick(plant, apple, out var _);
		val.theMoney -= 5000;
		int num = BonusAmount(10000, multTier);
		val.GetSun((float)num, true);
		PlayFx(plant);
		TryShowText($"Gained sun {num}");
		return true;
	}

	internal static bool TryMitigateIncomingDamage(Plant plant, ref int damage)
	{
		if (damage <= 0)
		{
			return false;
		}
		Board val = ((Entity)plant).board ?? Board.Instance;
		if ((UnityEngine.Object)(object)val == null)
		{
			return false;
		}
		Apple component = ((Component)(object)plant).GetComponent<Apple>();
		if (plant.attributeCount >= 1)
		{
			int attributeCount = plant.attributeCount;
			plant.attributeCount = attributeCount - 1;
			plant.attributeCountdown = 0f;
			try
			{
				if ((UnityEngine.Object)(object)component != null)
				{
					((Plant)component).UpdateText();
				}
			}
			catch
			{
			}
			damage = 0;
			return true;
		}
		if (val.theMoney >= 1000)
		{
			val.UseMoney(1000);
			damage = 0;
			return true;
		}
		if (val.theSun >= 1000)
		{
			val.UseSun(1000f);
			damage = 0;
			return true;
		}
		return false;
	}

	private static void TryDropMimic(Plant plant)
	{
		try
		{
			Lawnf.SetDroppedCard((Vector2)((((Entity)plant).axis != null) ? ((Entity)plant).axis.position : ((Component)(object)plant).transform.position), (PlantType)245, 0);
		}
		catch (Exception ex)
		{
			ManualLogSource logger = Core.Logger;
			if (logger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(20, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[Emerald] 掉落模仿者卡片失败：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				logger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}

	private static void PlayFx(Plant plant)
	{
		try
		{
			if (plant.shoot != null)
			{
				global::MengxiLib.MelonLoader.ParticleBridge.SpawnLegacy(69, plant.shoot.position, plant.thePlantRow, true);
			}
			GameAPP.PlaySound(66, 0.65f, 1f);
		}
		catch
		{
		}
	}

	private static void TryShowText(string msg)
	{
	}
}
