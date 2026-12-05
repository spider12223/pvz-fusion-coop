using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using UnityEngine;

namespace SuperIceDoomMachineNut.BepInEx;

[HarmonyPatch(typeof(WallNut), "ReplaceSprite")]
public static class WallNutReplaceSpritePatch
{
	[HarmonyPrefix]
	public static bool Prefix(WallNut __instance)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)__instance != null && (int)((Plant)__instance).thePlantType == 1719 && !((Plant)__instance).isCrashed)
			{
				SuperIceDoomMachineNutComponent component = ((Component)(object)__instance).GetComponent<SuperIceDoomMachineNutComponent>();
				if (component != null)
				{
					component.UpdateSpriteBasedOnHealth(((Plant)__instance).thePlantHealth);
				}
				return false;
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[SuperIceDoomMachineNut] WallNutReplaceSpritePatch错误: " + ex.Message);
		}
		return true;
	}
}
