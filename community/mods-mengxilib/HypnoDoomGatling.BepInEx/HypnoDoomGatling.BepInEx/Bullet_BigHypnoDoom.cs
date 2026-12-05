using Il2Cpp;
using MelonLoader;
using UnityEngine;

namespace HypnoDoomGatling.BepInEx;

public class Bullet_BigHypnoDoom : Bullet_doom
{
	public override void HitZombie(Zombie zombie)
	{
		if ((Object)(object)zombie != null)
		{
			((Plant)((Component)(object)CreatePlant.Instance.SetPlant((int)zombie.ColliderPosition.x, ((Bullet)this).theBulletRow, (PlantType)928, (Plant)null, default(Vector2), true, true, (Plant)null)).GetComponent<SuperHypnoDoom>()).thePlantSpeed = 99f;
		}
		((Bullet)this).Die();
	}

	public override void HitLand()
	{
		((Bullet)this).Die();
	}
}
