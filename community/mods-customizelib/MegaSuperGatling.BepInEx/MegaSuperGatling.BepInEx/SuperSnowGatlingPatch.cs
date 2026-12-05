using Object = UnityEngine.Object;
using Random = UnityEngine.Random;
using Il2Cpp;
using MelonLoader;
using System;
using System.Collections;
using CustomizeLib.MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace MegaSuperGatling.BepInEx;

[HarmonyPatch(typeof(SuperSnowGatling))]
public static class SuperSnowGatlingPatch
{
	[HarmonyPatch("Shoot1")]
	[HarmonyPostfix]
	public static void PostShoo1(SuperSnowGatling __instance)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if ((int)((Plant)__instance).thePlantType == 1168 && Lawnf.TravelAdvanced(((BuffID)(Core.BuffID))) && Random.Range(1, 101) <= 30)
		{
			Extensions.StartCoroutine((MonoBehaviour)(object)__instance, StartExtraShoot(__instance));
		}
	}

	[HarmonyPatch("SuperShoot", new Type[]
	{
		typeof(float),
		typeof(float),
		typeof(float),
		typeof(float),
		typeof(BulletMoveWay),
		typeof(int)
	})]
	[HarmonyPostfix]
	public static void PostSuperShoot(SuperSnowGatling __instance)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		if ((int)((Plant)__instance).thePlantType != 1168 || !Lawnf.TravelAdvanced(((BuffID)(Core.BuffID))))
		{
			return;
		}
		bool flag = CoreTools.TravelUltimate("精准射击");
		BulletMoveWay val = (BulletMoveWay)((!flag) ? 5 : 0);
		for (int i = 0; i < Random.Range(1, 3); i++)
		{
			Bullet val2 = CreateBullet.Instance.SetBullet(((Plant)__instance).shoot.position.x, ((Plant)__instance).shoot.position.y, ((Plant)__instance).thePlantRow, Core.SuperGatlingBullet[Random.Range(0, Core.SuperGatlingBullet.Count)], val, false);
			val2.Damage = ((Plant)__instance).attackDamage * Random.Range(1, 4) * ((!flag) ? 1 : 2);
			if (!flag)
			{
				((Component)val2).transform.Rotate(0f, 0f, Random.Range(-6f, 6f));
			}
			val2.normalSpeed *= 2f;
		}
	}

	[HarmonyPatch("GetBulletType")]
	[HarmonyPostfix]
	public static void PostGetBulletType(SuperSnowGatling __instance, ref BulletType __result)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if ((int)((Plant)__instance).thePlantType == 1165 && Lawnf.TravelAdvanced(((BuffID)(Core.BuffID))))
		{
			__result = (BulletType)17;
		}
	}

	public static IEnumerator StartExtraShoot(SuperSnowGatling plant)
	{
		int count = 20;
		bool hasBuff = CoreTools.TravelUltimate("精准射击");
		BulletMoveWay moveWay = (BulletMoveWay)((!hasBuff) ? 5 : 0);
		while (count > 0 && !((Object)(object)plant == (Object)null))
		{
			for (int i = 0; i < Random.Range(3, 10); i++)
			{
				if (count <= 0)
				{
					break;
				}
				Bullet bullet = CreateBullet.Instance.SetBullet(((Plant)plant).shoot.position.x, ((Plant)plant).shoot.position.y, ((Plant)plant).thePlantRow, Core.SuperGatlingBullet[Random.Range(0, Core.SuperGatlingBullet.Count)], moveWay, false);
				bullet.Damage = ((Plant)plant).attackDamage * Random.Range(1, 4);
				if (!hasBuff)
				{
					((Component)bullet).transform.Rotate(0f, 0f, Random.Range(-6f, 6f));
				}
				bullet.normalSpeed *= 2f;
				count--;
			}
			yield return null;
		}
	}
}
