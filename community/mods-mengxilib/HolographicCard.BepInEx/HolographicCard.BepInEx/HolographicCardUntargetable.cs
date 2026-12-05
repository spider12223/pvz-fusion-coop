using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;

namespace HolographicCard.BepInEx;

internal static class HolographicCardUntargetable
{
	internal static void ApplyToPlant(Plant plant)
	{
		if ((((UnityEngine.Object)(object)plant != null) ? ((Component)(object)plant).gameObject : null) == null)
		{
			return;
		}
		try
		{
			Il2CppArrayBase<BoxCollider2D> componentsInChildren = ((Component)(object)plant).GetComponentsInChildren<BoxCollider2D>(true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				BoxCollider2D boxCollider2D = componentsInChildren[i];
				if (!(boxCollider2D == null))
				{
					boxCollider2D.contactCaptureLayers = 0;
				}
			}
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLogger = Core.PluginLogger;
			if (pluginLogger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(32, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[HolographicCard] ApplyToPlant: ");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}
}
