using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace SuperMachineObsidianJalapeno.BepInEx;

[HarmonyPatch(typeof(Plant), "Recover")]
public static class PlantRecoverPatch
{
	[HarmonyPrefix]
	public static bool Prefix(Plant __instance, ref float health, DamageType damageType, bool particle)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Invalid comparison between Unknown and I4
		try
		{
			if ((Object)(object)__instance == null || __instance.isCrashed || (int)__instance.thePlantType != 5120)
			{
				return true;
			}
			int num = Mathf.RoundToInt(health);
			if (num <= 0)
			{
				return false;
			}
			long num2 = (long)__instance.thePlantHealth + (long)num;
			if (num2 > int.MaxValue)
			{
				num2 = 2147483647L;
			}
			__instance.thePlantHealth = (int)num2;
			__instance.UpdateText();
			return false;
		}
		catch
		{
			return true;
		}
	}
}
