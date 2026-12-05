using Il2Cpp;
using MelonLoader;
using CustomizeLib.MelonLoader;
using Il2CppGameLevel.RogueShooting;
using HarmonyLib;

namespace UltimatePortalSpring.BepInEx;

[HarmonyPatch(typeof(ShootingManager))]
public static class ShootingManagerPatch
{
	[HarmonyPatch("Awake")]
	[HarmonyPostfix]
	public static void PostShootingManager(ShootingManager __instance)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		__instance.ExpertPlants.Add(((ID)(UltimatePortalSpring.PlantID)));
	}

	[HarmonyPatch("ShowBuff")]
	[HarmonyPrefix]
	public static void ShowBuff()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		if (Config.configs != null && !Config.configs.ContainsKey(((ID)(UltimatePortalSpring.PlantID))))
		{
			Config.configs.Add(((ID)(UltimatePortalSpring.PlantID)), (BaseConfig)(object)new UltimatePortalSpringConfig());
		}
	}
}
