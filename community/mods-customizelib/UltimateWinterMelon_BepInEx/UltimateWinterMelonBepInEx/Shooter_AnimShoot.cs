using Random = UnityEngine.Random;
using Object = UnityEngine.Object;
using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using UnityEngine;

namespace UltimateWinterMelonBepInEx;

[HarmonyPatch(typeof(Shooter), "AnimShoot")]
public class Shooter_AnimShoot
{
	[HarmonyPrefix]
	public static void Prefix(Shooter __instance)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		try
		{
			if ((Object)(object)__instance != (Object)null && (int)((Plant)__instance).thePlantType == UltimateWinterMelon.PlantID)
			{
				PotEffects.MelonPotEffect((Plant)(object)__instance, ((Plant)__instance).thePlantColumn, ((Plant)__instance).thePlantRow);
				if (((Plant)__instance).melonSputter)
				{
					((Plant)__instance).attackDamage = 500;
				}
				else if (((Plant)__instance).attackDamage == 500)
				{
					((Plant)__instance).attackDamage = 300;
				}
			}
		}
		catch (Exception)
		{
		}
	}

	[HarmonyPostfix]
	public static void Postfix(Shooter __instance)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		try
		{
			if ((Object)(object)__instance != (Object)null && (int)((Plant)__instance).thePlantType == UltimateWinterMelon.PlantID)
			{
				UltimateWinterMelon component = ((Component)__instance).GetComponent<UltimateWinterMelon>();
				component.superShoot += 5;
				component.superShoot = ((component.superShoot > 100) ? 100 : component.superShoot);
				int num = Random.Range(0, 100);
				if (component.superShoot == 100)
				{
					component.SuperShoot();
				}
				if (num <= component.superShoot)
				{
					component.SuperShoot();
				}
			}
		}
		catch (Exception)
		{
		}
	}
}
