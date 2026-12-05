using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using UnityEngine;

namespace SunnyCommando_BepInEx;

[HarmonyPatch(typeof(SuperSnowGatling))]
internal static class SuperSnowGatlingPatch
{
	[HarmonyPostfix]
	[HarmonyPatch("GetBulletType")]
	private static void OverrideBulletType(SuperSnowGatling __instance, ref BulletType __result)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if ((int)((Plant)__instance).thePlantType == 806)
		{
			__result = (BulletType)8;
		}
	}

	[HarmonyPrefix]
	[HarmonyPatch("SuperShoot", new Type[]
	{
		typeof(float),
		typeof(float),
		typeof(float),
		typeof(float),
		typeof(BulletMoveWay),
		typeof(int)
	})]
	private static bool OverrideSuperShoot(SuperSnowGatling __instance, ref float angle, ref float speed, ref float x, ref float y, ref BulletMoveWay mw, ref int dmg)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if ((int)((Plant)__instance).thePlantType != 806)
		{
			return true;
		}
		Bullet val = CreateBullet.Instance.SetBullet(x, y, ((Plant)__instance).thePlantRow, (BulletType)8, (BulletMoveWay)5, false);
		if ((UnityEngine.Object)(object)val != null)
		{
			((Component)(object)val).transform.Rotate(0f, 0f, angle);
			val.normalSpeed = speed;
			val.from = (Plant)(object)__instance;
			val.fromType = (PlantType)806;
			Bullet val2 = val;
			int damage;
			if (dmg > 0)
			{
				damage = dmg;
			}
			else
			{
				damage = ((((Plant)__instance).attackDamage > 0) ? ((Plant)__instance).attackDamage : 100);
			}
			((Bullet)val2).Damage = damage;
		}
		return false;
	}
}
