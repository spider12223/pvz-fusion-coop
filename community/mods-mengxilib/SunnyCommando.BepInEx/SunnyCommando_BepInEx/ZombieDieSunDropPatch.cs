using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace SunnyCommando_BepInEx;

[HarmonyPatch(typeof(Zombie), "Die")]
internal static class ZombieDieSunDropPatch
{
	[HarmonyPostfix]
	private static void Postfix(Zombie __instance)
	{
		if ((Object)(object)__instance == null)
		{
			return;
		}
		SunnyCommandoSunStack component = ((Component)(object)__instance).GetComponent<SunnyCommandoSunStack>();
		if (component == null || component.Stacks <= 0)
		{
			return;
		}
		int num = component.Stacks / 5;
		component.ClearStacks();
		if (num > 0)
		{
			Vector3 vector = ((Component)(object)__instance).transform.position + new Vector3(0f, 1.2f, 0f);
			for (int i = 0; i < num; i++)
			{
				Vector3 vector2 = new Vector3(Random.Range(-0.5f, 0.5f), Random.Range(0f, 0.5f), 0f);
				SunDropUtility.DropSmallSun(vector + vector2, __instance.theZombieRow);
			}
		}
	}
}
