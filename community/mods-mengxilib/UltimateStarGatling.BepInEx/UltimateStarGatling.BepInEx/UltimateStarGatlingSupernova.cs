using Il2Cpp;
using MelonLoader;
using System;
using System.Collections;
using System.Collections.Generic;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP.Utils;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace UltimateStarGatling.BepInEx;

internal static class UltimateStarGatlingSupernova
{
	internal static int _colorPatchDepth;

	private const int SupernovaEnergyThreshold = 100000;

	private const float ProxyCleanupTimeoutSeconds = 20f;

	private const float PreviewScanIntervalSeconds = 0.35f;

	private const float PreviewScanRadiusSqr = 900f;

	private static readonly System.Collections.Generic.List<(int, int, int)> SpawnCellScratch = new System.Collections.Generic.List<(int, int, int)>(64);

	private static readonly System.Collections.Generic.HashSet<IntPtr> TempProxyPlanterns = new System.Collections.Generic.HashSet<IntPtr>();

	private static readonly System.Collections.Generic.HashSet<IntPtr> ActiveTintTargets = new System.Collections.Generic.HashSet<IntPtr>();

	private static readonly System.Collections.Generic.Dictionary<IntPtr, float> LastAppliedBrightness = new System.Collections.Generic.Dictionary<IntPtr, float>();

	private static readonly System.Collections.Generic.Dictionary<IntPtr, SpriteRenderer[]> PreviewRendererCache = new System.Collections.Generic.Dictionary<IntPtr, SpriteRenderer[]>();

	internal static int ActiveTintTargetCount { get; private set; }

	internal static void TriggerBurst(Plant source, MonoBehaviour host)
	{
		if (!((UnityEngine.Object)(object)source == null) && !(host == null))
		{
			Board val = (((UnityEngine.Object)(object)((Entity)source).board != null) ? ((Entity)source).board : Board.Instance);
			if (!((UnityEngine.Object)(object)val == null) && !((UnityEngine.Object)(object)CreatePlant.Instance == null))
			{
				MelonCoroutines.Start(TriggerBurstRoutine(source, host, val));
			}
		}
	}

	[HideFromIl2Cpp]
	private static IEnumerator TriggerBurstRoutine(Plant source, MonoBehaviour host, Board board)
	{
		UltimatePlantern plantern = AcquireShrinkCaster(source, board);
		if ((UnityEngine.Object)(object)plantern == null)
		{
			Core.PluginLogger?.LogWarning("[UltimateStarGatling] 超新星爆发：无法获取究极路灯花载体");
			yield break;
		}
		bool isTemp = IsTempProxy(plantern);
		yield return null;
		yield return null;
		AlignShrinkOrigin(plantern, source);
		if (!TryTriggerNativeSupernova(plantern))
		{
			Core.PluginLogger?.LogWarning("[UltimateStarGatling] 超新星爆发：原生 OnSuperCharge 未进入坍缩状态");
			if (isTemp)
			{
				TryDestroyTempProxy(plantern);
			}
			yield break;
		}
		MelonCoroutines.Start(TintSupernovaLightRoutine(plantern));
		if (!isTemp)
		{
			yield break;
		}
		float elapsed = 0f;
		while (elapsed < 20f)
		{
			if ((UnityEngine.Object)(object)plantern == null || ((Plant)plantern).dying)
			{
				yield break;
			}
			if ((int)((Plant)plantern).theStatus != 42)
			{
				break;
			}
			elapsed += Time.deltaTime;
			yield return null;
		}
		TryDestroyTempProxy(plantern);
	}

	private static UltimatePlantern AcquireShrinkCaster(Plant source, Board board)
	{
		UltimatePlantern val = TrySpawnTempPlantern(source, board);
		if ((UnityEngine.Object)(object)val != null)
		{
			return val;
		}
		return FindExistingPlantern(source);
	}

	private static UltimatePlantern TrySpawnTempPlantern(Plant source, Board board)
	{
		int num = 0;
		foreach (var item3 in EnumerateSpawnCells(source, board))
		{
			int item = item3.Item1;
			int item2 = item3.Item2;
			num++;
			UltimatePlantern val = TrySetPlanternAt(item, item2);
			if ((UnityEngine.Object)(object)val != null)
			{
				TempProxyPlanterns.Add(((Il2CppObjectBase)(object)val).Pointer);
				return val;
			}
		}
		ManualLogSource pluginLogger = Core.PluginLogger;
		if (pluginLogger != null)
		{
			bool isEnabled = true;
			BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(57, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[UltimateStarGatling] 临时路灯花生成失败（已尝试 ");
				bepInExWarningLogInterpolatedStringHandler.AppendFormatted(num);
				bepInExWarningLogInterpolatedStringHandler.AppendLiteral(" 个格子，可能未解锁究极路灯花或植物上限）");
			}
			pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
		}
		return null;
	}

	private static UltimatePlantern TrySetPlanternAt(int col, int row)
	{
		try
		{
			Plant val = CreatePlant.Instance.SetPlant(col, row, (PlantType)949, (Plant)null, default(Vector2), true, false, (Plant)null);
			UltimatePlantern val2 = AsUltimatePlantern(val);
			if ((UnityEngine.Object)(object)val2 != null)
			{
				return val2;
			}
			if ((UnityEngine.Object)(object)val != null && !val.dying)
			{
				try
				{
					val.Die((Plant.DieReason)0);
				}
				catch
				{
				}
			}
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLogger = Core.PluginLogger;
			if (pluginLogger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(37, 3, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[UltimateStarGatling] SetPlant(");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(col);
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral(",");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(row);
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral(") 异常：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
		return null;
	}

	private static System.Collections.Generic.IEnumerable<(int, int)> EnumerateSpawnCells(Plant source, Board board)
	{
		int columnNum = board.columnNum;
		int rowNum = board.rowNum;
		if (columnNum <= 0 || rowNum <= 0)
		{
			yield break;
		}
		SpawnCellScratch.Clear();
		for (int i = 0; i < columnNum; i++)
		{
			for (int j = 0; j < rowNum; j++)
			{
				int num = Math.Abs(i - source.thePlantColumn) + Math.Abs(j - source.thePlantRow);
				if (i == source.thePlantColumn && j == source.thePlantRow)
				{
					num -= 10000;
				}
				SpawnCellScratch.Add((i, j, num));
			}
		}
		SpawnCellScratch.Sort(((int, int, int) a, (int, int, int) b) => a.Item3.CompareTo(b.Item3));
		foreach (var item in SpawnCellScratch)
		{
			yield return (item.Item1, item.Item2);
		}
	}

	private static UltimatePlantern AsUltimatePlantern(Plant plant)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)plant == null || plant.dying)
		{
			return null;
		}
		if ((int)plant.thePlantType != 949)
		{
			return null;
		}
		return ((Il2CppObjectBase)(object)plant).TryCast<UltimatePlantern>();
	}

	private static UltimatePlantern FindExistingPlantern(Plant source)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Invalid comparison between Unknown and I4
		try
		{
			Il2CppSystem.Collections.Generic.List<Plant> allPlants = Lawnf.GetAllPlants();
			if (allPlants == null)
			{
				return null;
			}
			UltimatePlantern val = null;
			UltimatePlantern val2 = null;
			UltimatePlantern val3 = null;
			foreach (Plant item in allPlants)
			{
				if ((UnityEngine.Object)(object)item == null || item.dying || item.thePlantHealth <= 0)
				{
					continue;
				}
				UltimatePlantern val4 = AsUltimatePlantern(item);
				if ((UnityEngine.Object)(object)val4 == null || (int)((Plant)val4).theStatus == 42)
				{
					continue;
				}
				val3 = val4;
				if (item.thePlantRow == source.thePlantRow)
				{
					if ((UnityEngine.Object)(object)val2 == null)
					{
						val2 = val4;
					}
				}
				else if (item.thePlantColumn > source.thePlantColumn + 1 && (UnityEngine.Object)(object)val == null)
				{
					val = val4;
				}
			}
			UltimatePlantern result;
			if ((UnityEngine.Object)(object)(result = val) == null)
			{
				result = val2 ?? val3;
			}
			return result;
		}
		catch
		{
			return null;
		}
	}

	private static void AlignShrinkOrigin(UltimatePlantern plantern, Plant source)
	{
		try
		{
			Vector3 position = ((((Entity)source).axis != null) ? ((Entity)source).axis.position : ((Component)(object)source).transform.position);
			if (((Entity)plantern).axis != null)
			{
				((Entity)plantern).axis.position = position;
			}
			else
			{
				((Component)(object)plantern).transform.position = position;
			}
			SpriteRenderer ultimateLight = plantern.ultimateLight;
			if (ultimateLight != null)
			{
				ultimateLight.transform.position = position;
			}
		}
		catch
		{
		}
	}

	private static bool TryTriggerNativeSupernova(UltimatePlantern plantern)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Invalid comparison between Unknown and I4
		if ((int)((Plant)plantern).theStatus == 42)
		{
			return false;
		}
		try
		{
			if (plantern.ultimateLight == null)
			{
				Core.PluginLogger?.LogWarning("[UltimateStarGatling] 超新星爆发：载体缺少 ultimateLight");
				return false;
			}
			plantern.ultimateLight.enabled = true;
			RegisterTintTargets(plantern);
			((Plant)plantern).theStatus = (PlantStatus)25;
			((Plant)plantern).attributeCount = 100000;
			plantern.OnSuperCharge();
			if ((int)((Plant)plantern).theStatus == 42)
			{
				return true;
			}
			UnregisterTintTargets();
			return false;
		}
		catch (Exception ex)
		{
			UnregisterTintTargets();
			ManualLogSource pluginLogger = Core.PluginLogger;
			if (pluginLogger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(41, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[UltimateStarGatling] OnSuperCharge 调用失败：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
			return false;
		}
	}

	private static bool IsTempProxy(UltimatePlantern plantern)
	{
		try
		{
			return TempProxyPlanterns.Contains(((Il2CppObjectBase)(object)plantern).Pointer);
		}
		catch
		{
			return false;
		}
	}

	internal static bool IsTintTarget(IntPtr rendererPtr)
	{
		if (ActiveTintTargetCount > 0)
		{
			return ActiveTintTargets.Contains(rendererPtr);
		}
		return false;
	}

	internal static void ClearTintGpuState()
	{
		LastAppliedBrightness.Clear();
		PreviewRendererCache.Clear();
	}

	internal static bool TryApplyTintBrightness(SpriteRenderer renderer, Color tintedColor)
	{
		if (renderer == null)
		{
			return false;
		}
		try
		{
			IntPtr pointer = renderer.Pointer;
			float num = 1.75f * (0.4f + tintedColor.a * 0.35f);
			if (LastAppliedBrightness.TryGetValue(pointer, out var value) && Mathf.Abs(value - num) < 0.02f)
			{
				return false;
			}
			SetRendererBrightness(renderer, num);
			LastAppliedBrightness[pointer] = num;
			return true;
		}
		catch
		{
			return false;
		}
	}

	private static void SetRendererBrightness(SpriteRenderer renderer, float brightness)
	{
		if (!(renderer == null))
		{
			Color color = renderer.color;
			float num = Mathf.Clamp(brightness, 0f, 4f);
			SetRendererColorBypassPatch(renderer, new Color(color.r * num, color.g * num, color.b * num, color.a));
		}
	}

	private static void SetRendererColorBypassPatch(SpriteRenderer renderer, Color value)
	{
		if (renderer == null)
		{
			return;
		}
		_colorPatchDepth++;
		try
		{
			renderer.color = value;
		}
		finally
		{
			_colorPatchDepth--;
		}
	}

	internal static Color ApplyTintToColor(Color value)
	{
		Color supernovaTintColor = Core.SupernovaTintColor;
		float num = Mathf.Max(value.r, Mathf.Max(value.g, value.b));
		float num2 = Mathf.Clamp01((num > 0.02f) ? num : value.a);
		return new Color(Mathf.Max(value.r * supernovaTintColor.r, supernovaTintColor.r * num2), Mathf.Max(value.g * supernovaTintColor.g, supernovaTintColor.g * num2), Mathf.Max(value.b * supernovaTintColor.b, supernovaTintColor.b * num2), value.a);
	}

	internal static Color ApplyFullTint(Color value)
	{
		value = ApplyTintToColor(value);
		float num = Mathf.Clamp(1.75f * (0.4f + value.a * 0.35f), 0f, 4f);
		return new Color(value.r * num, value.g * num, value.b * num, value.a);
	}

	private static void RegisterTintTargets(UltimatePlantern plantern)
	{
		ActiveTintTargets.Clear();
		ActiveTintTargetCount = 0;
		try
		{
			SpriteRenderer ultimateLight = plantern.ultimateLight;
			if (!(ultimateLight == null))
			{
				ActiveTintTargets.Add(ultimateLight.Pointer);
				ActiveTintTargetCount = 1;
			}
		}
		catch
		{
		}
	}

	private static void UnregisterTintTargets()
	{
		ActiveTintTargets.Clear();
		ActiveTintTargetCount = 0;
		ClearTintGpuState();
	}

	private static void AddTintTarget(IntPtr ptr)
	{
		if (ActiveTintTargets.Add(ptr))
		{
			ActiveTintTargetCount = ActiveTintTargets.Count;
		}
	}

	[HideFromIl2Cpp]
	private static IEnumerator TintSupernovaLightRoutine(UltimatePlantern plantern)
	{
		System.Collections.Generic.HashSet<IntPtr> trackedPreviews = new System.Collections.Generic.HashSet<IntPtr>();
		float nextPreviewScanTime = 0f;
		try
		{
			while ((UnityEngine.Object)(object)plantern != null && !((Plant)plantern).dying && (int)((Plant)plantern).theStatus == 42)
			{
				if (Time.time >= nextPreviewScanTime)
				{
					nextPreviewScanTime = Time.time + 0.35f;
					RegisterNearbyPreviewRenderers(plantern, trackedPreviews);
				}
				yield return null;
			}
		}
		finally
		{
			UnregisterTintTargets();
		}
	}

	private static void RegisterNearbyPreviewRenderers(UltimatePlantern plantern, System.Collections.Generic.HashSet<IntPtr> tracked)
	{
		try
		{
			SpriteRenderer ultimateLight = plantern.ultimateLight;
			if (ultimateLight == null)
			{
				return;
			}
			Vector3 position = ultimateLight.transform.position;
			if ((UnityEngine.Object)(object)(((UnityEngine.Object)(object)((Entity)plantern).board != null) ? ((Entity)plantern).board : Board.Instance) == null)
			{
				return;
			}
			Il2CppSystem.Collections.Generic.List<Zombie> allZombies = Lawnf.GetAllZombies(false);
			if (allZombies == null)
			{
				return;
			}
			foreach (Zombie item in allZombies)
			{
				if ((UnityEngine.Object)(object)item == null)
				{
					continue;
				}
				GameObject gameObject = ((Component)(object)item).gameObject;
				if (gameObject == null || !gameObject.name.Contains("Preview", StringComparison.OrdinalIgnoreCase) || !((gameObject.transform.position - position).sqrMagnitude <= 900f))
				{
					continue;
				}
				IntPtr pointer;
				try
				{
					pointer = ((Il2CppObjectBase)(object)item).Pointer;
				}
				catch
				{
					continue;
				}
				if (!PreviewRendererCache.TryGetValue(pointer, out SpriteRenderer[] value) || value == null)
				{
					value = gameObject.GetComponentsInChildren<SpriteRenderer>(includeInactive: true);
					PreviewRendererCache[pointer] = value;
				}
				SpriteRenderer[] array = value;
				foreach (SpriteRenderer spriteRenderer in array)
				{
					if (!(spriteRenderer == null) && !tracked.Contains(spriteRenderer.Pointer))
					{
						tracked.Add(spriteRenderer.Pointer);
						AddTintTarget(spriteRenderer.Pointer);
					}
				}
			}
		}
		catch
		{
		}
	}

	private static void TryDestroyTempProxy(UltimatePlantern proxy)
	{
		try
		{
			TempProxyPlanterns.Remove(((Il2CppObjectBase)(object)proxy).Pointer);
		}
		catch
		{
		}
		if ((UnityEngine.Object)(object)proxy == null || ((Plant)proxy).dying)
		{
			return;
		}
		try
		{
			((Plant)proxy).Die((Plant.DieReason)0);
		}
		catch
		{
		}
	}
}
