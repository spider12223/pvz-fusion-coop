using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace MScardyShroom.BepInEx;

[HarmonyPatch(typeof(CreateZombie), "SetZombieWithMindControl")]
public class CreateZombie_SetZombieWithMindCtrl_Patch
{
	[HarmonyPostfix]
	public static void Postfix(ref Zombie __result)
	{
		if ((Object)(object)__result == (Object)null)
		{
			return;
		}
		foreach (MScardyShroom m in MScardyShroom.ms)
		{
			m.add = true;
		}
	}
}
