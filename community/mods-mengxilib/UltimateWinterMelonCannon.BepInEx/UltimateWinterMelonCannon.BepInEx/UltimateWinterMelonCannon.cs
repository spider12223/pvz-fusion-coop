using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace UltimateWinterMelonCannon.BepInEx;

public class UltimateWinterMelonCannon : MonoBehaviour
{
	public static BuffID Buff1 { get; set; } = -1;

	public static BuffID Buff2 { get; set; } = -1;

	public static int BulletId { get; set; } = 901;

	public MelonCannon plant => gameObject.GetComponent<MelonCannon>();

	public UltimateWinterMelonCannon()
		: base(ClassInjector.DerivedConstructorPointer<UltimateWinterMelonCannon>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public UltimateWinterMelonCannon(IntPtr i)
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
		val.theStatus = (BulletStatus)2;
		val.Damage = ((Plant)plant).attackDamage;
	}

	public void Awake()
	{
		((Plant)(object)plant).DisableDisMix();
		((Plant)plant).shoot = gameObject.transform.FindChild("Shoot");
	}

	public void Update()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		if ((int)GameAPP.theGameStatus == 0 && Lawnf.TravelUltimate((UltiBuff)15) && plant != null && ((Plant)plant).attributeCountdown > 10f)
		{
			((Plant)plant).attributeCountdown = 10f;
		}
	}
}
