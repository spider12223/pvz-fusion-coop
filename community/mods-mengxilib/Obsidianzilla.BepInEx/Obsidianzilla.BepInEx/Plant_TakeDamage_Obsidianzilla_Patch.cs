using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace Obsidianzilla.BepInEx;

[HarmonyPatch(typeof(Plant), "TakeDamage")]
public static class Plant_TakeDamage_Obsidianzilla_Patch
{
	[HarmonyPrefix]
	public static bool Prefix(Plant __instance, ref int damage, DamageType damageType)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Invalid comparison between Unknown and I4
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)__instance == null || damage <= 0)
		{
			return true;
		}
		if ((int)__instance.thePlantType == 5134)
		{
			damage = Math.Min(damage, 8000);
		}
		try
		{
			Board instance = Board.Instance;
			bool flag;
			if ((UnityEngine.Object)(object)instance == null)
			{
				flag = false;
			}
			else
			{
				BoardEntity boardEntity = instance.boardEntity;
				flag = ((boardEntity != null) ? boardEntity.plants : null) != null;
			}
			if (!flag)
			{
				return true;
			}
			int num = 0;
			foreach (Plant item in instance.boardEntity.plants)
			{
				if ((UnityEngine.Object)(object)item != null && (int)item.thePlantType == 5134 && item.thePlantHealth > 1)
				{
					num++;
				}
			}
			if (num == 0)
			{
				return true;
			}
			int num2 = (int)Math.Floor((float)Math.Min(damage, 8000) / (float)num);
			foreach (Plant item2 in instance.boardEntity.plants)
			{
				if ((UnityEngine.Object)(object)item2 == null || (int)item2.thePlantType != 5134 || item2.thePlantHealth <= 1)
				{
					continue;
				}
				if (num2 > 0)
				{
					item2.thePlantHealth = Mathf.Max(1, item2.thePlantHealth - num2);
					try
					{
						item2.UpdateText();
					}
					catch
					{
					}
				}
				item2.FlashOnce();
			}
			return false;
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLogger = Core.PluginLogger;
			if (pluginLogger != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(32, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[Obsidianzilla] TakeDamage 分摊异常：");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
			return true;
		}
	}
}
