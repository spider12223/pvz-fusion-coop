using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using MengxiLib.MelonLoader;

namespace UltimateHypnoMagnet_BepInEx;

[HarmonyPatch(typeof(CustomCore), "Load")]
public static class CustomCoreLoadPatch
{
	private static bool hasEnsuredMagnetPlant;

	[HarmonyPostfix]
	private static void EnsureMagnetPlant()
	{
		if (hasEnsuredMagnetPlant)
		{
			return;
		}
		try
		{
			if (!CustomCore.TypeMgrExtra.IsMagnetPlants.Contains((PlantType)261))
			{
				CustomCore.TypeMgrExtra.IsMagnetPlants.Add((PlantType)261);
				Core.Instance?.Log.LogInfo("魅帝磁力菇植物BepInEx版本: CustomizeLib 初始化后再次写入磁力系统");
			}
			else
			{
				Core.Instance?.Log.LogInfo("魅帝磁力菇植物BepInEx版本: CustomizeLib 初始化后确认磁力系统已包含魅帝磁力菇");
			}
			hasEnsuredMagnetPlant = true;
		}
		catch (Exception ex)
		{
			Core instance = Core.Instance;
			if (instance != null)
			{
				ManualLogSource log = instance.Log;
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(46, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("魅帝磁力菇植物BepInEx版本: CustomizeLib 初始化补丁添加磁力系统失败: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}
}
