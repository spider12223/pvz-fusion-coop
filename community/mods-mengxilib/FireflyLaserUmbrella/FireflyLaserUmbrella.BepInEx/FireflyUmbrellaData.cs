using Il2Cpp;
using MelonLoader;
using System.Collections.Generic;

namespace FireflyLaserUmbrella.BepInEx;

public static class FireflyUmbrellaData
{
	public static Dictionary<Umbrellaleaf, float> LastAutoBlockTime = new Dictionary<Umbrellaleaf, float>();

	public static float AutoBlockCooldown = 0.5f;

	public static Dictionary<Plant, float> LastRandomRedHeatTime = new Dictionary<Plant, float>();

	public static float RandomRedHeatCooldown = 1f;

	public static Dictionary<Plant, float> LastHealTime = new Dictionary<Plant, float>();

	public static float HealCooldown = 1f;
}
