using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using UnityEngine;

namespace CherryTallNut;

[HarmonyPatch(typeof(BombCherry), "Explode", new Type[] { typeof(IDamageMaker) })]
public class BombCherry_Explode_Patch
{
	public static bool IsHealingFromBombExplode;

	[HarmonyPostfix]
	public static void Postfix(BombCherry __instance, IDamageMaker damageMaker)
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Invalid comparison between Unknown and I4
		try
		{
			if (__instance == null || (UnityEngine.Object)(object)Mouse.Instance == null)
			{
				return;
			}
			int columnFromX = Mouse.Instance.GetColumnFromX(__instance.bombPosition.x);
			int bombRow = __instance.bombRow;
			List<Plant> list = Lawnf.Get3x3Plants(columnFromX, bombRow).ToArray().ToList();
			if (list == null || list.Count == 0)
			{
				return;
			}
			IsHealingFromBombExplode = true;
			try
			{
				foreach (Plant item in list)
				{
					if ((UnityEngine.Object)(object)item != null && (int)item.thePlantType == CherryTallNut.PlantID)
					{
						item.Recover(1000f, (DamageType)0, true, false);
					}
				}
			}
			finally
			{
				IsHealingFromBombExplode = false;
			}
		}
		catch
		{
		}
	}
}
