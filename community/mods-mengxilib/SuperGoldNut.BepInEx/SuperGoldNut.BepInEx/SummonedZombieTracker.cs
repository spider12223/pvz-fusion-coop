using Il2Cpp;
using MelonLoader;
using UnityEngine;

namespace SuperGoldNut.BepInEx;

public static class SummonedZombieTracker
{
	public static void Register(Zombie zombie, int reward)
	{
		if (!((Object)(object)zombie == null))
		{
			ApplyAntiCharm(zombie);
			SuperGoldNut.SummonZombieList.Add((zombie, reward));
		}
	}

	public static void ApplyAntiCharm(Zombie zombie)
	{
		if ((Object)(object)zombie == null)
		{
			return;
		}
		try
		{
			zombie.isMindControlled = false;
			zombie.towards = (Towards)0;
		}
		catch
		{
		}
	}

	public static void OnZombieRemoved(Zombie zombie, bool grantReward)
	{
		if ((Object)(object)zombie == null)
		{
			return;
		}
		for (int num = SuperGoldNut.SummonZombieList.Count - 1; num >= 0; num--)
		{
			(Zombie, int) tuple = SuperGoldNut.SummonZombieList[num];
			if (!((Object)(object)tuple.Item1 != (Object)(object)zombie))
			{
				if (grantReward)
				{
					SuperGoldNut.Gold += tuple.Item2;
					SuperGoldNut.NotifyGoldChanged();
				}
				SuperGoldNut.SummonZombieList.RemoveAt(num);
				break;
			}
		}
	}

	public static bool IsTracked(Zombie zombie)
	{
		if ((Object)(object)zombie == null)
		{
			return false;
		}
		for (int i = 0; i < SuperGoldNut.SummonZombieList.Count; i++)
		{
			if ((Object)(object)SuperGoldNut.SummonZombieList[i].Item1 == (Object)(object)zombie)
			{
				return true;
			}
		}
		return false;
	}
}
