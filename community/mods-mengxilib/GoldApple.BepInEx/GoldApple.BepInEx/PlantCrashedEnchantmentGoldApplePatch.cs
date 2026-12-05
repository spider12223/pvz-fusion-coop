using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using UnityEngine;

namespace GoldApple.BepInEx;

[HarmonyPatch(typeof(Plant), "Crashed")]
public static class PlantCrashedEnchantmentGoldApplePatch
{
	private const int CRASH_ENERGY_COST = 1000;

	private const int CRASH_HEALTH_COST = 1000;

	[HarmonyPrefix]
	public static bool Prefix(Plant __instance, ref Zombie zombie)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)__instance == null || (int)__instance.thePlantType != 4035 || !StarUpHelper.HasStarUp(__instance))
			{
				return true;
			}
			Apple component = ((Component)(object)__instance).GetComponent<Apple>();
			if ((UnityEngine.Object)(object)component == null)
			{
				return true;
			}
			if (((Plant)component).attributeCount >= 1000)
			{
				((Plant)component).attributeCount = ((Plant)component).attributeCount - 1000;
				((Plant)component).attributeCountdown = 0f;
				((Plant)component).UpdateText();
				if (((Plant)component).attributeCount <= 0)
				{
					GoldAppleComponent component2 = ((Component)(object)__instance).GetComponent<GoldAppleComponent>();
					if (component2 != null)
					{
						component2.PauseEnergyRegen(5f);
					}
				}
				if ((UnityEngine.Object)(object)zombie != null)
				{
					try
					{
						zombie.KnockBack(2f, (Zombie.KnockBackReason)2);
						try
						{
							if (((Component)(object)zombie).transform != null && ((Entity)zombie).axis != null)
							{
								Vector3 position = ((Entity)zombie).axis.position;
								((Entity)zombie).axis.position = new Vector3(position.x + 0.5f, position.y, position.z);
							}
						}
						catch
						{
						}
					}
					catch
					{
					}
				}
				return false;
			}
			int num = Mathf.Min(1000, __instance.thePlantHealth);
			__instance.thePlantHealth -= num;
			__instance.UpdateText();
			if ((UnityEngine.Object)(object)zombie != null)
			{
				try
				{
					zombie.KnockBack(2f, (Zombie.KnockBackReason)2);
					try
					{
						if (((Component)(object)zombie).transform != null && ((Entity)zombie).axis != null)
						{
							Vector3 position2 = ((Entity)zombie).axis.position;
							((Entity)zombie).axis.position = new Vector3(position2.x + 0.5f, position2.y, position2.z);
						}
					}
					catch
					{
					}
				}
				catch
				{
				}
			}
			if (__instance.thePlantHealth <= 0)
			{
				return true;
			}
			return false;
		}
		catch (Exception ex)
		{
			Debug.LogError("[GoldApple] PlantCrashedEnchantmentGoldApplePatch错误: " + ex.Message + "\n" + ex.StackTrace);
			return true;
		}
	}
}
