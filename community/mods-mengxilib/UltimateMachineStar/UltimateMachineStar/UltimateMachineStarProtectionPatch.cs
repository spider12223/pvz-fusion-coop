using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace UltimateMachineStar;

[HarmonyPatch(typeof(Plant), "TakeDamage")]
public static class UltimateMachineStarProtectionPatch
{
	private static bool isProcessingProtection;

	[HarmonyPrefix]
	public static bool PreTakeDamage(Plant __instance, ref int damage)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Invalid comparison between Unknown and I4
		if (isProcessingProtection)
		{
			return true;
		}
		if (!Board.Instance.ObjectExist<UltimateMachineStar>())
		{
			return true;
		}
		if ((int)__instance.thePlantType == UltimateMachineStar.PlantID)
		{
			if (damage > 8000)
			{
				damage = 8000;
			}
			return true;
		}
		foreach (UltimateMachineStar componentsInChild in ((Component)(object)Board.Instance).gameObject.transform.GetComponentsInChildren<UltimateMachineStar>())
		{
			if (componentsInChild == null || (Object)(object)componentsInChild.plant == null)
			{
				continue;
			}
			int num = Mathf.Abs(((Plant)componentsInChild.plant).thePlantColumn - __instance.thePlantColumn);
			int num2 = Mathf.Abs(((Plant)componentsInChild.plant).thePlantRow - __instance.thePlantRow);
			if (num <= 1 && num2 <= 1)
			{
				isProcessingProtection = true;
				try
				{
					int damage2 = Mathf.Min(damage, 8000);
					((Plant)(object)componentsInChild.plant).TakeDamage(damage2);
					damage = 0;
				}
				finally
				{
					isProcessingProtection = false;
				}
				return false;
			}
		}
		return true;
	}
}
