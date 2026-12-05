using Il2Cpp;
using MelonLoader;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace DoroCatBepInEx;

public class DoroCat : MonoBehaviour
{
	public static int PlantID = 1903;

	public CattailPlant plant => ((Component)this).gameObject.GetComponent<CattailPlant>();

	public DoroCat()
		: base(ClassInjector.DerivedConstructorPointer<DoroCat>())
	{
		ClassInjector.DerivedConstructorBody((Il2CppObjectBase)(object)this);
	}

	public DoroCat(nint i)
		: base(i)
	{
	}

	public Bullet AnimShoot_DoroCat()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		Bullet val = ((Component)Board.Instance).GetComponent<CreateBullet>().SetBullet(((Plant)plant).shoot.position.x, ((Plant)plant).shoot.position.y, ((Plant)plant).thePlantRow, (BulletType)Bullet_doroCat.BulletID, (BulletMoveWay)3, false);
		val.Damage = ((Plant)plant).attackDamage;
		int num = Random.Range(3, 5);
		GameAPP.PlaySound(num, 0.5f, 1f);
		return val;
	}

	public void Start()
	{
		((Plant)plant).shoot = ((Component)plant).gameObject.transform.FindChild("Shoot");
		((Plant)plant).attackDamage = 150;
	}
}
