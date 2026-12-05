using Il2Cpp;
using MelonLoader;
using CustomizeLib.MelonLoader;
using UnityEngine;

namespace GarlicSuperGatling.BepInEx;

public class Bullet_garlicPea_super : MonoBehaviour
{
	public static ID BulletID = ((ID)(1918));

	public Bullet_pea_garlic bullet => ((Component)this).gameObject.GetComponent<Bullet_pea_garlic>();

	public void OnTriggerEnter2D(Collider2D collision)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Invalid comparison between Unknown and I4
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		Plant val = default;
		if (((Component)collision).TryGetComponent<Plant>(out val) && CoreTools.IsObjExist((Component)(object)val) && (int)val.thePlantType == 1391)
		{
			((Bullet)bullet).board.boardAction.FirePeas((Bullet)(object)bullet, val, ((Bullet)bullet).Damage, ((ID)(Bullet_garlicPea_fire_super.BulletID)), true);
		}
	}

	static Bullet_garlicPea_super()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
	}
}
