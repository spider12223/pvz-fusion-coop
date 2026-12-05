using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace SuperMachineTallNut.BepInEx;

[HarmonyPatch(typeof(WallNut), "ReplaceSprite")]
public static class WallNutReplaceSpritePatch
{
	[HarmonyPrefix]
	public static bool Prefix(WallNut __instance)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)__instance == null || ((Il2CppObjectBase)(object)__instance).Pointer == IntPtr.Zero)
			{
				return true;
			}
			if (((Component)(object)__instance).gameObject == null)
			{
				return true;
			}
			if (((Plant)__instance).isCrashed)
			{
				return true;
			}
			PlantType thePlantType;
			try
			{
				thePlantType = ((Plant)__instance).thePlantType;
			}
			catch
			{
				return true;
			}
			if ((int)thePlantType == 5191)
			{
				SuperMachineTallNutComponent component = ((Component)(object)__instance).GetComponent<SuperMachineTallNutComponent>();
				if (component != null)
				{
					component.UpdateSpriteBasedOnHealth(((Plant)__instance).thePlantHealth);
				}
				return false;
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[SuperMachineTallNut] WallNutReplaceSpritePatch错误: " + ex.Message);
		}
		return true;
	}
}
