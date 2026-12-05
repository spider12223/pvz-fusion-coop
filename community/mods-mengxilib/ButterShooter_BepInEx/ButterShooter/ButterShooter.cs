using Il2Cpp;
using MelonLoader;
using System;
using UnityEngine;

namespace ButterShooter;

public class ButterShooter : MonoBehaviour
{
	public static int PlantID = 2033;

	public static BulletType PeaBulletID = (BulletType)0;

	public static BulletType ButterBulletID = (BulletType)55;

	public float timeCountDown;

	public Vector2 startPos;

	public int thePlantColumn;

	public int thePlantRow;

	public Shooter plant => gameObject.GetComponent<Shooter>();

	public static int Buff1 { get; set; } = -1;

	public static int Buff2 { get; set; } = -1;

	public ButterShooter(IntPtr i)
		: base(i)
	{
	}

	private void Awake()
	{
		((Plant)plant).shoot = ((Component)(object)plant).gameObject.transform.FindChild("Shoot");
	}

	public void MyAnimShoot()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		BulletType val = ((UnityEngine.Random.Range(0f, 1f) < 0.5f) ? PeaBulletID : ButterBulletID);
		((Component)(object)Board.Instance).GetComponent<CreateBullet>().SetBullet(((Plant)plant).shoot.position.x + 0.1f, ((Plant)plant).shoot.position.y, ((Plant)plant).thePlantRow, val, (BulletMoveWay)0, false).Damage = ((Plant)plant).attackDamage;
	}

	static ButterShooter()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
	}
}
