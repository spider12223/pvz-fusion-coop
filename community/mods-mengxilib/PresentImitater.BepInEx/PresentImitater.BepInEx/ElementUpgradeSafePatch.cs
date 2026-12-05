using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;

namespace PresentImitater.BepInEx;

[HarmonyPatch(typeof(ElementUpgrade), "GetPossibleUpgradeTypes")]
internal static class ElementUpgradeSafePatch
{
	[HarmonyFinalizer]
	private static Exception Finalizer(PlantType plantType, bool includeIndirect, ref List<PlantType> __result, Exception __exception)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (__exception != null)
		{
			try
			{
				Core instance = Core.Instance;
				if (instance != null)
				{
					ManualLogSource log = instance.Log;
					bool isEnabled = true;
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(57, 3, ref isEnabled);
					if (isEnabled)
					{
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[PresentImitater] GetPossibleUpgradeTypes 出错(");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted<PlantType>(plantType);
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral(",");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(includeIndirect);
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral(")，已安全返回空列表：");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(__exception.Message);
					}
					log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
			}
			catch
			{
			}
			__result = new List<PlantType>();
			return null;
		}
		return null;
	}
}
