using Il2Cpp;
using MelonLoader;
using UnityEngine;

namespace GatlingIronPuff;

public class GatlingIronPuff : MonoBehaviour
{
	public static int PlantID = 1501;

	public static int BulletID = PlantID * 10 + 1;

	public Shooter plant => gameObject.GetComponent<Shooter>();

	public static int Buff1 { get; set; } = -1;

	public static int Buff2 { get; set; } = -1;

	public void Awake()
	{
		((Plant)plant).shoot = ((Component)(object)plant).gameObject.transform.FindChild("Shoot");
		((Plant)plant).isShort = true;
	}

	public void MyAnimShoot()
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Invalid comparison between Unknown and I4
		Bullet val = ((Component)(object)Board.Instance).GetComponent<CreateBullet>().SetBullet(((Plant)plant).shoot.position.x + 0.1f, ((Plant)plant).shoot.position.y, ((Plant)plant).thePlantRow, (BulletType)BulletID, (BulletMoveWay)0, false);
		val.Damage = ((Plant)plant).attackDamage;
		if (!Lawnf.TravelAdvanced((AdvBuff)Buff1))
		{
			return;
		}
		int num = 0;
		foreach (Plant item in Lawnf.Get1x1Plants(((Plant)plant).thePlantColumn, ((Plant)plant).thePlantRow))
		{
			if ((int)item.thePlantType == PlantID)
			{
				num++;
			}
		}
		if (num >= 3)
		{
			val.Damage = ((Plant)plant).attackDamage * 3;
		}
	}
}
