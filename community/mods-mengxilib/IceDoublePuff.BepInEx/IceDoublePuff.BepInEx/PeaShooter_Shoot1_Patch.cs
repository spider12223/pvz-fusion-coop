using Il2Cpp;
using MelonLoader;
using System;
using System.Collections;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace IceDoublePuff.BepInEx;

[HarmonyPatch(typeof(PeaShooter), "Shoot1")]
public static class PeaShooter_Shoot1_Patch
{
	private const float SecondPeaDelaySeconds = 0.07f;

	[HarmonyPrefix]
	public static bool Prefix(PeaShooter __instance, ref Bullet __result)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)__instance == null)
		{
			return true;
		}
		try
		{
			if ((int)((Plant)__instance).thePlantType != IceDoublePuff.PlantID)
			{
				return true;
			}
			if (((Plant)__instance).shoot != null && (UnityEngine.Object)(object)CreateBullet.Instance != null)
			{
				SpawnIcePea(__instance, ref __result);
				((MonoBehaviour)(object)__instance).StartCoroutine(DelaySecondIcePea(__instance));
				return false;
			}
		}
		catch (Exception ex)
		{
			Core instance = Core.Instance;
			if (instance != null)
			{
				ManualLogSource log = instance.Log;
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(41, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[IceDoublePuff] PeaShooter.Shoot1补丁执行失败: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
		return true;
	}

	private static void SpawnIcePea(PeaShooter shooter, ref Bullet primary)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		Bullet val = CreateBullet.Instance.SetBullet(((Plant)shooter).shoot.position.x, ((Plant)shooter).shoot.position.y, ((Plant)shooter).thePlantRow, (BulletType)18, (BulletMoveWay)0, false);
		if (!((UnityEngine.Object)(object)val == null))
		{
			val.Damage = ((Plant)shooter).attackDamage;
			val.fromType = ((Plant)shooter).thePlantType;
			if ((UnityEngine.Object)(object)primary == null)
			{
				primary = val;
			}
		}
	}

	private static IEnumerator DelaySecondIcePea(PeaShooter shooter)
	{
		yield return new WaitForSeconds(0.07f);
		if (!((UnityEngine.Object)(object)shooter == null) && ((Component)(object)shooter).gameObject.activeInHierarchy && !((Plant)shooter).isCrashed && !(((Plant)shooter).shoot == null) && !((UnityEngine.Object)(object)CreateBullet.Instance == null))
		{
			Bullet val = CreateBullet.Instance.SetBullet(((Plant)shooter).shoot.position.x, ((Plant)shooter).shoot.position.y, ((Plant)shooter).thePlantRow, (BulletType)18, (BulletMoveWay)0, false);
			if (!((UnityEngine.Object)(object)val == null))
			{
				val.Damage = ((Plant)shooter).attackDamage;
				val.fromType = ((Plant)shooter).thePlantType;
			}
		}
	}
}
