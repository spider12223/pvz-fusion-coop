using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace MengxiLib.MelonLoader.Patch;

[HarmonyPatch(typeof(TravelStore))]
public static class TravelStorePatch
{
	[HarmonyPatch("SetCost")]
	[HarmonyPostfix]
	public static void PostRefreshBuff(ref TravelStoreWindow window)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		var (item, item2) = window.TryGetTypeAndID();
		if (CustomCore.CustomBuffCost.ContainsKey((item, item2)))
		{
			window.cost = CustomCore.CustomBuffCost[(item, item2)];
			if ((Lawnf.TravelCurse() || TravelMgr.Instance.data.Invest) && window.cost > 15000)
			{
				window.UpdateButtonText("过于昂贵", Color.red);
				window.canBuy = false;
				return;
			}
			window.UpdateButtonText($"{window.cost}分", Color.yellow);
			window.canBuy = true;
		}
	}
}
