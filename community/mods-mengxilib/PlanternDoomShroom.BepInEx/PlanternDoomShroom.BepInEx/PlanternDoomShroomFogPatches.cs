using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using UnityEngine;

namespace PlanternDoomShroom.BepInEx;

internal static class PlanternDoomShroomFogPatches
{
	[HarmonyPatch(typeof(FogMgr), "Light")]
	internal static class FogMgr_Light_Patch
	{
		[HarmonyPrefix]
		private static bool Prefix()
		{
			if (!PlanternDoomShroomGameState.PermanentFogIllumination)
			{
				return true;
			}
			PlanternDoomShroomFogUtil.ForceLightAllFogBlocks();
			return false;
		}
	}

	[HarmonyPatch(typeof(FogMgr), "FixedUpdate")]
	internal static class FogMgr_FixedUpdate_Patch
	{
		[HarmonyPrefix]
		private static bool Prefix()
		{
			if (!PlanternDoomShroomGameState.PermanentFogIllumination)
			{
				return true;
			}
			PlanternDoomShroomFogUtil.ForceLightAllFogBlocks();
			return false;
		}
	}

	[HarmonyPatch(typeof(FogMgr), "InLanternRange", new Type[]
	{
		typeof(Plant),
		typeof(FogBlock)
	})]
	internal static class FogMgr_InLanternRange_Patch
	{
		[HarmonyPrefix]
		private static bool Prefix(ref bool __result)
		{
			if (!PlanternDoomShroomGameState.PermanentFogIllumination)
			{
				return true;
			}
			__result = true;
			return false;
		}
	}

	[HarmonyPatch(typeof(FogMgr), "InTorchRange", new Type[]
	{
		typeof(Plant),
		typeof(FogBlock)
	})]
	internal static class FogMgr_InTorchRange_Patch
	{
		[HarmonyPrefix]
		private static bool Prefix(ref bool __result)
		{
			if (!PlanternDoomShroomGameState.PermanentFogIllumination)
			{
				return true;
			}
			__result = true;
			return false;
		}
	}

	[HarmonyPatch(typeof(FogMgr), "AppearFog")]
	internal static class FogMgr_AppearFog_Patch
	{
		[HarmonyPrefix]
		private static bool Prefix()
		{
			return !PlanternDoomShroomGameState.PermanentFogIllumination;
		}
	}

	[HarmonyPatch(typeof(FogMgr), "MoveFog")]
	internal static class FogMgr_MoveFog_Patch
	{
		[HarmonyPrefix]
		private static bool Prefix()
		{
			return !PlanternDoomShroomGameState.PermanentFogIllumination;
		}
	}

	[HarmonyPatch(typeof(FogMgr), "Blown")]
	internal static class FogMgr_Blown_Patch
	{
		[HarmonyPrefix]
		private static bool Prefix()
		{
			if (!PlanternDoomShroomGameState.PermanentFogIllumination)
			{
				return true;
			}
			PlanternDoomShroomFogUtil.ForceLightAllFogBlocks();
			return false;
		}
	}

	[HarmonyPatch(typeof(FogMgr), "FadeFog")]
	internal static class FogMgr_FadeFog_Patch
	{
		[HarmonyPrefix]
		private static bool Prefix()
		{
			return !PlanternDoomShroomGameState.PermanentFogIllumination;
		}
	}

	[HarmonyPatch(typeof(FogBlock), "Update")]
	internal static class FogBlock_Update_Patch
	{
		[HarmonyPostfix]
		private static void Postfix(FogBlock __instance)
		{
			if (!PlanternDoomShroomGameState.PermanentFogIllumination || (UnityEngine.Object)(object)__instance == null)
			{
				return;
			}
			try
			{
				PlanternDoomShroomFogUtil.SetFogBlockLanternLit(__instance);
			}
			catch
			{
			}
		}
	}

	[HarmonyPatch(typeof(Board), "Update")]
	internal static class Board_Update_BuffAndFog_Postfix
	{
		internal static float LastFogRefreshTime = -1f;

		private const float FogRefreshInterval = 0.25f;

		[HarmonyPostfix]
		private static void Postfix()
		{
			if (PlanternDoomShroomGameState.PermanentFogIllumination)
			{
				float time = Time.time;
				if (LastFogRefreshTime < 0f || time - LastFogRefreshTime >= 0.25f)
				{
					LastFogRefreshTime = time;
					PlanternDoomShroomFogUtil.ForceLightAllFogBlocks();
				}
			}
			PlanternFusionAttackBuff.Tick();
		}
	}

	[HarmonyPatch(typeof(Board), "Start")]
	internal static class Board_Start_ResetState_Postfix
	{
		[HarmonyPostfix]
		private static void Postfix()
		{
			Board_Update_BuffAndFog_Postfix.LastFogRefreshTime = -1f;
			PlanternDoomShroomGameState.ResetForNewBoard();
		}
	}

	[HarmonyPatch(typeof(MixData), "InitMixData")]
	internal static class MixData_InitMixData_InvalidateFusionCache_Postfix
	{
		[HarmonyPostfix]
		private static void Postfix()
		{
			PlanternFusionRegistry.InvalidateCache();
		}
	}
}
