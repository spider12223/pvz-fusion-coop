using Object = UnityEngine.Object;
using Il2Cpp;
using MelonLoader;
using System;
using System.Runtime.CompilerServices;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace GatlingHypnoPea;

public class GatlingHypnoPea : MonoBehaviour
{
	public BigGatling plant => ((Component)this).gameObject.GetComponent<BigGatling>();

	public GatlingHypnoPea()
		: base(ClassInjector.DerivedConstructorPointer<GatlingHypnoPea>())
	{
		ClassInjector.DerivedConstructorBody((Il2CppObjectBase)(object)this);
	}

	public GatlingHypnoPea(IntPtr i)
		: base(i)
	{
	}

	public void AnimRaised()
	{
		if ((Object)(object)plant != (Object)null)
		{
			BigGatling val = plant;
			if ((Object)(object)val != (Object)null)
			{
				((Plant)val).theStatus = (PlantStatus)8;
			}
		}
	}

	public void AnimShoot()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Invalid comparison between Unknown and I4
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		if ((int)((Plant)plant).thePlantType == -2007 && (int)((Plant)plant).theStatus == 8)
		{
			Vector3 position = ((Component)((Plant)plant).shoot).transform.position;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(40, 28);
			defaultInterpolatedStringHandler.AppendLiteral("Spawning SnowPea bullet at ");
			defaultInterpolatedStringHandler.AppendFormatted(position.x);
			defaultInterpolatedStringHandler.AppendLiteral(", ");
			defaultInterpolatedStringHandler.AppendFormatted(position.y);
			defaultInterpolatedStringHandler.AppendLiteral(" with type ");
			defaultInterpolatedStringHandler.AppendFormatted<BulletType>((BulletType)25);
			CreateBullet.Instance.SetBullet(position.x, position.y - 0.6f, ((Plant)plant).thePlantRow, (BulletType)13, (BulletMoveWay)0, false).Damage = 300;
			CreateBullet.Instance.SetBullet(position.x, position.y - 0.5f, ((Plant)plant).thePlantRow, (BulletType)13, (BulletMoveWay)0, false).Damage = 300;
			CreateBullet.Instance.SetBullet(position.x, position.y - 0.4f, ((Plant)plant).thePlantRow, (BulletType)14, (BulletMoveWay)0, false).Damage = 300;
			CreateBullet.Instance.SetBullet(position.x, position.y - 0.3f, ((Plant)plant).thePlantRow, (BulletType)14, (BulletMoveWay)0, false).Damage = 300;
			CreateBullet.Instance.SetBullet(position.x, position.y - 0.2f, ((Plant)plant).thePlantRow, (BulletType)14, (BulletMoveWay)0, false).Damage = 300;
			CreateBullet.Instance.SetBullet(position.x, position.y - 0.1f, ((Plant)plant).thePlantRow, (BulletType)14, (BulletMoveWay)0, false).Damage = 300;
			CreateBullet.Instance.SetBullet(position.x, position.y, ((Plant)plant).thePlantRow, (BulletType)14, (BulletMoveWay)0, false).Damage = 300;
			CreateBullet.Instance.SetBullet(position.x, position.y + 0.1f, ((Plant)plant).thePlantRow, (BulletType)14, (BulletMoveWay)0, false).Damage = 300;
			CreateBullet.Instance.SetBullet(position.x, position.y + 0.2f, ((Plant)plant).thePlantRow, (BulletType)14, (BulletMoveWay)0, false).Damage = 300;
		}
	}

	public void Awake()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		((Plant)plant).shoot = ((Component)plant).gameObject.transform.GetChild(0).GetChild(3);
		Plant.PlantTag plantTag = ((Plant)plant).plantTag;
		plantTag.doubleBoxPlant = true;
		((Plant)plant).plantTag = plantTag;
		((Plant)plant).isConnected = true;
		((Plant)plant).theStatus = (PlantStatus)8;
		plant.attackSpeed = 0f;
		((Plant)plant).attackDamage = 300;
	}
}
