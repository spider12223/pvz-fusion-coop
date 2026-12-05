using Il2Cpp;
using MelonLoader;
using System.Reflection;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace IFVPotatoPumpkin.BepInEx;

[HarmonyPatch(typeof(MinerZombie), "OnTriggerStay2D")]
internal static class MinerZombieOnTriggerStay2DPatch
{
	[HarmonyPostfix]
	public static void Postfix(MinerZombie __instance, Collider2D collision)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Invalid comparison between Unknown and I4
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Invalid comparison between Unknown and I4
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Invalid comparison between Unknown and I4
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Invalid comparison between Unknown and I4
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
					try
					{
						FieldInfo field = typeof(MinerZombie).GetField("towards", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
						if (field != null)
						{
							field.SetValue(__instance, 1);
						}
						else
						{
							((Component)(object)__instance).transform.rotation = Quaternion.Euler(0f, 0f, 0f);
						}
					}
					catch
					{
					}
					try
					{
						if (__instance.audioSource != null)
						{
							__instance.audioSource.Pause();
						}
						__instance.audioSourcePlaying = false;
						return;
					}
					catch
					{
						return;
					}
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
					if (!((Object)(object)item != null) || (int)item.thePlantType != 1791)
					{
						continue;
					}
					try
					{
						__instance.Rise();
						try
						{
							FieldInfo field2 = typeof(MinerZombie).GetField("towards", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
							if (field2 != null)
							{
								field2.SetValue(__instance, 1);
							}
							else
							{
								((Component)(object)__instance).transform.rotation = Quaternion.Euler(0f, 0f, 0f);
							}
						}
						catch
						{
						}
						try
						{
							if (__instance.audioSource != null)
							{
								__instance.audioSource.Pause();
							}
							__instance.audioSourcePlaying = false;
							break;
						}
						catch
						{
							break;
						}
					}
					catch
					{
						break;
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
