using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;

namespace MengxiLib.MelonLoader.Patch;

[HarmonyPatch(typeof(Lawnf))]
public static class LawnfPatch_BuffGet
{
	[HarmonyPatch("TravelAdvanced", new Type[] { typeof(AdvBuff) })]
	[HarmonyPrefix]
	public static void PreTravelAdvanced_1(ref AdvBuff buff)
	{
		if (CustomCore.CustomBuffIDMapping.ContainsKey(((BuffType)1, (int)buff)))
		{
			buff = (AdvBuff)CustomCore.CustomBuffIDMapping[((BuffType)1, (int)buff)];
		}
	}

	[HarmonyPatch("TravelUltimate", new Type[] { typeof(UltiBuff) })]
	[HarmonyPrefix]
	public static void PreTravelUltimate_1(ref UltiBuff buff)
	{
		if (CustomCore.CustomBuffIDMapping.ContainsKey(((BuffType)2, (int)buff)))
		{
			buff = (UltiBuff)CustomCore.CustomBuffIDMapping[((BuffType)2, (int)buff)];
		}
	}

	[HarmonyPatch("TravelDebuff", new Type[] { typeof(TravelDebuff) })]
	[HarmonyPrefix]
	public static void PreTravelDebuff_1(ref TravelDebuff buff)
	{
		if (CustomCore.CustomBuffIDMapping.ContainsKey(((BuffType)3, (int)buff)))
		{
			buff = (TravelDebuff)CustomCore.CustomBuffIDMapping[((BuffType)3, (int)buff)];
		}
	}
}
