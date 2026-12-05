using Object = UnityEngine.Object;
using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using Unity.VisualScripting;
using UnityEngine;

namespace UltimateWinterMelonBepInEx;

[HarmonyPatch(typeof(Zombie), "Start")]
public class Zombie_Start
{
	[HarmonyPostfix]
	public static void Postfix(Zombie __instance)
	{
		try
		{
			ZombieIceExtension zombieIceExtension = null;
			if ((Object)(object)__instance != (Object)null)
			{
				zombieIceExtension = ComponentHolderProtocol.AddComponent<ZombieIceExtension>((Object)(object)__instance);
			}
			if ((Object)(object)zombieIceExtension != (Object)null)
			{
				zombieIceExtension.parent = __instance;
			}
		}
		catch (Exception)
		{
		}
	}
}
