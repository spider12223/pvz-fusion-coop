using Il2Cpp;
using MelonLoader;
using Object = UnityEngine.Object;
using Math = System.Math;
using Random = UnityEngine.Random;
using Exception = System.Exception;
using Type = System.Type;
using String = System.String;
using System;
using System.Collections.Generic;
using System.Linq;
using CustomizeLib.MelonLoader;
using Il2CppSystem;
using UnityEngine;

namespace UltimateWinterCabbagecannon.BepInEx;

public class SubCabbage : MonoBehaviour
{
	public int damage = 300;

	public Board? board = null;

	public Vector3 targetPosition;

	public PlantType plantType = UltimateWinterCabbagecannon.PlantID;

	public bool iceDoom = false;

	public float speed = 10f;

	public int row = 0;

	public void Start()
	{
		if ((Object)(object)board == (Object)null)
		{
			Object.Destroy((Object)(object)((Component)this).gameObject);
		}
		if (Lawnf.TravelUltimate((UltiBuff)14))
		{
			damage *= 4;
		}
		SetPosition();
	}

	public void SetPosition()
	{
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		List<Zombie> list = (from z in Il2CppExtensions.ToSystemList<Zombie>(Lawnf.GetAllZombies(false))
			where (Object)(object)z != (Object)null && !z.isMindControlled
			select z).ToList();
		Vector3 val2;
		if (list.Count > 0)
		{
			Zombie val = list[Random.Range(0, list.Count)];
			val2 = ((Component)((Entity)val).axis).transform.position;
			targetPosition = ((Component)((Entity)val).axis).transform.position;
		}
		else
		{
			targetPosition = new Vector3(Random.Range(board.boardMinX, board.boardMaxX), Random.Range(board.boardMinY, board.boardMaxY));
			val2 = new Vector3(Random.Range(board.boardMinX, board.boardMaxX) + Random.Range(-1.1f, 1.1f), board.boardMaxY + Random.Range(1.8f, 2.7f));
		}
		((Component)this).transform.position = val2 + new Vector3(0f, Random.Range(5.2f, 6.7f), 0f) + new Vector3(Random.Range(-3f, 3f), Random.Range(0f, 6f));
		row = Mouse.Instance.GetRowFromY(val2.x, val2.y);
	}

	public void Update()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		if ((int)GameAPP.theGameStatus > 0)
		{
			return;
		}
		if (Vector3.Distance(((Component)this).transform.position, targetPosition) > 0.1f)
		{
			((Component)this).transform.position = Vector3.MoveTowards(((Component)this).transform.position, targetPosition, speed * Time.deltaTime);
			Vector2 val = ((Vector2)(targetPosition - ((Component)this).transform.position));
			if (val.magnitude > 0.1f)
			{
				float num = Mathf.Atan2(val.y, val.x) * 57.29578f;
				((Component)this).transform.rotation = Quaternion.Euler(0f, 0f, num);
			}
		}
		if (Vector3.Distance(((Component)this).transform.position, targetPosition) < 0.1f)
		{
			Die();
		}
	}

	public void Die()
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		if (iceDoom)
		{
			Board? val = board;
			if (val != null)
			{
				val.boardAction.SetDoom(0, 0, false, ((Vector2)(((Component)this).transform.position)), 1800, null, true, plantType, (ParticleType)25);
			}
		}
		else
		{
			System.Action<Zombie> action = (Zombie z) =>
			{
				//IL_0062: Unknown result type (might be due to invalid IL or missing references)
				//IL_0048: Unknown result type (might be due to invalid IL or missing references)
				z.SetFreeze(5f, 0);
				z.SetCold(10f, 0, false);
				z.AddfreezeLevel(25, 0);
				if (ZombieExtensions.GetAttrTimers(z).freezeTimer > 0f)
				{
					PlantExtensions.TakeDamage(z, (DmgType)12, damage * 4, plantType, false);
				}
				else
				{
					PlantExtensions.TakeDamage(z, (DmgType)12, damage * 8, plantType, false);
				}
			};
			Board? val2 = board;
			BombCherry val3 = ((val2 != null) ? val2.boardAction.CreateCherryExplode(((Vector2)(((Component)this).transform.position)), row, (CherryBombType)3, 1800, plantType, ((System.Action<Zombie>)(action)), false) : null);
			if (val3 == null)
			{
				Object.Destroy((Object)(object)((Component)this).gameObject);
				return;
			}
			val3.range = 1.5f;
			val3.fromType = plantType;
			val3.damageToZombie = damage;
			val3.maxRow = 1;
			GameExtensions.Explode(val3);
		}
		Object.Destroy((Object)(object)((Component)this).gameObject);
	}

	public SubCabbage()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
	}
}
