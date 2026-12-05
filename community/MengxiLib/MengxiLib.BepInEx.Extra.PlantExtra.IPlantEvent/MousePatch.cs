using Il2Cpp;
using MelonLoader;
using System.Runtime.CompilerServices;
using HarmonyLib;
using MengxiLib.MelonLoader.Utility;
using UnityEngine;

namespace MengxiLib.MelonLoader.Extra.PlantExtra.IPlantEvent;

[HarmonyPatch(typeof(Mouse))]
[HarmonyPriority(800)]
public static class MousePatch
{
	private static ResetSig sig = false;

	[HarmonyPatch("LeftClickWithNothing")]
	[HarmonyPrefix]
	public static bool PreLeftClickWithNothing(Mouse __instance)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)__instance.board != null && __instance.board.boardTag.isIZ)
		{
			return true;
		}
		return PreLeftClickWithNothingCore(__instance);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool PreLeftClickWithNothingCore(Mouse instance)
	{
		bool flag = false;
		bool flag2 = false;
		Camera.main.ScreenToWorldPoint(Input.mousePosition);
		foreach (Plant item3 in instance.GetPlantsOnMouse())
		{
			if (!((Object)(object)item3 == null))
			{
				(bool block, bool success) tuple = PlantEvent.OnClicked((Component)(object)item3, instance, flag2, TriggerType.Pre);
				bool item = tuple.block;
				bool item2 = tuple.success;
				flag |= item;
				flag2 |= item2;
			}
		}
		return !flag;
	}

	[HarmonyPatch("LeftClickWithNothing")]
	[HarmonyPostfix]
	public static void PostLeftClickWithNothing(Mouse __instance)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)__instance.board != null) || !__instance.board.boardTag.isIZ)
		{
			PostLeftClickWithNothingCore(__instance);
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void PostLeftClickWithNothingCore(Mouse instance)
	{
		bool flag = false;
		Camera.main.ScreenToWorldPoint(Input.mousePosition);
		foreach (Plant item2 in instance.GetPlantsOnMouse())
		{
			if (!((Object)(object)item2 == null))
			{
				bool item = PlantEvent.OnClicked((Component)(object)item2, instance, flag, TriggerType.Post).success;
				flag |= item;
			}
		}
	}

	[HarmonyPatch("LeftClickWithSomeThing")]
	[HarmonyPrefix]
	public static bool PreLeftClickWithSomeThing(Mouse __instance, out Plant? __state)
	{
		bool flag = false;
		if (__instance.theItemOnMouse != null && __instance.theItemOnMouse.name == "cannon" && __instance.mouseX > -6.5f && (Object)(object)__instance.cannonPlant != null)
		{
			flag |= PlantEvent.SetTargetByMouse((Component)(object)__instance.cannonPlant, __instance, TriggerType.Pre);
			if (PlantEvent.GetCachedCompCount((Component)(object)__instance.cannonPlant) > 0 && !flag)
			{
				sig.Set();
			}
		}
		__state = __instance.cannonPlant;
		return !flag;
	}

	[HarmonyPatch("LeftClickWithSomeThing")]
	[HarmonyPostfix]
	public static void PostLeftClickWithSomeThing(Mouse __instance, Plant? __state)
	{
		if (__instance.theItemOnMouse != null && __instance.theItemOnMouse.name == "cannon")
		{
			if (__instance.mouseX > -6.5f && (Object)(object)__state != null)
			{
				PlantEvent.SetTargetByMouse((Component)(object)__state, __instance, TriggerType.Post);
			}
			__instance.ClearItemOnMouse(true);
		}
	}

	[HarmonyPatch("ClearItemOnMouse")]
	[HarmonyPrefix]
	public static bool PreClearItemOnMouse()
	{
		if (sig.Reset())
		{
			return false;
		}
		return true;
	}

	[HarmonyPatch("Awake")]
	[HarmonyPrefix]
	public static void PreAwake(Mouse __instance)
	{
		MouseBehaviour? orAddComponent = ((Component)(object)__instance).GetOrAddComponent<MouseBehaviour>();
		if ((object)orAddComponent != null)
		{
			orAddComponent.mouse = __instance;
		}
	}

	[HarmonyPatch("Update")]
	[HarmonyPrefix]
	public static void PreUpdate()
	{
		MouseBehaviour.Instance.ProcMouse(TriggerType.Pre);
	}

	[HarmonyPatch("Update")]
	[HarmonyPostfix]
	public static void PostUpdate()
	{
		MouseBehaviour.Instance.ProcMouse(TriggerType.Post);
	}
}
