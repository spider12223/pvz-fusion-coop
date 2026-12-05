using Object = UnityEngine.Object;
using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using UnityEngine;

namespace UltimateWinterMelonBepInEx;

[HarmonyPatch(typeof(Bullet), "Update")]
public class Bullet_Update
{
	[HarmonyPrefix]
	public static bool Prefix(Bullet __instance)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if ((Object)(object)__instance != (Object)null && (int)__instance.theBulletType == Bullet_ultimateWinterMelon.Bullet_ID && (int)__instance.MoveWay == 9)
			{
				Vector3 position = ((Component)__instance).transform.position;
				position.y += Time.deltaTime * __instance.velocity.y;
				((Component)__instance).transform.position = position;
				__instance.theExistTime += Time.deltaTime;
				if (position.y < __instance.cannonPos.y + 0.5f && __instance.theBulletRow == __instance.from.thePlantRow)
				{
					if ((Object)(object)__instance.targetZombie == (Object)null)
					{
						__instance.HitLand();
					}
					else
					{
						__instance.HitZombie(__instance.targetZombie);
					}
				}
				Vector3 val = Camera.main.WorldToScreenPoint(position);
				if (val.y < 0f)
				{
					__instance.Die();
				}
				return false;
			}
		}
		catch (Exception)
		{
		}
		return true;
	}
}
