using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace SuperMachineTallNut.BepInEx;

[HarmonyPatch(typeof(Bucket), "Die")]
public static class BucketDiePatch
{
	[HarmonyPrefix]
	public static void Prefix(Bucket __instance)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)Board.Instance == null || Lawnf.GetAllPlants() == null)
			{
				return;
			}
			List<Plant> list = new List<Plant>();
			int num = 0;
			for (int i = 0; i < Lawnf.GetAllPlants().Count; i++)
			{
				Plant val = Lawnf.GetAllPlants()[i];
				if ((UnityEngine.Object)(object)val != null && !val.isCrashed && val.thePlantHealth > 0 && (int)val.thePlantType == 5191)
				{
					num++;
					list.Add(val);
				}
			}
			if (num <= 0 || list.Count <= 0)
			{
				return;
			}
			int num2 = 8000 / num;
			foreach (Plant item in list)
			{
				if ((UnityEngine.Object)(object)item != null && !item.isCrashed && item.thePlantHealth > 0)
				{
					item.Recover((float)num2, (DamageType)0, false, false);
					item.UpdateText();
					SuperMachineTallNutComponent component = ((Component)(object)item).GetComponent<SuperMachineTallNutComponent>();
					if (component != null)
					{
						component.UpdateSpriteBasedOnHealth(item.thePlantHealth);
					}
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[SuperMachineTallNut] BucketDiePatch错误: " + ex.Message);
		}
	}
}
