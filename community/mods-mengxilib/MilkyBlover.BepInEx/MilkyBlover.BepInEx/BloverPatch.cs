using Il2Cpp;
using MelonLoader;
using BepInEx.Unity.IL2CPP.Utils;
using HarmonyLib;
using UnityEngine;

namespace MilkyBlover.BepInEx;

[HarmonyPatch(typeof(Blover), "AnimBlow")]
public static class BloverPatch
{
	public static void Postfix(Blover __instance)
	{
		if (((Component)(object)__instance).gameObject.TryGetComponent<MilkyBlover>(out var component) && Lawnf.TravelAdvanced((AdvBuff)45))
		{
			MonoBehaviourExtensions.StartCoroutine((MonoBehaviour)(object)__instance, component.CreateStar());
		}
	}
}
