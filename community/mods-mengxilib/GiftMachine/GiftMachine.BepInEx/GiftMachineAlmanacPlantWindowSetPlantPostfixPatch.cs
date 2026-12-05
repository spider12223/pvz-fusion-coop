using Il2Cpp;
using MelonLoader;
using System;
using System.Reflection;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace GiftMachine.BepInEx;

[HarmonyPatch]
internal static class GiftMachineAlmanacPlantWindowSetPlantPostfixPatch
{
	private static Type _almanacPlantWindowType;

	private static bool Prepare()
	{
		_almanacPlantWindowType = AccessTools.TypeByName("AlmanacPlantWindow");
		if (_almanacPlantWindowType != null)
		{
			return AccessTools.Method(_almanacPlantWindowType, "SetPlant", new Type[1] { typeof(PlantType) }) != null;
		}
		return false;
	}

	[HarmonyTargetMethod]
	private static MethodBase TargetMethod()
	{
		return AccessTools.Method(_almanacPlantWindowType, "SetPlant", new Type[1] { typeof(PlantType) });
	}

	[HarmonyPostfix]
	[HarmonyPriority(0)]
	private static void Postfix(object __instance, PlantType thePlantType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Invalid comparison between Unknown and I4
		if ((int)thePlantType != 5146)
		{
			return;
		}
		try
		{
			if (!(__instance is Component component))
			{
				return;
			}
			foreach (Plant componentsInChild in component.GetComponentsInChildren<Plant>(includeInactive: true))
			{
				if (!((UnityEngine.Object)(object)componentsInChild == null) && !(((Il2CppObjectBase)(object)componentsInChild).Pointer == IntPtr.Zero) && (int)componentsInChild.thePlantType == 5146)
				{
					GiftMachineVisualScale.TryApply(componentsInChild);
					GiftMachineGridSnap.TrySnapAlmanacPreviewOnly(componentsInChild);
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[GiftMachine] AlmanacPlantWindow.SetPlant: " + ex.Message);
		}
	}
}
