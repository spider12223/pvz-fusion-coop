using Il2Cpp;
using MelonLoader;
using System;
using System.Reflection;
using HarmonyLib;

namespace MengxiLib.MelonLoader.Patch;

[HarmonyPatch]
public static class OptionMenuPatch
{
	[HarmonyTargetMethod]
	public static MethodBase GetTargetMethod()
	{
		Type[] nestedTypes = typeof(OptionMenu).GetNestedTypes(BindingFlags.Instance | BindingFlags.Public);
		for (int i = 0; i < nestedTypes.Length; i++)
		{
			MethodInfo method = nestedTypes[i].GetMethod("_OnLockAlmanacMenu_b__0", BindingFlags.Instance | BindingFlags.Public);
			if (method != null)
			{
				return method;
			}
		}
		return null;
	}

	[HarmonyPostfix]
	public static void PostOnLockAlmanacMenu()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		foreach (PlantType allPlant in GameAPP.resourcesManager.allPlants)
		{
			if (!GameAPP.config.meetPlant_runTime.Contains(allPlant))
			{
				GameAPP.config.meetPlant_runTime.Add(allPlant);
			}
		}
	}
}
