using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace ElectricPeaReborn.BepInEx;

public class ElectricPea : MonoBehaviour
{
	public static int Buff { get; set; } = -1;

	public Shooter plant => gameObject.GetComponent<Shooter>();

	public ElectricPea()
		: base(ClassInjector.DerivedConstructorPointer<ElectricPea>())
	{
		ClassInjector.DerivedConstructorBody((Il2CppObjectBase)(object)this);
	}

	public ElectricPea(IntPtr i)
		: base(i)
	{
	}

	public Bullet AnimShooting()
	{
		Bullet val = ((Component)(object)Board.Instance).GetComponent<CreateBullet>().SetBullet(((Plant)plant).shoot.position.x + 0.1f, ((Plant)plant).shoot.position.y, ((Plant)plant).thePlantRow, (BulletType)903, (BulletMoveWay)0, false);
		val.Damage = ((Plant)plant).attackDamage;
		return val;
	}

	public void Start()
	{
		((Plant)plant).shoot = ((Component)(object)plant).gameObject.transform.FindChild("Shoot");
	}
}
