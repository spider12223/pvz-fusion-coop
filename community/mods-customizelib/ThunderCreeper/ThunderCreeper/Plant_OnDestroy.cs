using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using Unity.VisualScripting;
using UnityEngine;

namespace ThunderCreeper;

[HarmonyPatch(typeof(Plant), "Die")]
public class Plant_OnDestroy
{
	[HarmonyPostfix]
	public static void Prefix(Plant __instance)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Invalid comparison between Unknown and I4
		if ((Object)(object)__instance != (Object)null && (int)__instance.thePlantType == ThunderCreeper.PlantID && (Object)(object)Board.Instance != (Object)null && (int)GameAPP.theGameStatus == 0)
		{
			Board.Instance.SetSun(250);
			for (int num = Board.Instance.griditemArray.Count - 1; num >= 0; num--)
			{
				Object.Destroy((Object)(object)ComponentHolderProtocol.GameObject((Object)(object)Board.Instance.griditemArray[num]));
			}
			Board.Instance.griditemArray.Clear();
		}
	}
}
