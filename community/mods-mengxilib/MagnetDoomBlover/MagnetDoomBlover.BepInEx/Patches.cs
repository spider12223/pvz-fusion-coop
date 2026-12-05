using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace MagnetDoomBlover.BepInEx;

public static class Patches
{
	[HarmonyPatch(typeof(DoomBlover), "AnimBlow")]
	public static class AnimBlowPatch
	{
		[HarmonyPrefix]
		public static bool Prefix(DoomBlover __instance)
		{
			if (!IsFamily((Plant)(object)__instance))
			{
				return true;
			}
			try
			{
				if (!PerformsSpin(__instance))
				{
					return false;
				}
				try
				{
					GameAPP.PlaySound(87, 0.5f, 1f);
				}
				catch
				{
				}
				try
				{
					((Blover)__instance).BlowZombie();
				}
				catch
				{
				}
				try
				{
					if ((UnityEngine.Object)(object)FogMgr.Instance != null)
					{
						FogMgr.Instance.Blown();
					}
				}
				catch
				{
				}
			}
			catch (Exception ex)
			{
				Core.Log?.LogWarning("[毁灭三叶草] AnimBlow 接管失败: " + ex.Message);
			}
			return false;
		}

		private static bool PerformsSpin(DoomBlover p)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Invalid comparison between Unknown and I4
			try
			{
				if ((int)((Plant)p).thePlantType == 5248)
				{
					return false;
				}
				return true;
			}
			catch
			{
				return true;
			}
		}
	}

	[HarmonyPatch(typeof(DoomBlover), "KeepEffect")]
	public static class KeepEffectPatch
	{
		[HarmonyPrefix]
		public static bool Prefix(DoomBlover __instance)
		{
			return !IsFamily((Plant)(object)__instance);
		}
	}

	[HarmonyPatch(typeof(Board), "Update")]
	public static class BoardUpdateMarkTickPatch
	{
		[HarmonyPostfix]
		public static void Postfix()
		{
			MarkRegistry.Tick();
		}
	}

	[HarmonyPatch(typeof(Zombie), "Die")]
	public static class ZombieDieMarkPatch
	{
		[HarmonyPostfix]
		public static void Postfix(Zombie __instance)
		{
			try
			{
				if (__instance == null || (object)((Component)(object)__instance).gameObject == null || !FamilyConst.TryMarkDeathBroadcast(__instance))
				{
					return;
				}
				List<DoomBloverFamilyComponentBase> activeSpinners = DoomBloverFamilyComponentBase.ActiveSpinners;
				if (activeSpinners.Count > 0)
				{
					DoomBloverFamilyComponentBase[] array = activeSpinners.ToArray();
					foreach (DoomBloverFamilyComponentBase doomBloverFamilyComponentBase in array)
					{
						if (doomBloverFamilyComponentBase != null)
						{
							doomBloverFamilyComponentBase.NotifyExternalKill(__instance);
						}
					}
				}
				MarkRegistry.OnZombieDied(__instance);
			}
			catch
			{
			}
		}
	}

	internal static bool IsFamily(Plant p)
	{
		return FamilyConst.IsFamily(p);
	}
}
