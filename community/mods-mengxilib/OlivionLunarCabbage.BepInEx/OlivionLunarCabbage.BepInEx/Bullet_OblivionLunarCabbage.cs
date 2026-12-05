using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace OlivionLunarCabbage.BepInEx;

public class Bullet_OblivionLunarCabbage : Bullet_lunarCabbage
{
	private static Dictionary<Bullet_OblivionLunarCabbage, int> bulletHitCounts = new Dictionary<Bullet_OblivionLunarCabbage, int>();

	private static Dictionary<Bullet_OblivionLunarCabbage, float> bulletLastHitTime = new Dictionary<Bullet_OblivionLunarCabbage, float>();

	private static Dictionary<Bullet_OblivionLunarCabbage, Zombie> bulletLastHitZombie = new Dictionary<Bullet_OblivionLunarCabbage, Zombie>();

	private const float HitCooldown = 0.15f;

	private const int MaxHitCount = 3;

	public Bullet_OblivionLunarCabbage()
		: base(ClassInjector.DerivedConstructorPointer<Bullet_OblivionLunarCabbage>())
	{
		ClassInjector.DerivedConstructorBody((Il2CppObjectBase)(object)this);
	}

	public Bullet_OblivionLunarCabbage(IntPtr ptr)
		: base(ptr)
	{
	}

	public override void HitZombie(Zombie zombie)
	{
		if (!((UnityEngine.Object)(object)zombie == null) && !(((Component)(object)zombie).gameObject == null))
		{
			int damage = ((Bullet)this).Damage;
			if (damage < 3000 || damage > 8000)
			{
				((Bullet_lunarCabbage)this).HitZombie(zombie);
				return;
			}
			_ = zombie.theZombieRow;
			_ = ((Bullet)this).theBulletRow;
		}
	}

	public void Update()
	{
		int damage = ((Bullet)this).Damage;
		if (damage < 3000 || damage > 8000)
		{
			return;
		}
		try
		{
			if (((Component)this).gameObject == null || !((Component)this).gameObject.activeInHierarchy)
			{
				CleanupBulletData(this);
				return;
			}
			if (bulletHitCounts.ContainsKey(this) && bulletHitCounts[this] >= 3)
			{
				CleanupBulletData(this);
				((Bullet)this).Die();
				return;
			}
			Vector3 position = ((Component)this).transform.position;
			if (position.x < -15f || position.x > 15f || position.y < -10f || position.y > 10f)
			{
				CleanupBulletData(this);
				((Bullet)this).Die();
				return;
			}
			float time = Time.time;
			if (bulletHitCounts.ContainsKey(this) && bulletHitCounts[this] > 0)
			{
				try
				{
					((Bullet)this).acceleration = new Vector2(((Bullet)this).acceleration.x, -9.8f);
					if (((Bullet)this).velocity.y > 3f)
					{
						((Bullet)this).velocity = new Vector2(((Bullet)this).velocity.x, Mathf.Min(((Bullet)this).velocity.y, 3f));
					}
					if (position.y > 6f)
					{
						if (((Bullet)this).velocity.y > 0f)
						{
							((Bullet)this).velocity = new Vector2(((Bullet)this).velocity.x, Mathf.Min(((Bullet)this).velocity.y, 1f));
						}
						((Bullet)this).velocity = new Vector2(((Bullet)this).velocity.x, Mathf.Max(((Bullet)this).velocity.y, -5f));
					}
				}
				catch
				{
				}
			}
			if (((Bullet)this).zombieLayer.m_Mask != 0)
			{
				Il2CppReferenceArray<Collider2D> il2CppReferenceArray = Physics2D.OverlapCircleAll(new Vector2(position.x, position.y), 1.2f, ((Bullet)this).zombieLayer.m_Mask);
				Zombie val = null;
				foreach (Collider2D item in il2CppReferenceArray)
				{
					if (item == null || item.gameObject == null)
					{
						continue;
					}
					Zombie component = item.GetComponent<Zombie>();
					if ((UnityEngine.Object)(object)component == null || ((Component)(object)component).gameObject == null || component.isMindControlled || component.theZombieRow != ((Bullet)this).theBulletRow)
					{
						continue;
					}
					if (bulletLastHitZombie.ContainsKey(this) && (UnityEngine.Object)(object)bulletLastHitZombie[this] == (UnityEngine.Object)(object)component)
					{
						float valueOrDefault = bulletLastHitTime.GetValueOrDefault(this, 0f);
						if (time - valueOrDefault < 0.15f)
						{
							continue;
						}
					}
					val = component;
					break;
				}
				if ((UnityEngine.Object)(object)val != null)
				{
					if (!bulletHitCounts.ContainsKey(this) || bulletHitCounts[this] == 0)
					{
						try
						{
							Collider2D component2 = ((Component)this).GetComponent<Collider2D>();
							if (component2 != null && component2.enabled)
							{
								component2.enabled = false;
							}
						}
						catch
						{
						}
					}
					if (!bulletHitCounts.ContainsKey(this))
					{
						bulletHitCounts[this] = 0;
					}
					bulletHitCounts[this]++;
					bulletLastHitZombie[this] = val;
					bulletLastHitTime[this] = time;
					int num = damage;
					if (val.GetAttrTimers().freezeTimer > 0f)
					{
						num = damage * 4;
					}
					val.BodyTakeDamage(num);
					val.AddfreezeLevel(40, 0);
					val.SetCold(2f, 0, false);
					global::MengxiLib.MelonLoader.ParticleBridge.SpawnLegacy(24, new Vector3(position.x, position.y, position.z), ((Bullet)this).theBulletRow, true);
					try
					{
						((Bullet)this).PlaySound(val);
					}
					catch
					{
					}
					try
					{
						float f = 10f;
						((Bullet)this).velocity = new Vector2(Mathf.Abs(f), ((Bullet)this).velocity.y);
						((Bullet)this).velocity = new Vector2(((Bullet)this).velocity.x, -1f);
						((Bullet)this).acceleration = new Vector2(((Bullet)this).acceleration.x, -9.8f);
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
					if (bulletHitCounts[this] >= 3)
					{
						CleanupBulletData(this);
						((Bullet)this).Die();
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

	private static void CleanupBulletData(Bullet_OblivionLunarCabbage bullet)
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
		List<Bullet_OblivionLunarCabbage> list = new List<Bullet_OblivionLunarCabbage>();
		foreach (Bullet_OblivionLunarCabbage key in bulletHitCounts.Keys)
		{
			if (((UnityEngine.Object)(object)key == null || ((Component)(object)key).gameObject == null || !((Component)(object)key).gameObject.activeInHierarchy) && (UnityEngine.Object)(object)key != null)
			{
				list.Add(key);
			}
		}
		foreach (Bullet_OblivionLunarCabbage item in list)
		{
			if ((UnityEngine.Object)(object)item != null)
			{
				CleanupBulletData(item);
			}
		}
	}
}
