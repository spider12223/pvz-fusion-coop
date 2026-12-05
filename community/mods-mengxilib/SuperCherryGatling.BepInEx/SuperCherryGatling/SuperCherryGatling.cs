using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace SuperCherryGatling;

public class SuperCherryGatling : MonoBehaviour
{
	[HarmonyPatch(typeof(SuperSnowGatling), "GetBulletType")]
	public class SuperCherryGatling_GetBulletType
	{
		[HarmonyPrefix]
		private static bool Prefix(SuperSnowGatling __instance, ref BulletType __result)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Invalid comparison between Unknown and I4
			if ((int)((Plant)__instance).thePlantType == PlantID)
			{
				__result = (BulletType)BulletID;
				return false;
			}
			return true;
		}
	}

	public static int PlantID = 1505;

	public static int BulletID = 3;

	public SuperSnowGatling plant => gameObject.GetComponent<SuperSnowGatling>();

	public static int Buff1 { get; set; } = -1;

	public static int Buff2 { get; set; } = -1;

	private void Awake()
	{
		SuperCherryGatlingExtra.EnsureShoot((Plant)(object)plant);
		if (SuperCherryGatlingExtra.EnableRightProtect && gameObject.GetComponent<SuperCherryGatlingProtectDriver>() == null)
		{
			gameObject.AddComponent<SuperCherryGatlingProtectDriver>();
		}
	}
}
