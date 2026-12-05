using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace IFVPotatoPumpkin.BepInEx;

[HarmonyPatch(typeof(Pickaxe_b), "OnTriggerStay2D")]
internal static class Pickaxe_bOnTriggerStay2DPatch
{
	[HarmonyPostfix]
	public static void Postfix(Pickaxe_b __instance, Collider2D collision)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Invalid comparison between Unknown and I4
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Invalid comparison between Unknown and I4
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Invalid comparison between Unknown and I4
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Invalid comparison between Unknown and I4
		try
		{
			if ((Object)(object)__instance == null || collision == null || (int)((Zombie)__instance).theStatus != 12)
			{
				return;
			}
			Plant component = collision.GetComponent<Plant>();
			if ((Object)(object)component == null || component.thePlantRow != ((Zombie)__instance).theZombieRow)
			{
				return;
			}
			if ((int)component.thePlantType == 1791)
			{
				try
				{
					__instance.Rise();
					return;
				}
				catch
				{
					return;
				}
			}
			PlantType thePlantType = component.thePlantType;
			if ((int)thePlantType != 911 && (int)thePlantType != 922)
			{
				return;
			}
			try
			{
				List<Plant> plants = MagnetSystem.GetPlants(component);
				if (plants == null)
				{
					return;
				}
				foreach (Plant item in plants)
				{
					if ((Object)(object)item != null && (int)item.thePlantType == 1791)
					{
						try
						{
							__instance.Rise();
							break;
						}
						catch
						{
							break;
						}
					}
				}
			}
			catch
			{
			}
		}
		catch
		{
		}
	}
}
