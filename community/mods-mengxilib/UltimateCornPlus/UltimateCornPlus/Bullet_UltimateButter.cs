using Il2Cpp;
using MelonLoader;
using UnityEngine;

namespace UltimateCornPlus;

public class Bullet_UltimateButter : Bullet_butter
{
	public override void HitZombie(Zombie zombie)
	{
		zombie.BodyTakeDamage(250);
		zombie.SetCold(3f, 0, false);
		zombie.AddfreezeLevel(15, 0);
		zombie.Buttered(3f, true);
		global::MengxiLib.MelonLoader.ParticleBridge.SpawnLegacy(61, ((Component)this).transform.position, ((Bullet)this).theBulletRow, true);
		((Bullet)this).Die();
	}
}
