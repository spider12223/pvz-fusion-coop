using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace UltimateCornPlus;

public class UltimateCornPlus : MonoBehaviour
{
	[HarmonyPatch(typeof(Plant), "Die")]
	public class UltimateCornPlus_Die
	{
		[HarmonyPrefix]
		private static bool Prefix(Plant __instance, Plant.DieReason reason)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Invalid comparison between Unknown and I4
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Invalid comparison between Unknown and I4
			if ((int)__instance.thePlantType == PlantID && (int)reason == 7)
			{
				Lawnf.SetDroppedCard((Vector2)((Component)(object)__instance).transform.position, (PlantType)915, 0);
				Lawnf.SetDroppedCard((Vector2)((Component)(object)__instance).transform.position, (PlantType)28, 0);
			}
			return true;
		}
	}

	[HarmonyPatch(typeof(Cornpult), "GetBulletType")]
	public class CornpultBullet1
	{
		[HarmonyPrefix]
		private static bool Prefix(Cornpult __instance, ref BulletType __result)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Invalid comparison between Unknown and I4
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Expected I4, but got Unknown
			if ((int)((Plant)__instance).thePlantType == PlantID)
			{
				((Component)(object)Board.Instance).GetComponent<CreateBullet>().SetBullet(((Component)(object)__instance).gameObject.transform.FindChild("Wingman").position.x + 0.2f, ((Component)(object)__instance).gameObject.transform.FindChild("Wingman").position.y, ((Plant)__instance).thePlantRow, (BulletType)Bullet1ID, (BulletMoveWay)0, false).Damage = ((Plant)__instance).attackDamage;
				if (Random.Range(0, 75) > 5)
				{
					if (Lawnf.TravelAdvanced((AdvBuff)Buff1) && ((Plant)__instance).thePlantHealth < 300)
					{
						((Component)(object)Board.Instance).GetComponent<CreateBullet>().SetBullet(((Component)(object)__instance).gameObject.transform.FindChild("Wingman").position.x - 0.4f, ((Component)(object)__instance).gameObject.transform.FindChild("Wingman").position.y, ((Plant)__instance).thePlantRow, (BulletType)Bullet1ID, (BulletMoveWay)0, false).Damage = ((Plant)__instance).attackDamage;
						if (Random.Range(0, 75) > 25)
						{
							__result = (BulletType)Bullet1ID;
						}
						else
						{
							__result = (BulletType)Bullet2ID;
						}
					}
					else
					{
						__result = (BulletType)Bullet1ID;
					}
				}
				else
				{
					__result = (BulletType)(int)Bullet3ID;
				}
				return false;
			}
			return true;
		}
	}

	[HarmonyPatch(typeof(Cornpult), "GetBulletType2")]
	public class CornpultBullet2
	{
		[HarmonyPrefix]
		private static bool Prefix(Cornpult __instance, ref BulletType __result)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Invalid comparison between Unknown and I4
			if ((int)((Plant)__instance).thePlantType == PlantID)
			{
				((Component)(object)Board.Instance).GetComponent<CreateBullet>().SetBullet(((Component)(object)__instance).gameObject.transform.FindChild("Wingman").position.x + 0.2f, ((Component)(object)__instance).gameObject.transform.FindChild("Wingman").position.y, ((Plant)__instance).thePlantRow, (BulletType)Bullet2ID, (BulletMoveWay)0, false).Damage = ((Plant)__instance).attackDamage;
				__result = (BulletType)Bullet2ID;
				((Component)(object)Board.Instance).GetComponent<CreateBullet>().SetBullet(((Component)(object)__instance).gameObject.transform.FindChild("Wingman").position.x - 0.4f, ((Component)(object)__instance).gameObject.transform.FindChild("Wingman").position.y, ((Plant)__instance).thePlantRow, (BulletType)Bullet2ID, (BulletMoveWay)0, false).Damage = ((Plant)__instance).attackDamage;
				return false;
			}
			return true;
		}
	}

	[HarmonyPatch(typeof(Bullet_cannon), "HitLand")]
	public class UltimateCanno_HitLand
	{
		[HarmonyPrefix]
		private static bool Prefix(Bullet_cannon __instance)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			if (((Bullet)__instance).theBulletType == Bullet3ID)
			{
				((Bullet)__instance).cannonPos = ((Component)(object)__instance).transform.position;
				if (((Bullet)__instance).Damage < 1800)
				{
					((Bullet)__instance).Damage = 1800;
				}
			}
			return true;
		}
	}

	public static int PlantID = 1502;

	public static int Bullet1ID = PlantID * 10 + 1;

	public static int Bullet2ID = PlantID * 10 + 2;

	public static BulletType Bullet3ID = (BulletType)84;

	public static Sprite UltimateButterSplatSprite;

	public Cornpult plant => gameObject.GetComponent<Cornpult>();

	public static int Buff1 { get; set; } = -1;

	public static int Buff2 { get; set; } = -1;

	public void Awake()
	{
		((Plant)plant).shoot = ((Component)(object)plant).gameObject.transform.FindChild("Shoot");
	}

	static UltimateCornPlus()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
	}
}
