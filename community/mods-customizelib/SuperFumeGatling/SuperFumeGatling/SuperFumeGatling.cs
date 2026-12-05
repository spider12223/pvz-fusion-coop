using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace SuperFumeGatling;

public class SuperFumeGatling : MonoBehaviour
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
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			if ((int)((Plant)__instance).thePlantType == PlantID && ((Plant)__instance).starUp)
			{
				__instance.SuperShoot((float)Random.Range(-45, 45), 1.5f, ((Plant)__instance).shoot.position.x, ((Plant)__instance).shoot.position.y, (BulletMoveWay)0, 300);
				__instance.SuperShoot((float)Random.Range(-45, 45), 1.5f, ((Plant)__instance).shoot.position.x, ((Plant)__instance).shoot.position.y, (BulletMoveWay)0, 300);
				__instance.SuperShoot((float)Random.Range(-45, 45), 1.5f, ((Plant)__instance).shoot.position.x, ((Plant)__instance).shoot.position.y, (BulletMoveWay)0, 300);
				__instance.SuperShoot((float)Random.Range(-45, 45), 1.5f, ((Plant)__instance).shoot.position.x, ((Plant)__instance).shoot.position.y, (BulletMoveWay)0, 300);
				__instance.SuperShoot((float)Random.Range(-45, 45), 1.5f, ((Plant)__instance).shoot.position.x, ((Plant)__instance).shoot.position.y, (BulletMoveWay)0, 300);
			}
		}
	}

	public static int PlantID = -2025;

	public static BulletType BulletID = (BulletType)100;

	public static float Timer = 0f;

	public const float Interval = 15f;

	public SuperGatling plant => ((Component)this).gameObject.GetComponent<SuperGatling>();

	private void Awake()
	{
		((Component)plant).gameObject.layer = LayerMask.NameToLayer("Plant");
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
		if ((Object)(object)plant == (Object)null || !((Object)((Object)(object)Board.Instance)) || Board.Instance.isEveStart || !((Plant)plant).starUp)
		{
			return;
		}
		Timer += Time.deltaTime;
		if (!(Timer >= 15f))
		{
			return;
		}
		Timer = 0f;
		int num = Random.Range(0, 100);
		if (num == 5 || num == 15 || num == 25 || num == 35 || num == 45 || num == 55 || num == 65 || num == 75 || num == 85 || num == 95)
		{
			var enumerator = Lawnf.GetAllZombies(false).GetEnumerator();
			while (enumerator.MoveNext())
			{
				Zombie current = enumerator.Current;
				current.SetMindControl(0);
			}
		}
	}

	static SuperFumeGatling()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
	}
}
