using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using MengxiLib.MelonLoader.ExtensionData.Basic;
using UnityEngine;

namespace MengxiLib.MelonLoader.Patch;

[HarmonyPatch(typeof(Bullet))]
public static class BulletPatch
{
	[HarmonyPatch("Update")]
	[HarmonyPostfix]
	public static void PrePostionUpdate(Bullet __instance)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected I4, but got Unknown
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected I4, but got Unknown
		if (CustomCore.CustomBulletMovingWay.ContainsKey((int)__instance.MoveWay))
		{
			CustomCore.CustomBulletMovingWay[(int)__instance.MoveWay](__instance);
		}
	}

	[HarmonyPatch("Die")]
	[HarmonyPrefix]
	public static void PreDie(Bullet __instance)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (((Component)(object)__instance).GetData("MengxiLib_SkinData") != null)
		{
			PositionRecorder.AddPositonToList(((Component)(object)__instance).transform.position, __instance.fromType);
			__instance.theBulletType = ((Component)(object)__instance).GetData<BulletType>("MengxiLib_SkinData");
		}
	}
}
