using Il2Cpp;
using MelonLoader;
using UnityEngine;

namespace UltimateDoomMinigun.BepInEx;

public class UltimateDoomMinigun : MonoBehaviour
{
	public static int PlantID = 1933;

	public int shootCount = 0;

	public UltimateMinigun plant => ((Component)this).gameObject.GetComponent<UltimateMinigun>();

	public void Start()
	{
		((Plant)plant).shoot = ((Component)plant).gameObject.transform.FindChild("GatlingPea_head/Shoot");
		if ((Object)(object)((Entity)plant).board != (Object)null)
		{
			((Entity)plant).board.OnPlantCreate((Plant)(object)plant);
		}
		((Plant)plant).UpdateText();
		((Plant)plant).ReplaceSprite();
	}

	public Bullet AnimShoot_Doom()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		shootCount++;
		BulletType val = (BulletType)23;
		int damage = ((Plant)plant).attackDamage;
		bool flag = false;
		if (shootCount % (Lawnf.TravelAdvanced((AdvBuff)3) ? 4 : 16) == 0)
		{
			shootCount = 0;
			val = (BulletType)126;
			damage = 6 * ((Plant)plant).attackDamage;
			flag = true;
		}
		if (Random.Range(0, 100) <= 5)
		{
			val = (BulletType)126;
			damage = 6 * ((Plant)plant).attackDamage;
			flag = true;
		}
		Bullet val2 = CreateBullet.Instance.SetBullet(((Component)((Plant)plant).shoot).transform.position.x, ((Component)((Plant)plant).shoot).transform.position.y, ((Plant)plant).thePlantRow, val, (BulletMoveWay)0, false);
		if ((Object)(object)val2 != (Object)null)
		{
			val2.Damage = damage;
			val2.normalSpeed *= 2f;
			if (flag)
			{
				val2.theStatus = (BulletStatus)6;
			}
			GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1f);
		}
		return val2;
	}
}
