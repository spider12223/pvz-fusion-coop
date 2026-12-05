using Il2Cpp;
using MelonLoader;
using System;
using Il2CppAlmanacData;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;

namespace MengxiLib.MelonLoader.Patch;

[HarmonyPatch(typeof(AlmanacDataLoader), "GetZombieData")]
internal static class AlmanacGetZombieDataCompat
{
	[HarmonyPostfix]
	private static void Postfix(ZombieType type, ref ZombieInfo __result)
	{
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Expected I4, but got Unknown
		//IL_00a6: Expected I4, but got Unknown
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected Obj, but got Unknown
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (__result != null)
		{
			return;
		}
		try
		{
			if (AlmanacFixCompat.EnsureZombieInfo(type))
			{
				Dictionary<ZombieType, ZombieInfo> zombieDatas = AlmanacDataLoader.zombieDatas;
				if (zombieDatas != null && zombieDatas.TryGetValue(type, out var value) && value != null)
				{
					__result = value;
				}
			}
			if (__result == null)
			{
				__result = new ZombieInfo
				{
					name = AlmanacFixCompat.ZombieName(type),
					introduce = "",
					info = "",
					theZombieType = type
				};
			}
			AlmanacFixCompat.ReportZombie((int)type, $"僵尸 {type}((int){(int)type}) 的图鉴条目缺失，已用兜底数据顶上以免图鉴崩溃。");
		}
		catch (Exception ex)
		{
			ManualLogSource cLogger = CustomCore.CLogger;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(22, 3, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[图鉴兼容] 为僵尸 ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted<ZombieType>(type);
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral(" 造图鉴兜底时抛出：");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.GetType().Name);
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral(" ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			cLogger.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
	}
}
