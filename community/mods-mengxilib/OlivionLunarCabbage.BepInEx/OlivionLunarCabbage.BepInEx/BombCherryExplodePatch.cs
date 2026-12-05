using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace OlivionLunarCabbage.BepInEx;

[HarmonyPatch]
public static class BombCherryExplodePatch
{
	private static Queue<Vector3> frostExplosionPositions = new Queue<Vector3>();

	private static readonly object lockObject = new object();

	private static MethodBase TargetMethod()
	{
		return AccessTools.Method(typeof(BombCherry), "Explode", new Type[1] { typeof(IDamageMaker) });
	}

	[HarmonyPrefix]
	public static void Prefix(BombCherry __instance, IDamageMaker damageMaker)
	{
	}

	[HarmonyPostfix]
	public static void Postfix(BombCherry __instance, IDamageMaker damageMaker)
	{
		if (!FrostMoonlightHelper.IsActive())
		{
			return;
		}
		Vector3? vector = null;
		lock (lockObject)
		{
			if (frostExplosionPositions.Count > 0)
			{
				vector = frostExplosionPositions.Dequeue();
			}
		}
		if (!vector.HasValue)
		{
			return;
		}
		try
		{
			float num = 3f;
			if (!((UnityEngine.Object)(object)Board.Instance != null))
			{
				return;
			}
			foreach (Zombie componentsInChild in ((Component)(object)Board.Instance).GetComponentsInChildren<Zombie>())
			{
				if (!((UnityEngine.Object)(object)componentsInChild == null) && !(((Component)(object)componentsInChild).gameObject == null) && !componentsInChild.isMindControlled)
				{
					Vector3 position = ((Component)(object)componentsInChild).transform.position;
					if (Vector3.Distance(vector.Value, position) <= num)
					{
						componentsInChild.AddfreezeLevel(100, 0);
					}
				}
			}
		}
		catch (Exception ex)
		{
			Core instance = Core.Instance;
			if (instance != null)
			{
				ManualLogSource log = instance.Log;
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(36, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("OblivionLunarCabbage: 寒烬爆炸冻结效果应用失败: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	public static void RegisterFrostExplosion(Vector3 position)
	{
		lock (lockObject)
		{
			frostExplosionPositions.Enqueue(position);
		}
	}
}
