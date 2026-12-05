using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace SuperSunSniperPea;

[HarmonyPatch(typeof(SniperPea), "Update")]
public class SniperPea_Update
{
	[HarmonyPrefix]
	public static void Prefix(SniperPea __instance)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		if (!((Object)(object)__instance == null) && (int)((Plant)__instance).thePlantType == SuperSunSniperPea.PlantID)
		{
			SuperSunSniperPea component = ((Component)(object)__instance).gameObject.GetComponent<SuperSunSniperPea>();
			if (component != null)
			{
				component.UpdateDamageBoost();
			}
		}
	}
}
