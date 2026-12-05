using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using UnityEngine;

namespace OlivionLunarCabbage.BepInEx;

[HarmonyPatch(typeof(Board), "Update")]
public static class BoardUpdateMoonLightCleanupPatch
{
	[HarmonyPostfix]
	public static void Postfix()
	{
		if (MoonLight.NeedsCleanup && !((UnityEngine.Object)(object)Board.Instance == null))
		{
			bool flag;
			try
			{
				Lunar instance = Lunar.Instance;
				flag = (UnityEngine.Object)(object)instance != null && ((Component)(object)instance).gameObject != null && ((Component)(object)instance).gameObject.activeInHierarchy;
			}
			catch (Exception)
			{
				flag = false;
			}
			if (!flag)
			{
				MoonLight.Reset(refund: true);
			}
		}
	}
}
