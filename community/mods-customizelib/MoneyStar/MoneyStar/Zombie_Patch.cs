using Il2Cpp;
using MelonLoader;
using CustomizeLib.MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace MoneyStar;

[HarmonyPatch(typeof(Zombie))]
public static class Zombie_Patch
{
	[HarmonyPrefix]
	[HarmonyPatch("AttackEffect")]
	public static bool AttackEffect(Zombie __instance, Plant plant)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Invalid comparison between Unknown and I4
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Invalid comparison between Unknown and I4
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		if ((int)plant.thePlantType == -2015 || (int)plant.thePlantType == -2016 || (int)plant.thePlantType == -2017)
		{
			PlantExtensions.TakeDamage(__instance, (DmgType)6, 1437, (PlantType)(-1), true);
		}
		bool flag = Lawnf.TravelAdvanced((AdvBuff)Core.Buff2);
		if ((int)plant.thePlantType == -2017 && flag)
		{
			CreateItem.Instance.SetCoin(plant.thePlantColumn, plant.thePlantRow, 36, 0, default(Vector3), true);
			int num = Random.Range(1, 1000);
			if (num == 100 || num == 300 || num == 600 || num == 1000)
			{
				Lawnf.SetDroppedCard(((Vector2)(((Entity)plant).axis.position)), (PlantType)227, 0);
			}
		}
		return true;
	}
}
