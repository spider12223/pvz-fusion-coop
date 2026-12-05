using UltimateSpring = Il2Cpp.UltimateSpring;
using Il2Cpp;
using MelonLoader;
using CustomizeLib.MelonLoader;
using Il2CppGameLevel.RogueShooting;
using HarmonyLib;
using UnityEngine;

namespace UltimatePortalSpring.BepInEx;

[HarmonyPatch(typeof(UltimateSpring))]
public static class UltimateSpringPatch
{
	[HarmonyPatch("OnClicked")]
	[HarmonyPrefix]
	public static bool PreOnlicked(UltimateSpring __instance, ref Mouse mouse, ref bool __result)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if (((Plant)__instance).thePlantType == ((ID)(UltimatePortalSpring.PlantID)))
		{
			if ((int)((Plant)__instance).theStatus != 17)
			{
				__result = false;
				return false;
			}
			mouse.cannonPlant = (Plant)(object)__instance;
			mouse.theItemOnMouse = Object.Instantiate<GameObject>(UltimatePortalSpring.target, ((Vector2)(mouse.MousePosition)), Quaternion.identity, ((Component)((Entity)__instance).board).transform);
			((Object)mouse.theItemOnMouse).name = "target_portal";
			__result = true;
			return false;
		}
		return true;
	}

	[HarmonyPatch("TimerUpdate")]
	[HarmonyPrefix]
	public static bool PreTimerUpdate(UltimateSpring __instance)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		if (((Plant)__instance).thePlantType == ((ID)(UltimatePortalSpring.PlantID)) && ((Entity)__instance).board.boardTag.rogueShooting)
		{
			float num = 1f;
			Plant val = default;
			if (ShootingManager.Instance.TryGetPlant(((ID)(UltimatePortalSpring.PlantID)), out val) && (Object)(object)val != (Object)null)
			{
				num += val.attributeFloat * 0.4f;
			}
			((MelonFume)__instance).timer = Mathf.Min(((MelonFume)__instance).timer + Time.deltaTime * num, 30f * num);
			if (((MelonFume)__instance).timer >= 30f * num)
			{
				float boxXFromColumn = Mouse.Instance.GetBoxXFromColumn(7);
				float boxYFromRow = Mouse.Instance.GetBoxYFromRow(2);
				((Plant)__instance).cannonTarget = new Vector3(boxXFromColumn, boxYFromRow);
				((Entity)__instance).anim.SetTrigger("shoot2");
			}
			return false;
		}
		return true;
	}
}
