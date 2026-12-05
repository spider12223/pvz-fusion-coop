using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace BigHelmetGatlingPea.BepInEx;

public class BigHelmetGatlingPeaComponent : MonoBehaviour
{
	public BigGatling Plant => gameObject.GetComponent<BigGatling>();

	public BigHelmetGatlingPeaComponent()
		: base(ClassInjector.DerivedConstructorPointer<BigHelmetGatlingPeaComponent>())
	{
		ClassInjector.DerivedConstructorBody((Il2CppObjectBase)(object)this);
	}

	public BigHelmetGatlingPeaComponent(IntPtr ptr)
		: base(ptr)
	{
	}

	public void AnimShoot()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Invalid comparison between Unknown and I4
		BigGatling plant = Plant;
		if (!((UnityEngine.Object)(object)plant == null) && (int)((Plant)plant).theStatus == 8 && !(((Plant)plant).shoot == null))
		{
			Vector3 position = ((Plant)plant).shoot.transform.position;
			int thePlantRow = ((Plant)plant).thePlantRow;
			FireOneBullet(position.x, position.y - 0.3f, thePlantRow);
			FireOneBullet(position.x, position.y, thePlantRow);
			FireOneBullet(position.x, position.y + 0.3f, thePlantRow);
		}
	}

	private static void FireOneBullet(float x, float y, int row)
	{
		int num = ((UnityEngine.Random.Range(0, 3) == 0) ? 168 : 11);
		Bullet val = CreateBullet.Instance.SetBullet(x, y, row, (BulletType)num, (BulletMoveWay)0, false);
		if (!((UnityEngine.Object)(object)val == null))
		{
			val.Damage = 60;
		}
	}

	public void Awake()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		BigGatling plant = Plant;
		if ((UnityEngine.Object)(object)plant == null)
		{
			return;
		}
		try
		{
			((Plant)plant).shoot = ((Component)(object)plant).gameObject.transform.GetChild(0).GetChild(3);
			Plant.PlantTag plantTag = ((Plant)plant).plantTag;
			plantTag.doubleBoxPlant = true;
			((Plant)plant).plantTag = plantTag;
			((Plant)plant).isConnected = true;
			((Plant)plant).theStatus = (PlantStatus)8;
			plant.attackSpeed = 0f;
			((Plant)plant).attackDamage = 60;
		}
		catch (Exception ex)
		{
			Console.WriteLine("[BigHelmetGatlingPea] Awake 过程中异常: " + ex.Message);
		}
	}
}
