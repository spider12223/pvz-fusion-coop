using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace IFVPotatoPumpkin.BepInEx;

[HarmonyPatch(typeof(Plant), "TakeDamage")]
internal static class PlantTakeDamageMagnetReductionPatch
{
	[HarmonyPrefix]
	public static void Prefix(Plant __instance, ref int damage)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Invalid comparison between Unknown and I4
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Invalid comparison between Unknown and I4
		try
		{
			if ((Object)(object)__instance == null)
			{
				return;
			}
			int num = 0;
			PlantType thePlantType;
			try
			{
				thePlantType = __instance.thePlantType;
			}
			catch
			{
				return;
			}
			if ((int)thePlantType == 1791)
			{
				try
				{
					num = __instance.magnetCount;
				}
				catch
				{
					return;
				}
			}
			else
			{
				try
				{
					List<Plant> allPlants = Lawnf.GetAllPlants();
					if (allPlants == null)
					{
						return;
					}
					List<Plant>.Enumerator enumerator = allPlants.GetEnumerator();
					while (true)
					{
						if (!enumerator.MoveNext())
						{
							return;
						}
						Plant current = enumerator.Current;
						if ((Object)(object)current == null || current.isCrashed || (int)current.thePlantType != 1791)
						{
							continue;
						}
						List<Plant> plants = MagnetSystem.GetPlants(current);
						if (plants == null)
						{
							continue;
						}
						foreach (Plant item in plants)
						{
							if ((Object)(object)item == (Object)(object)__instance)
							{
								try
								{
									num = current.magnetCount;
								}
								catch
								{
									return;
								}
								goto end_IL_00b4;
							}
						}
						continue;
						end_IL_00b4:
						break;
					}
				}
				catch
				{
					return;
				}
			}
			int num2 = Mathf.Min(90, num * 10);
			if (num2 > 0)
			{
				float num3 = 1f - (float)num2 / 100f;
				damage = Mathf.Max(1, (int)((float)damage * num3));
			}
		}
		catch
		{
		}
	}
}
