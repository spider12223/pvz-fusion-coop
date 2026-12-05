using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using MengxiLib.MelonLoader.ExtensionData.Unity;
using MengxiLib.MelonLoader.LibTools;
using UnityEngine;

namespace MengxiLib.MelonLoader.Extra.ZombieExtra;

[HarmonyPatch(typeof(Zombie))]
public static class ZombieColorPatch
{
	[HarmonyPatch("UpdateColor")]
	[HarmonyPrefix]
	public static bool PreUpdateColor(Zombie __instance, ref Zombie.ZombieColor zombieColor)
	{
		__instance.colorsBuffers.Clear();
		foreach (Color currentColor2 in ((Component)(object)__instance).GetData<ZombieColorData>(Strings.ZombieColorData).val.GetCurrentColors())
		{
			__instance.colorsBuffers.Add(currentColor2);
		}
		Color color;
		if ((int)zombieColor != 0)
		{
			color = __instance.GetColor(zombieColor);
		}
		else
		{
			if (((Entity)__instance).HasBuff((EffectType)1))
			{
				__instance.colorsBuffers.Add(__instance.GetColor((Zombie.ZombieColor)3));
			}
			if (((Entity)__instance).HasBuff((EffectType)3))
			{
				__instance.colorsBuffers.Add(__instance.GetColor((Zombie.ZombieColor)7));
			}
			if (((Entity)__instance).HasBuff((EffectType)0) || ((Entity)__instance).HasBuff((EffectType)2))
			{
				__instance.colorsBuffers.Add(__instance.GetColor((Zombie.ZombieColor)1));
			}
			if (((Entity)__instance).HasBuff((EffectType)4))
			{
				__instance.colorsBuffers.Add(__instance.GetColor((Zombie.ZombieColor)5));
			}
			if (__instance.isGold)
			{
				__instance.colorsBuffers.Add(__instance.GetColor((Zombie.ZombieColor)9));
			}
			if (__instance.isDoom || __instance.garlicDoom)
			{
				__instance.colorsBuffers.Add(__instance.GetColor((Zombie.ZombieColor)4));
			}
			if (__instance.isMindControlled)
			{
				__instance.colorsBuffers.Add(__instance.GetColor((Zombie.ZombieColor)2));
			}
			color = __instance.GetMixColor(__instance.colorsBuffers);
		}
		Color currentColor = __instance.currentColor;
		float num = currentColor.r - color.r;
		float num2 = currentColor.g - color.g;
		float num3 = currentColor.b - color.b;
		float num4 = currentColor.a - color.a;
		if (num * num + num2 * num2 + num3 * num3 + num4 * num4 < 1E-10f)
		{
			return false;
		}
		for (int i = 0; i < ((Entity)__instance).spriteRenderers.Count; i++)
		{
			SpriteRenderer spriteRenderer = ((Entity)__instance).spriteRenderers[i];
			if (spriteRenderer != null)
			{
				spriteRenderer.color = color;
			}
		}
		__instance.currentColor = color;
		return false;
	}
}
