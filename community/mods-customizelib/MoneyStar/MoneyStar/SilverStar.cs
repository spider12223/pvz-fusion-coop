using Il2Cpp;
using MelonLoader;
using UnityEngine;

namespace MoneyStar;

public class SilverStar : MonoBehaviour
{
	public static int PlantID = -2015;

	public StarFruit plant => ((Component)this).gameObject.GetComponent<StarFruit>();

	public Bullet Shoot1()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Vector3 position = ((Component)this).transform.Find("Shoot1").position;
		Bullet val = CreateBullet.Instance.SetBullet(position.x, position.y, ((Plant)plant).thePlantRow, (BulletType)98, (BulletMoveWay)3, false);
		val.Damage = ((Plant)plant).attackDamage;
		return val;
	}

	public Bullet Shoot2()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Vector3 position = ((Component)this).transform.Find("Shoot2").position;
		Bullet val = CreateBullet.Instance.SetBullet(position.x, position.y, ((Plant)plant).thePlantRow, (BulletType)98, (BulletMoveWay)3, false);
		val.Damage = ((Plant)plant).attackDamage;
		return val;
	}

	public Bullet Shoot3()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Vector3 position = ((Component)this).transform.Find("Shoot3").position;
		Bullet val = CreateBullet.Instance.SetBullet(position.x, position.y, ((Plant)plant).thePlantRow, (BulletType)98, (BulletMoveWay)3, false);
		val.Damage = ((Plant)plant).attackDamage;
		return val;
	}

	public Bullet Shoot4()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Vector3 position = ((Component)this).transform.Find("Shoot4").position;
		Bullet val = CreateBullet.Instance.SetBullet(position.x, position.y, ((Plant)plant).thePlantRow, (BulletType)98, (BulletMoveWay)3, false);
		val.Damage = ((Plant)plant).attackDamage;
		return val;
	}

	public Bullet Shoot5()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Vector3 position = ((Component)this).transform.Find("Shoot5").position;
		Bullet val = CreateBullet.Instance.SetBullet(position.x, position.y, ((Plant)plant).thePlantRow, (BulletType)98, (BulletMoveWay)3, false);
		val.Damage = ((Plant)plant).attackDamage;
		return val;
	}
}
