using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace Obsidianzilla.BepInEx;

[HarmonyPatch(typeof(UltimateChomper), "AnimShoot")]
public static class ObsidianzillaAnimShootPatch
{
	[HarmonyPrefix]
	public static bool Prefix(UltimateChomper __instance)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)__instance == null || (int)((Plant)__instance).thePlantType != 5134)
		{
			return true;
		}
		try
		{
			if (((Plant)__instance).shoot == null)
			{
				Transform transform = ((Component)(object)__instance).transform.FindChild("Shoot") ?? ((Component)(object)__instance).transform.FindChild("shoot");
				if (transform == null)
				{
					return false;
				}
				((Plant)__instance).shoot = transform;
			}
			if ((UnityEngine.Object)(object)CreateBullet.Instance == null)
			{
				return false;
			}
			Transform shoot = ((Plant)__instance).shoot;
			CreateBullet.Instance.SetBullet(shoot.position.x + 0.1f, shoot.position.y, ((Plant)__instance).thePlantRow, (BulletType)100, (BulletMoveWay)0, false).Damage = ((Plant)__instance).attackDamage;
			GameAPP.PlaySound(68, 0.5f, 1f);
			return false;
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLogger = Core.PluginLogger;
			if (pluginLogger != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(27, 2, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[Obsidianzilla] AnimShoot：");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("\n");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.StackTrace);
				}
				pluginLogger.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
			return true;
		}
	}
}
