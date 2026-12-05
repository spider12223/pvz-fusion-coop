using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace WildUltimateChomper.BepInEx;

public static class PickaxeProtectionPatch
{
	[HarmonyPatch(typeof(Pickaxe_a), "ZombieUpdate")]
	public class Pickaxe_aZombieUpdatePatch
	{
		[HarmonyPrefix]
		public static bool Prefix(Pickaxe_a __instance)
		{
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Invalid comparison between Unknown and I4
			try
			{
				if ((((UnityEngine.Object)(object)__instance != null) ? ((Zombie)__instance).theAttackTarget : null) != null)
				{
					Plant val = ((Il2CppObjectBase)(object)((Zombie)__instance).theAttackTarget).TryCast<Plant>();
					if ((UnityEngine.Object)(object)val != null && (int)val.thePlantType == 5187)
					{
						return false;
					}
				}
			}
			catch (Exception ex)
			{
				Debug.LogError("WildUltimateChomper Pickaxe_aZombieUpdatePatch: 错误 - " + ex.Message + "\n" + ex.StackTrace);
			}
			return true;
		}
	}

	[HarmonyPatch(typeof(PickaxeZombie), "ZombieUpdate")]
	public class PickaxeZombieZombieUpdatePatch
	{
		[HarmonyPrefix]
		public static bool Prefix(PickaxeZombie __instance)
		{
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Invalid comparison between Unknown and I4
			try
			{
				if ((((UnityEngine.Object)(object)__instance != null) ? ((Zombie)__instance).theAttackTarget : null) != null)
				{
					Plant val = ((Il2CppObjectBase)(object)((Zombie)__instance).theAttackTarget).TryCast<Plant>();
					if ((UnityEngine.Object)(object)val != null && (int)val.thePlantType == 5187)
					{
						return false;
					}
				}
			}
			catch (Exception ex)
			{
				Debug.LogError("WildUltimateChomper PickaxeZombieZombieUpdatePatch: 错误 - " + ex.Message + "\n" + ex.StackTrace);
			}
			return true;
		}
	}
}
