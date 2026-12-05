using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace MoneyGatlingPea;

public class SilverGatlingPea : MonoBehaviour
{
	[HarmonyPatch(typeof(SnowPeaShooter), "GetBulletType")]
	public class MyClass
	{
		[HarmonyPrefix]
		public static bool Prefix(SnowPeaShooter __instance, ref BulletType __result)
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

	public static int PlantID = -2013;

	public static BulletType BulletID = (BulletType)98;

	public SnowPeaShooter plant => ((Component)this).gameObject.GetComponent<SnowPeaShooter>();

	private void Awake()
	{
		((Plant)plant).shoot = ((Component)plant).gameObject.transform.GetChild(0).FindChild("Shoot");
	}

	static SilverGatlingPea()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
	}
}
