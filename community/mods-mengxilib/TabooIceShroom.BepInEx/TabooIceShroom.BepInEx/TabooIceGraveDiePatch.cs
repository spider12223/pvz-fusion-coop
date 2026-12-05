using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace TabooIceShroom.BepInEx;

[HarmonyPatch(typeof(Grave), "Die")]
internal static class TabooIceGraveDiePatch
{
	[HarmonyPostfix]
	private static void Postfix(Grave __instance)
	{
		try
		{
			if (!((UnityEngine.Object)(object)__instance == null) && !(((Component)(object)__instance).gameObject.GetComponent<TabooIceGraveMarker>() == null))
			{
				TabooIceGraveAuraRunner.Unregister(__instance);
				Board val = ((GridItem)__instance).board ?? Board.Instance;
				if (!((UnityEngine.Object)(object)val == null))
				{
					TabooIceShroomFieldEffect.FreezeZombiesIn3x3(val, ((GridItem)__instance).theItemColumn, ((GridItem)__instance).theItemRow, 4f);
				}
			}
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLogger = Core.PluginLogger;
			if (pluginLogger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(22, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[TabooIceShroom] 寒冰墓碑：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}
}
