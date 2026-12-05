using Il2Cpp;
using MelonLoader;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace IceDoomGatlingBepInEx;

public class IceDoomGatling : MonoBehaviour
{
	public static int PlantID = 1912;

	public DoomGatling plant => ((Component)this).gameObject.GetComponent<DoomGatling>();

	public IceDoomGatling()
		: base(ClassInjector.DerivedConstructorPointer<IceDoomGatling>())
	{
		ClassInjector.DerivedConstructorBody((Il2CppObjectBase)(object)this);
	}

	public IceDoomGatling(nint i)
		: base(i)
	{
	}

	public void Start()
	{
		((Plant)plant).shoot = ((Component)plant).transform.GetChild(0).FindChild("Shoot");
	}

	public Bullet AnimShoot_IceDoomGatling()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		Vector3 position = ((Plant)plant).shoot.position;
		bool flag = Lawnf.TravelAdvanced((AdvBuff)3);
		DoomGatling val = plant;
		int doomTimes = val.doomTimes;
		val.doomTimes = doomTimes + 1;
		Bullet val2;
		if (plant.doomTimes < (flag ? 4 : 8))
		{
			val2 = CreateBullet.Instance.SetBullet(position.x + 0.1f, position.y - 0.2f, ((Plant)plant).thePlantRow, (BulletType)Bullet_iceDoomGatling_doom.Bullet_ID, (BulletMoveWay)0, false);
			val2.Damage = ((Plant)plant).attackDamage;
		}
		else
		{
			val2 = CreateBullet.Instance.SetBullet(position.x + 0.1f, position.y - 0.2f, ((Plant)plant).thePlantRow, (BulletType)Bullet_iceDoomGatling_doomBig.Bullet_ID, (BulletMoveWay)0, false);
			val2.Damage = 6 * ((Plant)plant).attackDamage;
			val2.theStatus = (BulletStatus)6;
			plant.doomTimes = 0;
			if (!Lawnf.TravelAdvanced((AdvBuff)2))
			{
				((Plant)plant).thePlantAttackCountDown = 3f;
			}
		}
		int num = Random.Range(3, 5);
		GameAPP.PlaySound(num, 0.5f, 1f);
		return val2;
	}
}
