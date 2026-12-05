using Il2Cpp;
using MelonLoader;
using System.Linq;
using CustomizeLib.MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace ZombieImitater.BepInEx;

[HarmonyPatch(typeof(ZombieBoss))]
public static class ZombieBossStartPatch
{
	[HarmonyPatch("Start")]
	[HarmonyPostfix]
	public static void Postfix(ZombieBoss __instance)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		Vector3 position = ((Component)((Entity)__instance).axis).transform.position;
		position.y -= (float)Il2CppExtensions.ToSystemList<Zombie>(Lawnf.GetAllZombies(false)).Where((Zombie z) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Invalid comparison between Unknown and I4
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Invalid comparison between Unknown and I4
			return (int)z.theZombieType == 44 || (int)z.theZombieType == 46;
		}).ToList()
			.Count * 0.4f;
		((Zombie)__instance).healthText.transform.position = position;
	}
}
