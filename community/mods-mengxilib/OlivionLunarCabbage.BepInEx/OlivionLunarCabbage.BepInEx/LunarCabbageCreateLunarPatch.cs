using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace OlivionLunarCabbage.BepInEx;

[HarmonyPatch(typeof(LunarCabbage), "CreateLunar")]
public static class LunarCabbageCreateLunarPatch
{
	[HarmonyPrefix]
	public static bool Prefix(Board board)
	{
		Lunar instance = Lunar.Instance;
		if ((Object)(object)instance != null && ((Component)(object)instance).gameObject != null && ((Component)(object)instance).gameObject.activeInHierarchy)
		{
			LunarDurationHelper.ExtendLunarDuration(instance);
			Core.Instance?.Log.LogInfo("OblivionLunarCabbage: 月亮已存在，延长持续时间（拦截 CreateLunar）");
			return false;
		}
		return true;
	}
}
