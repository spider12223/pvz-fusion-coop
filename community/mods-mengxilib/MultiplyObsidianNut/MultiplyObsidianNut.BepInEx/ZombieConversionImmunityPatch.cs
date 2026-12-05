using Il2Cpp;
using MelonLoader;
using System;
using System.Diagnostics;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace MultiplyObsidianNut.BepInEx;

[HarmonyPatch]
public static class ZombieConversionImmunityPatch
{
	private static bool isShovelOperation;

	private static bool ShouldImmuneZombieConversion()
	{
		try
		{
			return true;
		}
		catch
		{
			return false;
		}
	}

	[HarmonyPatch(typeof(Plant), "Crashed")]
	[HarmonyPrefix]
	public static bool PlantCrashedPrefix(Plant __instance, ref Zombie zombie)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if ((UnityEngine.Object)(object)__instance != null && (int)__instance.thePlantType == MultiplyObsidianNut.PlantID)
			{
				if (isShovelOperation)
				{
					UnityEngine.Debug.Log("MultiplyObsidianNut: 允许铲子铲除终极黑曜石高坚果 (Crashed)");
					return true;
				}
				UnityEngine.Debug.Log("MultiplyObsidianNut: 阻止终极黑曜石高坚果被转化为僵尸 (Crashed), zombie: " + (((UnityEngine.Object)(object)zombie != null) ? ((object)zombie.theZombieType/*cast due to constrained. prefix*/).ToString() : "null"));
				if (__instance.thePlantHealth <= 0)
				{
					__instance.thePlantHealth = 1;
					__instance.UpdateText();
				}
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogError("MultiplyObsidianNut: 阻止僵尸转化时发生错误: " + ex.Message);
			return true;
		}
	}

	[HarmonyPatch(typeof(Plant), "TakeDamage")]
	[HarmonyPrefix]
	public static bool PlantTakeDamagePrefix(Plant __instance, ref int damage, DamageType damageType)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected I4, but got Unknown
		try
		{
			if ((UnityEngine.Object)(object)__instance != null && (int)__instance.thePlantType == MultiplyObsidianNut.PlantID)
			{
				if (damage <= 1000 || (int)damageType == 0)
				{
					isShovelOperation = true;
					return true;
				}
				UnityEngine.Debug.Log($"MultiplyObsidianNut: 阻止终极黑曜石高坚果被伤害 (TakeDamage), damage: {damage}, type: {(int)damageType}");
				damage = 0;
				return true;
			}
			return true;
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogError("MultiplyObsidianNut: TakeDamage补丁错误: " + ex.Message);
			return true;
		}
	}

	private static bool IsShovelOperation()
	{
		try
		{
			StackFrame[] frames = new StackTrace().GetFrames();
			for (int i = 0; i < frames.Length; i++)
			{
				MethodBase method = frames[i].GetMethod();
				if (method != null)
				{
					string text = method.Name.ToLower();
					if (text.Contains("shovel") || text.Contains("remove") || text.Contains("delete") || text.Contains("destroy"))
					{
						return true;
					}
				}
			}
			return false;
		}
		catch
		{
			return false;
		}
	}

	[HarmonyPatch(typeof(Plant), "Die")]
	[HarmonyPrefix]
	public static bool PlantDiePrefix(Plant __instance, Plant.DieReason reason)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)__instance != null && (int)__instance.thePlantType == MultiplyObsidianNut.PlantID)
			{
				if (isShovelOperation || IsShovelOperation())
				{
					UnityEngine.Debug.Log("MultiplyObsidianNut: 允许铲子铲除终极黑曜石高坚果 (Die)");
					isShovelOperation = false;
					return true;
				}
				UnityEngine.Debug.Log("MultiplyObsidianNut: 阻止终极黑曜石高坚果被黑将军杀死转化 (Die)");
				if (__instance.thePlantHealth <= 0)
				{
					__instance.thePlantHealth = 1;
					__instance.UpdateText();
				}
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogError("MultiplyObsidianNut: 阻止黑将军杀死转化时发生错误: " + ex.Message);
			return true;
		}
	}

	[HarmonyPatch(typeof(UltimateFootballZombie), "AttackEffect")]
	[HarmonyPrefix]
	public static bool UltimateFootballZombieAttackEffectPrefix(Plant plant)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)plant != null && (int)plant.thePlantType == MultiplyObsidianNut.PlantID)
			{
				UnityEngine.Debug.Log("MultiplyObsidianNut: 阻止黑将军攻击终极黑曜石高坚果 (AttackEffect)");
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogError("MultiplyObsidianNut: 阻止黑将军攻击时发生错误: " + ex.Message);
			return true;
		}
	}
}
