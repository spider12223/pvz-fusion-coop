using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace UltimateWinterMelonBepInEx;

[HarmonyPatch(typeof(WinterMelon), "GetBulletType")]
public class WinterMelon_GetBulletType
{
	[HarmonyPostfix]
	public static void Postfix(WinterMelon __instance, ref BulletType __result)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		if ((Object)(object)__instance != (Object)null && (int)((Plant)__instance).thePlantType == UltimateWinterMelon.PlantID)
		{
			__result = (BulletType)Bullet_ultimateWinterMelon.Bullet_ID;
		}
	}
}
