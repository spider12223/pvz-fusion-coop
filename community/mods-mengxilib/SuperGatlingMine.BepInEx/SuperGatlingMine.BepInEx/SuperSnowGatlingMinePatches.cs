using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using UnityEngine;

namespace SuperGatlingMine.BepInEx;

public static class SuperSnowGatlingMinePatches
{
	[HarmonyPatch(typeof(SuperSnowGatling), "GetBulletType")]
	public static class SuperSnowGatling_GetBulletType_Postfix
	{
		[HarmonyPostfix]
		public static void Postfix(SuperSnowGatling __instance, ref BulletType __result)
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Invalid comparison between Unknown and I4
			if ((UnityEngine.Object)(object)__instance != null && (int)((Plant)__instance).thePlantType == 5137)
			{
				__result = (BulletType)92;
			}
		}
	}

	[HarmonyPatch(typeof(SuperSnowGatling), "SuperShoot", new Type[]
	{
		typeof(float),
		typeof(float),
		typeof(float),
		typeof(float),
		typeof(BulletMoveWay),
		typeof(int)
	})]
	public static class SuperSnowGatling_SuperShoot_Prefix
	{
		[HarmonyPrefix]
		public static bool Prefix(SuperSnowGatling __instance, ref float angle, ref float speed, ref float x, ref float y, ref BulletMoveWay mw, ref int dmg)
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Invalid comparison between Unknown and I4
			if ((UnityEngine.Object)(object)__instance == null || (int)((Plant)__instance).thePlantType != 5137)
			{
				return true;
			}
			Bullet val = CreateBullet.Instance.SetBullet(x, y, ((Plant)__instance).thePlantRow, (BulletType)92, (BulletMoveWay)5, false);
			((Component)(object)val).transform.Rotate(0f, 0f, angle);
			val.normalSpeed = speed;
			return false;
		}
	}
}
