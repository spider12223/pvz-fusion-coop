using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace SuperHelmetGatling.BepInEx;

[HarmonyPatch(typeof(SuperSnowGatling), "GetBulletType")]
internal static class SuperSnowGatlingGetBulletTypePatch
{
	[HarmonyPrefix]
	public static bool Prefix(SuperSnowGatling __instance, ref BulletType __result)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if ((int)((Plant)__instance).thePlantType != 4079)
		{
			return true;
		}
		SuperHelmetGatlingComponent component = ((Component)(object)__instance).gameObject.GetComponent<SuperHelmetGatlingComponent>();
		if (component == null)
		{
			__result = (BulletType)11;
			return false;
		}
		component.bulletCount++;
		__result = (BulletType)((component.bulletCount % 3 == 0) ? 168 : 11);
		return false;
	}
}
