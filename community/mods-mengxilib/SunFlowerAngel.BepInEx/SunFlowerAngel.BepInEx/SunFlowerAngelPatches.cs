using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace SunFlowerAngel.BepInEx;

internal static class SunFlowerAngelPatches
{
	[HarmonyPatch(typeof(Producer), "ProduceSun")]
	internal static class SunFlowerAngelBlockProduceSunPatch
	{
		[HarmonyPrefix]
		private static bool Prefix(Producer __instance)
		{
			return !IsAngelSunflowerProducer(__instance);
		}
	}

	[HarmonyPatch(typeof(Producer), "ProduceSunWithNoSound")]
	internal static class SunFlowerAngelBlockProduceSunNoSoundPatch
	{
		[HarmonyPrefix]
		private static bool Prefix(Producer __instance)
		{
			return !IsAngelSunflowerProducer(__instance);
		}
	}

	internal static class SkyDropState
	{
		internal static int StackCount;

		internal static float Timer;

		internal static void ResetLevel()
		{
			StackCount = 0;
			Timer = 0f;
		}

		internal static void AddStack()
		{
			StackCount++;
		}
	}

	[HarmonyPatch(typeof(Board), "Start")]
	internal static class SunFlowerAngelBoardStartPatch
	{
		[HarmonyPostfix]
		private static void Postfix()
		{
			SkyDropState.ResetLevel();
		}
	}

	[HarmonyPatch(typeof(Board), "Update")]
	internal static class SunFlowerAngelBoardUpdatePatch
	{
		[HarmonyPostfix]
		private static void Postfix()
		{
			try
			{
				if ((UnityEngine.Object)(object)Board.Instance == null || SkyDropState.StackCount <= 0)
				{
					return;
				}
				SkyDropState.Timer += Time.deltaTime;
				if (!(SkyDropState.Timer >= 10f))
				{
					return;
				}
				SkyDropState.Timer = 0f;
				if ((UnityEngine.Object)(object)CreateItem.Instance == null)
				{
					return;
				}
				Board instance = Board.Instance;
				float num = instance.zombieMinX;
				float num2 = instance.zombieMaxX;
				if (num2 <= num)
				{
					num = -4f;
					num2 = 4f;
				}
				for (int i = 0; i < SkyDropState.StackCount; i++)
				{
					float x = UnityEngine.Random.Range(num + 0.2f, num2 - 0.2f);
					Vector3 vector = new Vector3(x, 8f, 0f);
					try
					{
						CreateItem.Instance.SetCoin(0, 0, 1, 0, vector, false);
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
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(30, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[SunFlowerAngel] Board.Update：");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
			}
		}
	}

	private static bool IsAngelSunflowerProducer(Producer p)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)p != null)
		{
			return (int)((Plant)p).thePlantType == 5141;
		}
		return false;
	}
}
