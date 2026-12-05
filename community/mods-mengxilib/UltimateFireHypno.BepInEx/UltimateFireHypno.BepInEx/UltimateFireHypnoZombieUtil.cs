using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace UltimateFireHypno.BepInEx;

internal static class UltimateFireHypnoZombieUtil
{
	private static readonly System.Collections.Generic.HashSet<int> BannedSummonZombieIds = new System.Collections.Generic.HashSet<int> { 44, 46, 224, 228, 229, 231 };

	private static readonly int[] CharmedZombiePool = CreateCharmedZombiePool();

	internal static int PickRandomCharmedZombieId()
	{
		if (CharmedZombiePool.Length == 0)
		{
			return 200;
		}
		return CharmedZombiePool[UnityEngine.Random.Range(0, CharmedZombiePool.Length)];
	}

	private static int[] CreateCharmedZombiePool()
	{
		System.Collections.Generic.List<int> list = new System.Collections.Generic.List<int>(72);
		AppendRange(list, 200, 210);
		AppendRange(list, 212, 223);
		AppendRange(list, 225, 227);
		AppendRange(list, 229, 242);
		AppendRange(list, 300, 335);
		return list.ToArray();
	}

	private static void AppendRange(System.Collections.Generic.List<int> pool, int start, int end)
	{
		for (int i = start; i <= end; i++)
		{
			if (!BannedSummonZombieIds.Contains(i))
			{
				pool.Add(i);
			}
		}
	}

	internal static void ForEachZombie(Action<Zombie> action)
	{
		if ((UnityEngine.Object)(object)Board.Instance == null || action == null)
		{
			return;
		}
		Il2CppSystem.Collections.Generic.List<Zombie> zombieArray = Board.Instance.zombieArray;
		if (zombieArray == null)
		{
			return;
		}
		for (int i = 0; i < zombieArray.Count; i++)
		{
			Zombie val = zombieArray[i];
			if (!((UnityEngine.Object)(object)val == null))
			{
				action(val);
			}
		}
	}

	internal static void CollectZombies(Predicate<Zombie> predicate, System.Collections.Generic.List<Zombie> output)
	{
		if (output == null || predicate == null)
		{
			return;
		}
		output.Clear();
		ForEachZombie((Zombie zombie) =>
		{
			if (predicate(zombie))
			{
				output.Add(zombie);
			}
		});
	}

	internal static bool CanCharmZombie(Zombie zombie)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)zombie == null || zombie.beforeDying || zombie.isMindControlled)
		{
			return false;
		}
		try
		{
			if (TypeMgr.IsBossZombie(zombie.theZombieType))
			{
				return false;
			}
			if (TypeMgr.IsLeaderZombie(zombie.theZombieType))
			{
				return false;
			}
		}
		catch
		{
			return false;
		}
		return true;
	}

	internal static bool IsInArea3x3(Zombie zombie, int centerCol, int centerRow)
	{
		if ((UnityEngine.Object)(object)zombie == null)
		{
			return false;
		}
		try
		{
			return Mathf.Abs(zombie.theZombieRow - centerRow) <= 1 && Mathf.Abs(zombie.Column - centerCol) <= 1;
		}
		catch
		{
			return false;
		}
	}
}
