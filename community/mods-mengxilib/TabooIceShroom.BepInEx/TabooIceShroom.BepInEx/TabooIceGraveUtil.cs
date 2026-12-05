using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;

namespace TabooIceShroom.BepInEx;

internal static class TabooIceGraveUtil
{
	internal static Grave TrySpawnIceGrave(Board board, int col, int row)
	{
		if ((UnityEngine.Object)(object)board == null)
		{
			return null;
		}
		if (col < 0 || row < 0 || col >= board.columnNum || row >= board.rowNum)
		{
			return null;
		}
		try
		{
			GridItem val = GridItem.SetGridItem(col, row, (GridItemType)7, (GraveType)0);
			if ((UnityEngine.Object)(object)val == null)
			{
				return null;
			}
			Grave val2 = ((Il2CppObjectBase)(object)val).TryCast<Grave>();
			if ((UnityEngine.Object)(object)val2 == null)
			{
				return null;
			}
			if (((Component)(object)val2).gameObject.GetComponent<TabooIceGraveMarker>() == null)
			{
				((Component)(object)val2).gameObject.AddComponent<TabooIceGraveMarker>();
			}
			ApplyBlueTint(val2);
			TabooIceGraveAuraRunner.Register(val2, board);
			return val2;
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLogger = Core.PluginLogger;
			if (pluginLogger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(24, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[TabooIceShroom] 生成寒冰墓碑：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
			return null;
		}
	}

	internal static void ApplyBlueTint(Grave grave)
	{
		if ((UnityEngine.Object)(object)grave == null)
		{
			return;
		}
		try
		{
			Il2CppArrayBase<SpriteRenderer> componentsInChildren = ((Component)(object)grave).GetComponentsInChildren<SpriteRenderer>(true);
			if (componentsInChildren == null)
			{
				return;
			}
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				SpriteRenderer spriteRenderer = componentsInChildren[i];
				if (!(spriteRenderer == null))
				{
					Color color = spriteRenderer.color;
					Color iceGraveTintMultiplier = Core.IceGraveTintMultiplier;
					spriteRenderer.color = new Color(color.r * iceGraveTintMultiplier.r, color.g * iceGraveTintMultiplier.g, color.b * iceGraveTintMultiplier.b, color.a * iceGraveTintMultiplier.a);
				}
			}
		}
		catch
		{
		}
	}

	internal static bool TryGetGridFromZombie(Zombie zombie, out int col, out int row)
	{
		col = 0;
		row = 0;
		if ((UnityEngine.Object)(object)zombie == null)
		{
			return false;
		}
		try
		{
			Mouse instance = Mouse.Instance;
			if ((UnityEngine.Object)(object)instance == null)
			{
				return false;
			}
			Vector3 position = ((Component)(object)zombie).transform.position;
			col = instance.GetColumnFromX(position.x);
			row = instance.GetRowFromY(position.x, position.y);
			return col >= 0 && row >= 0;
		}
		catch
		{
			return false;
		}
	}
}
