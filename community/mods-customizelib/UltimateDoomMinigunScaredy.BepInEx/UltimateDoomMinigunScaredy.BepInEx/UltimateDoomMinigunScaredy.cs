using Il2Cpp;
using MelonLoader;
using UnityEngine;

namespace UltimateDoomMinigunScaredy.BepInEx;

public class UltimateDoomMinigunScaredy : MonoBehaviour
{
	public static PlantType PlantID = (PlantType)1953;

	public GatlingDoomScaredy plant => ((Component)this).gameObject.GetComponent<GatlingDoomScaredy>();

	public void Awake()
	{
		((Plant)plant).shoot = ((Component)this).transform.FindChild("Shoot");
	}

	public void ScaredyShoot()
	{
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		if (((Plant)plant).thePlantAttackInterval > 0.1f)
		{
			GatlingDoomScaredy val = plant;
			((Plant)val).thePlantAttackInterval = ((Plant)val).thePlantAttackInterval - 0.02f;
			Animator anim = ((Entity)plant).anim;
			anim.speed += 0.375f;
		}
		((Plant)plant).thePlantAttackInterval = Mathf.Min(0.5f, ((Plant)plant).thePlantAttackInterval);
		((Entity)plant).anim.speed = 1f + (0.5f - Mathf.Min(((Plant)plant).thePlantAttackInterval, 0.5f)) / 0.02f * 0.375f;
		GatlingDoomScaredy val2 = plant;
		int doomTimes = val2.doomTimes;
		val2.doomTimes = doomTimes + 1;
		if (plant.doomTimes % (Lawnf.TravelAdvanced((AdvBuff)3) ? 4 : 16) == 0 || Random.Range(1, 101) <= 5)
		{
			Bullet val3 = CreateBullet.Instance.SetBullet(((Plant)plant).shoot.position.x, ((Plant)plant).shoot.position.y, ((Plant)plant).thePlantRow, (BulletType)126, (BulletMoveWay)0, false);
			val3.Damage = ((Plant)plant).attackDamage * 6;
			val3.theStatus = (BulletStatus)6;
			val3.normalSpeed *= 2f;
			plant.doomTimes = 0;
		}
		else
		{
			Bullet val4 = CreateBullet.Instance.SetBullet(((Plant)plant).shoot.position.x, ((Plant)plant).shoot.position.y, ((Plant)plant).thePlantRow, (BulletType)23, (BulletMoveWay)0, false);
			val4.Damage = ((Plant)plant).attackDamage;
			val4.normalSpeed *= 2f;
		}
		GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1f);
	}

	static UltimateDoomMinigunScaredy()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
	}
}
