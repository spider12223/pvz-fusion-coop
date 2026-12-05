using Il2Cpp;
using MelonLoader;
using CustomizeLib.MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace ZombieImitater.BepInEx;

[HarmonyPatch(typeof(CreatePlant), "SetPlant")]
public static class CreatePlantPatch
{
	[HarmonyPrefix]
	public static void Prefix(ref PlantType theSeedType)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between I4 and Unknown
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected I4, but got Unknown
		if ((int)theSeedType == (int)((ID)(ZombieImitater.PlantID)) && Random.Range(0, 2) == 0)
		{
			theSeedType = (PlantType)(int)((ID)(ZombieImitater.PlantIDRed));
		}
	}
}
