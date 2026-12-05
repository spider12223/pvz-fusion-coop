using Il2Cpp;
using MelonLoader;
using CustomizeLib.MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace SolarHypno.BepInEx;

[HarmonyPatch(typeof(Zombie), "PlayEatSound")]
public static class Zombie_Patch
{
	[HarmonyPrefix]
	public static bool Prefix(Zombie __instance)
	{
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		Plant val = default;
		if ((Object)(object)__instance != (Object)null && __instance.theAttackTarget != null && InterfaceExtensions.IsPlant(__instance.theAttackTarget, out val) && (Object)(object)val != (Object)null && val.thePlantType == SolarHypno.PlantID && val.attributeCount > 0)
		{
			Plant val2 = val;
			int attributeCount = val2.attributeCount;
			val2.attributeCount = attributeCount - 1;
			__instance.SetMindControl(0);
			if (((Object)val).name.Contains("Skin"))
			{
				UltimateJumpSun component = Object.Instantiate<GameObject>(SolarHypno.SmallSunSkin, ((Component)((Entity)val).axis).transform.position + new Vector3(0f, 0.5f, 0f), Quaternion.identity, ((Component)((Entity)val).board).transform).GetComponent<UltimateJumpSun>();
				component.damage = val.attackDamage;
			}
			else
			{
				UltimateJumpSun component2 = Object.Instantiate<GameObject>(SolarHypno.SmallSun, ((Component)((Entity)val).axis).transform.position + new Vector3(0f, 0.5f, 0f), Quaternion.identity, ((Component)((Entity)val).board).transform).GetComponent<UltimateJumpSun>();
				component2.damage = val.attackDamage;
			}
		}
		return true;
	}
}
