using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;
using Il2CppTMPro;

namespace MengxiLib.MelonLoader.Patch;

[HarmonyPatch(typeof(InGameUI))]
public static class InGameUIPatch
{
	[HarmonyPatch("SetUniqueText")]
	[HarmonyPostfix]
	public static void PostSetUniqueText(InGameUI __instance, ref List<TextMeshProUGUI> T)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)GameAPP.theBoardType == 66)
		{
			__instance.ChangeString(T, CustomCore.CustomLevels[GameAPP.theBoardLevel].Name());
		}
	}

	[HarmonyPatch("MoveCardToTarget")]
	[HarmonyPrefix]
	public static void PreMoveCardToTarget(ref CardUI card)
	{
		foreach (CheckCardState checkBehaviour in CustomCore.checkBehaviours)
		{
			if (checkBehaviour != null)
			{
				checkBehaviour.movingCardUI = card;
				checkBehaviour.CheckState();
			}
		}
	}

	[HarmonyPatch("RemoveCardFromBank")]
	[HarmonyPostfix]
	public static void PostReMoveCardFromBank(ref CardUI card)
	{
		foreach (CheckCardState checkBehaviour in CustomCore.checkBehaviours)
		{
			if (checkBehaviour != null)
			{
				checkBehaviour.movingCardUI = card;
				checkBehaviour.CheckState();
			}
		}
	}
}
