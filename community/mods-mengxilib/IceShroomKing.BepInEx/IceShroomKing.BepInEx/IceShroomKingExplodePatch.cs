using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;

namespace IceShroomKing.BepInEx;

[HarmonyPatch(typeof(IceShroom), "Explode")]
internal static class IceShroomKingExplodePatch
{
	[HarmonyPostfix]
	private static void Postfix(IceShroom __instance)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)__instance == null || (int)((Plant)__instance).thePlantType != 5139)
			{
				return;
			}
			Board board = ((Entity)__instance).board;
			if ((UnityEngine.Object)(object)board == null)
			{
				return;
			}
			if (board.zombieArray != null)
			{
				foreach (Zombie item in board.zombieArray)
				{
					if (!((UnityEngine.Object)(object)item == null) && item.Alive)
					{
						try
						{
							item.AddfreezeLevel(1000, 0);
						}
						catch
						{
						}
					}
				}
			}
			IceShroomKingBoardState.AccumulatedExtraCd += 25f;
			float num = IceShroomKingBoardState.CurrentFullCd();
			foreach (CardUI item2 in EnumerateSeedBankSlotCards())
			{
				if (IceShroomKingCardMatch.IsKingCard(item2))
				{
					item2.fullCD = num;
					item2.CD = 0f;
				}
				else
				{
					item2.CD = num;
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
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[IceShroomKing] Explode 补丁：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}

	private static List<CardUI> EnumerateSeedBankSlotCards()
	{
		List<CardUI> list = new List<CardUI>();
		if ((UnityEngine.Object)(object)InGameUI.Instance == null || InGameUI.Instance.SeedBank == null)
		{
			return list;
		}
		Il2CppArrayBase<CardUI> componentsInChildren = InGameUI.Instance.SeedBank.GetComponentsInChildren<CardUI>();
		if (componentsInChildren == null)
		{
			return list;
		}
		foreach (CardUI item in componentsInChildren)
		{
			if ((UnityEngine.Object)(object)item != null)
			{
				list.Add(item);
			}
		}
		return list;
	}
}
