using Il2Cpp;
using MelonLoader;
using System;
using System.Collections;
using System.Collections.Generic;
using HarmonyLib;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace JungleBamboo.BepInEx;

[HarmonyPatch]
public static class Patches
{
	private static readonly bool DebugRegrow = false;

	private static readonly HashSet<int> _scheduledRegrows = new HashSet<int>();

	private static readonly Dictionary<int, Vector2Int> _recordedDeathCells = new Dictionary<int, Vector2Int>();

	[HarmonyPatch(typeof(Plant), "Die")]
	[HarmonyPrefix]
	private static bool PlantDie_Prefix(Plant __instance, Plant.DieReason reason)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)__instance == null)
			{
				return true;
			}
			if ((int)__instance.thePlantType != 5118)
			{
				return true;
			}
			JungleBambooComponent component = ((Component)(object)__instance).GetComponent<JungleBambooComponent>();
			if (component != null && component.RegrowDisabled)
			{
				return true;
			}
			if (component != null && component.RegrowScheduled)
			{
				return true;
			}
			int instanceId = ((UnityEngine.Object)(object)__instance).GetInstanceID();
			if (instanceId != 0 && _scheduledRegrows.Contains(instanceId))
			{
				return true;
			}
			if (instanceId != 0)
			{
				_scheduledRegrows.Add(instanceId);
			}
			float value = UnityEngine.Random.value;
			if (value > 0.2f)
			{
				return true;
			}
			int col = __instance.thePlantColumn;
			int row = __instance.thePlantRow;
			if (instanceId != 0)
			{
				_recordedDeathCells[instanceId] = new Vector2Int(col, row);
			}
			if (component != null)
			{
				component.RegrowScheduled = true;
			}
			if (DebugRegrow)
			{
				Debug.Log($"[JungleBamboo] Die hit: instanceId={instanceId}, col={col}, row={row}, roll={value:F3}, will respawn in {30f}s.");
			}
			DelayRunner.Instance.Delay(30f, () =>
			{
				if (instanceId != 0 && _recordedDeathCells.TryGetValue(instanceId, out var value3))
				{
					_recordedDeathCells.Remove(instanceId);
					TryRespawnWithRetry(value3.x, value3.y);
				}
				else
				{
					TryRespawnWithRetry(col, row);
				}
			});
		}
		catch (Exception value2)
		{
			if (DebugRegrow)
			{
				Debug.LogError($"[JungleBamboo] PlantDie_Prefix exception: {value2}");
			}
		}
		return true;
	}

	private static void TryRespawnWithRetry(int col, int row)
	{
		try
		{
			if (DebugRegrow)
			{
				Debug.Log($"[JungleBamboo] Respawn attempt start: col={col}, row={row}");
			}
			DelayRunner.Instance.StartCoroutine(TryRespawnCoroutine(col, row));
		}
		catch
		{
		}
	}

	private static IEnumerator TryRespawnCoroutine(int col, int row)
	{
		for (int attempt = 0; attempt < 10; attempt++)
		{
			if (TryRespawnOnce(col, row))
			{
				break;
			}
			yield return null;
		}
	}

	private static bool TryRespawnOnce(int col, int row)
	{
		try
		{
			if ((UnityEngine.Object)(object)Board.Instance == null || (UnityEngine.Object)(object)CreatePlant.Instance == null)
			{
				if (DebugRegrow)
				{
					Debug.Log($"[JungleBamboo] Respawn failed early: Board/CreatePlant null (col={col}, row={row})");
				}
				return false;
			}
			Plant val = CreatePlant.Instance.SetPlant(col, row, (PlantType)5118, (Plant)null, default(Vector2), true, true, (Plant)null);
			if ((UnityEngine.Object)(object)val == null)
			{
				if (DebugRegrow)
				{
					Debug.Log($"[JungleBamboo] Respawn failed: SetPlant returned null (col={col}, row={row})");
				}
				return false;
			}
			Plant component = ((Component)(object)val).GetComponent<Plant>();
			if ((UnityEngine.Object)(object)component == null)
			{
				return false;
			}
			component.thePlantMaxHealth = 2000;
			component.thePlantHealth = 2000;
			try
			{
				component.UpdateText();
			}
			catch
			{
			}
			JungleBambooComponent component2 = ((Component)(object)val).GetComponent<JungleBambooComponent>();
			if (component2 != null)
			{
				component2.RegrowDisabled = true;
				component2.RegrowScheduled = true;
				component2.ForceStageUpdate();
			}
			if (DebugRegrow)
			{
				Debug.Log($"[JungleBamboo] Respawn success: new instance created at (col={col}, row={row}) with 2000 toughness.");
			}
			return true;
		}
		catch
		{
			return false;
		}
	}
}
