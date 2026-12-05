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

[HarmonyPatch(typeof(Bullet_winterMelon), "HitLand")]
public class Bullet_winterMelon_HitLand
{
	[HarmonyPrefix]
	public static bool Prefix(Bullet_winterMelon __instance)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0565: Unknown result type (might be due to invalid IL or missing references)
		//IL_0566: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_032a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0402: Unknown result type (might be due to invalid IL or missing references)
		//IL_0428: Unknown result type (might be due to invalid IL or missing references)
		//IL_0450: Unknown result type (might be due to invalid IL or missing references)
		//IL_045a: Invalid comparison between Unknown and I4
		//IL_045e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0468: Invalid comparison between Unknown and I4
		//IL_048d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0492: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0512: Unknown result type (might be due to invalid IL or missing references)
		//IL_0526: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if ((Object)(object)__instance != (Object)null && (int)((Bullet)__instance).theBulletType == Bullet_ultimateWinterMelon.Bullet_ID)
			{
				Vector3 position = ((Component)__instance).transform.position;
				Collider2D[] array = ((Il2CppArrayBase<Collider2D>)((Il2CppArrayBase<Collider2D>)(object)Physics2D.OverlapCircleAll((Vector2)(((Component)__instance).transform.position), 3f, (int)(((Bullet)__instance).zombieLayer))));
				Collider2D[] array2 = array;
				Zombie val2 = default;
				ColdEffect val3 = default;
				LegionZombie val4 = default;
				LegionZombie val5 = default;
				ZombieAttrTimers val6 = default;
				foreach (Collider2D val in array2)
				{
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
					if ((float)(val2.theHealth + val2.theFirstArmorHealth + val2.theSecondArmorHealth) < ZombieExtensions.GetAttrTimers(val2).portaledTimer * 30f && Lawnf.TravelAdvanced(((BuffID)(UltimateWinterMelon.Buff2))))
					{
						if (!((Component)val2).TryGetComponent<LegionZombie>(out val4) && !TypeMgr.IsBossZombie(val2.theZombieType))
						{
							ZombieExtensions.GetAttrTimers(val2).portaledTimer = 0f;
							val2.Die(0);
						}
						else
						{
							num *= 4;
						}
					}
					if (Lawnf.TravelAdvanced(((BuffID)(UltimateWinterMelon.Buff2))) && iceLevel >= 75)
					{
						if (TypeMgr.IsBossZombie(val2.theZombieType) || ((Component)val2).TryGetComponent<LegionZombie>(out val5))
						{
							num *= 4;
						}
						else if (!ZombieExtensions.GetAttrTimers(val2).isPortaled && val2.theFirstArmorHealth <= 0)
						{
							val2.SetPortaled((float)(((Bullet)__instance).Damage / 5));
						}
						else if (ZombieExtensions.GetAttrTimers(val2, out val6).isPortaled && val2.theFirstArmorHealth <= 0)
						{
							ZombieAttrTimers val7 = val6;
							val7.portaledTimer += (float)(((Bullet)__instance).Damage / 5);
						}
					}
					PlantExtensions.TakeDamage(val2, (DmgType)3, num, (PlantType)(-1), false);
					if (Random.Range(0, 5) == 0)
					{
						ParticleManager.Instance.SetParticle((ParticleType)11, ((Vector2)(((Component)((Entity)val2).axis).transform.position)), val2.theZombieRow, true, 0f);
						val2.KnockBack(((Component)((Entity)val2).axis).transform.position.x + 3f, (Zombie.KnockBackReason)0);
					}
					if (Random.Range(0, 10) == 0 && (int)val2.theZombieType != 228 && (int)val2.theZombieType != 221)
					{
						ParticleManager.Instance.SetParticle((ParticleType)11, ((Vector2)(((Component)((Entity)val2).axis).transform.position)), val2.theZombieRow, true, 0f);
						Vector3 position2 = ((Component)((Entity)val2).axis).transform.position;
						position2.x = Mouse.Instance.GetBoxXFromColumn(GameAPP.board.GetComponent<Board>().columnNum);
						Vector3 position3 = ((Component)val2).transform.position;
						position3.x = Mouse.Instance.GetBoxXFromColumn(GameAPP.board.GetComponent<Board>().columnNum);
						((Component)val2).transform.position = position3;
						((Component)((Entity)val2).axis).transform.position = position2;
					}
				}
				if ((Object)(object)Core.ultimateWinterMelonParticlePrefab != (Object)null)
				{
					Transform transform = ((Component)Board.Instance).transform;
					ParticleManager.Instance.Spawn(Core.ultimateWinterMelonParticlePrefab, position, ((Bullet)__instance).theBulletRow, true, new Il2CppSystem.Nullable<Quaternion>(Quaternion.identity), transform);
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
