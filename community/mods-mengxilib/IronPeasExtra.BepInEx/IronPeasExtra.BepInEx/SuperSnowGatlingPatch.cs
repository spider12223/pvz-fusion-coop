using Il2Cpp;
using MelonLoader;
using HarmonyLib;

namespace IronPeasExtra.BepInEx;

[HarmonyPatch(typeof(SuperSnowGatling))]
public static class SuperSnowGatlingPatch
{
	[HarmonyPostfix]
	[HarmonyPatch("GetBulletType")]
	public static void PostGetBulletType(SuperSnowGatling __instance, ref BulletType __result)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if ((int)((Plant)__instance).thePlantType == 163)
		{
			__result = (BulletType)11;
		}
	}
}
