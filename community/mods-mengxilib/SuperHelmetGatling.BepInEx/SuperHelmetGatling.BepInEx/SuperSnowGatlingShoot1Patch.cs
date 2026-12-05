using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace SuperHelmetGatling.BepInEx;

[HarmonyPatch(typeof(SuperSnowGatling), "Shoot1")]
internal static class SuperSnowGatlingShoot1Patch
{
	[HarmonyPostfix]
	public static void Postfix(SuperSnowGatling __instance, ref Bullet __result)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if ((int)((Plant)__instance).thePlantType == 4079 && !((Plant)__instance).isCrashed && !((Object)(object)__result == null))
		{
			SuperHelmetGatlingComponent component = ((Component)(object)__instance).gameObject.GetComponent<SuperHelmetGatlingComponent>();
			if (!(component == null) && !component.isUltimateActive && Random.Range(0f, 100f) < 2f)
			{
				component.TriggerUltimate();
			}
		}
	}
}
