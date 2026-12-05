using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using UnityEngine;

namespace WaterDrop.BepInEx;

[HarmonyPatch(typeof(CherryJalapeno), "OnTriggerStay2D")]
public static class CherryJalapeno_OnTriggerStay2D_Patch
{
	[HarmonyPrefix]
	public static bool Prefix(CherryJalapeno __instance, Collider2D collision)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)__instance == null || (int)((Plant)__instance).thePlantType != 1743)
		{
			return true;
		}
		if (((Component)(object)__instance).gameObject == null)
		{
			return true;
		}
		WaterDropComponent component = ((Component)(object)__instance).gameObject.GetComponent<WaterDropComponent>();
		if (component == null)
		{
			return true;
		}
		if (collision == null || collision.gameObject == null)
		{
			return true;
		}
		Zombie component2 = collision.gameObject.GetComponent<Zombie>();
		if ((UnityEngine.Object)(object)component2 == null)
		{
			return true;
		}
		try
		{
			if (component2.theHealth <= 0)
			{
				return true;
			}
			if (((Component)(object)component2).transform == null)
			{
				return true;
			}
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[WaterDrop] Patches检查僵尸失败: " + ex.Message);
			return true;
		}
		try
		{
			component.OnHitZombie(component2);
		}
		catch (Exception ex2)
		{
			Debug.LogError("[WaterDrop] Patches调用OnHitZombie失败: " + ex2.Message + "\n" + ex2.StackTrace);
			return true;
		}
		return false;
	}
}
