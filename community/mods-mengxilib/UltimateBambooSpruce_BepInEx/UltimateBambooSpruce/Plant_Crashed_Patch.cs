using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace UltimateBambooSpruce;

[HarmonyPatch(typeof(Plant), "Crashed")]
public static class Plant_Crashed_Patch
{
	[HarmonyPrefix]
	public static bool Prefix(Plant __instance, ref Zombie zombie)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if ((Object)(object)__instance == null || (int)__instance.thePlantType != UltimateBambooSpruceComponent.PlantID)
		{
			return true;
		}
		if ((Object)(object)zombie != null)
		{
			try
			{
				zombie.KnockBack(2f, (Zombie.KnockBackReason)2);
				try
				{
					if (((Component)(object)zombie).transform != null && ((Entity)zombie).axis != null)
					{
						Vector3 position = ((Entity)zombie).axis.position;
						((Entity)zombie).axis.position = new Vector3(position.x + 0.5f, position.y, position.z);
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
		return false;
	}
}
