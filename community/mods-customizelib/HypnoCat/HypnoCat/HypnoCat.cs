using Random = UnityEngine.Random;
using Object = UnityEngine.Object;
using Il2Cpp;
using MelonLoader;
using System;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace HypnoCat;

public class HypnoCat(IntPtr i) : MonoBehaviour(i)
{
	public static int PlantID = -2012;

	private float checkTimer = 0f;

	private const float checkInterval = 0.5f;

	public CattailPlant plant => ((Component)this).gameObject.GetComponent<CattailPlant>();

	private static int GetMindControlledZombieCount()
	{
		int num = 0;
		var enumerator = Board.Instance.zombieArray.GetEnumerator();
		while (enumerator.MoveNext())
		{
			Zombie current = enumerator.Current;
			if ((Object)(object)current != (Object)null && !current.beforeDying && current.isMindControlled)
			{
				num++;
			}
			if (num >= 30)
			{
				num = 30;
			}
		}
		return num;
	}

	public Bullet Shoot()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Vector3 position = ((Component)this).transform.Find("Shoot").position;
		Bullet val = CreateBullet.Instance.SetBullet(position.x, position.y, ((Plant)plant).thePlantRow, (BulletType)(-2012), (BulletMoveWay)3, false);
		val.Damage = (int)((double)((Plant)plant).attackDamage * (1.0 + 0.1 * (double)GetMindControlledZombieCount()));
		GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1f);
		return val;
	}
}
