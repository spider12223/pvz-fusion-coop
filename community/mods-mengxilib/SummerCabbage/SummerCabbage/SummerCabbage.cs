using Il2Cpp;
using MelonLoader;
using System;
using UnityEngine;

namespace SummerCabbage;

public class SummerCabbage : MonoBehaviour
{
	public static PlantType PlantID = (PlantType)815;

	public static BulletType BulletID = (BulletType)815;

	public Cabbage plant => gameObject.GetComponent<Cabbage>();

	public SummerCabbage(IntPtr i)
		: base(i)
	{
	}

	public Bullet Shoot()
	{
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if ((UnityEngine.Object)(object)plant == null || (UnityEngine.Object)(object)CreateBullet.Instance == null)
			{
				return null;
			}
			Transform transform = base.transform.Find("Shoot");
			if (transform == null)
			{
				return null;
			}
			Vector3 position = transform.position;
			Vector2 start = new Vector2(position.x + UnityEngine.Random.Range(-0.3f, 0.3f), position.y + UnityEngine.Random.Range(-0.3f, 0.3f));
			Zombie val = null;
			try
			{
				val = ((Thrower)plant).ThrowerSearchZombie();
			}
			catch
			{
				val = null;
			}
			Vector2 startVel = Vector2.zero;
			Vector2 target = new Vector2(start.x + 6f, start.y);
			int num = ((Plant)plant).thePlantRow;
			if ((UnityEngine.Object)(object)val != null)
			{
				try
				{
					startVel = val.Velocity;
				}
				catch
				{
					startVel = Vector2.zero;
				}
				try
				{
					target = new Vector2(val.ColliderPosition.x, val.ColliderPosition.y);
				}
				catch
				{
					target = new Vector2(start.x + 6f, start.y);
				}
				try
				{
					num = val.theZombieRow;
				}
				catch
				{
					num = ((Plant)plant).thePlantRow;
				}
			}
			else
			{
				try
				{
					if ((UnityEngine.Object)(object)((Entity)plant).board != null && (UnityEngine.Object)(object)Mouse.Instance != null)
					{
						float boxXFromColumn = Mouse.Instance.GetBoxXFromColumn(((Entity)plant).board.columnNum - 1);
						float landY = Mouse.Instance.GetLandY(boxXFromColumn, ((Plant)plant).thePlantRow);
						target = new Vector2(boxXFromColumn, landY);
					}
				}
				catch
				{
				}
			}
			float flightTime = 0.9f;
			try
			{
				flightTime = ((Thrower)plant).flightTime;
			}
			catch
			{
			}
			float[] array = null;
			try
			{
				array = CalculateProjectileWithSpeed(start, startVel, target, flightTime);
			}
			catch
			{
				array = null;
			}
			Bullet val2 = CreateBullet.Instance.SetBullet(start.x, start.y, num, BulletID, (BulletMoveWay)8, false);
			if ((UnityEngine.Object)(object)val2 != null)
			{
				val2.Damage = ((Plant)plant).attackDamage;
				val2.from = (Plant)(object)plant;
				if (array != null && array.Length >= 4)
				{
					try
					{
						val2.velocity = new Vector2(array[1], val2.velocity.y);
						val2.velocity = new Vector2(val2.velocity.x, array[2]);
						val2.acceleration = new Vector2(val2.acceleration.x, 0f - array[3]);
					}
					catch
					{
					}
				}
				try
				{
					GameAPP.PlaySound(145, 0.5f, UnityEngine.Random.Range(0.9f, 1.2f));
				}
				catch
				{
				}
			}
			return val2;
		}
		catch
		{
			return null;
		}
	}

	private static float[] CalculateProjectileWithSpeed(Vector2 start, Vector2 startVel, Vector2 target, float flightTime)
	{
		if (flightTime <= 0f)
		{
			return null;
		}
		float num = target.x - start.x;
		float num2 = target.y - start.y;
		float num3 = startVel.x + num / flightTime;
		float num4 = (num2 + 2f * flightTime * flightTime) / flightTime;
		return new float[4] { flightTime, num3, num4, 4f };
	}

	static SummerCabbage()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}
}
