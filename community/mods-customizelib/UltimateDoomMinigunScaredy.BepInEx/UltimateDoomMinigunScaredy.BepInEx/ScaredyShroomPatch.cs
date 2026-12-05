using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;

namespace UltimateDoomMinigunScaredy.BepInEx;

[HarmonyPatch(typeof(ScaredyShroom), "Shootable")]
public static class ScaredyShroomPatch
{
	[HarmonyPostfix]
	public static void Postfix(ScaredyShroom __instance, ref bool __result)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		if (((Plant)__instance).thePlantType != UltimateDoomMinigunScaredy.PlantID)
		{
			return;
		}
		((Entity)__instance).anim.SetBool("shooting", __result);
		if (!__result)
		{
			((Entity)__instance).anim.speed = 1f;
		}
		if (Lawnf.TravelAdvanced((AdvBuff)2) & __result)
		{
			((Entity)__instance).anim.Play("shooting");
		}
		Il2CppStructArray<AnimatorClipInfo> currentAnimatorClipInfo = ((Entity)__instance).anim.GetCurrentAnimatorClipInfo(1);
		if (((Il2CppArrayBase<AnimatorClipInfo>)(object)currentAnimatorClipInfo).Length > 0)
		{
			AnimatorClipInfo val = ((Il2CppArrayBase<AnimatorClipInfo>)(object)currentAnimatorClipInfo)[0];
			if (((Object)val.clip).name == "shooting" && ((Plant)__instance).thePlantAttackInterval <= 0.1f)
			{
				((Entity)__instance).anim.speed = 2f;
			}
		}
	}
}
