using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace CrazySqualourBepInEx;

[HarmonyPatch(typeof(InGameUI), "Start")]
public class InGameUIPatch
{
	[HarmonyPostfix]
	public static void Postfix(InGameUI __instance)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Invalid comparison between Unknown and I4
		if (GameAPP.theBoardLevel == Core.levelID && (int)GameAPP.theBoardType == 66 && (Object)(object)__instance != (Object)null && (int)GameAPP.theBoardType == 66)
		{
			__instance.ShovelBank.SetActive(false);
			__instance.SeedBank.SetActive(false);
		}
	}
}
