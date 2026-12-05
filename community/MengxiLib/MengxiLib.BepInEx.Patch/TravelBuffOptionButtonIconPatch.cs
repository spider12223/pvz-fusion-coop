using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using Il2CppSystem;
using UnityEngine;

namespace MengxiLib.MelonLoader.Patch;

[HarmonyPatch(typeof(TravelBuffOptionButton))]
public static class TravelBuffOptionButtonIconPatch
{
	[HarmonyPatch("SetBuff")]
	[HarmonyPrefix]
	public static void PreSetBuff(TravelBuffOptionButton __instance, Il2CppSystem.Object buff)
	{
		__instance.GeneralSet(buff);
	}

	[HarmonyPatch("SetBuff")]
	[HarmonyPostfix]
	public static void PostSetBuff(TravelBuffOptionButton __instance)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		(BuffType, int) key = __instance.TryGetTypeAndID();
		if (CustomCore.CustomBuffsBg.ContainsKey(key))
		{
			__instance.SetBackground((TravelBuffOptionButton.BgType)CustomCore.CustomBuffsBg[key]);
		}
		if (CustomCore.CustomBuffIcon.ContainsKey(key))
		{
			if (__instance.show.IsObjExist())
			{
				UnityEngine.Object.Destroy(__instance.show.gameObject);
			}
			__instance.SetPlant(CustomCore.CustomBuffIcon[key]);
		}
	}
}
