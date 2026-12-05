using Il2Cpp;
using MelonLoader;
using Object = UnityEngine.Object;
using Math = System.Math;
using Random = UnityEngine.Random;
using Exception = System.Exception;
using Type = System.Type;
using String = System.String;
using CustomizeLib.MelonLoader;
using HarmonyLib;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppTMPro;
using UnityEngine;

namespace PuffUltimateChomper.BepInEx;

[HarmonyPatch(typeof(UltimateChomper))]
public static class UltimateChomperPatch
{
	[HarmonyPatch("Bite")]
	[HarmonyPrefix]
	public static bool PreBite(UltimateChomper __instance, ref Zombie zombie)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		if (((Plant)__instance).thePlantType == ((ID)(PuffUltimateChomper.PlantID)))
		{
			((Entity)__instance).anim.SetBool("bite", false);
			if ((Object)(object)zombie == (Object)null)
			{
				return false;
			}
			ZombieType theZombieType = zombie.theZombieType;
			if (((Plant)__instance).attributeCountdown == 0f && !TypeMgr.IsBossZombie(theZombieType) && !TypeMgr.IsGargantuar(theZombieType))
			{
				zombie.Die(2);
				if (Lawnf.TravelUltimate((UltiBuff)1))
				{
					((Plant)__instance).attributeCountdown = 15f;
				}
				else
				{
					((Plant)__instance).attributeCountdown = 40f;
				}
				if (((Plant)__instance).attributeCount < 485)
				{
					int attributeCount = ((Plant)__instance).attributeCount;
					((Plant)__instance).attributeCount = attributeCount + 1;
				}
				((Plant)__instance).Recover((float)((Plant)__instance).thePlantMaxHealth, (DamageType)0, true, false);
				__instance.chomperUndead = true;
				__instance.undeadTimer = 0f;
				GameAPP.PlaySound(49, 0.5f, 1f);
				if (((Plant)__instance).starUp && (Object)(object)((Entity)__instance).anim != (Object)null)
				{
					((Entity)__instance).anim.SetTrigger("supershoot");
				}
			}
			else
			{
				float num = (float)((Plant)__instance).attackDamage + (float)((Plant)__instance).attackDamage * 0.001f * (float)zombie.TotalFirstHealth * (1.5f + (float)((Plant)__instance).attributeCount * 0.2f) * 0.01f;
				if (Lawnf.TravelAdvanced(CoreTools.GetAdvBuffByString("Rogue_究极樱桃战神专精II")))
				{
					num *= 1.5f;
				}
				PlantExtensions.TakeDamage(zombie, (DmgType)1, (int)num, ((Plant)__instance).thePlantType, false);
				((Plant)__instance).Recover((float)((Plant)__instance).thePlantMaxHealth, (DamageType)0, true, false);
				GameAPP.PlaySound(49, 0.5f, 1f);
			}
			return false;
		}
		return true;
	}

	[HarmonyPatch("OnAfterInitText")]
	[HarmonyPostfix]
	public static void PostOnAfterInitText(UltimateChomper __instance)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		if (((Plant)__instance).thePlantType == ((ID)(PuffUltimateChomper.PlantID)))
		{
			var enumerator = ((Plant)__instance).healthSlider.registedTexts.GetEnumerator();
			while (enumerator.MoveNext())
			{
				KeyValuePair<TextMeshProUGUI, Func<string>> current = enumerator.Current;
				Object.Destroy((Object)(object)((Component)current.Key).gameObject);
			}
			((Plant)__instance).healthSlider.registedTexts = new Dictionary<TextMeshProUGUI, Func<string>>();
		}
	}
}
