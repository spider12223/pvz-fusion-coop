using Il2Cpp;
using MelonLoader;
using System;
using System.Collections;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace MagmaShroom.BepInEx;

public class MagmaShroomCustom : MonoBehaviour
{
	public Shooter plant => gameObject.GetComponent<Shooter>();

	public MagmaShroomCustom()
		: base(ClassInjector.DerivedConstructorPointer<MagmaShroomCustom>())
	{
		ClassInjector.DerivedConstructorBody((Il2CppObjectBase)(object)this);
	}

	public MagmaShroomCustom(IntPtr i)
		: base(i)
	{
	}

	public void Start()
	{
		if (!((UnityEngine.Object)(object)plant == null))
		{
			Transform transform = ((Component)(object)plant).transform.Find("Shoot");
			if (transform != null)
			{
				((Plant)plant).shoot = transform;
			}
		}
	}

	public void AnimShoot()
	{
		Extensions.StartCoroutine(this, ShootCoroutine());
	}

	[HideFromIl2Cpp]
	private IEnumerator ShootCoroutine()
	{
		Shooter shooter = plant;
		if ((UnityEngine.Object)(object)shooter == null || (UnityEngine.Object)(object)CreateBullet.Instance == null)
		{
			yield break;
		}
		Transform shootPoint = ((Plant)shooter).shoot;
		if (shootPoint == null)
		{
			shootPoint = ((Component)(object)shooter).transform.Find("Shoot");
			if (shootPoint == null)
			{
				yield break;
			}
		}
		for (int i = 0; i < 4; i++)
		{
			if ((UnityEngine.Object)(object)shooter == null)
			{
				break;
			}
			if (((Plant)shooter).isCrashed)
			{
				break;
			}
			if ((UnityEngine.Object)(object)Board.Instance == null)
			{
				break;
			}
			try
			{
				Vector3 position = shootPoint.position;
				Bullet val = CreateBullet.Instance.SetBullet(position.x + 0.1f, position.y, ((Plant)shooter).thePlantRow, (BulletType)110, (BulletMoveWay)0, false);
				if ((UnityEngine.Object)(object)val != null)
				{
					val.maxHitCount = int.MaxValue;
					val.Damage = 60;
					val.fromType = (PlantType)817;
					val.from = (Plant)(object)shooter;
				}
			}
			catch
			{
				break;
			}
			if (i < 3)
			{
				yield return new WaitForSeconds(0.1f);
			}
		}
	}
}
