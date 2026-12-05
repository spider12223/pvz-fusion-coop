using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace HeliosCattailLour.BepInEx;

public class HeliosCattailLour(IntPtr i) : MonoBehaviour(i)
{
	private readonly Stack<HeliosCattailLour_fly> _lourFlies = new Stack<HeliosCattailLour_fly>();

	public static GameObject flyPrefab { get; set; }

	public Transform flyPos { get; set; }

	public CattailLour plant => gameObject.GetComponent<CattailLour>();

	public Bullet Shoot()
	{
		Vector3 position = transform.Find("Shoot").position;
		Bullet val = CreateBullet.Instance.SetBullet(position.x, position.y, ((Plant)plant).thePlantRow, (BulletType)53, (BulletMoveWay)3, false);
		int damage = (Lawnf.TravelAdvanced((AdvBuff)35) ? (5 * ((Plant)plant).attackDamage) : ((Plant)plant).attackDamage);
		val.Damage = damage;
		Bullet_lourCactus val2 = (Bullet_lourCactus)(object)((val is Bullet_lourCactus) ? val : null);
		if ((UnityEngine.Object)(object)val2 != null)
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
		if (GetLourFlyCount() <= 6)
		{
			Vector3 position = flyPos.position;
			position.z = 0f;
			position.y = 6f;
			GameObject gameObject = UnityEngine.Object.Instantiate(flyPrefab, position, Quaternion.identity, ((Component)(object)((Entity)plant).board).transform);
			LourFly component = gameObject.GetComponent<LourFly>();
			if (component != null)
			{
				component.theRow = ((Plant)plant).thePlantRow;
				component.targetPosition = flyPos.position;
				component.lour = plant;
				component.shootPos = component.transform.Find("Pos");
				component.arrived = false;
			}
			PushLourFly(gameObject.GetComponent<HeliosCattailLour_fly>());
			Renderer component2 = gameObject.GetComponent<Renderer>();
			if (component2 != null)
			{
				component2.sortingLayerName = $"bullet{((Plant)plant).thePlantRow}";
			}
		}
	}

	public int GetLourFlyCount()
	{
		return _lourFlies.Count;
	}

	public void PushLourFly(HeliosCattailLour_fly fly)
	{
		if (fly != null)
		{
			_lourFlies.Push(fly);
		}
	}

	public bool TryPopLourFly()
	{
		if (_lourFlies.Count <= 0)
		{
			return false;
		}
		_lourFlies.Pop();
		return true;
	}
}
