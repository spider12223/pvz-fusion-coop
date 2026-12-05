using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace OlivionLunarCabbage.BepInEx;

[HarmonyPatch(typeof(Bullet), "Update")]
public static class BulletUpdatePatch
{
	private static Dictionary<Bullet_lunarCabbage, int> bulletHitCounts = new Dictionary<Bullet_lunarCabbage, int>();

	private static Dictionary<Bullet_lunarCabbage, float> bulletLastHitTime = new Dictionary<Bullet_lunarCabbage, float>();

	private static Dictionary<Bullet_lunarCabbage, Zombie> bulletLastHitZombie = new Dictionary<Bullet_lunarCabbage, Zombie>();

	private const float HitCooldown = 0.15f;

	private const int MaxHitCount = 3;

	[HarmonyPostfix]
	public static void Postfix(Bullet __instance)
	{
		if ((UnityEngine.Object)(object)__instance == null)
		{
			return;
		}
		Bullet_lunarCabbage val = (Bullet_lunarCabbage)(object)((__instance is Bullet_lunarCabbage) ? __instance : null);
		if ((UnityEngine.Object)(object)val == null)
		{
			return;
		}
		int damage = ((Bullet)val).Damage;
		if (damage < 3000 || damage > 8000)
		{
			return;
		}
		try
		{
			if (((Component)(object)val).gameObject == null || !((Component)(object)val).gameObject.activeInHierarchy)
			{
				CleanupBulletData(val);
				return;
			}
			if (bulletHitCounts.ContainsKey(val) && bulletHitCounts[val] >= 3)
			{
				CleanupBulletData(val);
				((Bullet)val).Die();
				return;
			}
			Vector3 position = ((Component)(object)val).transform.position;
			if (position.x < -15f || position.x > 15f || position.y < -10f || position.y > 10f)
			{
				CleanupBulletData(val);
				((Bullet)val).Die();
				return;
			}
			float time = Time.time;
			if (bulletHitCounts.ContainsKey(val) && bulletHitCounts[val] > 0)
			{
				try
				{
					((Bullet)val).acceleration = new Vector2(((Bullet)val).acceleration.x, -9.8f);
					if (((Bullet)val).velocity.y > 0f)
					{
						if (position.y > 4f)
						{
							((Bullet)val).velocity = new Vector2(((Bullet)val).velocity.x, -2f);
						}
						else
						{
							((Bullet)val).velocity = new Vector2(((Bullet)val).velocity.x, Mathf.Min(((Bullet)val).velocity.y, 1f));
						}
					}
					if (position.y > 5f)
					{
						((Bullet)val).velocity = new Vector2(((Bullet)val).velocity.x, Mathf.Max(((Bullet)val).velocity.y, -5f));
						if (((Bullet)val).velocity.y > 0f)
						{
							((Bullet)val).velocity = new Vector2(((Bullet)val).velocity.x, -2f);
						}
					}
				}
				catch
				{
				}
			}
			if (((Bullet)val).zombieLayer.m_Mask != 0)
			{
				Il2CppReferenceArray<Collider2D> il2CppReferenceArray = Physics2D.OverlapCircleAll(new Vector2(position.x, position.y), 1.2f, ((Bullet)val).zombieLayer.m_Mask);
				Zombie val2 = null;
				foreach (Collider2D item in il2CppReferenceArray)
				{
					if (item == null || item.gameObject == null)
					{
						continue;
					}
					Zombie component = item.GetComponent<Zombie>();
					if ((UnityEngine.Object)(object)component == null || ((Component)(object)component).gameObject == null || component.isMindControlled || component.theZombieRow != ((Bullet)val).theBulletRow)
					{
						continue;
					}
					if (bulletLastHitZombie.ContainsKey(val) && (UnityEngine.Object)(object)bulletLastHitZombie[val] == (UnityEngine.Object)(object)component)
					{
						float valueOrDefault = bulletLastHitTime.GetValueOrDefault(val, 0f);
						if (time - valueOrDefault < 0.15f)
						{
							continue;
						}
					}
					val2 = component;
					break;
				}
				if ((UnityEngine.Object)(object)val2 != null)
				{
					if (!bulletHitCounts.ContainsKey(val) || bulletHitCounts[val] == 0)
					{
						try
						{
							Collider2D component2 = ((Component)(object)val).GetComponent<Collider2D>();
							if (component2 != null && component2.enabled)
							{
								component2.enabled = false;
							}
						}
						catch
						{
						}
					}
					if (!bulletHitCounts.ContainsKey(val))
					{
						bulletHitCounts[val] = 0;
					}
					bulletHitCounts[val]++;
					bulletLastHitZombie[val] = val2;
					bulletLastHitTime[val] = time;
					int num = damage;
					if (val2.GetAttrTimers().freezeTimer > 0f)
					{
						num = damage * 4;
					}
					val2.BodyTakeDamage(num);
					val2.AddfreezeLevel(40, 0);
					val2.SetCold(2f, 0, false);
					global::MengxiLib.MelonLoader.ParticleBridge.SpawnLegacy(24, new Vector3(position.x, position.y, position.z), ((Bullet)val).theBulletRow, true);
					try
					{
						((Bullet)val).PlaySound(val2);
					}
					catch
					{
					}
					try
					{
						float f = 8f;
						((Bullet)val).velocity = new Vector2(Mathf.Abs(f), ((Bullet)val).velocity.y);
						((Bullet)val).velocity = new Vector2(((Bullet)val).velocity.x, -2f);
						((Bullet)val).acceleration = new Vector2(((Bullet)val).acceleration.x, -9.8f);
						if (position.y > 5f)
						{
							((Bullet)val).velocity = new Vector2(((Bullet)val).velocity.x, Mathf.Max(((Bullet)val).velocity.y, -5f));
						}
					}
					catch (Exception ex)
					{
						Core instance = Core.Instance;
						if (instance != null)
						{
							ManualLogSource log = instance.Log;
							bool isEnabled = true;
							BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(32, 1, ref isEnabled);
							if (isEnabled)
							{
								bepInExWarningLogInterpolatedStringHandler.AppendLiteral("OblivionLunarCabbage: 设置弹跳速度失败: ");
								bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
							}
							log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
						}
					}
					if (bulletHitCounts[val] >= 3)
					{
						CleanupBulletData(val);
						((Bullet)val).Die();
						return;
					}
				}
			}
			if (Time.frameCount % 60 == 0)
			{
				CleanupDestroyedBullets();
			}
		}
		catch (Exception ex2)
		{
			Core instance2 = Core.Instance;
			if (instance2 != null)
			{
				ManualLogSource log2 = instance2.Log;
				bool isEnabled2 = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(30, 1, ref isEnabled2);
				if (isEnabled2)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("OblivionLunarCabbage: 子弹更新失败: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex2.Message);
				}
				log2.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	private static void CleanupBulletData(Bullet_lunarCabbage bullet)
	{
		if (bulletHitCounts.ContainsKey(bullet))
		{
			bulletHitCounts.Remove(bullet);
		}
		if (bulletLastHitTime.ContainsKey(bullet))
		{
			bulletLastHitTime.Remove(bullet);
		}
		if (bulletLastHitZombie.ContainsKey(bullet))
		{
			bulletLastHitZombie.Remove(bullet);
		}
	}

	private static void CleanupDestroyedBullets()
	{
		List<Bullet_lunarCabbage> list = new List<Bullet_lunarCabbage>();
		foreach (Bullet_lunarCabbage key in bulletHitCounts.Keys)
		{
			if (((UnityEngine.Object)(object)key == null || ((Component)(object)key).gameObject == null || !((Component)(object)key).gameObject.activeInHierarchy) && (UnityEngine.Object)(object)key != null)
			{
				list.Add(key);
			}
		}
		foreach (Bullet_lunarCabbage item in list)
		{
			if ((UnityEngine.Object)(object)item != null)
			{
				CleanupBulletData(item);
			}
		}
	}
}
