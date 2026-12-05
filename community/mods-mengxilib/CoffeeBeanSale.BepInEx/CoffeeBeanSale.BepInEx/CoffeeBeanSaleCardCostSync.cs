using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;

namespace CoffeeBeanSale.BepInEx;

internal static class CoffeeBeanSaleCardCostSync
{
	internal static PlantType ResolveCardPlantType(CardUI c)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)c == null)
		{
			return (PlantType)0;
		}
		if (c.theSeedType != 0)
		{
			return (PlantType)c.theSeedType;
		}
		return c.thePlantType;
	}

	internal static void ReapplyDiscountToCard(CardUI c)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if (!((UnityEngine.Object)(object)c == null))
		{
			PlantType val = ResolveCardPlantType(c);
			int discount = CoffeeBeanSaleSunDiscount.GetDiscount(val);
			if (discount > 0)
			{
				int theSeedCost = c.theSeedCost;
				c.theSeedCost = theSeedCost - discount;
				ReapplyCdReductionToCard(c, val);
			}
		}
	}

	internal static void ReapplyCdReductionToCard(CardUI c, PlantType pt)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)c == null || CoffeeBeanSaleSunDiscount.GetDiscount(pt) <= 0)
		{
			return;
		}
		float num = 10f;
		if (num <= 0f)
		{
			return;
		}
		float fullCD = c.fullCD;
		float num2;
		if (CoffeeBeanSaleSunDiscount.TryGetPromoTargetFullCd(pt, out var targetFullCd))
		{
			num2 = targetFullCd;
		}
		else
		{
			num2 = Mathf.Max(0f, fullCD - num);
			CoffeeBeanSaleSunDiscount.SetPromoTargetFullCd(pt, num2);
		}
		if (Mathf.Abs(num2 - fullCD) < 0.0001f)
		{
			c.fullCD = num2;
			return;
		}
		c.fullCD = num2;
		if (fullCD > 0.0001f)
		{
			c.CD = Mathf.Clamp(c.CD * (num2 / fullCD), 0f, num2);
		}
		else
		{
			c.CD = Mathf.Min(num2, Mathf.Max(0f, c.CD));
		}
	}

	internal static void ReapplyDiscountToAllCardsOfType(PlantType targetType)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			Il2CppArrayBase<CardUI> il2CppArrayBase = UnityEngine.Object.FindObjectsOfType<CardUI>();
			if (il2CppArrayBase == null)
			{
				return;
			}
			for (int i = 0; i < il2CppArrayBase.Length; i++)
			{
				CardUI val = il2CppArrayBase[i];
				if (!((UnityEngine.Object)(object)val == null) && ResolveCardPlantType(val) == targetType)
				{
					ReapplyDiscountToCard(val);
				}
			}
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLogger = Core.PluginLogger;
			if (pluginLogger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(27, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[CoffeeBeanSale] 同步卡面阳光/冷却：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}
}
