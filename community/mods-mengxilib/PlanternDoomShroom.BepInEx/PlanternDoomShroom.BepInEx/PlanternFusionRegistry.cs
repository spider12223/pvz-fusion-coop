using Il2Cpp;
using MelonLoader;
using System.Collections.Generic;
using Il2CppSystem;
using MengxiLib.MelonLoader;

namespace PlanternDoomShroom.BepInEx;

internal static class PlanternFusionRegistry
{
	private static readonly Dictionary<int, bool> Cache = new Dictionary<int, bool>();

	private static readonly Dictionary<int, List<(PlantType, PlantType)>> CustomParentPairsByTarget = new Dictionary<int, List<(PlantType, PlantType)>>();

	private static bool _customParentIndexBuilt;

	private const int MaxRecursionDepth = 48;

	public static void EnsureCustomParentIndexBuilt()
	{
		if (!_customParentIndexBuilt)
		{
			RebuildCustomParentIndex();
		}
	}

	public static bool ContainsPlanternInFusionRecipe(PlantType plantType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected I4, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected I4, but got Unknown
		try
		{
			return Query((int)plantType, 0, null);
		}
		catch
		{
			return IsFallbackPlanternLinePlant((int)plantType);
		}
	}

	private static bool Query(int plantTypeId, int depth, HashSet<int> visited)
	{
		if (depth > 48)
		{
			return false;
		}
		if (plantTypeId == 20)
		{
			return false;
		}
		if (visited == null)
		{
			visited = new HashSet<int>();
		}
		if (!visited.Add(plantTypeId))
		{
			return false;
		}
		if (Cache.TryGetValue(plantTypeId, out var value))
		{
			return value;
		}
		bool flag = Compute(plantTypeId, depth, visited);
		Cache[plantTypeId] = flag;
		return flag;
	}

	private static bool Compute(int plantTypeId, int depth, HashSet<int> visited)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		List<(PlantType, PlantType)> list = CollectParentPairs(plantTypeId);
		if (list.Count == 0)
		{
			return IsFallbackPlanternLinePlant(plantTypeId);
		}
		for (int i = 0; i < list.Count; i++)
		{
			(PlantType, PlantType) tuple = list[i];
			if (ParentChainContainsPlantern(tuple.Item1, depth, visited) || ParentChainContainsPlantern(tuple.Item2, depth, visited))
			{
				return true;
			}
		}
		return IsFallbackPlanternLinePlant(plantTypeId);
	}

	private static bool ParentChainContainsPlantern(PlantType parent, int depth, HashSet<int> visited)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected I4, but got Unknown
		if (!IsPlanternRelatedType(parent))
		{
			return Query((int)parent, depth + 1, visited);
		}
		return true;
	}

	private static bool IsPlanternRelatedType(PlantType type)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Invalid comparison between Unknown and I4
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if ((int)type == 20)
		{
			return true;
		}
		try
		{
			if (TypeMgr.IsPlantern(type))
			{
				return true;
			}
		}
		catch
		{
		}
		try
		{
			List<PlantType> isPlantern = CustomCore.TypeMgrExtra.IsPlantern;
			if (isPlantern != null && isPlantern.Contains(type))
			{
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	private static List<(PlantType, PlantType)> CollectParentPairs(int plantTypeId)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		EnsureCustomParentIndexBuilt();
		List<(PlantType, PlantType)> list = new List<(PlantType, PlantType)>();
		try
		{
			ValueTuple<PlantType, PlantType> valueTuple = default;
			if (MixData.TryGetDisMix((PlantType)plantTypeId, out valueTuple))
			{
				AddUniquePair(list, valueTuple.Item1, valueTuple.Item2);
			}
		}
		catch
		{
		}
		if (CustomParentPairsByTarget.TryGetValue(plantTypeId, out var value))
		{
			for (int i = 0; i < value.Count; i++)
			{
				(PlantType, PlantType) tuple = value[i];
				AddUniquePair(list, tuple.Item1, tuple.Item2);
			}
		}
		return list;
	}

	private static void AddUniquePair(List<(PlantType, PlantType)> pairs, PlantType left, PlantType right)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < pairs.Count; i++)
		{
			(PlantType, PlantType) tuple = pairs[i];
			if ((tuple.Item1 == left && tuple.Item2 == right) || (tuple.Item1 == right && tuple.Item2 == left))
			{
				return;
			}
		}
		pairs.Add((left, right));
	}

	private static bool IsFallbackPlanternLinePlant(int plantTypeId)
	{
		if (plantTypeId == 5157 || plantTypeId == 1379)
		{
			return true;
		}
		try
		{
			return TypeMgr.IsPlantern((PlantType)plantTypeId);
		}
		catch
		{
			return false;
		}
	}

	private static void RebuildCustomParentIndex()
	{
		CustomParentPairsByTarget.Clear();
		_customParentIndexBuilt = true;
		try
		{
			List<(int, int, int)> customFusions = CustomCore.CustomFusions;
			if (customFusions == null)
			{
				return;
			}
			for (int i = 0; i < customFusions.Count; i++)
			{
				(int, int, int) tuple = customFusions[i];
				var (key, _, _) = tuple;
				if (!CustomParentPairsByTarget.TryGetValue(key, out var value))
				{
					value = new List<(PlantType, PlantType)>();
					CustomParentPairsByTarget[key] = value;
				}
				AddUniquePair(value, (PlantType)tuple.Item2, (PlantType)tuple.Item3);
			}
		}
		catch
		{
		}
	}

	public static void InvalidateCache()
	{
		Cache.Clear();
		_customParentIndexBuilt = false;
		RebuildCustomParentIndex();
	}
}
