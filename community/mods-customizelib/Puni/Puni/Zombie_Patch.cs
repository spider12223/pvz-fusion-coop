using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace Puni;

[HarmonyPatch(typeof(Zombie))]
public static class Zombie_Patch
{
	[HarmonyPrefix]
	[HarmonyPatch("AttackEffect")]
	public static bool AttackEffect(Zombie __instance, Plant plant)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Invalid comparison between Unknown and I4
		if ((int)plant.thePlantType == -2018)
		{
			if (Puni.a == 0)
			{
				__instance.theAttackDamage = 0;
			}
			if (Puni.a == 1)
			{
				int num = Random.Range(0, 6);
				if (num == 0)
				{
					__instance.SetJalaed();
				}
				if (num == 1)
				{
					__instance.SetCold(3f, 20, false);
				}
				if (num == 2)
				{
					__instance.SetEmbered(false);
				}
				if (num == 3)
				{
					__instance.SetFreeze(3f, 1);
				}
				if (num == 4)
				{
					__instance.SetPoison(10f);
				}
				if (num == 5)
				{
					__instance.SetPortaled(2f);
				}
			}
			if (Puni.a == 2)
			{
			}
			if (Puni.a == 3)
			{
			}
			if (Puni.a == 4)
			{
			}
			if (Puni.a == 5)
			{
			}
			if (Puni.a == 6)
			{
			}
			if (Puni.a == 7)
			{
				__instance.theAttackDamage = 0;
				int num2 = Random.Range(0, 6);
				if (num2 == 0)
				{
					__instance.SetJalaed();
				}
				if (num2 == 1)
				{
					__instance.SetCold(3f, 20, false);
				}
				if (num2 == 2)
				{
					__instance.SetEmbered(false);
				}
				if (num2 == 3)
				{
					__instance.SetFreeze(3f, 1);
				}
				if (num2 == 4)
				{
					__instance.SetPoison(10f);
				}
				if (num2 == 5)
				{
					__instance.SetPortaled(2f);
				}
			}
		}
		if ((int)plant.thePlantType == -2020)
		{
			if (Fy.a == 0)
			{
				__instance.theAttackDamage = 0;
			}
			if (Fy.a == 1)
			{
				int num3 = Random.Range(0, 6);
				if (num3 == 0)
				{
					__instance.SetJalaed();
				}
				if (num3 == 1)
				{
					__instance.SetCold(3f, 20, false);
				}
				if (num3 == 2)
				{
					__instance.SetEmbered(false);
				}
				if (num3 == 3)
				{
					__instance.SetFreeze(3f, 1);
				}
				if (num3 == 4)
				{
					__instance.SetPoison(10f);
				}
				if (num3 == 5)
				{
					__instance.SetPortaled(2f);
				}
			}
			if (Fy.a == 2)
			{
			}
			if (Fy.a == 3)
			{
			}
			if (Fy.a == 4)
			{
			}
			if (Fy.a == 5)
			{
			}
			if (Fy.a != 6)
			{
			}
		}
		return true;
	}
}
