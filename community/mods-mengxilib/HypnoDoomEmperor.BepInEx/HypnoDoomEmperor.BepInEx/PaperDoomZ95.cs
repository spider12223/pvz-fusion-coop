using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace HypnoDoomEmperor.BepInEx;

public class PaperDoomZ95 : MonoBehaviour
{
	public static int BulletBigDoomID = HypnoDoomEmperor.PlantID * 10;

	public List<float> list = new List<float>();

	public PaperCherryZ95 zombie => gameObject.GetComponent<PaperCherryZ95>();

	private void Awake()
	{
		((Zombie)zombie).shoot = gameObject.transform.GetChild(3).FindChild("Shoot");
		((Zombie)zombie).theSecondArmor = gameObject.transform.GetChild(1).gameObject;
		((Zombie)zombie).butterHead = gameObject.transform.FindChild("Zombie_head").gameObject;
	}

	private void Update()
	{
		if ((UnityEngine.Object)(object)zombie != null && (((Zombie)zombie).beforeDying || ((Zombie)zombie).theHealth <= 0))
		{
			try
			{
				global::MengxiLib.MelonLoader.ParticleBridge.SpawnLegacy(41, ((Component)(object)zombie).transform.position, ((Zombie)zombie).theZombieRow, true);
				UnityEngine.Object.Destroy(((Component)(object)zombie).gameObject);
			}
			catch (Exception ex)
			{
				_ = ex.Message;
			}
		}
	}

	public void MyAnimShoot()
	{
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		list.Add(((Zombie)zombie).shoot.position.y);
		float num = 0f;
		foreach (float item in list)
		{
			num += item;
		}
		float num2 = num / (float)list.Count;
		if (UnityEngine.Random.Range(0, 100) > 10)
		{
			BulletType val = (BulletType)23;
			Bullet val2 = ((Component)(object)Board.Instance).GetComponent<CreateBullet>().SetBullet(((Zombie)zombie).shoot.position.x + 0.1f, num2, ((Zombie)zombie).theZombieRow, val, (BulletMoveWay)0, !((Zombie)zombie).isMindControlled);
			val2.velocity = new Vector2(val2.velocity.x * 2f, val2.velocity.y);
			val2.Damage = 300;
		}
		else
		{
			BulletType val3 = (BulletType)126;
			Bullet val4 = ((Component)(object)Board.Instance).GetComponent<CreateBullet>().SetBullet(((Zombie)zombie).shoot.position.x + 0.1f, ((Zombie)zombie).shoot.position.y, ((Zombie)zombie).theZombieRow, val3, (BulletMoveWay)0, !((Zombie)zombie).isMindControlled);
			val4.velocity = new Vector2(val4.velocity.x * 2f, val4.velocity.y);
			val4.Damage = 1;
			val4.theBulletType = (BulletType)BulletBigDoomID;
			((Component)(object)val4).gameObject.AddComponent<Bullet_PaperDoomZ95_BigDoom>();
		}
	}
}
