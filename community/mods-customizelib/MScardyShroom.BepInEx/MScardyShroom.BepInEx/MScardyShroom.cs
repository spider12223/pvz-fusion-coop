using Il2Cpp;
using MelonLoader;
using System.Collections.Generic;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace MScardyShroom.BepInEx;

public class MScardyShroom : MonoBehaviour
{
	public static int PlantID = 1917;

	public static List<MScardyShroom> ms = new List<MScardyShroom>();

	public bool add = false;

	public ScaredyShroom plant => ((Component)this).gameObject.GetComponent<ScaredyShroom>();

	public void Awake()
	{
		((Plant)plant).shoot = ((Component)this).gameObject.transform.FindChild("Shoot");
		ms.Add(this);
	}

	public void Update()
	{
		if (!((Object)(object)plant == (Object)null))
		{
			if (add)
			{
				ScaredyShroom val = plant;
				int attributeCount = ((Plant)val).attributeCount;
				((Plant)val).attributeCount = attributeCount + 1;
				add = false;
			}
			int attackDamage = 300 + ((Plant)plant).attributeCount * 10;
			((Plant)plant).attackDamage = attackDamage;
		}
	}

	public Bullet AnimShoot_MScaredyShroom()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)CreateBullet.Instance == (Object)null)
		{
			return null;
		}
		if ((Object)(object)((Plant)plant).shoot == (Object)null)
		{
			return null;
		}
		Bullet val = CreateBullet.Instance.SetBullet(((Plant)plant).shoot.position.x + 0.1f, ((Plant)plant).shoot.position.y, ((Plant)plant).thePlantRow, (BulletType)9, (BulletMoveWay)0, false);
		if ((Object)(object)val == (Object)null)
		{
			return null;
		}
		val.Damage = ((Plant)plant).attackDamage;
		val.fromType = ((Plant)plant).thePlantType;
		GameAPP.PlaySound(57, 0.5f, 1f);
		return val;
	}

	public void OnDestroy()
	{
		ms.Remove(this);
	}

	public MScardyShroom()
		: base(ClassInjector.DerivedConstructorPointer<MScardyShroom>())
	{
		ClassInjector.DerivedConstructorBody((Il2CppObjectBase)(object)this);
	}

	public MScardyShroom(nint i)
		: base(i)
	{
	}
}
