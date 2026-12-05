using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace OverloadCherryShooter_BepInEx;

public class OverloadCherryShooter : MonoBehaviour
{
	public static int PlantID = 1997;

	public static BulletType BulletID = (BulletType)105;

	public float timeCountDown;

	public Vector2 startPos;

	public int thePlantColumn;

	public int thePlantRow;

	public static int Buff1 { get; set; } = -1;

	public static int Buff2 { get; set; } = -1;

	public Shooter plant => gameObject.GetComponent<Shooter>();

	public OverloadCherryShooter()
		: base(ClassInjector.DerivedConstructorPointer<OverloadCherryShooter>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public OverloadCherryShooter(IntPtr ptr)
		: base(ptr)
	{
	}

	private void Awake()
	{
		((Plant)plant).shoot = ((Component)(object)plant).gameObject.transform.FindChild("Shoot");
		timeCountDown = 30f;
		thePlantColumn = ((Plant)plant).thePlantColumn;
		thePlantRow = ((Plant)plant).thePlantRow;
		startPos = ((Plant)plant).startPos;
	}

	public void MyAnimShoot()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		Bullet val = ((Component)(object)Board.Instance).GetComponent<CreateBullet>().SetBullet(((Plant)plant).shoot.position.x + 0.1f, ((Plant)plant).shoot.position.y, ((Plant)plant).thePlantRow, BulletID, (BulletMoveWay)0, false);
		val.Damage = ((Plant)plant).attackDamage;
		OverloadCherryBullet overloadCherryBullet = ((Component)(object)val).gameObject.GetComponent<OverloadCherryBullet>();
		if (overloadCherryBullet == null)
		{
			overloadCherryBullet = ((Component)(object)val).gameObject.AddComponent<OverloadCherryBullet>();
		}
		if (overloadCherryBullet != null)
		{
			overloadCherryBullet.ResetState();
		}
	}

	private void Update()
	{
		if ((UnityEngine.Object)(object)plant != null)
		{
			startPos = ((Plant)plant).startPos;
			thePlantColumn = ((Plant)plant).thePlantColumn;
			thePlantRow = ((Plant)plant).thePlantRow;
			timeCountDown -= Time.deltaTime;
			if (timeCountDown < 0f)
			{
				((Plant)plant).Die((Plant.DieReason)0);
			}
		}
	}

	static OverloadCherryShooter()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
	}
}
