using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using UnityEngine;

namespace SuperObsidianGatling2;

[HarmonyPatch(typeof(CreateBullet), "SetBullet")]
internal static class CreateBullet_SetBullet_UltimateDamageMult_Patch
{
	[HarmonyPostfix]
	private static void Postfix(float x, float y, int theRow, BulletType theBulletType, BulletMoveWay theMovingWay, bool fromEnermy, ref Bullet __result)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Invalid comparison between Unknown and I4
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Invalid comparison between Unknown and I4
		try
		{
			SuperSnowGatling superShootContext = SuperSnowGatling_SuperShoot_NoFullHeal_Patch.SuperShootContext;
			if ((UnityEngine.Object)(object)superShootContext == null || !SuperSnowGatling_SuperShoot_NoFullHeal_Patch.IsInSuperShoot || fromEnermy || (int)((Plant)superShootContext).thePlantType != SuperObsidianGatling.PlantID || (int)theBulletType != SuperObsidianGatling.BulletID)
			{
				return;
			}
			Bullet val = __result;
			if (!((UnityEngine.Object)(object)val == null))
			{
				double damageMultByMissingPercent = DamageMultiplierHelper.GetDamageMultByMissingPercent(((Plant)superShootContext).thePlantHealth, ((Plant)superShootContext).thePlantMaxHealth);
				int num = val.Damage;
				if (num <= 0)
				{
					num = ((Plant)superShootContext).attackDamage;
				}
				if (num > 0 && damageMultByMissingPercent != 1.0)
				{
					val.Damage = (int)Math.Round((double)num * damageMultByMissingPercent);
				}
			}
		}
		catch
		{
		}
	}
}
