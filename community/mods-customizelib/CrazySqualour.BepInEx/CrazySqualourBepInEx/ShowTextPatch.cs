using Il2Cpp;
using MelonLoader;
using Il2CppCore;
using HarmonyLib;

namespace CrazySqualourBepInEx;

[HarmonyPatch(typeof(Board), "NewZombieUpdate")]
public class ShowTextPatch
{
	public static bool showed;

	[HarmonyPostfix]
	public static void Postfix(Board __instance)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if (GameAPP.theBoardLevel == Core.levelID && (int)GameAPP.theBoardType == 66 && __instance.theWave == 0 && !showed)
		{
			InGameText.Instance.ShowText("Have Cat Squash crush the Fire Lotus to earn a reward!", 5f, false, -400f);
			InGameUI.Instance.BackToMenu.SetActive(false);
			showed = true;
		}
	}
}
