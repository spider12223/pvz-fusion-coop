using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace SuperBambooShulkSpruce;

public class Bullet_SuperBambooShulkSpruce : MonoBehaviour
{
	public static int BulletID = 7521;

	private bool isLowHealthMode;

	public Bullet? bullet => gameObject.GetComponent<Bullet>();

	public Bullet_SuperBambooShulkSpruce()
		: base(ClassInjector.DerivedConstructorPointer<Bullet_SuperBambooShulkSpruce>())
	{
		ClassInjector.DerivedConstructorBody((Il2CppObjectBase)(object)this);
	}

	public Bullet_SuperBambooShulkSpruce(IntPtr i)
		: base(i)
	{
	}

	public void Start()
	{
		if (!((UnityEngine.Object)(object)bullet == null))
		{
			bullet.normalSpeed *= 2f;
		}
	}

	public void SetLowHealthMode(bool lowHealth)
	{
		isLowHealthMode = lowHealth;
		if (((UnityEngine.Object)(object)bullet != null) & lowHealth)
		{
			bullet.maxHitCount = 2;
		}
	}

	public bool IsOurBullet()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)bullet == null)
		{
			return false;
		}
		if ((int)bullet.theBulletType == BulletID)
		{
			return true;
		}
		if ((UnityEngine.Object)(object)bullet.from != null && (int)bullet.from.thePlantType == SuperBambooShulkSpruceComponent.PlantID)
		{
			return true;
		}
		return false;
	}

	public bool HandleHitZombie(Zombie zombie)
	{
		if ((UnityEngine.Object)(object)bullet == null || (UnityEngine.Object)(object)zombie == null || zombie.isMindControlled)
		{
			return false;
		}
		SuperBambooShulkSpruceComponent superBambooShulkSpruceComponent = null;
		if ((UnityEngine.Object)(object)bullet.from != null)
		{
			superBambooShulkSpruceComponent = ((Component)(object)bullet.from).gameObject.GetComponent<SuperBambooShulkSpruceComponent>();
		}
		if (superBambooShulkSpruceComponent != null && superBambooShulkSpruceComponent.HandleCrashWithZombie(zombie))
		{
			return true;
		}
		zombie.TakeDamage(DmgType.Normal, bullet.Damage, (PlantType)(-1));
		return true;
	}
}
