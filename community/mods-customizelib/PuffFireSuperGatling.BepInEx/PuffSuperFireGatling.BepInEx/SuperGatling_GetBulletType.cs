using Il2Cpp;
using MelonLoader;
using HarmonyLib;

namespace PuffSuperFireGatling.BepInEx;

[HarmonyPatch(typeof(SuperGatling), "GetBulletType")]
public class SuperGatling_GetBulletType
{
	[HarmonyPostfix]
	public static void Postfix(SuperGatling __instance, ref BulletType __result)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		if ((int)((Plant)__instance).thePlantType == PuffFireSuperGatling.PlantID)
		{
			__result = (BulletType)50;
		}
	}
}
