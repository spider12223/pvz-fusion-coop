using Il2Cpp;
using MelonLoader;
using System.Collections.Generic;
using System.Linq;
using CustomizeLib.MelonLoader;
using UnityEngine;

namespace UltimateWinterCabbagecannon.BepInEx;

public class UltimateWinterCabbagecannon : MonoBehaviour
{
	public static PlantType PlantID = (PlantType)1956;

	public static BulletType BulletID = (BulletType)1956;

	public static CherryBombType BombID = (CherryBombType)1956;

	public static GameObject? sub = null;

	public float originSpeed = 1f;

	public CabbageCannon plant => ((Component)this).gameObject.GetComponent<CabbageCannon>();

	public void Awake()
	{
		((Plant)plant).shoot = ((Component)this).transform.FindChild("Cabbagepult_cabbage _2");
	}

	public void Update()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		if ((Object)(object)plant != (Object)null && (int)GameAPP.theGameStatus == 0 && Lawnf.TravelUltimate((UltiBuff)15))
		{
			CabbageCannon val = plant;
			((Plant)val).thePlantAttackCountDown = ((Plant)val).thePlantAttackCountDown - Time.deltaTime;
		}
	}

	public void AnimSuper_IceDoomCabbagecannon()
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		List<Zombie> list = (from z in Il2CppExtensions.ToSystemList<Zombie>(Lawnf.GetAllZombies(false))
			where (Object)(object)z != (Object)null && !z.isMindControlled
			select z).ToList();
		for (int num = 1; num <= 20; num++)
		{
			if ((Object)(object)sub == (Object)null)
			{
				continue;
			}
			SubCabbage component = Object.Instantiate<GameObject>(sub, Vector3.zero, Quaternion.identity, ((Component)((Entity)plant).board).transform).GetComponent<SubCabbage>();
			if ((Object)(object)component != (Object)null)
			{
				int attackDamage = ((Plant)plant).attackDamage;
				component.board = ((Entity)plant).board;
				component.plantType = ((Plant)plant).thePlantType;
				if (num % 10 == 0)
				{
					component.iceDoom = true;
				}
			}
		}
	}

	public void SuperStart()
	{
		((Plant)plant).attributeCountdown = 0.666f;
	}

	public void ShootStart()
	{
		originSpeed = ((Entity)plant).anim.speed;
		if (Lawnf.TravelUltimate((UltiBuff)15))
		{
			((Entity)plant).anim.speed = originSpeed * 2f;
		}
	}

	public void ShootEnd()
	{
		((Entity)plant).anim.speed = originSpeed;
	}

	static UltimateWinterCabbagecannon()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
	}
}
