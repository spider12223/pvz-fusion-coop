using Il2Cpp;
using MelonLoader;
using System;
using UnityEngine;

namespace WildUltimateChomper.BepInEx;

public static class PlantHealthCapPatch
{
	public static void Postfix(Plant __instance)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		try
		{
			if (!((UnityEngine.Object)(object)__instance == null) && (int)__instance.thePlantType == 5187 && __instance.thePlantMaxHealth == 40000)
			{
				_ = __instance.thePlantHealth;
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[巨型樱桃战神] PlantHealthCapPatch 错误: " + ex.Message);
		}
	}
}
