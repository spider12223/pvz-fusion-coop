using Random = UnityEngine.Random;
using Object = UnityEngine.Object;
using Il2Cpp;
using MelonLoader;
using System;
using CustomizeLib.MelonLoader;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Unity.VisualScripting;
using UnityEngine;

namespace UltimateWinterMelonBepInEx;

[HarmonyPatch(typeof(Bullet_winterMelon), "HitZombie")]
public class Bullet_winterMelon_HitZombie
{
	[HarmonyPrefix]
	public static bool Prefix(Bullet_winterMelon __instance, ref Zombie zombie)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0307: Invalid comparison between Unknown and I4
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0315: Invalid comparison between Unknown and I4
		//IL_035b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0360: Unknown result type (might be due to invalid IL or missing references)
		//IL_0384: Unknown result type (might be due to invalid IL or missing references)
		//IL_0389: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0319: Unknown result type (might be due to invalid IL or missing references)
		//IL_0320: Invalid comparison between Unknown and I4
		//IL_0324: Unknown result type (might be due to invalid IL or missing references)
		//IL_032b: Invalid comparison between Unknown and I4
		//IL_032f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0339: Invalid comparison between Unknown and I4
		try
		{
			if ((Object)(object)__instance != (Object)null && (int)((Bullet)__instance).theBulletType == Bullet_ultimateWinterMelon.Bullet_ID)
			{
				Vector3 position = ((Component)__instance).transform.position;
				Collider2D[] array = ((Il2CppArrayBase<Collider2D>)((Il2CppArrayBase<Collider2D>)(object)Physics2D.OverlapCircleAll((Vector2)(((Component)__instance).transform.position), 3f, (int)(((Entity)zombie).zombieLayer))));
				Collider2D[] array2 = array;
				ColdEffect val3 = default;
				foreach (Collider2D val in array2)
				{
					Zombie val2 = null;
					if (val == null || UnityObjectUtility.IsDestroyed((Object)(object)val) || !((Component)val).TryGetComponent<Zombie>(out val2) || val2 == null || val2.isMindControlled || UnityObjectUtility.IsDestroyed((Object)(object)val2) || (((Bullet)__instance).theBulletRow != val2.theZombieRow && val2.theZombieRow != ((Bullet)__instance).theBulletRow + 1 && val2.theZombieRow != ((Bullet)__instance).theBulletRow - 1))
					{
						continue;
					}
					int num = ((Bullet)__instance).Damage;
					if (((Entity)val2).TryGetEffect<ColdEffect>((EffectType)0, out val3) && val3.duration > 0f)
					{
						num *= 4;
					}
					if (val2.theFirstArmorHealth > 0)
					{
						num *= 3;
					}
					val2.AddfreezeLevel(75, 0);
					val2.SetCold(10f, int.MaxValue, false);
					ZombieIceExtension component = ((Component)val2).GetComponent<ZombieIceExtension>();
					if (component.iceLevel < 75 && Lawnf.TravelAdvanced(((BuffID)(UltimateWinterMelon.Buff1))))
					{
						component.iceLevel++;
					}
					int iceLevel = component.iceLevel;
					if (Lawnf.TravelAdvanced(((BuffID)(UltimateWinterMelon.Buff1))) && iceLevel >= 50)
					{
						val2.coldSpeed = (float)Math.Pow(0.95, iceLevel);
						val2.coldSpeed = ((val2.coldSpeed < 0.3f) ? 0.3f : val2.coldSpeed);
						if ((double)val2.theSpeed < 0.5)
						{
							num += (int)((float)(val2.theHealth + val2.theFirstArmorHealth + val2.theSecondArmorHealth) * 0.05f);
						}
					}
					if (Lawnf.TravelAdvanced(((BuffID)(UltimateWinterMelon.Buff1))) && iceLevel >= 75)
					{
						num += (int)((float)(val2.theHealth + val2.theFirstArmorHealth + val2.theSecondArmorHealth) * 0.15f);
					}
					PlantExtensions.TakeDamage(val2, (DmgType)3, num, (PlantType)(-1), false);
					if (Random.Range(0, 5) == 0)
					{
						ParticleManager.Instance.SetParticle((ParticleType)11, ((Vector2)(((Component)((Entity)val2).axis).transform.position)), val2.theZombieRow, true, 0f);
						val2.KnockBack(((Component)((Entity)val2).axis).transform.position.x + 3f, (Zombie.KnockBackReason)0);
					}
					if (Random.Range(0, 10) == 0 && (int)val2.theZombieType != 228 && (int)val2.theZombieType != 221 && (int)val2.theZombieType != 44 && (int)val2.theZombieType != 46 && (int)val2.theZombieType != 229)
					{
						ParticleManager.Instance.SetParticle((ParticleType)11, ((Vector2)(((Component)((Entity)val2).axis).transform.position)), val2.theZombieRow, true, 0f);
						Vector3 position2 = ((Component)((Entity)val2).axis).transform.position;
						position2.x = Mouse.Instance.GetBoxXFromColumn(GameAPP.board.GetComponent<Board>().columnNum);
						((Entity)val2).SetPosition(position2);
					}
				}
				if ((Object)(object)Core.ultimateWinterMelonParticlePrefab != (Object)null)
				{
					Transform transform = ((Component)Board.Instance).transform;
					ParticleManager.Instance.Spawn(Core.ultimateWinterMelonParticlePrefab, position, zombie.theZombieRow, true, new Il2CppSystem.Nullable<Quaternion>(Quaternion.identity), transform);
				}
				int num2 = Random.Range(104, 106);
				GameAPP.PlaySound(num2, 0.5f, 1f);
				((Bullet)__instance).Die();
				return false;
			}
		}
		catch (Exception)
		{
		}
		return true;
	}
}
