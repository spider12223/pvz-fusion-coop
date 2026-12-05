using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace IceSunShroom.BepInEx;

[HarmonyPatch(typeof(IceShroom), "Explode")]
internal static class IceSunShroomExplodePatch
{
	[HarmonyPostfix]
	private static void Postfix(IceShroom __instance)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)__instance == null || (int)((Plant)__instance).thePlantType != 5140)
			{
				return;
			}
			Board board = ((Entity)__instance).board;
			if ((UnityEngine.Object)(object)board == null || board.zombieArray == null || (UnityEngine.Object)(object)CreateItem.Instance == null)
			{
				return;
			}
			int num = 2;
			foreach (Zombie item in board.zombieArray)
			{
				if (!((UnityEngine.Object)(object)item == null) && item.Alive)
				{
					try
					{
						Vector3 position = ((Component)(object)item).transform.position;
						position.z = 0f;
						CreateItem.Instance.SetCoin(item.Column, item.theZombieRow, num, 0, position, false);
					}
					catch
					{
					}
				}
			}
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLogger = Core.PluginLogger;
			if (pluginLogger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(26, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[IceSunShroom] Explode 补丁：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}
}
