using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace ZombieGatlingPea;

public class ZombieGatlingPea : MonoBehaviour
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

	public static int PlantID = -2033;

	public static BulletType BulletID = (BulletType)6;

	public static float Timer = 0f;

	public const float Interval = 15f;

	public SnowPeaShooter plant => ((Component)this).gameObject.GetComponent<SnowPeaShooter>();

	private void Awake()
	{
		((Plant)plant).shoot = ((Component)plant).gameObject.transform.GetChild(0).FindChild("Shoot");
	}

	private void Start()
	{
		if (((Object)((Object)(object)Board.Instance)) && !Board.Instance.isEveStart)
		{
			int num = Random.Range(0, 1000);
			if (num == 11 || num == 33 || num == 55 || num == 77 || num == 99 || num == 111 || num == 133 || num == 155 || num == 177 || num == 199 || num == 211 || num == 233 || num == 255 || num == 277 || num == 299 || num == 311 || num == 333 || num == 355 || num == 377 || num == 399 || num == 411 || num == 433 || num == 455 || num == 477 || num == 499 || num == 511 || num == 533 || num == 555 || num == 577 || num == 599 || num == 611 || num == 633 || num == 655 || num == 677 || num == 699 || num == 711 || num == 733 || num == 755 || num == 777 || num == 799 || num == 811 || num == 833 || num == 855 || num == 877 || num == 899 || num == 911 || num == 933 || num == 955 || num == 977 || num == 999)
			{
				((Plant)plant).starUp = true;
				((Plant)plant).UpdateStarIcon();
			}
		}
	}

	private void Update()
	{
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)plant == (Object)null) && ((Object)((Object)(object)Board.Instance)) && !Board.Instance.isEveStart && ((Plant)plant).starUp)
		{
			Timer += Time.deltaTime;
			if (Timer >= 15f)
			{
				Timer = 0f;
				CreateZombie.Instance.SetZombieWithMindControl(((Plant)plant).thePlantRow, (ZombieType)130, ((Entity)plant).axis.position.x, false);
			}
		}
	}

	static ZombieGatlingPea()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
	}
}
