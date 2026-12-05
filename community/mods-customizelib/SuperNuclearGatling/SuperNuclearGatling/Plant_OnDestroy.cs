using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace SuperNuclearGatling;

[HarmonyPatch(typeof(Plant), "Die")]
public class Plant_OnDestroy
{
	[HarmonyPostfix]
	public static void Prefix(Plant __instance)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Invalid comparison between Unknown and I4
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)__instance != (Object)null && (int)__instance.thePlantType == SuperNuclearGatling.PlantID && (Object)(object)Board.Instance != (Object)null && (int)GameAPP.theGameStatus == 0)
		{
			Plant val = CreatePlant.Instance.SetPlant(__instance.thePlantColumn, __instance.thePlantRow, (PlantType)959, (Plant)null, default(Vector2), true, true, (Plant)null);
			val.Crashed(0, 0, (Zombie)null);
			Object.Destroy((Object)(object)((Component)val).gameObject);
		}
	}
}
