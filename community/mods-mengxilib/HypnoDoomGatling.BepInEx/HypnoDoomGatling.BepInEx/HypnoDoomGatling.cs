using Il2Cpp;
using MelonLoader;
using UnityEngine;

namespace HypnoDoomGatling.BepInEx;

public class HypnoDoomGatling : MonoBehaviour
{
	public static int PlantID = 1510;

	public static int Bullet1ID = PlantID * 10 + 1;

	public static int Bullet2ID = PlantID * 10 + 2;

	public DoomGatling plant => gameObject.GetComponent<DoomGatling>();

	public static int Buff1 { get; set; } = -1;

	public static int Buff2 { get; set; } = -1;

	public void Awake()
	{
		((Plant)plant).shoot = ((Component)(object)plant).gameObject.transform.GetChild(0).FindChild("Shoot");
	}

	public void MyAnimShoot()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		if (plant.doomTimes <= 16)
		{
			BulletType val = ((Random.Range(0, 100) <= 0) ? ((BulletType)Bullet2ID) : ((BulletType)Bullet1ID));
			((Component)(object)Board.Instance).GetComponent<CreateBullet>().SetBullet(((Plant)plant).shoot.position.x + 0.1f, ((Plant)plant).shoot.position.y, ((Plant)plant).thePlantRow, val, (BulletMoveWay)0, false).Damage = ((Plant)plant).attackDamage;
			DoomGatling val2 = plant;
			int doomTimes = val2.doomTimes;
			val2.doomTimes = doomTimes + 1;
		}
		else
		{
			plant.doomTimes = 0;
			((Plant)plant).thePlantAttackCountDown = ((Plant)plant).thePlantAttackInterval * 2f;
		}
	}
}
