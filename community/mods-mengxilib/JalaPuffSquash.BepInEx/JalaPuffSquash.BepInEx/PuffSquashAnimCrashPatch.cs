using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace JalaPuffSquash.BepInEx;

[HarmonyPatch(typeof(PuffSquash), "AnimCrash")]
public static class PuffSquashAnimCrashPatch
{
	private static Dictionary<PuffSquash, float> _lastCrashTime = new Dictionary<PuffSquash, float>();

	private const float CrashCooldown = 0.5f;

	[HarmonyPrefix]
	public static bool Prefix(PuffSquash __instance)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if ((int)((Plant)__instance).thePlantType != 6000)
		{
			return true;
		}
		try
		{
			float time = Time.time;
			if (_lastCrashTime.TryGetValue(__instance, out var value) && time - value < 0.5f)
			{
				return false;
			}
			_lastCrashTime[__instance] = time;
			JalaPuffSquashComponent jalaPuffSquashComponent = null;
			try
			{
				jalaPuffSquashComponent = ((Component)(object)__instance).GetComponent<JalaPuffSquashComponent>();
				if (jalaPuffSquashComponent == null && ((Component)(object)__instance).gameObject != null)
				{
					jalaPuffSquashComponent = ((Component)(object)__instance).gameObject.AddComponent<JalaPuffSquashComponent>();
				}
			}
			catch (Exception)
			{
				return false;
			}
			if (jalaPuffSquashComponent == null)
			{
				return false;
			}
			try
			{
				((Component)(object)__instance).GetComponent<Plant>();
			}
			catch (Exception)
			{
			}
			try
			{
				GameAPP.PlaySound(74, 0.3f, 1f);
			}
			catch (Exception)
			{
			}
			try
			{
				__instance.status = (PuffSquash.Status)0;
				__instance.timer = 0.3f;
			}
			catch (Exception)
			{
			}
			try
			{
				Transform shadow = __instance.shadow;
				if (shadow != null)
				{
					GameObject gameObject = shadow.gameObject;
					if (gameObject != null)
					{
						gameObject.SetActive(value: true);
					}
				}
			}
			catch (Exception)
			{
			}
			try
			{
				if (__instance.col != null)
				{
					__instance.col.enabled = true;
				}
			}
			catch (Exception)
			{
			}
			jalaPuffSquashComponent.HandleCrashDamage();
			return false;
		}
		catch (Exception)
		{
			return true;
		}
	}
}
