using Il2Cpp;
using MelonLoader;
using System;
using UnityEngine;

namespace UltimateStarGatling.BepInEx;

internal static class ParticleLayerBinder
{
	internal enum Result
	{
		NotReady,
		Missing,
		Ready
	}

	internal const string ParticleLayerName = "particle";

	internal static Result Ensure(Animator anim)
	{
		if (anim == null)
		{
			return Result.NotReady;
		}
		try
		{
			int layerCount = anim.layerCount;
			for (int i = 0; i < layerCount; i++)
			{
				if (string.Equals(anim.GetLayerName(i), "particle", StringComparison.Ordinal))
				{
					if (anim.GetLayerWeight(i) < 1f)
					{
						anim.SetLayerWeight(i, 1f);
					}
					return Result.Ready;
				}
			}
			return Result.Missing;
		}
		catch
		{
			return Result.NotReady;
		}
	}
}
