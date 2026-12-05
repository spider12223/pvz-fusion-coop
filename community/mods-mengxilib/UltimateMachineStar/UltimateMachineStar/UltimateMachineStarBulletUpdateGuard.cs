using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace UltimateMachineStar;

[HarmonyPatch(typeof(Bullet), "Update")]
public static class UltimateMachineStarBulletUpdateGuard
{
	[HarmonyPrefix]
	[HarmonyPriority(800)]
	public static bool PreBulletUpdate(Bullet __instance)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Invalid comparison between Unknown and I4
		try
		{
			if ((Object)(object)__instance == null)
			{
				return true;
			}
			if ((int)__instance.theBulletType != UltimateMachineStar.BulletID)
			{
				return true;
			}
			Bullet_MachineStar component = ((Component)(object)__instance).GetComponent<Bullet_MachineStar>();
			if ((Object)(object)component != null)
			{
				component.ExplodeImmediately();
				return false;
			}
		}
		catch
		{
		}
		return true;
	}
}
