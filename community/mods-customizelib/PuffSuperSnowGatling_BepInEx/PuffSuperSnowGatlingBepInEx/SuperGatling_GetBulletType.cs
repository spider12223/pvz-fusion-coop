using Il2Cpp;
using MelonLoader;
using HarmonyLib;

namespace PuffSuperSnowGatlingBepInEx;

[HarmonyPatch(typeof(SuperGatling), "GetBulletType")]
public class SuperGatling_GetBulletType
{
	public static void Postfix(SuperGatling __instance, ref BulletType __result)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		if ((int)((Plant)__instance).thePlantType == PuffSuperGatling.PlantID)
		{
			__result = (BulletType)18;
		}
	}
}
