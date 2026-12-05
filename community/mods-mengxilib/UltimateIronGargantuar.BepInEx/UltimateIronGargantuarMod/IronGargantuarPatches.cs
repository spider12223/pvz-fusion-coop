using Il2Cpp;
using MelonLoader;
using System;
using System.Collections;
using System.Collections.Generic;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace UltimateIronGargantuarMod;

[HarmonyPatch]
public class IronGargantuarPatches
{
	private static System.Collections.Generic.Dictionary<int, float> lastDamageLimitTime = new System.Collections.Generic.Dictionary<int, float>();

	private const float DAMAGE_LIMIT_COOLDOWN = 1.5f;

	private static readonly System.Collections.Generic.HashSet<ZombieType> UnpickableZombieTypes = new System.Collections.Generic.HashSet<ZombieType>
	{
		Plugin.theNewZombieType_a,
		Plugin.theNewZombieType_b
	};

	[HarmonyPatch(typeof(GameAPP), "Start")]
	[HarmonyPostfix]
	public static void GameAPP_Postfix()
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			ManualLogSource log = Plugin.Log;
			bool isEnabled = true;
			BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(25, 0, ref isEnabled);
			if (isEnabled)
			{
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("终极黑橄榄机械巨人插件:GameAPP Start");
			}
			log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
			_ = Plugin.Instance;
			if (Plugin.sprite_a != null && GameAPP.resourcesManager != null && GameAPP.resourcesManager.zombieSprites != null)
			{
				GameAPP.resourcesManager.zombieSprites[Plugin.theNewZombieType_a] = Plugin.sprite_a;
				GameAPP.resourcesManager.zombieSprites[Plugin.theNewZombieType_b] = Plugin.sprite_b;
			}
		}
		catch (Exception ex)
		{
			if (Plugin.Instance != null)
			{
				bool isEnabled2 = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(21, 1, ref isEnabled2);
				if (isEnabled2)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("终极黑橄榄机械巨人插件: 注册僵尸预览图失败: ");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
			}
		}
	}

	[HarmonyPatch(typeof(Bucket), "Die")]
	[HarmonyPrefix]
	public static bool Bucket_Die_Prefix(Bucket __instance)
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		Il2CppSystem.Collections.Generic.List<Zombie> allZombies = Lawnf.GetAllZombies(false);
		if ((UnityEngine.Object)(object)Plugin.ironZombie != null && Plugin.ironZombie.theHealth >= 0)
		{
			UltimateIronGargantuar component = ((Component)(object)Plugin.ironZombie).GetComponent<UltimateIronGargantuar>();
			if (component != null)
			{
				Plugin.Recover((Zombie)(object)component.zombie, 500f, "终极巨人铁器死亡回血");
			}
		}
		foreach (Zombie item in allZombies)
		{
			if (!item.isMindControlled && !item.beforeDying && item.theZombieType == Plugin.theNewZombieType_b)
			{
				IronGuardGargantuar component2 = ((Component)(object)item).gameObject.GetComponent<IronGuardGargantuar>();
				if (component2 != null && !component2.isInDeathDelay)
				{
					Plugin.Recover(item, 500f, "守卫巨人铁器死亡回血");
				}
			}
		}
		return true;
	}

	[HarmonyPatch(typeof(Zombie), "Die")]
	[HarmonyPrefix]
	public static bool Die_Prefix(Zombie __instance, int reason)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (__instance.theZombieType == Plugin.theNewZombieType_b)
		{
			return false;
		}
		if (__instance.theZombieType == Plugin.theNewZombieType_a)
		{
			if ((UnityEngine.Object)(object)Plugin.ironZombie == (UnityEngine.Object)(object)__instance)
			{
				Plugin.FlagDestory();
				Plugin.ironZombie = null;
			}
			return true;
		}
		return true;
	}

	[HarmonyPatch(typeof(Tentacle), "Grab")]
	[HarmonyPrefix]
	private static bool Grab_Prefix(Tentacle __instance)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		Zombie targetZombie = __instance.targetZombie;
		if ((UnityEngine.Object)(object)targetZombie == null)
		{
			return true;
		}
		if ((UnityEngine.Object)(object)Plugin.ironZombie == null)
		{
			return true;
		}
		UltimateIronGargantuar component = ((Component)(object)Plugin.ironZombie).GetComponent<UltimateIronGargantuar>();
		if (component == null)
		{
			return true;
		}
		if (component.summonZombies.Contains(targetZombie))
		{
			__instance.targetZombie = null;
			return false;
		}
		if (targetZombie.theZombieType == Plugin.theNewZombieType_a)
		{
			__instance.targetZombie = null;
			return false;
		}
		return true;
	}

	[HarmonyPatch(typeof(Zombie), "Awake")]
	[HarmonyPostfix]
	public static void IronGargantuar_Awake_Postfix(Zombie __instance)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (__instance.theZombieType == Plugin.theNewZombieType_a)
			{
				if (((Component)(object)__instance).gameObject.GetComponent<UltimateIronGargantuar>() == null)
				{
					((Component)(object)__instance).gameObject.AddComponent<UltimateIronGargantuar>();
				}
				Plugin.ironZombie = __instance;
			}
			if (__instance.theZombieType == Plugin.theNewZombieType_b && ((Component)(object)__instance).gameObject.GetComponent<IronGuardGargantuar>() == null)
			{
				((Component)(object)__instance).gameObject.AddComponent<IronGuardGargantuar>();
			}
		}
		catch (Exception)
		{
		}
	}

	[HarmonyPatch(typeof(IronGargantuar), "DieEvent")]
	[HarmonyPrefix]
	public static bool DieEvent_Prefix(IronGargantuar __instance, int reason)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		_ = ((Zombie)__instance).theZombieType;
		_ = Plugin.theNewZombieType_a;
		if (((Zombie)__instance).theZombieType == Plugin.theNewZombieType_b)
		{
			return false;
		}
		return true;
	}

	[HarmonyPatch(typeof(IronGargantuar), "OnTriggerEnter2D")]
	[HarmonyPrefix]
	public static bool IronGargantuar_OnTriggerEnter2D_Prefix(IronGargantuar __instance, Collider2D collision)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (((Zombie)__instance).theZombieType == Plugin.theNewZombieType_b && ((UnityEngine.Object)(object)__instance == null || ((Zombie)__instance).beforeDying))
			{
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ManualLogSource log = Plugin.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(46, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("IronGargantuar_OnTriggerEnter2D_Prefix error: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
		return true;
	}

	[HarmonyPatch(typeof(IronGargantuar), "OnTriggerStay2D")]
	[HarmonyPrefix]
	public static bool IronGargantuar_OnTriggerStay2D_Prefix(IronGargantuar __instance, Collider2D collision)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (((Zombie)__instance).theZombieType == Plugin.theNewZombieType_b || ((Zombie)__instance).theZombieType == Plugin.theNewZombieType_a)
			{
				if (!((UnityEngine.Object)(object)__instance == null))
				{
					_ = ((Zombie)__instance).beforeDying;
				}
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ManualLogSource log = Plugin.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(45, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("IronGargantuar_OnTriggerStay2D_Prefix error: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
		return true;
	}

	[HarmonyPatch(typeof(Zombie), "KnockBack")]
	[HarmonyPrefix]
	public static bool KnockBack_Prefix(Zombie __instance, float x, Zombie.KnockBackReason reason)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (__instance.theZombieType == Plugin.theNewZombieType_a || __instance.theZombieType == Plugin.theNewZombieType_b)
		{
			return false;
		}
		return true;
	}

	[HarmonyPatch(typeof(Zombie), "SetMindControl")]
	[HarmonyPrefix]
	public static bool SetMindControl_Prefix(Zombie __instance, int controlLevel)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (__instance.theZombieType == Plugin.theNewZombieType_a || __instance.theZombieType == Plugin.theNewZombieType_b)
		{
			return false;
		}
		return true;
	}

	[HarmonyPatch(typeof(Zombie), "SetJalaed")]
	[HarmonyPrefix]
	public static bool SetJalaed_Prefix(Zombie __instance)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (__instance.theZombieType == Plugin.theNewZombieType_a)
			{
				return false;
			}
			return true;
		}
		catch (Exception t)
		{
			ManualLogSource log = Plugin.Log;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(24, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("SetJalaed_Prefix error: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(t);
			}
			log.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
		return true;
	}

	[HarmonyPatch(typeof(Zombie), "SetPoison")]
	[HarmonyPrefix]
	public static bool SetPoison_Prefix(Zombie __instance, float time)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (__instance.theZombieType == Plugin.theNewZombieType_a || __instance.theZombieType == Plugin.theNewZombieType_b)
			{
				return false;
			}
			return true;
		}
		catch (Exception t)
		{
			ManualLogSource log = Plugin.Log;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(24, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("SetPoison_Prefix error: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(t);
			}
			log.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
		return true;
	}

	[HarmonyPatch(typeof(Zombie), "AddPoisonLevel")]
	[HarmonyPrefix]
	public static bool AddPoisonLevel_Prefix(Zombie __instance)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (__instance.theZombieType == Plugin.theNewZombieType_a || __instance.theZombieType == Plugin.theNewZombieType_b)
			{
				return false;
			}
			return true;
		}
		catch (Exception t)
		{
			ManualLogSource log = Plugin.Log;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(29, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("AddPoisonLevel_Prefix error: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(t);
			}
			log.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
		return true;
	}

	[HarmonyPatch(typeof(Zombie), "SetEmbered")]
	[HarmonyPrefix]
	public static bool SetEmbered_Prefix(Zombie __instance, bool ulti)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (__instance.theZombieType == Plugin.theNewZombieType_a)
			{
				return false;
			}
			return true;
		}
		catch (Exception t)
		{
			ManualLogSource log = Plugin.Log;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(25, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("SetEmbered_Prefix error: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(t);
			}
			log.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
		return true;
	}

	[HarmonyPatch(typeof(Zombie), "Charred")]
	[HarmonyPrefix]
	public static bool Charred_Prefix(Zombie __instance, int damage, PlantType reportType, bool fix, DamageType damageType)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (__instance.theZombieType == Plugin.theNewZombieType_a)
		{
			return false;
		}
		return true;
	}

	[HarmonyPatch(typeof(Zombie), "BeSmall")]
	[HarmonyPrefix]
	public static bool BeSmall_Prefix(Zombie __instance, float scale)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (__instance.theZombieType == Plugin.theNewZombieType_a || __instance.theZombieType == Plugin.theNewZombieType_b)
		{
			return false;
		}
		return true;
	}

	[HarmonyPatch(typeof(Zombie), "Buttered")]
	[HarmonyPrefix]
	public static bool Buttered_Prefix(Zombie __instance, float time, bool sprite)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (__instance.theZombieType == Plugin.theNewZombieType_a || __instance.theZombieType == Plugin.theNewZombieType_b)
		{
			return false;
		}
		return true;
	}

	[HarmonyPatch(typeof(Zombie), "SetPortaled")]
	[HarmonyPrefix]
	public static bool SetPortaled_Prefix(Zombie __instance, float timer)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (__instance.theZombieType == Plugin.theNewZombieType_a || __instance.theZombieType == Plugin.theNewZombieType_b)
		{
			return false;
		}
		return true;
	}

	[HarmonyPatch(typeof(Zombie), "AddfreezeLevel")]
	[HarmonyPrefix]
	public static bool AddfreezeLevel_Prefix(Zombie __instance, int level)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (__instance.theZombieType == Plugin.theNewZombieType_a || __instance.theZombieType == Plugin.theNewZombieType_b)
		{
			return false;
		}
		return true;
	}

	[HarmonyPatch(typeof(Zombie), "SetFreeze")]
	[HarmonyPrefix]
	public static bool SetFreeze_Prefix(Zombie __instance, float time, int theFreezeLevel)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (__instance.theZombieType == Plugin.theNewZombieType_a || __instance.theZombieType == Plugin.theNewZombieType_b)
		{
			return false;
		}
		return true;
	}

	[HarmonyPatch(typeof(Zombie), "SetCold")]
	[HarmonyPrefix]
	public static bool SetCold_Prefix(Zombie __instance, float time)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (__instance.theZombieType == Plugin.theNewZombieType_a)
		{
			return false;
		}
		return true;
	}

	[HarmonyPatch(typeof(UltimateChomper), "Bite")]
	[HarmonyPrefix]
	public static bool Bite_Prefix(UltimateChomper __instance, Zombie zombie)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (zombie.theZombieType == Plugin.theNewZombieType_a || zombie.theZombieType == Plugin.theNewZombieType_b)
		{
			return false;
		}
		return true;
	}

	[HarmonyPatch(typeof(Mouse), "GetZombiesOnMouse")]
	[HarmonyPostfix]
	public static void Mouse_GetZombiesOnMouse_Postfix(Mouse __instance, ref Il2CppSystem.Collections.Generic.List<Zombie> __result)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if (__result == null || __result.Count == 0)
		{
			return;
		}
		for (int num = __result.Count - 1; num >= 0; num--)
		{
			if (UnpickableZombieTypes.Contains(__result[num].theZombieType))
			{
				__result.RemoveAt(num);
			}
		}
	}

	[HarmonyPatch(typeof(Mouse), "MoveZombie")]
	[HarmonyPrefix]
	public static bool MoveZombie_Prefix(Mouse __instance, Zombie zombie, float x, int row)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (zombie.theZombieType == Plugin.theNewZombieType_a || zombie.theZombieType == Plugin.theNewZombieType_b)
		{
			return false;
		}
		return true;
	}

	private static IEnumerator DelayedTriggerDeathDelay(IronGuardGargantuar guardComponent)
	{
		yield return null;
		if (guardComponent != null && (UnityEngine.Object)(object)guardComponent.zombie != null && ((Zombie)guardComponent.zombie).theHealth == 1)
		{
			guardComponent.TriggerDeathDelay();
		}
	}

	[HarmonyPatch(typeof(IronGargantuar), "BodyTakeDamage")]
	[HarmonyPrefix]
	public static bool IronGargantuar_BodyTakeDamage_Prefix(IronGargantuar __instance, ref int theDamage)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		bool isEnabled = true;
		try
		{
			int instanceID = ((UnityEngine.Object)(object)__instance).GetInstanceID();
			if (UltimateIronGargantuar.healingZombieIds.Contains(instanceID))
			{
				theDamage = 0;
				return true;
			}
			if (((Zombie)__instance).theZombieType == Plugin.theNewZombieType_a)
			{
				UltimateIronGargantuar component = ((Component)(object)__instance).gameObject.GetComponent<UltimateIronGargantuar>();
				if (component == null)
				{
					return true;
				}
				if (component.isFlagActive1 || component.isFlagActive2 || component.isGrapActive || component.isGrap1Active || component.isKickActive || component.isSmashActive)
				{
					theDamage = 0;
					return true;
				}
				IronGuardGargantuar ironGuardGargantuar = null;
				if (component.summonZombies != null)
				{
					foreach (Zombie summonZombie in component.summonZombies)
					{
						if (!((UnityEngine.Object)(object)summonZombie == null))
						{
							ironGuardGargantuar = ((Component)(object)summonZombie).GetComponent<IronGuardGargantuar>();
						}
					}
				}
				if (component.flag2Used)
				{
					if (theDamage > 5000)
					{
						theDamage = 5000;
					}
				}
				else if (theDamage > 1000)
				{
					theDamage = 1000;
				}
				int instanceID2 = ((UnityEngine.Object)(object)__instance).GetInstanceID();
				float time = Time.time;
				bool flag = component.isRandomLaserActive || component.isLaser1Active || component.isLaserActive || component.isHealLaserActive;
				if (ironGuardGargantuar != null && !ironGuardGargantuar.isInDeathDelay && component.flag2Used)
				{
					flag = true;
				}
				if (flag && lastDamageLimitTime.TryGetValue(instanceID2, out var value))
				{
					float num = 1.5f;
					if (component.flag2Used)
					{
						num = 3f;
					}
					else if (component.flag1Used)
					{
						num = 2f;
					}
					if (time - value < num)
					{
						theDamage = 0;
						return true;
					}
				}
				lastDamageLimitTime[instanceID2] = time;
			}
			if (((Zombie)__instance).theZombieType == Plugin.theNewZombieType_b)
			{
				IronGuardGargantuar component2 = ((Component)(object)__instance).gameObject.GetComponent<IronGuardGargantuar>();
				if (component2 != null && component2.isInDeathDelay)
				{
					theDamage = 0;
					return true;
				}
				if (component2 != null && component2.isUltimateInRange)
				{
					theDamage = 0;
					((Zombie)component2.zombie).UpdateHealthText();
					return true;
				}
				if (theDamage > 2000)
				{
					theDamage = 2000;
				}
				if (component2 != null && component2.isInDeathDelay)
				{
					theDamage = 0;
					ManualLogSource log = Plugin.Log;
					if (log != null)
					{
						BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(41, 2, ref isEnabled);
						if (isEnabled)
						{
							bepInExInfoLogInterpolatedStringHandler.AppendLiteral("guard BodyTakeDamage: 防止血量降至0，伤害调整为");
							bepInExInfoLogInterpolatedStringHandler.AppendFormatted(theDamage);
							bepInExInfoLogInterpolatedStringHandler.AppendLiteral("，当前血量=");
							bepInExInfoLogInterpolatedStringHandler.AppendFormatted(((Zombie)__instance).theHealth);
						}
						log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
					}
				}
				if (component2 != null && theDamage > 0)
				{
					component2.OnTakeDamage(theDamage);
				}
			}
		}
		catch (Exception ex)
		{
			ManualLogSource log = Plugin.Log;
			if (log != null)
			{
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(44, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("IronGargantuar_BodyTakeDamage_Prefix error: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
		return true;
	}

	[HarmonyPatch(typeof(Zombie), "TakeDamage")]
	[HarmonyPrefix]
	public static bool IronGargantuar_TakeDamage_Prefix(Zombie __instance, DamageType theDamageType, ref int theDamage, bool fix)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			int instanceID = ((UnityEngine.Object)(object)__instance).GetInstanceID();
			if (UltimateIronGargantuar.healingZombieIds.Contains(instanceID))
			{
				theDamage = 0;
				return true;
			}
			if (__instance.theZombieType == Plugin.theNewZombieType_a)
			{
				UltimateIronGargantuar component = ((Component)(object)__instance).gameObject.GetComponent<UltimateIronGargantuar>();
				if (component == null)
				{
					return true;
				}
				if (component.isFlagActive1 || component.isFlagActive2 || component.isGrapActive || component.isGrap1Active || component.isKickActive || component.isSmashActive)
				{
					theDamage = 0;
					return true;
				}
				IronGuardGargantuar ironGuardGargantuar = null;
				if (component.summonZombies != null)
				{
					foreach (Zombie summonZombie in component.summonZombies)
					{
						if (!((UnityEngine.Object)(object)summonZombie == null))
						{
							ironGuardGargantuar = ((Component)(object)summonZombie).GetComponent<IronGuardGargantuar>();
						}
					}
				}
				if (component.flag2Used)
				{
					if (theDamage > 5000)
					{
						theDamage = 5000;
					}
				}
				else if (theDamage > 1000)
				{
					theDamage = 1000;
				}
				int instanceID2 = component.GetInstanceID();
				float time = Time.time;
				bool flag = component.isRandomLaserActive || component.isLaser1Active || component.isLaserActive || component.isHealLaserActive;
				if (ironGuardGargantuar != null && !ironGuardGargantuar.isInDeathDelay && component.flag2Used)
				{
					flag = true;
				}
				if (flag && lastDamageLimitTime.TryGetValue(instanceID2, out var value))
				{
					float num = 1.5f;
					if (component.flag2Used)
					{
						num = 3f;
					}
					else if (component.flag1Used)
					{
						num = 2f;
					}
					if (time - value < num)
					{
						theDamage = 0;
						return true;
					}
				}
				lastDamageLimitTime[instanceID2] = time;
			}
			else if (__instance.theZombieType == Plugin.theNewZombieType_b)
			{
				IronGuardGargantuar component2 = ((Component)(object)__instance).gameObject.GetComponent<IronGuardGargantuar>();
				if (component2 != null && component2.isInDeathDelay)
				{
					theDamage = 0;
					return true;
				}
				if (component2 != null && component2.isUltimateInRange)
				{
					theDamage = 0;
					((Zombie)component2.zombie).UpdateHealthText();
					return true;
				}
				if (theDamage > 2000)
				{
					theDamage = 2000;
				}
				if (component2 != null && component2.isInDeathDelay)
				{
					theDamage = 0;
				}
				if (component2 != null && theDamage > 0)
				{
					component2.OnTakeDamage(theDamage);
				}
			}
		}
		catch (Exception ex)
		{
			ManualLogSource log = Plugin.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(41, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("IronGargantuar_TakeDamagee_Prefix error: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
		return true;
	}

	[HarmonyPatch(typeof(IronGargantuar), "DieEvent")]
	[HarmonyPostfix]
	public static void IronGargantuar_DieEvent_Postfix(IronGargantuar __instance, int reason)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (((Zombie)__instance).theZombieType == Plugin.theNewZombieType_a)
			{
				int instanceID = ((UnityEngine.Object)(object)__instance).GetInstanceID();
				lastDamageLimitTime.Remove(instanceID);
			}
		}
		catch (Exception ex)
		{
			ManualLogSource log = Plugin.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(34, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("IronGargantuar_Die_Postfix error: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	[HarmonyPatch(typeof(TypeMgr), "IsBossZombie")]
	[HarmonyPostfix]
	public static void IsBossZombie_Postfix(ref ZombieType theZombieType, ref bool __result)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between I4 and Unknown
		if ((int)theZombieType == (int)Plugin.theNewZombieType_a)
		{
			__result = true;
		}
	}

	[HarmonyPatch(typeof(TypeMgr), "UltimateZombie")]
	[HarmonyPostfix]
	private static void UltimateZombie_Postfix(ref ZombieType theZombieType, ref bool __result)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between I4 and Unknown
		if ((int)theZombieType == (int)Plugin.theNewZombieType_a)
		{
			__result = true;
		}
	}

	[HarmonyPatch(typeof(Zombie), "SetCold")]
	[HarmonyPrefix]
	public static bool IronGargantuar_SetCold_Prefix(Zombie __instance, float time, int coldLevel, bool fromFreeze)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (__instance.theZombieType != Plugin.theNewZombieType_a)
		{
			return true;
		}
		return false;
	}

	[HarmonyPatch(typeof(Zombie), "SetFreeze")]
	[HarmonyPrefix]
	public static bool IronGargantuar_SetFreeze_Prefix(Zombie __instance, float time, int theFreezeLevel)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (__instance.theZombieType != Plugin.theNewZombieType_a)
		{
			return true;
		}
		return false;
	}

	[HarmonyPatch(typeof(Zombie), "Buttered")]
	[HarmonyPrefix]
	public static bool IronGargantuar_Buttered_Prefix(Zombie __instance, float time, bool sprite)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (__instance.theZombieType != Plugin.theNewZombieType_a)
		{
			return true;
		}
		return false;
	}

	[HarmonyPatch(typeof(Zombie), "SetPoison")]
	[HarmonyPrefix]
	public static bool IronGargantuar_SetPoison_Prefix(Zombie __instance, float time)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (__instance.theZombieType != Plugin.theNewZombieType_a)
		{
			return true;
		}
		return false;
	}

	[HarmonyPatch(typeof(Zombie), "Garliced")]
	[HarmonyPrefix]
	public static bool IronGargantuar_Garliced_Prefix(Zombie __instance, bool playSound, bool certainRow)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (__instance.theZombieType != Plugin.theNewZombieType_a)
		{
			return true;
		}
		return false;
	}

	[HarmonyPatch(typeof(Zombie), "SetJalaed")]
	[HarmonyPrefix]
	public static bool IronGargantuar_SetJalaed_Prefix(Zombie __instance)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (__instance.theZombieType != Plugin.theNewZombieType_a)
		{
			return true;
		}
		return false;
	}

	[HarmonyPatch(typeof(Zombie), "SetEmbered")]
	[HarmonyPrefix]
	public static bool IronGargantuar_SetEmbered_Prefix(Zombie __instance, bool ulti)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (__instance.theZombieType != Plugin.theNewZombieType_a)
		{
			return true;
		}
		return false;
	}

	[HarmonyPatch(typeof(CreateZombie), "SetZombieWithMindControl")]
	[HarmonyPrefix]
	public static bool SetZombieWithMindControl_Prefix(CreateZombie __instance, int theRow, ZombieType theZombieType, float theX, bool withEffect)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		if (theZombieType == Plugin.theNewZombieType_a || theZombieType == Plugin.theNewZombieType_b)
		{
			return false;
		}
		return true;
	}

	[HarmonyPatch(typeof(Zombie), "SetMindControl")]
	[HarmonyPrefix]
	public static bool IronGargantuar_SetMindControl_Prefix(Zombie __instance, int controlLevel)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (__instance.theZombieType == Plugin.theNewZombieType_a || __instance.theZombieType == Plugin.theNewZombieType_b)
		{
			return false;
		}
		return true;
	}

	[HarmonyPatch(typeof(CreateZombie), "SetZombie")]
	[HarmonyPrefix]
	public static bool SetZombie_Prefix(CreateZombie __instance, ref int theRow, ref ZombieType theZombieType, ref float theX, bool isMindControlled)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between I4 and Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Invalid comparison between I4 and Unknown
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		if ((int)theZombieType == (int)Plugin.theNewZombieType_a)
		{
			if (theRow == 0 || theRow == 1)
			{
				theRow = 2;
			}
			if (theRow == Board.Instance.rowNum - 1 || theRow == Board.Instance.rowNum - 2)
			{
				theRow = 3;
			}
			theX = 6f;
			if ((UnityEngine.Object)(object)Plugin.ironZombie != null && Plugin.ironZombie.theHealth >= 0)
			{
				theZombieType = (ZombieType)39;
				return true;
			}
		}
		if ((int)theZombieType == (int)Plugin.theNewZombieType_b)
		{
			foreach (Zombie allZombie in Lawnf.GetAllZombies(false))
			{
				if ((UnityEngine.Object)(object)allZombie != null && allZombie.theZombieType == Plugin.theNewZombieType_b)
				{
					theZombieType = (ZombieType)39;
					return true;
				}
			}
		}
		return true;
	}

	[HarmonyPatch(typeof(IronGargantuar), "LoseIronHead")]
	[HarmonyPostfix]
	public static void IronGargantuar_LoseIronHead_Postfix(IronGargantuar __instance)
	{
		try
		{
			_ = ((Component)(object)__instance).gameObject.GetComponent<UltimateIronGargantuar>() != null;
		}
		catch (Exception ex)
		{
			ManualLogSource log = Plugin.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(41, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("IronGargantuar_TurnAround_Postfix error: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	static IronGargantuarPatches()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
	}
}
