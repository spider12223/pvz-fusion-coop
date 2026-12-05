using Il2Cpp;
using MelonLoader;
using UnityEngine;

namespace SplitSuperGatling.BepInEx;

public class SplitSuperGatling : MonoBehaviour
{
	public static int PlantID = 1955;

	public SuperGatling plant => ((Component)this).gameObject.GetComponent<SuperGatling>();

	public void Awake()
	{
		((Plant)plant).shoot = ((Component)this).transform.FindChild("SplitGatling_head/shooting/Shoot");
		((Plant)plant).shoot2 = ((Component)this).transform.FindChild("SplitGatling_head/shooting/Shoot (1)");
	}

	public void AnimShoot_All()
	{
		if (Random.Range(0, 100) < 2 || ((Plant)plant).keepShooting)
		{
			((SuperSnowGatling)plant).timer = 5f;
			((Plant)plant).flashCountDown = 5f;
			AttributeEvent();
			if ((Object)(object)((Entity)plant).anim != (Object)null)
			{
				((Entity)plant).anim.SetBool("shooting", true);
			}
			if (!((Plant)plant).keepShooting)
			{
				((Plant)plant).Recover((float)((Plant)plant).thePlantMaxHealth, (DamageType)0, true, false);
			}
		}
		else
		{
			Shoot(all: true);
		}
	}

	public void AnimShoot_Left()
	{
		if (Random.Range(0, 100) < 2 || ((Plant)plant).keepShooting)
		{
			((SuperSnowGatling)plant).timer = 5f;
			((Plant)plant).flashCountDown = 5f;
			AttributeEvent();
			if ((Object)(object)((Entity)plant).anim != (Object)null)
			{
				((Entity)plant).anim.SetBool("shooting", true);
			}
			if (!((Plant)plant).keepShooting)
			{
				((Plant)plant).Recover((float)((Plant)plant).thePlantMaxHealth, (DamageType)0, true, false);
			}
		}
		else
		{
			Shoot();
		}
	}

	public void Shoot(bool all = false)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)((Plant)plant).shoot != (Object)null)
		{
			Bullet val = CreateBullet.Instance.SetBullet(((Component)((Plant)plant).shoot2).transform.position.x, ((Component)((Plant)plant).shoot2).transform.position.y, ((Plant)plant).thePlantRow, ((Shooter)plant).GetBulletType(), (BulletMoveWay)7, false);
			val.Damage = ((Plant)plant).attackDamage;
			val.fromType = ((Plant)plant).thePlantType;
			GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1f);
			if (all)
			{
				Bullet val2 = CreateBullet.Instance.SetBullet(((Component)((Plant)plant).shoot).transform.position.x + 0.1f, ((Component)((Plant)plant).shoot).transform.position.y, ((Plant)plant).thePlantRow, ((Shooter)plant).GetBulletType(), (BulletMoveWay)0, false);
				val2.Damage = ((Plant)plant).attackDamage;
				val2.fromType = ((Plant)plant).thePlantType;
			}
		}
	}

	public void AttributeEvent()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		float x = ((Component)((Entity)plant).axis).transform.position.x;
		float num = ((Component)((Entity)plant).axis).transform.position.y + 0.5f;
		for (int i = 0; i < 12; i++)
		{
			SuperShoot(Random.Range(12f, 14f), x + Random.Range(-0.1f, 0.1f), num + Random.Range(-0.1f, 0.1f));
		}
		if (((SuperSnowGatling)plant).timer <= 0f && !((Plant)plant).keepShooting)
		{
			((Plant)plant).attributeCountdown = 0f;
			if ((Object)(object)((Entity)plant).anim != (Object)null)
			{
				((Entity)plant).anim.SetBool("shooting", false);
			}
		}
		else
		{
			((Plant)plant).attributeCountdown = 0.02f;
		}
	}

	public void SuperShoot(float speed, float x, float y)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		Bullet val = CreateBullet.Instance.SetBullet(x, y, ((Plant)plant).thePlantRow, (BulletType)0, (BulletMoveWay)5, false);
		((Component)val).transform.Rotate(0f, 0f, Random.Range(0f, 360f));
		val.normalSpeed = speed;
		val.Damage = ((Plant)plant).attackDamage * 3;
		val.fromType = ((Plant)plant).thePlantType;
	}
}
