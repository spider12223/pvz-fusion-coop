using Il2Cpp;
using MelonLoader;
using System;

namespace WaterPot.BepInEx;

internal static class WaterPotPlacementBypass
{
	[ThreadStatic]
	private static bool s_active;

	[ThreadStatic]
	private static PlantType s_targetType;

	public static void Begin(PlantType plantType)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		s_active = true;
		s_targetType = plantType;
	}

	public static void End()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		s_active = false;
		s_targetType = (PlantType)0;
	}

	public static bool ShouldIgnore(PlantType plantType)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		if (s_active)
		{
			return plantType == s_targetType;
		}
		return false;
	}
}
