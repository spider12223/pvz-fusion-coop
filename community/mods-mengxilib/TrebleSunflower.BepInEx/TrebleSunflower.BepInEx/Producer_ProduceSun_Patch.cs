using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace TrebleSunflower.BepInEx;

[HarmonyPatch(typeof(Producer), "ProduceSun")]
public static class Producer_ProduceSun_Patch
{
	[HarmonyPostfix]
	public static void Postfix(Producer __instance)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if ((int)((Plant)__instance).thePlantType == 1827 && !((Object)(object)CreateItem.Instance == null) && !(((Entity)__instance).axis == null))
		{
			for (int i = 0; i < 2; i++)
			{
				CreateItem.Instance.SetCoin(((Plant)__instance).thePlantColumn, ((Plant)__instance).thePlantRow, 0, 0, ((Entity)__instance).axis.position, false);
			}
			if (Random.value < 0.5f)
			{
				CreateItem.Instance.SetCoin(((Plant)__instance).thePlantColumn, ((Plant)__instance).thePlantRow, 0, 0, ((Entity)__instance).axis.position, false);
			}
		}
	}
}
