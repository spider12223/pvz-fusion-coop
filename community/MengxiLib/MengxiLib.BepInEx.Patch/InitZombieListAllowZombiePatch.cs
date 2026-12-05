using Il2Cpp;
using MelonLoader;
using HarmonyLib;

namespace MengxiLib.MelonLoader.Patch;

[HarmonyPatch(typeof(InitZombieList))]
public static class InitZombieListAllowZombiePatch
{
	[HarmonyPatch("PickZombie")]
	[HarmonyPrefix]
	public static void PrePickZombie()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if (!Utils.IsCustomLevel(out var levelData))
		{
			return;
		}
		foreach (ZombieType item in levelData.ZombieList())
		{
			InitZombieList.zombieToSpawns.Add(item);
		}
	}
}
