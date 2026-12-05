using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace CherryTallNut;

[HarmonyPatch(typeof(WallNut), "ReplaceSprite")]
public class WallNut_ReplaceSprite_Patch
{
	[HarmonyPostfix]
	public static void Postfix(WallNut __instance)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		if (BombCherry_Explode_Patch.IsHealingFromBombExplode || (int)((Plant)__instance).thePlantType != CherryTallNut.PlantID)
		{
			return;
		}
		CherryTallNut component = ((Component)(object)__instance).GetComponent<CherryTallNut>();
		if (((Plant)__instance).thePlantHealth < ((Plant)__instance).thePlantMaxHealth * 2 / 3 && ((Plant)__instance).thePlantHealth > ((Plant)__instance).thePlantMaxHealth / 3)
		{
			if (!component.isExplode1)
			{
				component.Explode();
				component.isExplode1 = true;
			}
		}
		else if (((Plant)__instance).thePlantHealth < ((Plant)__instance).thePlantMaxHealth / 3 && !component.isExplode2)
		{
			component.Explode();
			component.isExplode2 = true;
		}
	}
}
