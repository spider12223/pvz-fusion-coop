using Il2Cpp;
using MelonLoader;
using System.Collections.Generic;
using UnityEngine;

namespace CherryFume.BepInEx;

internal static class CherrySporeDeathTracker
{
	private struct Entry
	{
		public float ExpireAt;

		public PlantType FromType;
	}

	private static readonly Dictionary<int, Entry> Entries = new Dictionary<int, Entry>();

	internal static void Clear()
	{
		Entries.Clear();
	}

	internal static void Mark(Zombie zombie, Plant sourcePlant)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)zombie == null))
		{
			PlantType fromType;
			try
			{
				fromType = (PlantType)((!((Object)(object)sourcePlant != null)) ? 5179 : ((int)sourcePlant.thePlantType));
			}
			catch
			{
				fromType = (PlantType)5179;
			}
			Entries[((Object)(object)zombie).GetInstanceID()] = new Entry
			{
				ExpireAt = Time.time + 3f,
				FromType = fromType
			};
		}
	}

	internal static void Unmark(Zombie zombie)
	{
		if (!((Object)(object)zombie == null))
		{
			Entries.Remove(((Object)(object)zombie).GetInstanceID());
		}
	}

	internal static bool TryConsumeAndExplode(Zombie zombie)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)zombie == null)
		{
			return false;
		}
		if (!Entries.TryGetValue(((Object)(object)zombie).GetInstanceID(), out var value))
		{
			return false;
		}
		if (Time.time > value.ExpireAt)
		{
			Entries.Remove(((Object)(object)zombie).GetInstanceID());
			return false;
		}
		Entries.Remove(((Object)(object)zombie).GetInstanceID());
		CherryFumeExplosionUtil.TriggerCherryExplodeAtZombie(zombie, 200, value.FromType);
		return true;
	}
}
