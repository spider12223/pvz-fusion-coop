using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace SuperDoomSqualour.BepInEx;

public class SuperHypnoDoomCattailLour : MonoBehaviour
{
	public static GameObject? flyPrefab { get; set; }

	public Transform? flyPos { get; set; }

	public Stack<SuperHypnoDoomCattailLour_fly> LourFlies
	{
		[HideFromIl2Cpp]
		get;
		[HideFromIl2Cpp]
		set;
	} = new Stack<SuperHypnoDoomCattailLour_fly>();

	public CattailLour plant => gameObject.GetComponent<CattailLour>();

	public SuperHypnoDoomCattailLour()
		: base(ClassInjector.DerivedConstructorPointer<SuperHypnoDoomCattailLour>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public SuperHypnoDoomCattailLour(IntPtr i)
		: base(i)
	{
	}

	public Bullet Shoot()
	{
		Vector3 position = transform.Find("Shoot").position;
		Bullet val = CreateBullet.Instance.SetBullet(position.x, position.y, ((Plant)plant).thePlantRow, (BulletType)904, (BulletMoveWay)3, false);
		int damage = (Lawnf.TravelAdvanced((AdvBuff)35) ? (5 * ((Plant)plant).attackDamage) : ((Plant)plant).attackDamage);
		val.Damage = damage;
		Bullet_lourCactus val2 = (Bullet_lourCactus)(object)((val is Bullet_lourCactus) ? val : null);
		if (val2 != null)
		{
			val2.lour = plant;
			((Bullet)val2).targetZombie = ((Plant)plant).targetZombie;
		}
		GameAPP.PlaySound(UnityEngine.Random.Range(3, 5), 0.5f, 1f);
		return val;
	}

	public void Start()
	{
		flyPos = transform.FindChild("FlyPos");
	}

	public void Supply()
	{
		if (LourFlies.Count <= 6)
		{
			Vector3 position = flyPos.position;
			position.z = 0f;
			position.y = 6f;
			GameObject gameObject = UnityEngine.Object.Instantiate(flyPrefab, position, Quaternion.identity, ((Component)(object)((Entity)plant).board).transform);
			LourFly component = gameObject.GetComponent<LourFly>();
			if ((object)component != null)
			{
				component.theRow = ((Plant)plant).thePlantRow;
				component.targetPosition = flyPos.position;
				component.lour = plant;
				component.shootPos = component.transform.Find("Pos");
				component.arrived = false;
			}
			LourFlies.Push(gameObject.GetComponent<SuperHypnoDoomCattailLour_fly>());
			Renderer component2 = gameObject.GetComponent<Renderer>();
			if ((object)component2 != null)
			{
				component2.sortingLayerName = $"bullet{((Plant)plant).thePlantRow}";
			}
		}
	}
}
