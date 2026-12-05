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
using UnityEngine;

namespace Holo;

public class HoloDouble : MonoBehaviour
{
	[HarmonyPatch(typeof(DoubleSnowPeaShooter), "GetBulletType")]
	public class MyClass
	{
		[HarmonyPrefix]
		public static bool Prefix(DoubleSnowPeaShooter __instance, ref BulletType __result)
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

	public static int PlantID = -2009;

	public static BulletType BulletID = (BulletType)(-2009);

	public DoubleSnowPeaShooter plant => ((Component)this).gameObject.GetComponent<DoubleSnowPeaShooter>();

	public Bullet Shoot()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Vector3 position = ((Component)this).transform.Find("Shoot").position;
		Bullet val = CreateBullet.Instance.SetBullet(position.x, position.y, ((Plant)plant).thePlantRow, (BulletType)(-2009), (BulletMoveWay)0, false);
		val.Damage = ((Plant)plant).attackDamage;
		return val;
	}

	private void Awake()
	{
		Object.Destroy((Object)(object)((Component)plant).GetComponents<BoxCollider2D>()[1]);
		if ((Object)(object)plant == (Object)null)
		{
			Debug.LogError(((Object)("plant is not assigned in HoloGatling script.")));
			return;
		}
		if ((Object)(object)((Component)plant).gameObject == (Object)null)
		{
			Debug.LogError(((Object)("plant's gameObject is null.")));
			return;
		}
		Transform transform = ((Component)plant).gameObject.transform;
		if (transform.childCount == 0)
		{
			Debug.LogError(((Object)("plant has no children, cannot get child at index 0.")));
			return;
		}
		Transform child = transform.GetChild(0);
		if ((Object)(object)child == (Object)null)
		{
			Debug.LogError(((Object)("First child of plant is null.")));
		}
		else
		{
			((Plant)plant).shoot = ((Component)plant).gameObject.transform.GetChild(0).FindChild("Shoot");
		}
	}

	static HoloDouble()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}
}
