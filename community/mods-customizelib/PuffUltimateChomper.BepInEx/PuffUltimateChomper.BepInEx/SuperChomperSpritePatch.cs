using Il2Cpp;
using MelonLoader;
using CustomizeLib.MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace PuffUltimateChomper.BepInEx;

[HarmonyPatch(typeof(SuperChomper), "ReplaceSprite")]
public static class SuperChomperSpritePatch
{
	[HarmonyPrefix]
	public static bool Prefix(SuperChomper __instance)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		if (((Plant)__instance).thePlantType == ((ID)(PuffUltimateChomper.PlantID)))
		{
			if (((Plant)__instance).thePlantHealth > ((Plant)__instance).thePlantMaxHealth * 2 / 3)
			{
				((Component)((Component)__instance).transform.FindChild("PuffCherrychomper/Head/face/mouth1")).gameObject.SetActive(true);
				((Component)((Component)__instance).transform.FindChild("PuffCherrychomper/Head/face/mouth2")).gameObject.SetActive(false);
				((Component)((Component)__instance).transform.FindChild("PuffCherrychomper/Head/face/mouth3")).gameObject.SetActive(false);
				((Component)((Component)__instance).transform.FindChild("PuffCherrychomper/Body/Body1")).gameObject.SetActive(true);
				((Component)((Component)__instance).transform.FindChild("PuffCherrychomper/Body/Body2")).gameObject.SetActive(false);
				((Component)((Component)__instance).transform.FindChild("PuffCherrychomper/Body/Body3")).gameObject.SetActive(false);
			}
			else if (((Plant)__instance).thePlantHealth > ((Plant)__instance).thePlantMaxHealth / 3 && ((Plant)__instance).thePlantHealth <= ((Plant)__instance).thePlantMaxHealth * 2 / 3)
			{
				((Component)((Component)__instance).transform.FindChild("PuffCherrychomper/Head/face/mouth1")).gameObject.SetActive(false);
				((Component)((Component)__instance).transform.FindChild("PuffCherrychomper/Head/face/mouth2")).gameObject.SetActive(true);
				((Component)((Component)__instance).transform.FindChild("PuffCherrychomper/Head/face/mouth3")).gameObject.SetActive(false);
				((Component)((Component)__instance).transform.FindChild("PuffCherrychomper/Body/Body1")).gameObject.SetActive(false);
				((Component)((Component)__instance).transform.FindChild("PuffCherrychomper/Body/Body2")).gameObject.SetActive(true);
				((Component)((Component)__instance).transform.FindChild("PuffCherrychomper/Body/Body3")).gameObject.SetActive(false);
			}
			else if (((Plant)__instance).thePlantHealth <= ((Plant)__instance).thePlantMaxHealth / 3)
			{
				((Component)((Component)__instance).transform.FindChild("PuffCherrychomper/Head/face/mouth1")).gameObject.SetActive(false);
				((Component)((Component)__instance).transform.FindChild("PuffCherrychomper/Head/face/mouth2")).gameObject.SetActive(false);
				((Component)((Component)__instance).transform.FindChild("PuffCherrychomper/Head/face/mouth3")).gameObject.SetActive(true);
				((Component)((Component)__instance).transform.FindChild("PuffCherrychomper/Body/Body1")).gameObject.SetActive(false);
				((Component)((Component)__instance).transform.FindChild("PuffCherrychomper/Body/Body2")).gameObject.SetActive(false);
				((Component)((Component)__instance).transform.FindChild("PuffCherrychomper/Body/Body3")).gameObject.SetActive(true);
			}
		}
		return true;
	}
}
