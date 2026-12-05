using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using Unity.VisualScripting;
using UnityEngine;

namespace CrazySqualourBepInEx;

[HarmonyPatch(typeof(Plant), "Start")]
public class PlantStartPatch
{
	[HarmonyPostfix]
	public static void Postfix(Plant __instance)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Invalid comparison between Unknown and I4
		if ((int)__instance.thePlantType == 248 || (int)__instance.thePlantType == 1913 || (int)__instance.thePlantType == 1914)
		{
			ComponentHolderProtocol.AddComponent<EndoFlameSaver>((Object)(object)__instance).endoFlame = null;
		}
	}
}
