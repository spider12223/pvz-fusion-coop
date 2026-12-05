using Il2Cpp;
using MelonLoader;
using UnityEngine;

namespace MoonlightGrass.BepInEx;

internal static class MoonlightVisualScale
{
	internal static void ApplyGrassInstance(Transform tr)
	{
		Apply(tr, Core.GrassBundleRootScale, 1.32f);
	}

	internal static void ApplyMoonInstance(Transform tr)
	{
		Apply(tr, Core.MoonBundleRootScale, 0.68f);
	}

	private static void Apply(Transform tr, Vector3 bundleRootScale, float multiplier)
	{
		if (!(tr == null) && !(multiplier <= 0f))
		{
			Vector3 vector = ((bundleRootScale.sqrMagnitude < 1E-10f) ? Vector3.one : bundleRootScale);
			if (Mathf.Abs(multiplier - 1f) > 0.001f)
			{
				tr.localScale = vector * multiplier;
			}
			else
			{
				tr.localScale = vector;
			}
		}
	}
}
