using Il2Cpp;
using MelonLoader;
using System.Reflection;
using HarmonyLib;

namespace ReincarnateApple.BepInEx;

[HarmonyPatch(typeof(Apple), "FixedUpdate")]
public static class Apple_FixedUpdate_ReincarnateApple_Patch
{
	[HarmonyPrefix]
	public static bool Prefix(Apple __instance)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if ((int)((Plant)__instance).thePlantType != 5107)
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
			return false;
		}
		catch
		{
			return true;
		}
	}
}
