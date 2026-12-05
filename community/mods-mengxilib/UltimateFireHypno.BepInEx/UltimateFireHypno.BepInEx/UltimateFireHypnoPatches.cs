using Il2Cpp;
using MelonLoader;
using System;
using System.Collections;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace UltimateFireHypno.BepInEx;

[HarmonyPatch]
public static class UltimateFireHypnoPatches
{
	[HarmonyPatch(typeof(Plant), "TakeDamage")]
	public static class PlantTakeDamagePatch
	{
		[HarmonyPrefix]
		public static void Prefix(Plant __instance, ref int damage, IDamageMaker damageFrom, DamageType damageType)
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Invalid comparison between Unknown and I4
			if (!((UnityEngine.Object)(object)__instance == null) && (int)__instance.thePlantType == 5190)
			{
				Zombie val = null;
				try
				{
					val = ((Il2CppObjectBase)(object)damageFrom)?.TryCast<Zombie>();
				}
				catch
				{
				}
				if (!((UnityEngine.Object)(object)val == null))
				{
					damage = 0;
				}
			}
		}

		[HarmonyPostfix]
		public static void Postfix(Plant __instance, IDamageMaker damageFrom)
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Invalid comparison between Unknown and I4
			if (!((UnityEngine.Object)(object)__instance == null) && (int)__instance.thePlantType == 5190)
			{
				Zombie val = null;
				try
				{
					val = ((Il2CppObjectBase)(object)damageFrom)?.TryCast<Zombie>();
				}
				catch
				{
				}
				if ((UnityEngine.Object)(object)val == null)
				{
					UltimateFireHypnoComponent.CharmZombiesEatingPlant(__instance);
				}
				else
				{
					UltimateFireHypnoComponent.CharmZombie(val);
				}
			}
		}
	}

	[HarmonyPatch(typeof(UltimateHypno), "Update")]
	[HarmonyPostfix]
	public static void Update_Postfix(UltimateHypno __instance)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if (!((UnityEngine.Object)(object)__instance == null) && (int)((Plant)__instance).thePlantType == 5190)
		{
			((Component)(object)__instance).GetComponent<UltimateFireHypnoComponent>()?.RestoreChargeAfterNativeUpdate();
		}
	}

	[HarmonyPatch(typeof(UltimateHypno), "PlantShootUpdate")]
	[HarmonyPrefix]
	public static bool PlantShootUpdate_Prefix(UltimateHypno __instance)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)__instance == null || (int)((Plant)__instance).thePlantType != 5190)
		{
			return true;
		}
		UltimateFireHypnoComponent component = ((Component)(object)__instance).GetComponent<UltimateFireHypnoComponent>();
		if (component == null)
		{
			return true;
		}
		try
		{
			component.HandlePlantShootUpdate(__instance);
		}
		catch
		{
		}
		return false;
	}

	[HarmonyPatch(typeof(UltimateHypno), "Shoot1")]
	[HarmonyPrefix]
	public static bool Shoot1_Prefix(UltimateHypno __instance, ref Bullet __result)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)__instance == null || (int)((Plant)__instance).thePlantType != 5190)
		{
			return true;
		}
		UltimateFireHypnoComponent component = ((Component)(object)__instance).GetComponent<UltimateFireHypnoComponent>();
		if (component == null)
		{
			__result = null;
			return false;
		}
		__result = component.MyAnimShoot();
		return false;
	}

	[HarmonyPatch(typeof(Shooter), "AnimShoot")]
	[HarmonyPrefix]
	public static bool AnimShoot_Prefix(Shooter __instance, ref Bullet __result)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)__instance == null || (int)((Plant)__instance).thePlantType != 5190)
		{
			return true;
		}
		UltimateFireHypnoComponent component = ((Component)(object)__instance).GetComponent<UltimateFireHypnoComponent>();
		if (component == null)
		{
			return true;
		}
		__result = component.MyAnimShoot();
		return false;
	}

	[HarmonyPatch(typeof(Shooter), "AnimShoot2")]
	[HarmonyPrefix]
	public static bool AnimShoot2_Prefix(Shooter __instance)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)__instance == null || (int)((Plant)__instance).thePlantType != 5190)
		{
			return true;
		}
		UltimateFireHypnoComponent component = ((Component)(object)__instance).GetComponent<UltimateFireHypnoComponent>();
		if (component == null)
		{
			return true;
		}
		component.MyAnimShoot();
		return false;
	}

	[HarmonyPatch(typeof(UltimateHypno), "UseItem")]
	[HarmonyPrefix]
	public static bool UseItem_Prefix(UltimateHypno __instance, BucketType type, Bucket bucket, ref bool __result)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)__instance == null || (int)((Plant)__instance).thePlantType != 5190)
		{
			return true;
		}
		UltimateFireHypnoComponent component = ((Component)(object)__instance).GetComponent<UltimateFireHypnoComponent>();
		if (component == null)
		{
			return true;
		}
		try
		{
			if ((UnityEngine.Object)(object)bucket != null && ((Component)(object)bucket).gameObject != null)
			{
				UnityEngine.Object.Destroy(((Component)(object)bucket).gameObject);
			}
		}
		catch
		{
		}
		UltimateFireHypnoComponent.CastFullScreenFire((Plant)(object)__instance);
		component.AddCharge(1);
		__result = true;
		return false;
	}

	[HarmonyPatch(typeof(Plant), "Die")]
	[HarmonyPrefix]
	public static void PlantDie_Prefix(Plant __instance, Plant.DieReason reason)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if (!((UnityEngine.Object)(object)__instance == null) && (int)__instance.thePlantType == 5190)
		{
			((Component)(object)__instance).GetComponent<UltimateFireHypnoComponent>()?.OnPlantDie();
		}
	}

	[HarmonyPatch(typeof(CreateZombie), "SetZombie", new Type[]
	{
		typeof(int),
		typeof(ZombieType),
		typeof(float),
		typeof(bool)
	})]
	[HarmonyPostfix]
	public static void SetZombie_Postfix(Zombie __result, bool isMindControlled)
	{
		ScheduleYinHuoCheck(__result, isMindControlled);
	}

	private static void ScheduleYinHuoCheck(Zombie zombie, bool isMindControlled)
	{
		if ((((UnityEngine.Object)(object)zombie == null) | isMindControlled) || zombie.isMindControlled || (UnityEngine.Object)(object)Board.Instance == null || (UnityEngine.Object)(object)CreateZombie.Instance == null)
		{
			return;
		}
		try
		{
			((MonoBehaviour)(object)CreateZombie.Instance).StartCoroutine(CoApplyYinHuoOnSpawn(zombie));
		}
		catch
		{
			UltimateFireHypnoComponent.TryApplyYinHuoOnZombieSpawn(zombie);
		}
	}

	private static IEnumerator CoApplyYinHuoOnSpawn(Zombie zombie)
	{
		yield return null;
		if (!((UnityEngine.Object)(object)zombie == null))
		{
			UltimateFireHypnoComponent.TryApplyYinHuoOnZombieSpawn(zombie);
		}
	}
}
