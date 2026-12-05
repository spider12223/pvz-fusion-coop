using Il2Cpp;
using MelonLoader;
using UnityEngine;

namespace MoneyStar;

public class DiamondStar : MonoBehaviour
{
	public static int PlantID = -2017;

	public float Timer = 0f;

	public const float Interval = 20f;

	public StarFruit plant => ((Component)this).gameObject.GetComponent<StarFruit>();

	public void Awake()
	{
		if (!((Object)(object)plant == (Object)null) && !((Object)(object)Board.Instance == (Object)null))
		{
			Timer = 0f;
		}
	}

	public void Update()
	{
		if ((Object)(object)plant == (Object)null)
		{
			return;
		}
		Timer += Time.deltaTime;
		if (Timer >= 20f)
		{
			if (Lawnf.TravelAdvanced((AdvBuff)Core.Buff1))
			{
				Board.Instance.CreateUltimateMateorite();
				Timer = 0f;
			}
			else
			{
				Board.Instance.CreateActiveMateorite();
				Timer = 0f;
			}
		}
	}

	public Bullet Shoot1()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Vector3 position = ((Component)this).transform.Find("Shoot1").position;
		Bullet val = CreateBullet.Instance.SetBullet(position.x, position.y, ((Plant)plant).thePlantRow, (BulletType)(-2017), (BulletMoveWay)3, false);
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
		Bullet val = CreateBullet.Instance.SetBullet(position.x, position.y, ((Plant)plant).thePlantRow, (BulletType)(-2017), (BulletMoveWay)3, false);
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
		Bullet val = CreateBullet.Instance.SetBullet(position.x, position.y, ((Plant)plant).thePlantRow, (BulletType)(-2017), (BulletMoveWay)3, false);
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
		Bullet val = CreateBullet.Instance.SetBullet(position.x, position.y, ((Plant)plant).thePlantRow, (BulletType)(-2017), (BulletMoveWay)3, false);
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
		Bullet val = CreateBullet.Instance.SetBullet(position.x, position.y, ((Plant)plant).thePlantRow, (BulletType)(-2017), (BulletMoveWay)3, false);
		val.Damage = ((Plant)plant).attackDamage;
		return val;
	}
}
