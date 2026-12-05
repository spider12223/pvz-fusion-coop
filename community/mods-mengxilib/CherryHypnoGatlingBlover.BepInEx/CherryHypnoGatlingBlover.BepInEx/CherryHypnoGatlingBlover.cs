using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using Unity.VisualScripting;
using UnityEngine;

namespace CherryHypnoGatlingBlover.BepInEx;

public class CherryHypnoGatlingBlover : MonoBehaviour
{
	[HarmonyPatch(typeof(Plant), "Die")]
	public class CherryHypnoGatlingBlover_Die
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
				Lawnf.SetDroppedCard((Vector2)((Component)(object)__instance).transform.position, (PlantType)1176, 0);
				Lawnf.SetDroppedCard((Vector2)((Component)(object)__instance).transform.position, (PlantType)901, 0);
			}
			return true;
		}
	}

	[HarmonyPatch(typeof(CreatePlant), "SetPlant")]
	public class CherryHypnoGatlingBlover_CreatePlant
	{
		[HarmonyPrefix]
		private static bool Prefix(CreatePlant __instance, int newColumn, int newRow, PlantType theSeedType)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Invalid comparison between Unknown and I4
			if ((int)theSeedType == PlantID && ((Object)(object)Board.Instance).GameObject().transform.GetComponentsInChildren<CherryHypnoGatlingBlover>().Length > Board.Instance.rowNum * 2 - 1)
			{
				return false;
			}
			return true;
		}
	}

	public static int PlantID = 1503;

	public static int BulletID = PlantID * 10 + 1;

	public Shooter plant => gameObject.GetComponent<Shooter>();

	public static int Buff1 { get; set; } = -1;

	public static int Buff2 { get; set; } = -1;

	public void Awake()
	{
		((Plant)plant).shoot = ((Component)(object)plant).gameObject.transform.GetChild(0).FindChild("Shoot");
	}

	public void MyAnimShoot()
	{
		if (!((Object)(object)CreateBullet.Instance == null) && !((Object)(object)plant == null) && !(((Plant)plant).shoot == null))
		{
			Vector3 position = ((Plant)plant).shoot.transform.position;
			Bullet val = CreateBullet.Instance.SetBullet(position.x + 0.1f, position.y, ((Plant)plant).thePlantRow, (BulletType)BulletID, (BulletMoveWay)0, false);
			if ((Object)(object)val != null)
			{
				val.Damage = ((Plant)plant).attackDamage;
			}
			MyUpdateInterval();
		}
	}

	public void MyUpdateInterval()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Invalid comparison between Unknown and I4
		((Plant)plant).thePlantAttackInterval = 1.5f;
		float thePlantAttackInterval = ((Plant)plant).thePlantAttackInterval;
		foreach (Plant item in Lawnf.Get1x1Plants(((Plant)plant).thePlantColumn, ((Plant)plant).thePlantRow))
		{
			if ((int)item.thePlantType != PlantID && item.thePlantAttackInterval < thePlantAttackInterval)
			{
				thePlantAttackInterval = item.thePlantAttackInterval;
			}
		}
		((Plant)plant).thePlantAttackInterval = thePlantAttackInterval;
	}
}
