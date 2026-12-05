using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace BigDoomGatling.BepInEx;

public class BigDoomGatling : MonoBehaviour
{
	public BigGatling plant => gameObject.GetComponent<BigGatling>();

	public BigDoomGatling()
		: base(ClassInjector.DerivedConstructorPointer<BigDoomGatling>())
	{
		ClassInjector.DerivedConstructorBody((Il2CppObjectBase)(object)this);
	}

	public BigDoomGatling(IntPtr i)
		: base(i)
	{
	}

	public void AnimRaised()
	{
		if ((UnityEngine.Object)(object)plant != null)
		{
			((Plant)plant).theStatus = (PlantStatus)8;
		}
	}

	public void AnimShoot()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		if ((int)((Plant)plant).thePlantType == 5131 && (int)((Plant)plant).theStatus == 8)
		{
			Vector3 position = ((Plant)plant).shoot.transform.position;
			Console.WriteLine($"Spawning SnowPea bullet at {position.x}, {position.y} with type {123}");
			CreateBullet.Instance.SetBullet(position.x, position.y - 0.3f, ((Plant)plant).thePlantRow, (BulletType)123, (BulletMoveWay)0, false).Damage = 1000;
			CreateBullet.Instance.SetBullet(position.x, position.y, ((Plant)plant).thePlantRow, (BulletType)123, (BulletMoveWay)0, false).Damage = 1000;
			CreateBullet.Instance.SetBullet(position.x, position.y + 0.3f, ((Plant)plant).thePlantRow, (BulletType)123, (BulletMoveWay)0, false).Damage = 1000;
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
		((Plant)plant).theStatus = (PlantStatus)8;
		plant.attackSpeed = 0f;
		((Plant)plant).attackDamage = 1000;
	}
}
