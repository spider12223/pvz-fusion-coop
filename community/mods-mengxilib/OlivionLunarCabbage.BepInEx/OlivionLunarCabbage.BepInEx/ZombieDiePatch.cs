using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using Il2CppSystem;
using UnityEngine;

namespace OlivionLunarCabbage.BepInEx;

[HarmonyPatch(typeof(Zombie), "Die")]
public static class ZombieDiePatch
{
	[HarmonyPatch(typeof(Board), "Update")]
	public static class BoardUpdatePatch
	{
		private static float lastCleanupTime;

		private const float CleanupInterval = 5f;

		[HarmonyPostfix]
		public static void Postfix(Board __instance)
		{
			if (Time.time - lastCleanupTime >= 5f)
			{
				processedZombies.RemoveWhere((Zombie z) => (UnityEngine.Object)(object)z == null || ((Component)(object)z).gameObject == null);
				lastCleanupTime = Time.time;
			}
		}
	}

	private static HashSet<Zombie> processedZombies = new HashSet<Zombie>();

	[HarmonyPostfix]
	public static void Postfix(Zombie __instance, int reason)
	{
		if (!FrostMoonlightHelper.IsActive() || (UnityEngine.Object)(object)__instance == null || ((Component)(object)__instance).gameObject == null || __instance.isMindControlled || processedZombies.Contains(__instance))
		{
			return;
		}
		try
		{
			Vector3 position = ((Component)(object)__instance).transform.position;
			int theZombieRow = __instance.theZombieRow;
			int num = 3600;
			if (Core.Buff2Id >= 0 && Lawnf.TravelAdvanced((AdvBuff)Core.Buff2Id) && FrostMoonlightHelper.IsActive())
			{
				num *= 9;
			}
			Board.Instance.boardAction.CreateCherryExplode((Vector2)position, theZombieRow, (CherryBombType)3, num, (PlantType)(-1), (Il2CppSystem.Action<Zombie>)null, true);
			BombCherryExplodePatch.RegisterFrostExplosion(position);
			processedZombies.Add(__instance);
		}
		catch (System.Exception ex)
		{
			Core instance = Core.Instance;
			if (instance != null)
			{
				ManualLogSource log = instance.Log;
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(32, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("OblivionLunarCabbage: 寒烬爆炸创建失败: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}
}
