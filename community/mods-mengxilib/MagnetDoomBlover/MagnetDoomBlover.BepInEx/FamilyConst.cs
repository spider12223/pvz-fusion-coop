using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using Il2CppSystem;
using UnityEngine;

namespace MagnetDoomBlover.BepInEx;

internal static class FamilyConst
{
	public const float SpinDuration = 10f;

	public const float TickInterval = 1f;

	public const int TickCount = 10;

	public const int DamagePerTick = 180;

	public const int EmberMultiplier = 2;

	public const int EmberEffectType = 3;

	public const bool MagnetPerformsBlow = false;

	public const int MagnetHealth = 300;

	public const int BucketHealth = 2000;

	public const int JackboxHealth = 300;

	public const int PortalHealth = 300;

	public const float MarkDelay = 0f;

	public const int BucketMarkBonusHealth = 1100;

	public const float BucketKillDropChance = 0.3f;

	public const float JackboxKillExplodeChance = 0.2f;

	public const float JackboxMarkInterval = 5f;

	public const float JackboxMarkChance = 0.3f;

	public const int ExplosionDamage = 1800;

	public const int ExplosionRadius = 1;

	public const float StarProduceInterval = 10f;

	public const float StarOrbitDuration = 2f;

	public const float StarOrbitRadius = 0.85f;

	public const float StarOrbitYOffset = 0.75f;

	public const float StarOrbitDegreesPerSecond = 220f;

	public const float StarThrowSpeed = 6.5f;

	public const float StarThrowTurnRate = 420f;

	public const float StarThrowAccel = 14f;

	public const float StarThrowTimeout = 6f;

	public const float StarHitDistance = 0.45f;

	public const float StarMinFlightTime = 0.28f;

	public const int PortalMarkPoints = 300;

	public const float PortalStateDuration = 5f;

	public const float PortalStateRefresh = 4f;

	private static readonly HashSet<int> PortalFailedZombies = new HashSet<int>();

	public const bool IgnoreArmor = false;

	private static readonly HashSet<int> ExecutedZombies = new HashSet<int>();

	private static readonly HashSet<int> BucketDroppedZombies = new HashSet<int>();

	private static readonly HashSet<int> JackboxExplodedZombies = new HashSet<int>();

	private static readonly HashSet<int> DeathBroadcastDone = new HashSet<int>();

	private static int _explosionDepth;

	private const int MaxExplosionDepth = 3;

	public static DamageType TickDamageType => (DamageType)12;

	public static DamageType EffectDamageType => (DamageType)16;

	public static bool GrantPortalState(Zombie z, float duration)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (!IsOperable(z) || IsDying(z))
		{
			return false;
		}
		int instanceID;
		try
		{
			instanceID = ((UnityEngine.Object)(object)z).GetInstanceID();
		}
		catch
		{
			return false;
		}
		if (PortalFailedZombies.Contains(instanceID))
		{
			return false;
		}
		try
		{
			if (TypeMgr.IsBossZombie(z.theZombieType))
			{
				return false;
			}
			if (((Component)(object)z).GetComponent<Collider2D>() == null)
			{
				PortalFailedZombies.Add(instanceID);
				return false;
			}
			z.SetPortaled(duration);
			return true;
		}
		catch
		{
			PortalFailedZombies.Add(instanceID);
			if (PortalFailedZombies.Count > 4096)
			{
				PortalFailedZombies.Clear();
			}
			return false;
		}
	}

	public static bool IsFamily(Plant p)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected I4, but got Unknown
		if (p == null)
		{
			return false;
		}
		int num = (int)p.thePlantType;
		if (num != 5248 && num != 5249 && num != 5250)
		{
			return num == 5251;
		}
		return true;
	}

	public static bool IsEmbered(Zombie z)
	{
		try
		{
			if ((UnityEngine.Object)(object)z == null)
			{
				return false;
			}
			if (((Entity)z).HasBuff((EffectType)3))
			{
				return true;
			}
			return z.ultiEmbered;
		}
		catch
		{
			return false;
		}
	}

	public static void DealEmberDamage(Zombie z, int baseDamage, int plantType)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		if (z == null)
		{
			return;
		}
		try
		{
			int num = (IsEmbered(z) ? (baseDamage * 2) : baseDamage);
			((Entity)z).TakeDamage(num, (IDamageMaker)null, TickDamageType, (PlantType)plantType, false);
		}
		catch
		{
		}
	}

	public static bool IsOperable(Zombie z)
	{
		try
		{
			return z != null && (object)((Component)(object)z).gameObject != null && ((Entity)z).board != null;
		}
		catch
		{
			return false;
		}
	}

	public static List<Zombie> AllZombies()
	{
		List<Zombie> list = new List<Zombie>();
		try
		{
			Board instance = Board.Instance;
			if (instance == null || instance.zombieArray == null)
			{
				return list;
			}
			foreach (Zombie item in instance.zombieArray)
			{
				if (IsOperable(item))
				{
					list.Add(item);
				}
			}
		}
		catch
		{
		}
		return list;
	}

	public static Zombie LeftmostZombie()
	{
		Zombie result = null;
		float num = float.MaxValue;
		foreach (Zombie item in AllZombies())
		{
			try
			{
				if (!IsDying(item) && item.theHealth > 0)
				{
					float x = ((Component)(object)item).transform.position.x;
					if (x < num)
					{
						num = x;
						result = item;
					}
				}
			}
			catch
			{
			}
		}
		return result;
	}

	public static bool IsDying(Zombie z)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		try
		{
			return (int)z.theStatus == 1;
		}
		catch
		{
			return false;
		}
	}

	public static void Execute(Zombie z)
	{
		if (!IsOperable(z) || IsDying(z))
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
		if (ExecutedZombies.Contains(instanceID))
		{
			return;
		}
		ExecutedZombies.Add(instanceID);
		if (ExecutedZombies.Count > 4096)
		{
			ExecutedZombies.Clear();
		}
		try
		{
			z.Die(0);
		}
		catch (System.Exception ex)
		{
			Core.Log?.LogWarning("[毁灭三叶草] 秒杀 Die 抛异常: " + ex.Message);
		}
	}

	public static void DropItem(int itemType, Vector3 pos)
	{
		try
		{
			if (!((UnityEngine.Object)(object)CreateItem.Instance == null))
			{
				CreateItem.Instance.SetCoin(0, 0, itemType, 0, pos, false);
			}
		}
		catch (System.Exception ex)
		{
			Core.Log?.LogWarning("[毁灭三叶草] 掉落物品失败: " + ex.Message);
		}
	}

	public static bool TryDropBucket(Zombie z)
	{
		if (z == null)
		{
			return false;
		}
		int instanceID;
		try
		{
			instanceID = ((UnityEngine.Object)(object)z).GetInstanceID();
		}
		catch
		{
			return false;
		}
		if (BucketDroppedZombies.Contains(instanceID))
		{
			return false;
		}
		BucketDroppedZombies.Add(instanceID);
		if (BucketDroppedZombies.Count > 4096)
		{
			BucketDroppedZombies.Clear();
		}
		try
		{
			DropItem(4, ((Component)(object)z).transform.position);
		}
		catch
		{
		}
		return true;
	}

	public static bool TryJackboxExplodeOnDeath(Zombie z)
	{
		if (z == null)
		{
			return false;
		}
		int instanceID;
		try
		{
			instanceID = ((UnityEngine.Object)(object)z).GetInstanceID();
		}
		catch
		{
			return false;
		}
		if (JackboxExplodedZombies.Contains(instanceID))
		{
			return false;
		}
		JackboxExplodedZombies.Add(instanceID);
		if (JackboxExplodedZombies.Count > 4096)
		{
			JackboxExplodedZombies.Clear();
		}
		JackboxExplosion(z, 5250, friendly: true);
		return true;
	}

	public static bool TryMarkDeathBroadcast(Zombie z)
	{
		if (z == null)
		{
			return false;
		}
		int instanceID;
		try
		{
			instanceID = ((UnityEngine.Object)(object)z).GetInstanceID();
		}
		catch
		{
			return false;
		}
		if (DeathBroadcastDone.Contains(instanceID))
		{
			return false;
		}
		DeathBroadcastDone.Add(instanceID);
		if (DeathBroadcastDone.Count > 4096)
		{
			DeathBroadcastDone.Clear();
		}
		return true;
	}

	public static void JackboxExplosion(Zombie center, int plantType, bool friendly)
	{
		if (center != null)
		{
			int theZombieRow;
			Vector2 pos;
			try
			{
				theZombieRow = center.theZombieRow;
				Vector3 position = ((Entity)center).axis.position;
				pos = new Vector2(position.x, position.y + 0.5f);
			}
			catch
			{
				return;
			}
			JackboxExplosionAt(theZombieRow, pos);
		}
	}

	public static void JackboxExplosionAt(int row, Vector2 pos)
	{
		if (_explosionDepth >= 3)
		{
			return;
		}
		_explosionDepth++;
		try
		{
			Lawnf.ZombieExplode(pos, Board.Instance, true, row, (DamageType)16, 1800, 0, (Il2CppSystem.Action<Plant>)null);
			Core.LogV("[毁灭三叶草] 玩偶盒爆炸 @row=" + row + " pos=(" + pos.x.ToString("F2") + "," + pos.y.ToString("F2") + ")（原生 ZombieExplode，深度 " + _explosionDepth + "）");
		}
		catch (System.Exception ex)
		{
			Core.Log?.LogWarning("[毁灭三叶草] 玩偶盒爆炸失败: " + ex.Message);
		}
		finally
		{
			_explosionDepth--;
		}
	}

	public static void RevertToMagnet(Plant p)
	{
		if (p == null)
		{
			return;
		}
		try
		{
			int thePlantColumn = p.thePlantColumn;
			int thePlantRow = p.thePlantRow;
			try
			{
				p.Die((Plant.DieReason)2);
			}
			catch
			{
			}
			if ((UnityEngine.Object)(object)CreatePlant.Instance != null)
			{
				CreatePlant.Instance.SetPlant(thePlantColumn, thePlantRow, (PlantType)5248, (Plant)null, default(Vector2), false, true, (Plant)null);
				Core.LogV("[毁灭三叶草] 已还原为磁力毁灭三叶草 @(" + thePlantColumn + "," + thePlantRow + ")");
			}
			else
			{
				Core.Log?.LogWarning("[毁灭三叶草] 还原失败：CreatePlant.Instance 为空");
			}
		}
		catch (System.Exception ex)
		{
			Core.Log?.LogWarning("[毁灭三叶草] 还原为磁力毁灭三叶草失败: " + ex.Message);
		}
	}
}
