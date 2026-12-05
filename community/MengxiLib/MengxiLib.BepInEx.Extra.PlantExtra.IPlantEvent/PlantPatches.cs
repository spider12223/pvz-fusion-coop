using Il2Cpp;
using MelonLoader;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using HarmonyLib;
using UnityEngine;

namespace MengxiLib.MelonLoader.Extra.PlantExtra.IPlantEvent;

public static class PlantPatches
{
	[HarmonyPatch]
	[HarmonyPriority(800)]
	public static class PlantDiePatch
	{
		[HarmonyTargetMethods]
		public static IEnumerable<MethodBase> GetTargetMethods()
		{
			return SystemTools.GetAllMethods(SystemTools.GetAllDerivedTypes(typeof(Plant)), "Die", BindingFlags.Default.AddAllAccess().AddInstance().AddDeclaredOnly());
		}

		[HarmonyPrefix]
		public static void PreDie(Plant __instance, Plant.DieReason __0)
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			if ((Object)(object)__instance != null && PlantEvent.HasEventComp((Component)(object)__instance))
			{
				PlantEvent.DieEvent((Component)(object)__instance, __0, TriggerType.Pre);
			}
		}

		[HarmonyPostfix]
		public static void PostDie(Plant __instance, Plant.DieReason __0)
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			if ((Object)(object)__instance != null && PlantEvent.HasEventComp((Component)(object)__instance))
			{
				PlantEvent.DieEvent((Component)(object)__instance, __0, TriggerType.Post);
			}
		}
	}

	[HarmonyPatch]
	[HarmonyPriority(800)]
	public static class Plant_PlantUpdatePatch
	{
		[HarmonyTargetMethods]
		public static IEnumerable<MethodBase> GetTargetMethods()
		{
			return SystemTools.GetAllMethods(SystemTools.GetAllDerivedTypes(typeof(Plant)), "PlantUpdate", BindingFlags.Default.AddAllAccess().AddInstance().AddDeclaredOnly());
		}

		[HarmonyPrefix]
		public static void PrePlantUpdate(Plant __instance, ref bool __state)
		{
			if ((Object)(object)__instance != null && PlantEvent.HasEventComp((Component)(object)__instance) && __instance.attributeCountdown > 0f && __instance.attributeCountdown - Time.deltaTime * __instance.attributeSpeed <= 0f)
			{
				__state = true;
				PlantEvent.AttributeEvent((Component)(object)__instance, TriggerType.Pre);
			}
		}

		[HarmonyPostfix]
		public static void PostPlantUpdate(Plant __instance, bool __state)
		{
			if ((Object)(object)__instance != null && PlantEvent.HasEventComp((Component)(object)__instance) && __state)
			{
				PlantEvent.AttributeEvent((Component)(object)__instance, TriggerType.Post);
			}
		}
	}

	private const string UPDATE = "Plant_Update";

	private const string FIXEDUPDATE = "Plant_FixedUpdate";

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static async Task LocalMethod(Plant plant, TriggerType trigger, string callData)
	{
		if (!(callData == "Plant_Update"))
		{
			if (callData == "Plant_FixedUpdate" && (Object)(object)plant != null && PlantEvent.HasEventComp((Component)(object)plant))
			{
				PlantEvent.OnFixedUpdate((Component)(object)plant, plant, trigger);
			}
		}
		else if ((Object)(object)plant != null && PlantEvent.HasEventComp((Component)(object)plant))
		{
			PlantEvent.OnUpdate((Component)(object)plant, trigger);
		}
	}
}
