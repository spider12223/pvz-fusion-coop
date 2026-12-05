using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace WinterMelonPeaShooter;

public class WinterMelonPeaShooter : MonoBehaviour
{
	public static int PlantID = 2041;

	public static BulletType WinterMelonBulletID = (BulletType)60;

	public static BulletType PeaBulletID = (BulletType)0;

	public float timeCountDown;

	public Vector2 startPos;

	public int thePlantColumn;

	public int thePlantRow;

	public Shooter plant => gameObject.GetComponent<Shooter>();

	public static int Buff1 { get; set; } = -1;

	public static int Buff2 { get; set; } = -1;

	public WinterMelonPeaShooter()
		: base(ClassInjector.DerivedConstructorPointer<WinterMelonPeaShooter>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public WinterMelonPeaShooter(IntPtr i)
		: base(i)
	{
	}

	private void Awake()
	{
		Debug.Log("WinterMelonPeaShooter: Awake 被调用！");
		((Plant)plant).shoot = ((Component)(object)plant).gameObject.transform.FindChild("Shoot");
		Transform shoot = ((Plant)plant).shoot;
		Debug.Log("WinterMelonPeaShooter: shoot 对象: " + ((shoot != null) ? shoot.name : null));
	}

	private void Start()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected I4, but got Unknown
		Debug.Log("WinterMelonPeaShooter: Start 被调用！");
		Debug.Log($"WinterMelonPeaShooter: 植物类型: {((Plant)plant).thePlantType}, 植物ID: {(int)((Plant)plant).thePlantType}");
	}

	private void Update()
	{
		if ((UnityEngine.Object)(object)plant != null)
		{
			timeCountDown += Time.deltaTime;
			if (timeCountDown >= 2.5f)
			{
				timeCountDown = 0f;
				Debug.Log("WinterMelonPeaShooter: 定时射击触发！");
				MyAnimShoot();
			}
		}
	}

	public void MyAnimShoot()
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		Debug.Log("WinterMelonPeaShooter: MyAnimShoot 被调用！");
		((Component)(object)Board.Instance).GetComponent<CreateBullet>().SetBullet(((Plant)plant).shoot.position.x + 0.1f, ((Plant)plant).shoot.position.y, ((Plant)plant).thePlantRow, WinterMelonBulletID, (BulletMoveWay)0, false).Damage = ((Plant)plant).attackDamage;
		Debug.Log($"WinterMelonPeaShooter: 冰瓜子弹已发射！伤害: {((Plant)plant).attackDamage}, 类型: {WinterMelonBulletID}");
	}

	static WinterMelonPeaShooter()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
	}
}
