using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppTMPro;
using UnityEngine;

namespace HolographicCard.BepInEx;

internal static class HolographicCardCardCostSync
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

	internal static bool TryGetBaseCardStats(PlantType pt, out int baseSun, out float baseFullCd)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		baseSun = 0;
		baseFullCd = 0f;
		if (HolographicCardField.IsOurCardType(pt))
		{
			baseSun = 200;
			baseFullCd = 100f;
			return true;
		}
		try
		{
			PlantDataManager.PlantData plantData = PlantDataManager.GetPlantData(pt);
			if (plantData == null)
			{
				return false;
			}
			baseSun = plantData.cost;
			baseFullCd = plantData.cd;
			return true;
		}
		catch
		{
			return false;
		}
	}

	internal static void RefreshAllCards()
	{
		try
		{
			int holographicCountOnField = HolographicCardField.CountOnField();
			Il2CppArrayBase<CardUI> il2CppArrayBase = UnityEngine.Object.FindObjectsOfType<CardUI>();
			if (il2CppArrayBase != null)
			{
				for (int i = 0; i < il2CppArrayBase.Length; i++)
				{
					ApplyAuraToCard(il2CppArrayBase[i], holographicCountOnField);
				}
			}
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLogger = Core.PluginLogger;
			if (pluginLogger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(35, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[HolographicCard] RefreshAllCards: ");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}

	internal static void ApplyAuraToCard(CardUI c, int holographicCountOnField)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		if (!((UnityEngine.Object)(object)c == null) && (c.theSeedCost != 0 || !(c.fullCD <= 0.0001f)))
		{
			PlantType val = ResolveCardPlantType(c);
			int baseSun;
			float baseFullCd;
			if (HolographicCardField.IsOurCardType(val))
			{
				c.theSeedCost = HolographicCardField.GetDynamicPlantCost(holographicCountOnField);
				c.fullCD = 100f;
				SyncCostText(c, c.theSeedCost);
			}
			else if (TryGetBaseCardStats(val, out baseSun, out baseFullCd))
			{
				int num = holographicCountOnField * 25;
				c.theSeedCost = baseSun - num;
				SyncCostText(c, c.theSeedCost);
				ApplyCdReductionToCard(c, baseFullCd, holographicCountOnField);
			}
		}
	}

	private static void SyncCostText(CardUI c, int newCost)
	{
		try
		{
			TextMeshProUGUI[] array = ((Component)(object)c).GetComponentsInChildren<TextMeshProUGUI>(true);
			for (int i = 0; i < array.Length; i++)
			{
				string text = ((TMP_Text)array[i]).text;
				if (!string.IsNullOrEmpty(text) && int.TryParse(text.Trim(), out var _))
				{
					((TMP_Text)array[i]).text = newCost.ToString();
				}
			}
		}
		catch
		{
		}
	}

	private static void ApplyCdReductionToCard(CardUI c, float baseFullCd, int holographicCountOnField)
	{
		float num = (float)holographicCountOnField * 5f;
		float num2 = ((num > 0f) ? Mathf.Max(0f, baseFullCd - num) : baseFullCd);
		float fullCD = c.fullCD;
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
}
