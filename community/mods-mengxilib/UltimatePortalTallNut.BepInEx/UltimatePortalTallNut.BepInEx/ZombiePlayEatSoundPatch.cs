using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace UltimatePortalTallNut.BepInEx;

[HarmonyPatch(typeof(Zombie), "PlayEatSound")]
internal static class ZombiePlayEatSoundPatch
{
	private static readonly Dictionary<int, float> LastTeleportTimeByPlant = new Dictionary<int, float>();

	private const float TeleportCooldown = 10f;

	[HarmonyPostfix]
	private static void Postfix(Zombie __instance)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)__instance == null || __instance.theAttackTarget == null)
			{
				return;
			}
			Plant val = ((Il2CppObjectBase)(object)__instance.theAttackTarget).TryCast<Plant>();
			if (!((UnityEngine.Object)(object)val != null) || (int)val.thePlantType != 5125)
			{
				return;
			}
			TryArmorThornsAndLeech(__instance, val);
			int instanceID = ((UnityEngine.Object)(object)val).GetInstanceID();
			float time = Time.time;
			if ((LastTeleportTimeByPlant.TryGetValue(instanceID, out var value) && !(time - value >= 10f)) || UnityEngine.Random.Range(0, 4) != 0 || (UnityEngine.Object)(object)((Entity)__instance).board == null || (UnityEngine.Object)(object)Mouse.Instance == null)
			{
				return;
			}
			LastTeleportTimeByPlant[instanceID] = time;
			float num = ((Entity)__instance).board.boardMaxX + 0.5f;
			float landY = Mouse.Instance.GetLandY(num, __instance.theZombieRow);
			Vector3 vector = new Vector3(num, landY, 0f);
			try
			{
				ParticleManager instance = ParticleManager.Instance;
				if ((UnityEngine.Object)(object)instance != null)
				{
					instance.SetParticle((ParticleType)11, (Vector2)((Entity)__instance).axis.position, __instance.theZombieRow, true, 0f);
				}
			}
			catch
			{
			}
			__instance.AdjustPosition(vector);
			try
			{
				ParticleManager instance2 = ParticleManager.Instance;
				if ((UnityEngine.Object)(object)instance2 != null)
				{
					instance2.SetParticle((ParticleType)11, (Vector2)vector, __instance.theZombieRow, true, 0f);
				}
			}
			catch
			{
			}
		}
		catch (Exception ex)
		{
			Core instance3 = Core.Instance;
			if (instance3 != null)
			{
				ManualLogSource log = instance3.Log;
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(33, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[UltimatePortalTallNut] 咬触发传送失败: ");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}

	private static void TryArmorThornsAndLeech(Zombie zombie, Plant targetPlant)
	{
		try
		{
			if ((UnityEngine.Object)(object)zombie == null || (UnityEngine.Object)(object)targetPlant == null || targetPlant.isCrashed)
			{
				return;
			}
			int num = Math.Max(0, zombie.theFirstArmorHealth);
			int num2 = Math.Max(0, zombie.theSecondArmorHealth);
			int num3 = num + num2;
			if (num3 <= 0)
			{
				return;
			}
			int num5;
			int num4 = (num5 = Math.Max(1, Mathf.CeilToInt((float)num3 * 0.01f)));
			if (num > 0)
			{
				int num6 = Math.Min(num, num5);
				zombie.theFirstArmorHealth = num - num6;
				num5 -= num6;
			}
			if (num5 > 0 && num2 > 0)
			{
				int num7 = Math.Min(num2, num5);
				zombie.theSecondArmorHealth = num2 - num7;
				num5 -= num7;
			}
			int num8 = num4 - num5;
			if (num8 <= 0)
			{
				return;
			}
			int num9 = Math.Max(1, Mathf.CeilToInt((float)num8 * 0.5f));
			int thePlantHealth = targetPlant.thePlantHealth;
			int num10 = Mathf.Min((targetPlant.thePlantMaxHealth > 0) ? targetPlant.thePlantMaxHealth : 32000, thePlantHealth + num9);
			if (num10 > thePlantHealth)
			{
				targetPlant.thePlantHealth = num10;
				targetPlant.UpdateText();
				try
				{
					targetPlant.ReplaceSprite();
					return;
				}
				catch
				{
					return;
				}
			}
		}
		catch (Exception ex)
		{
			Core instance = Core.Instance;
			if (instance != null)
			{
				ManualLogSource log = instance.Log;
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(36, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[UltimatePortalTallNut] 防具反伤吸血触发失败: ");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}
}
