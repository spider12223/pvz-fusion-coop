using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;

namespace WaterPot.BepInEx;

internal static class WaterPotFusionBypass
{
	[ThreadStatic]
	private static HashSet<PlantType> s_ignoredTypes;

	[ThreadStatic]
	private static bool s_active;

	public static void Begin(IEnumerable<PlantType> plantTypes)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		s_active = true;
		if (s_ignoredTypes == null)
		{
			s_ignoredTypes = new HashSet<PlantType>();
		}
		s_ignoredTypes.Clear();
		foreach (PlantType plantType in plantTypes)
		{
			s_ignoredTypes.Add(plantType);
		}
	}

	public static void End()
	{
		s_active = false;
		s_ignoredTypes?.Clear();
	}

	public static bool ShouldIgnore(PlantType plantType)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (s_active && s_ignoredTypes != null)
		{
			return s_ignoredTypes.Contains(plantType);
		}
		return false;
	}
}
