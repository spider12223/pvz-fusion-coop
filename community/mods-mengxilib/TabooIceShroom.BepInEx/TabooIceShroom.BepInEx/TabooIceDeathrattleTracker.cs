using Il2Cpp;
using MelonLoader;
using System.Collections.Generic;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace TabooIceShroom.BepInEx;

internal static class TabooIceDeathrattleTracker
{
	private static readonly System.Collections.Generic.HashSet<int> MarkedZombieIds = new System.Collections.Generic.HashSet<int>();

	internal static void Clear()
	{
		MarkedZombieIds.Clear();
	}

	internal static void MarkAllOnBoard(Board board)
	{
		MarkedZombieIds.Clear();
		if ((((Object)(object)board != null) ? board.zombieArray : null) == null)
		{
			return;
		}
		Il2CppSystem.Collections.Generic.List<Zombie> zombieArray = board.zombieArray;
		for (int i = 0; i < zombieArray.Count; i++)
		{
			Zombie val = zombieArray[i];
			if (IsValidTarget(val))
			{
				MarkedZombieIds.Add(((Object)(object)val).GetInstanceID());
			}
		}
	}

	internal static bool Consume(Zombie zombie)
	{
		if (!((Object)(object)zombie == null))
		{
			return MarkedZombieIds.Remove(((Object)(object)zombie).GetInstanceID());
		}
		return false;
	}

	internal static bool IsMarked(Zombie zombie)
	{
		if ((Object)(object)zombie != null)
		{
			return MarkedZombieIds.Contains(((Object)(object)zombie).GetInstanceID());
		}
		return false;
	}

	internal static bool IsValidTarget(Zombie z)
	{
		if ((Object)(object)z == null || z.beforeDying)
		{
			return false;
		}
		try
		{
			if (!z.Alive || z.isMindControlled)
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
}
