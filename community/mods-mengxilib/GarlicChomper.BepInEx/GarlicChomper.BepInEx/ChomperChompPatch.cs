using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using MengxiLib.MelonLoader;

namespace GarlicChomper.BepInEx;

[HarmonyPatch(typeof(Chomper), "Chomp")]
public static class ChomperChompPatch
{
	public static void Prefix(Chomper __instance, Zombie zombie)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if ((int)((Plant)__instance).thePlantType == 2028)
		{
			int poisonLevel = zombie.poisonLevel;
			float num = ((poisonLevel > 0) ? (30f / (float)poisonLevel) : 30f);
			Console.WriteLine($"[大蒜大嘴花] 开始吞噬僵尸，蒜值: {poisonLevel}, 消化时间: {num:F1}秒");
			ZombieAttrTimers attrTimers = zombie.GetAttrTimers();
			Console.WriteLine($"[大蒜大嘴花] 僵尸状态 - poisonTimer: {attrTimers.poisonTimer:F1}, isJalaed: {attrTimers.isJalaed}");
			Console.WriteLine($"[大蒜大嘴花] 原始swallowMaxCountDown: {__instance.swallowMaxCountDown:F1}");
			__instance.swallowMaxCountDown = num;
			((Plant)__instance).attributeCountdown = num;
			Console.WriteLine($"[大蒜大嘴花] 设置新消化时间: {num:F1}秒");
			Console.WriteLine($"[大蒜大嘴花] 强制设置attributeCountdown: {num:F1}秒");
			GameAPP.PlaySound(40, 0.3f, 1f);
		}
	}
}
