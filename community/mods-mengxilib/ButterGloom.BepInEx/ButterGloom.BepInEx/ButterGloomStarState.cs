using Il2Cpp;
using MelonLoader;
using UnityEngine;

namespace ButterGloom.BepInEx;

internal static class ButterGloomStarState
{
	internal static bool IsStarGlimmer(GloomShroom plant)
	{
		if ((Object)(object)plant == null)
		{
			return false;
		}
		try
		{
			return ((Plant)plant).starUp;
		}
		catch
		{
			return false;
		}
	}

	internal static int GetBulletAreaGridRange(GloomShroom plant)
	{
		if (!IsStarGlimmer(plant))
		{
			return 2;
		}
		return 3;
	}

	internal static int GetGloomMaxRow(GloomShroom plant)
	{
		if (!IsStarGlimmer(plant))
		{
			return 2;
		}
		return 3;
	}

	internal static float GetMeleeDetectRadius(GloomShroom plant)
	{
		if (!IsStarGlimmer(plant))
		{
			return 5f;
		}
		return 7f;
	}
}
