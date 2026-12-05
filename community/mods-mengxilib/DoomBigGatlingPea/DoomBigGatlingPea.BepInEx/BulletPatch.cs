using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace DoomBigGatlingPea.BepInEx;

[HarmonyPatch(typeof(Bullet))]
public static class BulletPatch
{
	private static void DealDamage(Zombie zombie, int damage)
	{
		if ((UnityEngine.Object)(object)zombie == null || damage <= 0)
		{
			return;
		}
		long num = zombie.theHealth + zombie.theFirstArmorHealth + zombie.theSecondArmorHealth;
		zombie.TakeDamage(DmgType.NormalAll, damage, (PlantType)(-1));
		long num2 = zombie.theHealth + zombie.theFirstArmorHealth + zombie.theSecondArmorHealth;
		if (num2 - num > 0)
		{
			return;
		}
		num = num2;
		zombie.TakeDamage(DmgType.RealDamage, damage, (PlantType)(-1));
		num2 = zombie.theHealth + zombie.theFirstArmorHealth + zombie.theSecondArmorHealth;
		if (num2 - num > 0)
		{
			return;
		}
		zombie.theHealth -= damage;
		try
		{
			zombie.UpdateHealthText();
		}
		catch
		{
		}
	}

	[HarmonyPrefix]
	[HarmonyPatch("HitZombie")]
	[HarmonyPriority(300)]
	public static bool PreHitZombie(Bullet __instance, Zombie zombie)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if ((int)__instance.theBulletType != DoomBigGatlingPea.BulletId)
		{
			return true;
		}
		try
		{
			ZombieColorChanger.ChangeZombieColor(zombie, new Color(0.5f, 0f, 0f));
			DealDamage(zombie, __instance.Damage);
			if ((UnityEngine.Object)(object)UnityEngine.Object.FindObjectOfType<Board>() != null)
			{
				GameAPP.PlaySound(40, 0.5f, 1f);
				if (UnityEngine.Random.Range(0f, 1f) <= 0.1f)
				{
					int theBulletRow = __instance.theBulletRow;
					Vector2 vector = new Vector2(((Component)(object)__instance).transform.position.x, ((Component)(object)__instance).transform.position.y);
					global::MengxiLib.MelonLoader.ParticleBridge.Spawn((ParticleType)(int)(DoomBigGatlingPea.DoomEffect), (Vector3)vector, theBulletRow, true);
					global::MengxiLib.MelonLoader.ParticleBridge.Spawn((ParticleType)(int)(DoomBigGatlingPea.DoomSpark), (Vector3)vector, theBulletRow, true);
					GameAPP.PlaySound(41, 0.5f, 1f);
					Board instance = Board.Instance;
					List<Zombie> list = ((instance != null) ? instance.zombieArray : null);
					if (list != null)
					{
						for (int i = 0; i < list.Count; i++)
						{
							Zombie val = list._items[i];
							if ((UnityEngine.Object)(object)val != null && ((Behaviour)(object)val).isActiveAndEnabled)
							{
								DealDamage(val, 9999);
							}
						}
					}
				}
			}
			global::MengxiLib.MelonLoader.ParticleBridge.Spawn((ParticleType)(int)(DoomBigGatlingPea.DoomParticles), ((Component)(object)__instance).transform.position, __instance.theBulletRow, true);
			__instance.Die();
			return false;
		}
		catch (Exception ex)
		{
			Debug.LogError("Error in DoomBigGatlingPea BulletPatch: " + ex.Message);
			return true;
		}
	}
}
