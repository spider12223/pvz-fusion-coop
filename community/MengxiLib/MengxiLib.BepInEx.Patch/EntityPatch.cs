using Il2Cpp;
using MelonLoader;
using Il2CppCore;
using HarmonyLib;
using UnityEngine;

namespace MengxiLib.MelonLoader.Patch;

[HarmonyPatch(typeof(Entity))]
public static class EntityPatch
{
	[HarmonyPatch("GetSpriteRenderers")]
	[HarmonyPrefix]
	public static bool PreGetSpriteRenderers(Entity __instance)
	{
		if (((Component)(object)__instance).TryGetComponent(out SaveMaterial _))
		{
			foreach (GameObject child in Il2CppCore.Lawnf.GetChilds(((Component)(object)__instance).transform))
			{
				if (child.TryGetComponent<SpriteRenderer>(out var component2) && child.name != "Shadow")
				{
					__instance.spriteRenderers.Add(component2);
				}
			}
			return false;
		}
		return true;
	}
}
