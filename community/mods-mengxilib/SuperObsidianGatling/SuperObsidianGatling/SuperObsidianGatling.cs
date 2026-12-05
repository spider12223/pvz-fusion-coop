using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace SuperObsidianGatling;

public class SuperObsidianGatling : MonoBehaviour
{
	[HarmonyPatch(typeof(SuperSnowGatling), "GetBulletType")]
	public class SuperObsidianGatling_GetBulletType
	{
		[HarmonyPrefix]
		private static bool Prefix(SuperSnowGatling __instance, ref BulletType __result)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Invalid comparison between Unknown and I4
			if ((int)((Plant)__instance).thePlantType == PlantID)
			{
				if (Random.Range(0, 100) > 40)
				{
					__result = (BulletType)Bullet1ID;
				}
				else
				{
					__result = (BulletType)Bullet2ID;
				}
				return false;
			}
			return true;
		}
	}

	public static int PlantID = 1507;

	public static int Bullet1ID = 93;

	public static int Bullet2ID = 87;

	public SuperSnowGatling plant => gameObject.GetComponent<SuperSnowGatling>();

	public static int Buff1 { get; set; } = -1;

	public static int Buff2 { get; set; } = -1;

	private void Awake()
	{
		((Plant)plant).shoot = ((Component)(object)plant).gameObject.transform.GetChild(0).FindChild("Shoot");
	}
}
