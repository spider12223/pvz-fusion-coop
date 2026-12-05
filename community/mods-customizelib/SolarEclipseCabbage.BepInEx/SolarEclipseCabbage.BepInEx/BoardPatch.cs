using Il2Cpp;
using MelonLoader;
using CustomizeLib.MelonLoader;
using CustomizeLib.MelonLoader.ExtensionData.Basic;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace SolarEclipseCabbage.BepInEx;

[HarmonyPatch(typeof(Board), "Update")]
public static class BoardPatch
{
	[HarmonyPostfix]
	public static void Postfix(Board __instance)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Invalid comparison between Unknown and I4
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)__instance == (Object)null)
		{
			return;
		}
		if (ExtensionData.GetData((Component)(object)__instance, "SolarEclipse_superTime") == null)
		{
			ExtensionData.SetData((Component)(object)__instance, "SolarEclipse_superTime", (object)__instance.solarMaxTime);
			return;
		}
		if ((int)GameAPP.theGameStatus == 0)
		{
			ExtensionData.SetData((Component)(object)__instance, "SolarEclipse_superTime", (object)(ExtensionData.GetData<float>((Component)(object)__instance, "SolarEclipse_superTime") - Time.deltaTime));
		}
		if (!(ExtensionData.GetData<float>((Component)(object)__instance, "SolarEclipse_superTime") <= 0f))
		{
			return;
		}
		if ((Object)(object)SolarEclipse.Instance == (Object)null)
		{
			var enumerator = __instance.boardEntity.plants.GetEnumerator();
			SolarEclipseCabbage solarEclipseCabbage = default;
			while (enumerator.MoveNext())
			{
				Plant current = enumerator.Current;
				if (!((Object)(object)current == (Object)null) && current.thePlantType == SolarEclipseCabbage.PlantID && ((Component)current).TryGetComponent<SolarEclipseCabbage>(out solarEclipseCabbage) && (Object)(object)solarEclipseCabbage != (Object)null)
				{
					solarEclipseCabbage.byTimer = true;
					((Entity)current).anim.SetTrigger("super");
				}
			}
		}
		else if (GameExtensions.ObjectExist<SolarEclipseCabbage>(__instance))
		{
			SolarEclipse.Instance.deathTime += 15f;
		}
		ExtensionData.SetData((Component)(object)__instance, "SolarEclipse_superTime", (object)__instance.solarMaxTime);
	}
}
