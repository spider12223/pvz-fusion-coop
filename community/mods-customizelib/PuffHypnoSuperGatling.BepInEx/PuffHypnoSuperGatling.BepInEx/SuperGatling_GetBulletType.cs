using Il2Cpp;
using MelonLoader;
using HarmonyLib;

namespace PuffHypnoSuperGatling.BepInEx;

[HarmonyPatch(typeof(SuperGatling), "GetBulletType")]
public class SuperGatling_GetBulletType
{
	[HarmonyPostfix]
	public static void Postfix(SuperGatling __instance, ref BulletType __result)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		if ((int)((Plant)__instance).thePlantType == PuffHypnoSuperGatling.PlantID)
		{
			__result = (BulletType)Bullet_puffHypnoPea.BulletID;
		}
	}
}
