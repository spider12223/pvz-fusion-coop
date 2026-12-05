using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using Il2CppSystem;
using UnityEngine;

namespace MengxiLib.MelonLoader.Patch;

[HarmonyPatch(typeof(TravelStoreWindow))]
public static class TravelStoreWindowPatch
{
	[HarmonyPatch("SetType")]
	[HarmonyPostfix]
	public static void Postfix(TravelStoreWindow __instance, Il2CppSystem.Object buff)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		var (item, item2) = __instance.GeneralSet(buff);
		if (CustomCore.CustomBuffsBg.ContainsKey((item, item2)))
		{
			__instance.SetBackground((TravelStoreWindow.BgType)CustomCore.CustomBuffsBg[(item, item2)]);
		}
		if (CustomCore.CustomBuffIcon.ContainsKey((item, item2)))
		{
			if (((BaseWindow)__instance).show != null)
			{
				UnityEngine.Object.Destroy(((BaseWindow)__instance).show);
			}
			((BaseWindow)__instance).SetPlant(CustomCore.CustomBuffIcon[(item, item2)]);
		}
	}
}
