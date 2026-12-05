using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;

namespace GalaxyUltimateSunflower.BepInEx;

[HarmonyPatch(typeof(UltimateSunflower), "Shoot")]
public static class UltimateSunflower_Shoot_Patch
{
	[HarmonyPostfix]
	public static void Postfix(UltimateSunflower __instance, int damage)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Invalid comparison between Unknown and I4
		if ((int)((Plant)__instance).thePlantType != Core.PlantID || !(((Plant)__instance).shoot != null) || !((Object)(object)((Entity)__instance).board != null))
		{
			return;
		}
		Vector3 position = ((Plant)__instance).shoot.position;
		Bullet val = null;
		float num = float.MaxValue;
		Il2CppArrayBase<Bullet> il2CppArrayBase = Object.FindObjectsOfType<Bullet>();
		if (il2CppArrayBase == null)
		{
			return;
		}
		foreach (Bullet item in il2CppArrayBase)
		{
			if ((Object)(object)item != null && ((Component)(object)item).gameObject != null && ((Component)(object)item).transform != null && (int)item.theBulletType == 165)
			{
				float num2 = Vector3.Distance(((Component)(object)item).transform.position, position);
				if (num2 < num && num2 < 1f)
				{
					num = num2;
					val = item;
				}
			}
		}
		if ((Object)(object)val != null && ((Component)(object)val).transform != null)
		{
			Vector3 position2 = ((Component)(object)val).transform.position;
			position2.y += 0.3f;
			((Component)(object)val).transform.position = position2;
			if (val.rb != null)
			{
				val.rb.position = position2;
			}
		}
	}
}
