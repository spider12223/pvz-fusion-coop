using Il2Cpp;
using MelonLoader;
using System.Collections.Generic;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace TopScorerSunFlower.BepInEx;

internal static class TopScorerBuffManager
{
	private struct ProducerEntry
	{
		internal Plant Plant;

		internal float BaseInterval;
	}

	private static readonly Dictionary<int, ProducerEntry> TrackedProducers = new Dictionary<int, ProducerEntry>();

	private static readonly List<int> StaleProducerIds = new List<int>();

	internal static int StackCount { get; private set; }

	internal static void Clear()
	{
		StackCount = 0;
		TrackedProducers.Clear();
		StaleProducerIds.Clear();
	}

	internal static void OnTopScorerAdded()
	{
		StackCount++;
		UpdateAllTrackedProducerBuffs();
	}

	internal static void OnTopScorerRemoved()
	{
		if (StackCount > 0)
		{
			StackCount--;
		}
		UpdateAllTrackedProducerBuffs();
	}

	internal static void TryTrackProducer(Plant plant)
	{
		if (!IsSunProducerPlant(plant))
		{
			return;
		}
		int instanceID = ((Object)(object)plant).GetInstanceID();
		if (TrackedProducers.TryGetValue(instanceID, out var value))
		{
			value.Plant = plant;
			TrackedProducers[instanceID] = value;
			ApplyProduceBuff(plant, value.BaseInterval, GetProduceMultiplier());
			return;
		}
		try
		{
			float thePlantProduceInterval = plant.thePlantProduceInterval;
			if (thePlantProduceInterval > 0.5f)
			{
				TrackedProducers[instanceID] = new ProducerEntry
				{
					Plant = plant,
					BaseInterval = thePlantProduceInterval
				};
				ApplyProduceBuff(plant, thePlantProduceInterval, GetProduceMultiplier());
			}
		}
		catch
		{
		}
	}

	internal static void UntrackProducer(Plant plant)
	{
		if (!((Object)(object)plant == null))
		{
			TrackedProducers.Remove(((Object)(object)plant).GetInstanceID());
		}
	}

	internal static float GetCritChance()
	{
		return Mathf.Clamp01(0.1f * (float)StackCount);
	}

	internal static float GetCritDamageMultiplier()
	{
		return 1f + 0.5f * (float)StackCount;
	}

	internal static bool TryApplyCrit(ref int damage)
	{
		if (damage <= 0 || StackCount <= 0)
		{
			return false;
		}
		float critChance = GetCritChance();
		if (critChance <= 0f || Random.value >= critChance)
		{
			return false;
		}
		damage = Mathf.Max(1, Mathf.RoundToInt((float)damage * GetCritDamageMultiplier()));
		return true;
	}

	private static float GetProduceMultiplier()
	{
		if (StackCount <= 0)
		{
			return 1f;
		}
		return Mathf.Max(0f, 1f - 0.1f * (float)StackCount);
	}

	private static void UpdateAllTrackedProducerBuffs()
	{
		if (TrackedProducers.Count == 0)
		{
			return;
		}
		float produceMultiplier = GetProduceMultiplier();
		StaleProducerIds.Clear();
		foreach (KeyValuePair<int, ProducerEntry> trackedProducer in TrackedProducers)
		{
			Plant plant = trackedProducer.Value.Plant;
			if ((Object)(object)plant == null || plant.dying || plant.thePlantHealth <= 0)
			{
				StaleProducerIds.Add(trackedProducer.Key);
			}
			else
			{
				ApplyProduceBuff(plant, trackedProducer.Value.BaseInterval, produceMultiplier);
			}
		}
		for (int i = 0; i < StaleProducerIds.Count; i++)
		{
			TrackedProducers.Remove(StaleProducerIds[i]);
		}
	}

	private static void ApplyProduceBuff(Plant plant, float baseInterval, float multiplier)
	{
		if ((Object)(object)plant == null || baseInterval <= 0.5f)
		{
			return;
		}
		try
		{
			float num = ((StackCount <= 0) ? baseInterval : Mathf.Max(0.5f, baseInterval * multiplier));
			float thePlantProduceInterval = plant.thePlantProduceInterval;
			if (Mathf.Abs(thePlantProduceInterval) > 0.001f && Mathf.Abs(num - thePlantProduceInterval) > 0.001f)
			{
				float num2 = num / thePlantProduceInterval;
				plant.thePlantProduceInterval = num;
				float thePlantProduceCountDown = plant.thePlantProduceCountDown;
				if (thePlantProduceCountDown > 0.01f)
				{
					plant.thePlantProduceCountDown = thePlantProduceCountDown * num2;
				}
			}
			else
			{
				plant.thePlantProduceInterval = num;
			}
		}
		catch
		{
		}
	}

	internal static bool IsSunProducerPlant(Plant plant)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Invalid comparison between Unknown and I4
		if ((Object)(object)plant == null || plant.dying || plant.thePlantHealth <= 0)
		{
			return false;
		}
		if ((int)plant.thePlantType == 5180)
		{
			return false;
		}
		try
		{
			if ((Object)(object)((Il2CppObjectBase)(object)plant).TryCast<Producer>() != null)
			{
				return plant.thePlantProduceInterval > 0.01f;
			}
		}
		catch
		{
		}
		return plant.thePlantProduceInterval > 0.01f;
	}
}
