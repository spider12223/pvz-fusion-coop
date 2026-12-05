using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace ArmyCactus;

public class ArmyCactus : MonoBehaviour
{
	[HarmonyPatch(typeof(DoomCactus), "GetBulletType")]
	public class MyClass
	{
		[HarmonyPrefix]
		public static bool Prefix(DoomCactus __instance, ref BulletType __result)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Invalid comparison between Unknown and I4
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Expected I4, but got Unknown
			if ((int)((Plant)__instance).thePlantType == PlantID)
			{
				__result = (BulletType)(int)BulletID;
				return false;
			}
			return true;
		}
	}

	public static int PlantID = -2000;

	public static BulletType BulletID = (BulletType)100;

	public DoomCactus plant => ((Component)this).gameObject.GetComponent<DoomCactus>();

	private void Awake()
	{
		((Plant)plant).shoot = ((Component)plant).gameObject.transform.GetChild(0).FindChild("Shoot");
	}

	static ArmyCactus()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
	}
}
