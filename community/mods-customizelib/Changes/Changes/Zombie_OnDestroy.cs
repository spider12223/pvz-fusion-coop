using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace Changes;

[HarmonyPatch(typeof(Zombie), "DestoryZombie")]
public class Zombie_OnDestroy
{
	[HarmonyPostfix]
	public static void Prefix(Zombie __instance)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		if (((Object)((Object)(object)Board.Instance)) && !Board.Instance.boardTag.isIZ && !Board.Instance.isEveStart)
		{
			int num = Random.Range(0, 1000);
			if (num == 45)
			{
				Lawnf.SetDroppedCard(((Vector2)(((Entity)__instance).axis.position)), (PlantType)Changes.PlantID, 0);
			}
		}
	}
}
