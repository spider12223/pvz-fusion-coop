using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using UnityEngine;

namespace MengxiLib.MelonLoader.Patch;

[HarmonyPatch(typeof(BulletMovement))]
public static class BulletMovementPatch
{
	[HarmonyPatch("CanHit")]
	[HarmonyPostfix]
	public static void PreCanHit(BulletMovement __instance, ref Zombie zombie, ref bool __result)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)zombie == null)
		{
			return;
		}
		bool flag = __instance.bullet.Team != ((Entity)zombie).Team;
		foreach (BulletHitFilter hitFilter in __instance.bullet.hitFilters)
		{
			if (CustomCore.CustomBulletHitFilter.TryGetValue(hitFilter, out (bool, Func<Zombie, bool>) value) && (value.Item1 & flag))
			{
				__result = __result && value.Item2(zombie);
			}
		}
	}
}
