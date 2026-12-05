using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace MagnetDoomBlover.BepInEx;

internal static class MarkRegistry
{
	private class Entry
	{
		public Zombie Zombie;

		public DoomBloverMarkKind Kind;

		public float ApplyAt;

		public bool Applied;

		public bool DeathHandled;

		public float NextJackboxTick;

		public float NextPortalRefresh;

		public bool Removed;
	}

	private static readonly List<Entry> Entries = new List<Entry>();

	internal static void Add(Zombie z, DoomBloverMarkKind kind, float delay)
	{
		if (!FamilyConst.IsOperable(z))
		{
			return;
		}
		int instanceID;
		try
		{
			instanceID = ((UnityEngine.Object)(object)z).GetInstanceID();
		}
		catch
		{
			return;
		}
		foreach (Entry entry in Entries)
		{
			if (entry.Kind == kind && SafeInstanceId(entry.Zombie) == instanceID)
			{
				entry.ApplyAt = Time.time + delay;
				entry.Applied = false;
				entry.DeathHandled = false;
				Core.LogV("[毁灭三叶草] 标记刷新 " + kind.ToString() + "（延迟 " + delay + "s）");
				return;
			}
		}
		Entries.Add(new Entry
		{
			Zombie = z,
			Kind = kind,
			ApplyAt = Time.time + delay,
			Applied = false,
			DeathHandled = false
		});
		Core.LogV("[毁灭三叶草] 已登记标记 " + kind.ToString() + "（" + delay + "s 后生效），当前共 " + Entries.Count + " 条");
	}

	private static int SafeInstanceId(Zombie z)
	{
		try
		{
			return ((UnityEngine.Object)(object)z)?.GetInstanceID() ?? 0;
		}
		catch
		{
			return 0;
		}
	}

	internal static void Tick()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (Entries.Count == 0)
		{
			return;
		}
		try
		{
			if ((int)GameAPP.theGameStatus != 0)
			{
				return;
			}
		}
		catch
		{
			return;
		}
		float time = Time.time;
		Entry[] array = Entries.ToArray();
		bool flag = false;
		Entry[] array2 = array;
		foreach (Entry entry in array2)
		{
			if (entry == null || entry.Removed)
			{
				continue;
			}
			try
			{
				Zombie zombie = entry.Zombie;
				if (zombie == null || (object)((Component)(object)zombie).gameObject == null)
				{
					entry.Removed = true;
					flag = true;
				}
				else if (zombie.theHealth <= 0 || FamilyConst.IsDying(zombie))
				{
					HandleDeathInternal(entry, zombie);
					entry.Removed = true;
					flag = true;
				}
				else if (!entry.Applied)
				{
					if (time >= entry.ApplyAt)
					{
						entry.Applied = true;
						Apply(entry, zombie, time);
					}
				}
				else if (entry.Kind == DoomBloverMarkKind.Jackbox)
				{
					TickJackbox(entry, zombie, time);
				}
				else if (entry.Kind == DoomBloverMarkKind.Portal)
				{
					TickPortal(entry, zombie, time);
				}
			}
			catch
			{
			}
		}
		if (!flag)
		{
			return;
		}
		try
		{
			Entries.RemoveAll((Entry x) => x?.Removed ?? true);
		}
		catch
		{
		}
	}

	internal static void OnZombieDied(Zombie z)
	{
		int num = SafeInstanceId(z);
		if (num == 0)
		{
			return;
		}
		Entry[] array = Entries.ToArray();
		foreach (Entry entry in array)
		{
			if (entry != null && !entry.Removed && SafeInstanceId(entry.Zombie) == num)
			{
				if (entry.Applied)
				{
					HandleDeathInternal(entry, z);
				}
				entry.Removed = true;
			}
		}
		Entries.RemoveAll((Entry x) => x?.Removed ?? true);
	}

	private static void HandleDeathInternal(Entry e, Zombie z)
	{
		if (e.DeathHandled || !e.Applied)
		{
			return;
		}
		e.DeathHandled = true;
		try
		{
			if (e.Kind == DoomBloverMarkKind.Bucket)
			{
				if (FamilyConst.TryDropBucket(z))
				{
					Core.LogV("[毁灭三叶草] 铁桶标记僵尸死亡 → 掉落 1 个铁桶");
				}
			}
			else if (e.Kind == DoomBloverMarkKind.Jackbox && FamilyConst.TryJackboxExplodeOnDeath(z))
			{
				Core.LogV("[毁灭三叶草] 玩偶标记僵尸死亡 → 我方玩偶盒爆炸");
			}
		}
		catch
		{
		}
	}

	private static void Apply(Entry e, Zombie z, float now)
	{
		try
		{
			if (e.Kind == DoomBloverMarkKind.Bucket)
			{
				long theMaxHealth = z.theMaxHealth;
				long theHealth = z.theHealth;
				z.theMaxHealth = theMaxHealth + 1100;
				z.theHealth = theHealth + 1100;
				try
				{
					z.UpdateHealthText();
				}
				catch
				{
				}
				Core.LogV("[毁灭三叶草] 铁桶标记生效：上限 " + theMaxHealth + "→" + z.theMaxHealth + "，血量 " + theHealth + "→" + z.theHealth);
			}
			else if (e.Kind == DoomBloverMarkKind.Jackbox)
			{
				e.NextJackboxTick = now + 5f;
				Core.LogV("[毁灭三叶草] 玩偶标记生效（每 " + 5f + "s 有 " + 30.000002f + "% 概率爆炸）");
			}
			else if (e.Kind == DoomBloverMarkKind.Portal)
			{
				bool flag = FamilyConst.GrantPortalState(z, 5f);
				e.NextPortalRefresh = now + 4f;
				Core.LogV("[毁灭三叶草] 传送标记生效（" + 300 + " 点传送状态，半血即秒杀），状态赋予=" + flag);
			}
		}
		catch (Exception ex)
		{
			Core.Log?.LogWarning("[毁灭三叶草] 标记生效失败: " + ex.Message);
		}
	}

	private static void TickJackbox(Entry e, Zombie z, float now)
	{
		if (!(now < e.NextJackboxTick))
		{
			e.NextJackboxTick = now + 5f;
			if (!(UnityEngine.Random.value >= 0.3f))
			{
				Core.LogV("[毁灭三叶草] 玩偶标记：周期判定命中 → 敌方玩偶盒爆炸");
				FamilyConst.JackboxExplosion(z, 5250, friendly: false);
			}
		}
	}

	private static void TickPortal(Entry e, Zombie z, float now)
	{
		long theMaxHealth = z.theMaxHealth;
		if (theMaxHealth > 0 && z.theHealth > 0)
		{
			if (now >= e.NextPortalRefresh)
			{
				e.NextPortalRefresh = now + 4f;
				FamilyConst.GrantPortalState(z, 5f);
			}
			if (z.theHealth * 2 <= theMaxHealth)
			{
				FamilyConst.Execute(z);
			}
		}
	}
}
