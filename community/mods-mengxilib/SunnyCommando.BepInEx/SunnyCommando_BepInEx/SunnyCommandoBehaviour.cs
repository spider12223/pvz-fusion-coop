using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace SunnyCommando_BepInEx;

public class SunnyCommandoBehaviour : MonoBehaviour
{
	public SuperSnowGatling Plant => gameObject.GetComponent<SuperSnowGatling>();

	public SunnyCommandoBehaviour()
		: base(ClassInjector.DerivedConstructorPointer<SunnyCommandoBehaviour>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public SunnyCommandoBehaviour(IntPtr ptr)
		: base(ptr)
	{
	}

	public void Awake()
	{
		SuperSnowGatling plant = Plant;
		if (!((UnityEngine.Object)(object)plant == null))
		{
			Transform transform = TryResolveShoot(((Component)(object)plant).gameObject.transform);
			if (transform == null)
			{
				transform = CreateFallbackShoot(((Component)(object)plant).transform);
				Debug.LogWarning("SunnyCommando_BepInEx: 未能找到Shoot骨骼，已创建临时发射点。");
			}
			((Plant)plant).shoot = transform;
		}
	}

	public Bullet AnimShoot()
	{
		SuperSnowGatling plant = Plant;
		if ((UnityEngine.Object)(object)plant == null)
		{
			return null;
		}
		Transform transform = base.transform.Find("GatlingPea_head/Shoot") ?? ((Plant)plant).shoot;
		if (transform == null)
		{
			return null;
		}
		Vector3 position = transform.position;
		Bullet val = ((Component)(object)Board.Instance).GetComponent<CreateBullet>().SetBullet(position.x + 0.1f, position.y + 0.1f, ((Plant)plant).thePlantRow, (BulletType)8, (BulletMoveWay)0, false);
		if ((UnityEngine.Object)(object)val != null)
		{
			val.Damage = 100;
			val.theBulletRow = ((Plant)plant).thePlantRow;
			val.from = (Plant)(object)plant;
		}
		return val;
	}

	internal static Transform TryResolveShoot(Transform root)
	{
		Transform transform = root.Find("GatlingPea_head/Shoot");
		if (transform != null)
		{
			return transform;
		}
		if (root.childCount > 0)
		{
			Transform child = root.GetChild(0);
			if (child.childCount > 0)
			{
				return child.GetChild(0);
			}
		}
		return null;
	}

	internal static Transform CreateFallbackShoot(Transform parent)
	{
		Transform transform = new GameObject("Shoot").transform;
		transform.SetParent(parent, worldPositionStays: false);
		transform.localPosition = Vector3.zero;
		Transform transform2 = new GameObject("ShootPoint").transform;
		transform2.SetParent(transform, worldPositionStays: false);
		transform2.localPosition = Vector3.zero;
		return transform;
	}
}
