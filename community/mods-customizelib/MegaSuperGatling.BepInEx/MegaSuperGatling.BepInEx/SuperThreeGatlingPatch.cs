using Il2Cpp;
using MelonLoader;
using CustomizeLib.MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace MegaSuperGatling.BepInEx;

[HarmonyPatch(typeof(SuperThreeGatling))]
public static class SuperThreeGatlingPatch
{
	[HarmonyPatch("SuperShoot")]
	[HarmonyPrefix]
	public static bool PreSuperShoot(SuperThreeGatling __instance)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		if ((int)((Plant)__instance).thePlantType == 1271 && Lawnf.TravelAdvanced(((BuffID)(Core.BuffID))))
		{
			int num = ((Plant)__instance).attackDamage * 3;
			bool flag = CoreTools.TravelUltimate("精准射击");
			if (flag)
			{
				num *= 2;
			}
			BulletMoveWay val = (BulletMoveWay)((!flag) ? 5 : 0);
			for (int i = 0; i < 3; i++)
			{
				Bullet val2 = CreateBullet.Instance.SetBullet(((Plant)__instance).shoot.position.x + Random.Range(-0.1f, 0.1f), ((Plant)__instance).shoot.position.y + Random.Range(-0.1f, 0.1f), ((Plant)__instance).thePlantRow, (BulletType)0, val, false);
				val2.Damage = num;
				if (!flag)
				{
					((Component)val2).transform.Rotate(0f, 0f, Random.Range(-8f, 8f));
				}
				val2.normalSpeed *= 2f;
			}
			return false;
		}
		return true;
	}
}
