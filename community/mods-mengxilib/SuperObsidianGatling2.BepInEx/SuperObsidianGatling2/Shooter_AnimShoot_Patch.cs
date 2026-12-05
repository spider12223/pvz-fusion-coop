using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using UnityEngine;

namespace SuperObsidianGatling2;

[HarmonyPatch]
internal static class Shooter_AnimShoot_Patch
{
	[HarmonyPostfix]
	[HarmonyPatch(typeof(Shooter), "AnimShoot")]
	private static void Postfix(Shooter __instance, ref Bullet __result)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)__instance == null || (int)((Plant)__instance).thePlantType != SuperObsidianGatling.PlantID)
			{
				return;
			}
			Bullet val = __result;
			if ((UnityEngine.Object)(object)val == null)
			{
				return;
			}
			int thePlantHealth = ((Plant)__instance).thePlantHealth;
			int thePlantMaxHealth = ((Plant)__instance).thePlantMaxHealth;
			double damageMultByMissingPercent = DamageMultiplierHelper.GetDamageMultByMissingPercent(thePlantHealth, thePlantMaxHealth);
			int num = val.Damage;
			if (num <= 0)
			{
				num = ((Plant)__instance).attackDamage;
			}
			if (num > 0 && damageMultByMissingPercent != 1.0)
			{
				val.Damage = (int)Math.Round((double)num * damageMultByMissingPercent);
			}
			if (((Plant)__instance).starUp)
			{
				int thePlantMaxHealth2 = ((Plant)__instance).thePlantMaxHealth;
				int num2 = ((Plant)__instance).thePlantHealth + 50;
				if (thePlantMaxHealth2 > 0 && num2 > thePlantMaxHealth2)
				{
					num2 = thePlantMaxHealth2;
				}
				((Plant)__instance).thePlantHealth = num2;
				((Plant)__instance).UpdateText();
			}
			else if (((Plant)__instance).thePlantHealth > 500)
			{
				((Plant)__instance).thePlantHealth = Math.Max(500, ((Plant)__instance).thePlantHealth - 50);
				((Plant)__instance).UpdateText();
			}
		}
		catch
		{
		}
	}
}
