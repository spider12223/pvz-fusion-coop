using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using HarmonyLib;
using Il2CppSystem;

namespace MengxiLib.MelonLoader.Patch;

[HarmonyPatch(typeof(TravelBuffOptionButton))]
internal static class TravelBuffOptionButtonBoundsGuard
{
	private static readonly HashSet<string> Warned = new HashSet<string>();

	[HarmonyPatch("SetPlant", new System.Type[] { })]
	[HarmonyPrefix]
	internal static bool PreSetPlant(TravelBuffOptionButton __instance)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Invalid comparison between Unknown and I4
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Invalid comparison between Unknown and I4
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			Il2CppSystem.Object buff = __instance.buff;
			if (buff == null)
			{
				return true;
			}
			int num = TravelDictionary.allStrongUltimtePlant?.Count ?? 0;
			var (val, num2) = TravelExtensions.GetTypeAndID(buff);
			int num3;
			if ((int)val == 2)
			{
				num3 = num2 / 2;
			}
			else
			{
				if ((int)val != 0)
				{
					return true;
				}
				num3 = num2;
			}
			if (num3 >= 0 && num3 < num)
			{
				return true;
			}
			if ((int)val == 2 && TravelBuffCompat.TryPadTo(num3 + 1, TravelBuffCompat.FillerFor(num2)))
			{
				WarnOnce($"pad:{num2}", $"[词条兼容] allStrongUltimtePlant 长度不足（需要 {num3 + 1}，原为 {num}）⇒ 已就地补齐（究极词条 {num2}）");
				return true;
			}
			WarnOnce($"skip:{val}:{num2}", $"[词条兼容] 词条 {val}#{num2} 的下标 {num3} 越界（表长 {num}）⇒ 跳过原生绘制以免崩溃");
			return false;
		}
		catch
		{
			return true;
		}
	}

	private static void WarnOnce(string key, string message)
	{
		try
		{
			if (!Warned.Contains(key))
			{
				Warned.Add(key);
				CustomCore.CLogger.LogWarning(message);
			}
		}
		catch
		{
		}
	}
}
