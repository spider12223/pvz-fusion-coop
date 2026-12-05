using Il2Cpp;
using MelonLoader;
using CustomizeLib.MelonLoader;
using HarmonyLib;

namespace GarlicSuperGatling.BepInEx;

[HarmonyPatch(typeof(SuperSnowGatling))]
public class SuperSnowGatlingPatch
{
	[HarmonyPatch("TakeDamage")]
	[HarmonyPrefix]
	public static void Prefix(SuperSnowGatling __instance, ref int damage, ref DamageType damageType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Invalid comparison between Unknown and I4
		if ((int)((Plant)__instance).thePlantType == ((ID)(GarlicSuperGatling.PlantID)) && (int)damageType == 0)
		{
			if ((int)((Plant)__instance).PotType == 1130)
			{
				damage = 10;
			}
			else
			{
				damage = 15;
			}
		}
	}

	[HarmonyPatch("GetBulletType")]
	[HarmonyPostfix]
	public static void PostGetBulletType(SuperSnowGatling __instance, ref BulletType __result)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected I4, but got Unknown
		if (((Plant)__instance).thePlantType == ((ID)(GarlicSuperGatling.PlantID)))
		{
			if (__instance.timer <= 0f)
			{
				__result = (BulletType)177;
			}
			else
			{
				__result = (BulletType)(int)((ID)(Bullet_garlicPea_super.BulletID));
			}
		}
	}
}
