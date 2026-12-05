using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using UnityEngine;

namespace GatlingPeaPot.BepInEx;

[HarmonyPatch(typeof(Shooter), "AnimShoot")]
internal static class GatlingPeaPotShooterAnimShootPatch
{
	[HarmonyPrefix]
	public static bool Prefix(Shooter __instance)
	{
		if ((UnityEngine.Object)(object)__instance == null)
		{
			return true;
		}
		Pot val = ResolveGatlingPeaPot(__instance);
		if ((UnityEngine.Object)(object)val == null)
		{
			return true;
		}
		try
		{
			GatlingPeaPotComponent component = ((Component)(object)val).GetComponent<GatlingPeaPotComponent>();
			if (component != null && !((Plant)val).isCrashed)
			{
				component.SpawnPeaVolley();
			}
			return false;
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[GatlingPeaPot] Shooter.AnimShoot: " + ex.Message);
			return false;
		}
	}

	private static Pot ResolveGatlingPeaPot(Shooter shooter)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Invalid comparison between Unknown and I4
		if ((int)((Plant)shooter).thePlantType == 5156)
		{
			Pot component = ((Component)(object)shooter).GetComponent<Pot>();
			if ((UnityEngine.Object)(object)component != null)
			{
				return component;
			}
		}
		Transform transform = ((Component)(object)shooter).transform;
		while (transform != null)
		{
			Pot component2 = transform.GetComponent<Pot>();
			if ((UnityEngine.Object)(object)component2 != null && (int)((Plant)component2).thePlantType == 5156)
			{
				return component2;
			}
			transform = transform.parent;
		}
		return null;
	}
}
