using Il2Cpp;
using MelonLoader;
using Object = UnityEngine.Object;
using Math = System.Math;
using Random = UnityEngine.Random;
using Exception = System.Exception;
using Type = System.Type;
using String = System.String;
using HarmonyLib;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace SuperUltimateCannonGatling;

public class SuperUltimateCannonGatling : MonoBehaviour
{
	[HarmonyPatch(typeof(SuperGatling), "GetBulletType")]
	public class MyClass
	{
		[HarmonyPrefix]
		public static bool Prefix(SuperGatling __instance, ref BulletType __result)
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

	[HarmonyPatch(typeof(SuperSnowGatling))]
	public static class Bucket_Patch
	{
		[HarmonyPostfix]
		[HarmonyPatch("Shoot1")]
		public static void Shoot1(SuperSnowGatling __instance)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Invalid comparison between Unknown and I4
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Invalid comparison between Unknown and I4
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			if ((int)((Plant)__instance).thePlantType == PlantID)
			{
				int num = Random.Range(0, 100);
				if (num == 30 || num == 60 || num == 90)
				{
					if ((Object)(object)((Plant)__instance).SearchZombie() == (Object)null)
					{
						return;
					}
					Vector3 localPosition = ((Plant)__instance).SearchZombie().transform.localPosition;
					Bullet val = CreateBullet.Instance.SetBullet(((Entity)__instance).axis.position.x, ((Entity)__instance).axis.position.y + 1f, ((Plant)__instance).thePlantRow, (BulletType)84, (BulletMoveWay)9, false);
					val.cannonPos = ((Vector2)(localPosition));
				}
			}
			if ((int)((Plant)__instance).thePlantType == PlantID && ((Plant)__instance).starUp)
			{
				__instance.SuperShoot((float)Random.Range(-45, 45), 1.5f, ((Plant)__instance).shoot.position.x, ((Plant)__instance).shoot.position.y, (BulletMoveWay)0, 900);
				__instance.SuperShoot((float)Random.Range(-45, 45), 1.5f, ((Plant)__instance).shoot.position.x, ((Plant)__instance).shoot.position.y, (BulletMoveWay)0, 900);
				__instance.SuperShoot((float)Random.Range(-45, 45), 1.5f, ((Plant)__instance).shoot.position.x, ((Plant)__instance).shoot.position.y, (BulletMoveWay)0, 900);
				__instance.SuperShoot((float)Random.Range(-45, 45), 1.5f, ((Plant)__instance).shoot.position.x, ((Plant)__instance).shoot.position.y, (BulletMoveWay)0, 900);
				__instance.SuperShoot((float)Random.Range(-45, 45), 1.5f, ((Plant)__instance).shoot.position.x, ((Plant)__instance).shoot.position.y, (BulletMoveWay)0, 900);
			}
		}
	}

	public static int PlantID = -2027;

	public static BulletType BulletID = (BulletType)85;

	public static float Timer = 0f;

	public const float Interval = 0.5f;

	public SuperGatling plant => ((Component)this).gameObject.GetComponent<SuperGatling>();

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
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)plant == (Object)null || !((Object)((Object)(object)Board.Instance)) || Board.Instance.isEveStart || !((Plant)plant).starUp)
		{
			return;
		}
		Timer += Time.deltaTime;
		if (Timer >= 0.5f)
		{
			Timer = 0f;
			var enumerator = Lawnf.GetAllZombies(false).GetEnumerator();
			while (enumerator.MoveNext())
			{
				Zombie current = enumerator.Current;
				Board.Instance.boardAction.SetDoom(current.Column, current.theZombieRow, false, default(Vector2), 300, null, false, (PlantType)(-1), (ParticleType)25);
				current.Unfreezing();
			}
		}
	}

	static SuperUltimateCannonGatling()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
	}
}
