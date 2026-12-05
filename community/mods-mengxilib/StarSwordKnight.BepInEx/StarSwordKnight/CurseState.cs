using Il2Cpp;
using MelonLoader;
using System.Collections.Generic;
using UnityEngine;

namespace StarSwordKnight;

public static class CurseState
{
	public static readonly HashSet<Zombie> Cursed = new HashSet<Zombie>();

	private static readonly HashSet<int> _cursedIds = new HashSet<int>();

	private static readonly Dictionary<int, float> BaseSpeed = new Dictionary<int, float>();

	private static readonly Dictionary<string, float> _blockUntil = new Dictionary<string, float>();

	private static readonly Dictionary<string, HashSet<int>> _existingIds = new Dictionary<string, HashSet<int>>();

	private static float _lastTick;

	public static bool IsCursed(Zombie z)
	{
		if ((Object)(object)z != null && ((Component)(object)z).gameObject != null)
		{
			return _cursedIds.Contains(((Object)(object)z).GetInstanceID());
		}
		return false;
	}

	public static void Apply(Zombie z)
	{
		if ((Object)(object)z == null || ((Component)(object)z).gameObject == null)
		{
			return;
		}
		int instanceID = ((Object)(object)z).GetInstanceID();
		if (_cursedIds.Contains(instanceID))
		{
			return;
		}
		_cursedIds.Add(instanceID);
		Cursed.Add(z);
		try
		{
			foreach (SpriteRenderer componentsInChild in ((Component)(object)z).GetComponentsInChildren<SpriteRenderer>())
			{
				if (componentsInChild != null)
				{
					componentsInChild.color = new Color(0.72f, 0.52f, 1f, 1f);
				}
			}
		}
		catch
		{
		}
		try
		{
			if (BaseSpeed.TryGetValue(instanceID, out var value))
			{
				z.theOriginSpeed = value * 0.4f;
				z.theSpeed = value * 0.4f;
			}
			else
			{
				value = z.theOriginSpeed;
				BaseSpeed[instanceID] = value;
				z.theOriginSpeed = value * 0.4f;
				z.theSpeed = value * 0.4f;
			}
		}
		catch
		{
			try
			{
				float theSpeed = z.theSpeed;
				BaseSpeed[instanceID] = theSpeed;
				z.theSpeed = theSpeed * 0.4f;
			}
			catch
			{
			}
		}
		try
		{
			string name = ((Component)(object)z).gameObject.name;
			if (!string.IsNullOrEmpty(name))
			{
				_blockUntil[name] = Time.time + 20f;
			}
		}
		catch
		{
		}
	}

	public static void OnCurseHitPlant(Zombie z, int dmg, Plant pl)
	{
		if ((Object)(object)pl != null)
		{
			try
			{
				pl.thePlantHealth += dmg;
				if (pl.thePlantHealth > pl.thePlantMaxHealth)
				{
					pl.thePlantHealth = pl.thePlantMaxHealth;
				}
			}
			catch
			{
			}
		}
		try
		{
			z.theHealth -= dmg;
			if (z.theHealth <= 0)
			{
				z.Die(0);
			}
		}
		catch
		{
			try
			{
				z.theHealth -= dmg;
			}
			catch
			{
			}
		}
	}

	public static void Tick()
	{
		if (Time.time - _lastTick < 0.15f)
		{
			return;
		}
		_lastTick = Time.time;
		HashSet<int> hashSet = new HashSet<int>();
		List<Zombie> list = new List<Zombie>();
		foreach (Zombie item in Cursed)
		{
			bool flag = false;
			try
			{
				if ((Object)(object)item == null || ((Component)(object)item).gameObject == null || !((Component)(object)item).gameObject.activeInHierarchy)
				{
					flag = true;
				}
			}
			catch
			{
				flag = true;
			}
			if (flag)
			{
				list.Add(item);
				continue;
			}
			int instanceID;
			try
			{
				instanceID = ((Object)(object)item).GetInstanceID();
			}
			catch
			{
				list.Add(item);
				continue;
			}
			hashSet.Add(instanceID);
			if (!_cursedIds.Contains(instanceID))
			{
				continue;
			}
			try
			{
				if (BaseSpeed.TryGetValue(instanceID, out var value))
				{
					item.theOriginSpeed = value * 0.4f;
					item.theSpeed = value * 0.4f;
				}
			}
			catch
			{
			}
		}
		foreach (Zombie item2 in list)
		{
			Cursed.Remove(item2);
		}
		List<int> list2 = new List<int>();
		foreach (int cursedId in _cursedIds)
		{
			if (!hashSet.Contains(cursedId))
			{
				list2.Add(cursedId);
			}
		}
		foreach (int item3 in list2)
		{
			_cursedIds.Remove(item3);
			BaseSpeed.Remove(item3);
		}
		try
		{
			List<int> hitCountKeys = StarSwordKnightBehaviour.GetHitCountKeys();
			if (hitCountKeys != null)
			{
				foreach (int item4 in hitCountKeys)
				{
					if (!hashSet.Contains(item4))
					{
						StarSwordKnightBehaviour.RemoveHitCount(item4);
					}
				}
			}
		}
		catch
		{
		}
		List<string> list3 = new List<string>();
		foreach (KeyValuePair<string, float> item5 in _blockUntil)
		{
			if (Time.time >= item5.Value)
			{
				list3.Add(item5.Key);
			}
		}
		foreach (string item6 in list3)
		{
			_blockUntil.Remove(item6);
			_existingIds.Remove(item6);
		}
	}
}
