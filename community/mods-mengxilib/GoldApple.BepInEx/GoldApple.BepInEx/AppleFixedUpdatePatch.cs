using Il2Cpp;
using MelonLoader;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace GoldApple.BepInEx;

[HarmonyPatch(typeof(Apple), "FixedUpdate")]
public static class AppleFixedUpdatePatch
{
	[HarmonyPrefix]
	public static bool Prefix(Apple __instance)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if ((int)((Plant)__instance).thePlantType != 4035)
		{
			return true;
		}
		try
		{
			MethodInfo method = typeof(Plant).GetMethod("FixedUpdate", BindingFlags.Instance | BindingFlags.NonPublic);
			if (method != null)
			{
				method.Invoke(__instance, null);
			}
			FieldInfo field = typeof(Apple).GetField("shield", BindingFlags.Instance | BindingFlags.NonPublic);
			if (field != null)
			{
				SpriteRenderer spriteRenderer = field.GetValue(__instance) as SpriteRenderer;
				if (spriteRenderer != null)
				{
					float a = Mathf.Clamp01((float)((Plant)__instance).attributeCount / 5000f);
					spriteRenderer.color = new Color(1f, 1f, 1f, a);
				}
			}
			return false;
		}
		catch
		{
			return true;
		}
	}
}
