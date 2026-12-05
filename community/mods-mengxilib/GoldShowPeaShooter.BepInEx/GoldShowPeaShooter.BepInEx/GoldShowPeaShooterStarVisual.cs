using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;

namespace GoldShowPeaShooter.BepInEx;

internal static class GoldShowPeaShooterStarVisual
{
	private static readonly HashSet<IntPtr> StarRollAttempted = new HashSet<IntPtr>();

	internal static void TryRollStarGlimmerOnPlant(Plant plant)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)plant == null || (int)plant.thePlantType != 5159 || !StarRollAttempted.Add(((Il2CppObjectBase)(object)plant).Pointer))
		{
			return;
		}
		try
		{
			if ((int)GameAPP.theGameStatus != 0 || (UnityEngine.Object)(object)((Entity)plant).board == null)
			{
				return;
			}
		}
		catch
		{
			return;
		}
		if (UnityEngine.Random.Range(1, 101) > 10)
		{
			return;
		}
		ApplyStarStateToPlant(plant);
		SnowPeaShooter val = (SnowPeaShooter)(object)((plant is SnowPeaShooter) ? plant : null);
		if ((UnityEngine.Object)(object)val != null)
		{
			GoldShowPeaShooterBehaviour component = ((Component)(object)plant).GetComponent<GoldShowPeaShooterBehaviour>();
			if (!(component == null))
			{
				component.RefreshStarGlimmerStats(val);
			}
		}
	}

	internal static void ApplyStarStateToPlant(Plant plant)
	{
		if ((UnityEngine.Object)(object)plant == null)
		{
			return;
		}
		try
		{
			try
			{
				plant.StarUp();
			}
			catch
			{
			}
			plant.starUp = true;
			Imitater val = (Imitater)(object)((plant is Imitater) ? plant : null);
			if ((UnityEngine.Object)(object)val != null)
			{
				val.star = true;
			}
			else
			{
				try
				{
					Imitater component = ((Component)(object)plant).GetComponent<Imitater>();
					if ((UnityEngine.Object)(object)component != null)
					{
						component.star = true;
					}
				}
				catch
				{
				}
			}
			EnableLikelyStarVisualNodes(plant);
			try
			{
				plant.UpdateStarIcon();
			}
			catch
			{
			}
			try
			{
				plant.UpdateText();
			}
			catch
			{
			}
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLogger = Core.PluginLogger;
			if (pluginLogger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(44, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[GoldShowPeaShooter] ApplyStarStateToPlant: ");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}

	private static bool NameLooksLikeStarFxNode(string name)
	{
		if (!string.IsNullOrEmpty(name) && !name.StartsWith("Starting", StringComparison.OrdinalIgnoreCase))
		{
			if (!name.StartsWith("Star", StringComparison.OrdinalIgnoreCase) && name.IndexOf('星') < 0)
			{
				return name.IndexOf("star", StringComparison.OrdinalIgnoreCase) >= 0;
			}
			return true;
		}
		return false;
	}

	private static void EnableLikelyStarVisualNodes(Plant plant)
	{
		if ((((UnityEngine.Object)(object)plant != null) ? ((Component)(object)plant).transform : null) == null)
		{
			return;
		}
		try
		{
			Il2CppArrayBase<Transform> componentsInChildren = ((Component)(object)plant).GetComponentsInChildren<Transform>(true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				Transform transform = componentsInChildren[i];
				if (!(transform == null) && !(transform == ((Component)(object)plant).transform) && NameLooksLikeStarFxNode(transform.name))
				{
					transform.gameObject.SetActive(value: true);
				}
			}
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLogger = Core.PluginLogger;
			if (pluginLogger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(50, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[GoldShowPeaShooter] EnableLikelyStarVisualNodes: ");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}
}
