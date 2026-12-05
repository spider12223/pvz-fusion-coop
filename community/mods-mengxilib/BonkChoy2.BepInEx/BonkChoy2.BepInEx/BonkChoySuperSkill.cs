using Il2Cpp;
using MelonLoader;
using System.Collections.Generic;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace BonkChoy2.BepInEx;

internal static class BonkChoySuperSkill
{
	internal static void TickAttract(Plant plant, System.Collections.Generic.Dictionary<int, float> savedSpeeds)
	{
		if ((Object)(object)plant == null || savedSpeeds == null)
		{
			return;
		}
		Board board = ((Entity)plant).board;
		if ((((Object)(object)board != null) ? board.zombieArray : null) == null)
		{
			return;
		}
		Vector3 center = GetCenter(plant);
		float maxPullDistance = GetMaxPullDistance(plant);
		Il2CppSystem.Collections.Generic.List<Zombie> zombieArray = board.zombieArray;
		for (int i = 0; i < zombieArray.Count; i++)
		{
			Zombie val = zombieArray[i];
			if (!BonkChoyCombat.IsValidTarget(val) || ((Entity)val).axis == null || !BonkChoyCombat.IsZombieInArea3x3(plant, val))
			{
				continue;
			}
			int instanceID = ((Object)(object)val).GetInstanceID();
			if (!savedSpeeds.TryGetValue(instanceID, out var value))
			{
				value = (savedSpeeds[instanceID] = val.theOriginSpeed);
			}
			Vector3 position = ((Entity)val).axis.position;
			float num = Mathf.Clamp01(Vector3.Distance(position, center) / Mathf.Max(maxPullDistance, 0.01f));
			float num2 = Mathf.Lerp(0.25f, 0.75f, num);
			val.theOriginSpeed = value * num2;
			float num3 = Mathf.Lerp(2.5f, 6f, 1f - num);
			Vector3 position2 = Vector3.MoveTowards(position, center, num3 * Time.deltaTime);
			try
			{
				((Entity)val).SetPosition(position2);
				if ((Object)(object)Mouse.Instance != null)
				{
					val.theZombieRow = Mouse.Instance.GetRowFromY(position2.x, position2.y);
				}
			}
			catch
			{
			}
		}
		RestoreOutOfRange(plant, savedSpeeds);
	}

	internal static void RestoreAll(System.Collections.Generic.Dictionary<int, float> savedSpeeds, Plant plant)
	{
		if (savedSpeeds == null || savedSpeeds.Count == 0)
		{
			return;
		}
		Board val = (((Object)(object)plant != null) ? ((Entity)plant).board : null);
		if ((((Object)(object)val != null) ? val.zombieArray : null) != null)
		{
			foreach (System.Collections.Generic.KeyValuePair<int, float> savedSpeed in savedSpeeds)
			{
				for (int i = 0; i < val.zombieArray.Count; i++)
				{
					Zombie val2 = val.zombieArray[i];
					if (!((Object)(object)val2 == null) && ((Object)(object)val2).GetInstanceID() == savedSpeed.Key)
					{
						try
						{
							val2.theOriginSpeed = savedSpeed.Value;
						}
						catch
						{
						}
						break;
					}
				}
			}
		}
		savedSpeeds.Clear();
	}

	private static void RestoreOutOfRange(Plant plant, System.Collections.Generic.Dictionary<int, float> savedSpeeds)
	{
		if (savedSpeeds.Count == 0)
		{
			return;
		}
		Board board = ((Entity)plant).board;
		if ((((Object)(object)board != null) ? board.zombieArray : null) == null)
		{
			return;
		}
		System.Collections.Generic.List<int> list = new System.Collections.Generic.List<int>();
		foreach (System.Collections.Generic.KeyValuePair<int, float> savedSpeed in savedSpeeds)
		{
			Zombie val = null;
			for (int i = 0; i < board.zombieArray.Count; i++)
			{
				Zombie val2 = board.zombieArray[i];
				if ((Object)(object)val2 != null && ((Object)(object)val2).GetInstanceID() == savedSpeed.Key)
				{
					val = val2;
					break;
				}
			}
			if ((Object)(object)val == null || !BonkChoyCombat.IsValidTarget(val) || ((Entity)val).axis == null)
			{
				list.Add(savedSpeed.Key);
			}
			else if (!BonkChoyCombat.IsZombieInArea3x3(plant, val))
			{
				try
				{
					val.theOriginSpeed = savedSpeed.Value;
				}
				catch
				{
				}
				list.Add(savedSpeed.Key);
			}
		}
		for (int j = 0; j < list.Count; j++)
		{
			savedSpeeds.Remove(list[j]);
		}
	}

	private static Vector3 GetCenter(Plant plant)
	{
		if ((((Object)(object)plant != null) ? ((Entity)plant).axis : null) != null)
		{
			return ((Entity)plant).axis.position;
		}
		if (!((Object)(object)plant != null))
		{
			return Vector3.zero;
		}
		return ((Component)(object)plant).transform.position;
	}

	private static float GetMaxPullDistance(Plant plant)
	{
		try
		{
			int thePlantColumn = plant.thePlantColumn;
			if (thePlantColumn >= 0)
			{
				float num = Mathf.Abs(Lawnf.GetBoxXFromColumn(thePlantColumn + 1) - Lawnf.GetBoxXFromColumn(thePlantColumn));
				if (num > 0.01f)
				{
					return num * 1f * 1.45f;
				}
			}
		}
		catch
		{
		}
		return 1.35f;
	}
}
