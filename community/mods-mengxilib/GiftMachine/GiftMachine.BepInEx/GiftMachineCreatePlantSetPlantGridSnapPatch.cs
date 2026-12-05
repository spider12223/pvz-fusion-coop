using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace GiftMachine.BepInEx;

[HarmonyPatch(typeof(CreatePlant), "SetPlant")]
internal static class GiftMachineCreatePlantSetPlantGridSnapPatch
{
	[HarmonyPostfix]
	public static void Postfix(Plant __result)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Invalid comparison between Unknown and I4
		if (!((UnityEngine.Object)(object)__result == null) && !(((Il2CppObjectBase)(object)__result).Pointer == IntPtr.Zero))
		{
			GameStatus theGameStatus = GameAPP.theGameStatus;
			GiftMachineVisualScale.TryApply(__result);
			if ((int)theGameStatus == 0)
			{
				GiftMachineGridSnap.TrySnap(__result);
			}
			else if ((int)theGameStatus == 4)
			{
				GiftMachineGridSnap.TrySnapAlmanacPreviewOnly(__result);
			}
		}
	}
}
