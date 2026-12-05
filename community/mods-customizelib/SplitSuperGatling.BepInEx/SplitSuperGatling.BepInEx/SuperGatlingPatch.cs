using Il2Cpp;
using MelonLoader;
using HarmonyLib;

namespace SplitSuperGatling.BepInEx;

[HarmonyPatch(typeof(SuperGatling))]
public static class SuperGatlingPatch
{
	[HarmonyPatch("GetBulletType")]
	[HarmonyPrefix]
	public static bool PreGetBulletType(SuperGatling __instance, ref BulletType __result)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		if ((int)((Plant)__instance).thePlantType == SplitSuperGatling.PlantID)
		{
			__result = (BulletType)0;
			return false;
		}
		return true;
	}
}
