using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace UltimateCherryStar.BepInEx;

public class UltimateCherryStar : MonoBehaviour
{
	public static int PlantID;

	public static int BulletID;

	public static GameObject Meteorite;

	public List<Transform> listShoot = new List<Transform>();

	public UltimateStar plant => gameObject.GetComponent<UltimateStar>();

	public UltimateCherryStar()
		: base(ClassInjector.DerivedConstructorPointer<UltimateCherryStar>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public UltimateCherryStar(IntPtr i)
		: base(i)
	{
	}

	private void Awake()
	{
		for (int i = 1; i <= 5; i++)
		{
			Transform transform = ((Component)(object)plant).gameObject.transform.FindChild($"Shoot{i}");
			if (transform != null)
			{
				listShoot.Add(transform);
			}
		}
	}

	public Bullet AnimShoot_UltimateCherryStar()
	{
		return MyAnimShoot();
	}

	public void AnimShoot()
	{
		MyAnimShoot();
	}

	private Bullet MyAnimShoot()
	{
		if ((UnityEngine.Object)(object)plant == null || (UnityEngine.Object)(object)Board.Instance == null || (UnityEngine.Object)(object)CreateBullet.Instance == null)
		{
			return null;
		}
		Bullet val = null;
		foreach (Transform item in listShoot)
		{
			if (!(item != null))
			{
				continue;
			}
			try
			{
				Bullet val2 = CreateBullet.Instance.SetBullet(item.position.x + 0.1f, item.position.y, ((Plant)plant).thePlantRow, (BulletType)BulletID, (BulletMoveWay)3, false);
				if ((UnityEngine.Object)(object)val2 != null)
				{
					val2.Damage = ((Plant)plant).attackDamage;
					if (((Component)(object)val2).gameObject.GetComponent<Bullet_UltimateCherryStar>() == null)
					{
						((Component)(object)val2).gameObject.AddComponent<Bullet_UltimateCherryStar>();
					}
					if ((UnityEngine.Object)(object)val == null)
					{
						val = val2;
					}
				}
			}
			catch (Exception ex)
			{
				Debug.LogError("[UltimateCherryStar] 发射子弹失败: " + ex.Message);
			}
		}
		return val;
	}

	static UltimateCherryStar()
	{
		PlantID = 1947;
		_ = PlantID;
		BulletID = 145;
	}
}
