using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace IceMelonCannon.BepInEx;

public class IceMelonCannon : MonoBehaviour
{
	public static int BulletId { get; set; } = 902;

	public MelonCannon plant => gameObject.GetComponent<MelonCannon>();

	public IceMelonCannon()
		: base(ClassInjector.DerivedConstructorPointer<IceMelonCannon>())
	{
		ClassInjector.DerivedConstructorBody((Il2CppObjectBase)(object)this);
	}

	public IceMelonCannon(IntPtr i)
		: base(i)
	{
	}

	public void AnimShooting()
	{
		GameAPP.PlaySound(4, 1f, 1f);
		int rowFromY = Mouse.Instance.GetRowFromY(((Plant)plant).cannonTarget.x, ((Plant)plant).cannonTarget.y);
		Bullet val = ((Component)(object)((Entity)plant).board).GetComponent<CreateBullet>().SetBullet(((Plant)plant).shoot.transform.position.x, ((Plant)plant).shoot.transform.position.y, rowFromY, (BulletType)BulletId, (BulletMoveWay)9, false);
		Vector2 cannonPos = val.cannonPos;
		cannonPos.x = ((Plant)plant).cannonTarget.x;
		cannonPos.y = ((Plant)plant).cannonTarget.y;
		val.cannonPos = cannonPos;
		val.rb.velocity = new Vector2(1.5f, 0f);
		val.theStatus = (BulletStatus)1;
		val.Damage = ((Plant)plant).attackDamage;
	}

	public void Awake()
	{
		((Plant)plant).shoot = gameObject.transform.FindChild("Shoot");
	}
}
