using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace IronPeasExtra.BepInEx;

public class BigIronGatlingPea : MonoBehaviour
{
	public BigGatling plant => gameObject.GetComponent<BigGatling>();

	public BigIronGatlingPea()
		: base(ClassInjector.DerivedConstructorPointer<BigIronGatlingPea>())
	{
		ClassInjector.DerivedConstructorBody((Il2CppObjectBase)(object)this);
	}

	public BigIronGatlingPea(IntPtr i)
		: base(i)
	{
	}

	public void AnimRaised()
	{
		if (plant != null)
		{
			((Plant)plant).theStatus = (PlantStatus)8;
		}
	}

	public void AnimShooting()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		if ((int)((Plant)plant).thePlantType == 1680 && (int)((Plant)plant).theStatus == 8)
		{
			Vector3 position = ((Plant)plant).shoot.transform.position;
			CreateBullet.Instance.SetBullet(position.x, position.y - 0.3f, ((Plant)plant).thePlantRow, (BulletType)11, (BulletMoveWay)0, false).Damage = ((Plant)plant).attackDamage;
			CreateBullet.Instance.SetBullet(position.x, position.y, ((Plant)plant).thePlantRow, (BulletType)11, (BulletMoveWay)0, false).Damage = ((Plant)plant).attackDamage;
			CreateBullet.Instance.SetBullet(position.x, position.y + 0.3f, ((Plant)plant).thePlantRow, (BulletType)11, (BulletMoveWay)0, false).Damage = ((Plant)plant).attackDamage;
		}
	}

	public void Awake()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		((Plant)plant).shoot = ((Component)(object)plant).gameObject.transform.GetChild(0).GetChild(3);
		Plant.PlantTag plantTag = ((Plant)plant).plantTag;
		plantTag.doubleBoxPlant = true;
		((Plant)plant).plantTag = plantTag;
		((Plant)plant).isConnected = true;
	}
}
