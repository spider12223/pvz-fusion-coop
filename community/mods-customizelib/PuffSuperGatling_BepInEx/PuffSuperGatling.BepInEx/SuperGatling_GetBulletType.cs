using Il2Cpp;
using MelonLoader;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace PuffSuperGatling.BepInEx;

[HarmonyPatch(typeof(SuperGatling), "GetBulletType")]
public class SuperGatling_GetBulletType
{
	public static void Postfix(SuperGatling __instance, ref BulletType __result)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected I4, but got Unknown
		if ((int)((Plant)__instance).thePlantType == PuffSuperGatling.PlantID)
		{
			if (((SuperSnowGatling)__instance).timer <= 0f)
			{
				__result = (BulletType)10;
				return;
			}
			List<BulletType> list = new List<BulletType>
			{
				(BulletType)10,
				(BulletType)18,
				(BulletType)50
			};
			__result = (BulletType)(int)list[Random.Range(0, list.Count)];
		}
	}
}
