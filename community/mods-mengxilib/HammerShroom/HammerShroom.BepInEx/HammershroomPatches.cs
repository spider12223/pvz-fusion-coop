using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace HammerShroom.BepInEx;

internal static class HammershroomPatches
{
	[HarmonyPatch(typeof(Swordshroom), "Shoot1")]
	internal static class SwordshroomShoot1Patch
	{
		[HarmonyPrefix]
		private static bool Prefix(Swordshroom __instance)
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Invalid comparison between Unknown and I4
			try
			{
				if ((UnityEngine.Object)(object)__instance == null)
				{
					return true;
				}
				if ((int)((Plant)__instance).thePlantType != 8002)
				{
					return true;
				}
				HammershroomBehaviour component = ((Component)(object)__instance).GetComponent<HammershroomBehaviour>();
				if (component == null)
				{
					return true;
				}
				component.ResolveAttack();
				return false;
			}
			catch (Exception ex)
			{
				Core.Log?.LogWarning("[重槌菇] Shoot1 前缀异常，放行原版：" + ex.Message);
				return true;
			}
		}
	}

	[HarmonyPatch(typeof(Plant), "Shootable")]
	internal static class PlantShootablePatch
	{
		[HarmonyPostfix]
		private static void Postfix(Plant __instance, ref bool __result)
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Invalid comparison between Unknown and I4
			try
			{
				if (__result && !((UnityEngine.Object)(object)__instance == null) && (int)__instance.thePlantType == 8002)
				{
					HammershroomBehaviour component = ((Component)(object)__instance).GetComponent<HammershroomBehaviour>();
					if (component != null && component.SuppressAutoAttack)
					{
						__result = false;
					}
				}
			}
			catch (Exception ex)
			{
				Core.Log?.LogWarning("[重槌菇] Shootable 后缀异常：" + ex.Message);
			}
		}
	}

	[HarmonyPatch(typeof(Mouse), "LeftClickWithNothing")]
	internal static class MouseLeftClickPatch
	{
		[HarmonyPrefix]
		private static bool Prefix(Mouse __instance)
		{
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Invalid comparison between Unknown and I4
			try
			{
				if ((UnityEngine.Object)(object)__instance == null)
				{
					return true;
				}
				List<Plant> list = Lawnf.Get1x1Plants(__instance.theMouseColumn, __instance.theMouseRow);
				if (list == null)
				{
					return true;
				}
				int count = list.Count;
				for (int i = 0; i < count; i++)
				{
					Plant val = list[i];
					if (!((UnityEngine.Object)(object)val == null) && (int)val.thePlantType == 8002)
					{
						HammershroomBehaviour component = ((Component)(object)val).GetComponent<HammershroomBehaviour>();
						if (!(component == null))
						{
							component.HandleClick();
							return false;
						}
					}
				}
			}
			catch (Exception ex)
			{
				Core.Log?.LogWarning("[重槌菇] 点击处理异常，放行原版：" + ex.Message);
			}
			return true;
		}
	}
}
