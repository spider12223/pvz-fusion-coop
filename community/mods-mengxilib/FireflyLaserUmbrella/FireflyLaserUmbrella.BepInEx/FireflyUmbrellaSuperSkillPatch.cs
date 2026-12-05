using Il2Cpp;
using MelonLoader;
using System.Reflection;
using HarmonyLib;

namespace FireflyLaserUmbrella.BepInEx;

[HarmonyPatch(typeof(Plant), "SuperSkill")]
public static class FireflyUmbrellaSuperSkillPatch
{
	public static bool Prefix(Plant __instance, ref bool __result)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if ((int)__instance.thePlantType != 573)
		{
			return true;
		}
		__result = true;
		return false;
	}

	public static void Postfix(Plant __instance, ref bool __result)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if ((int)__instance.thePlantType != 573)
		{
			return;
		}
		try
		{
			FieldInfo field = typeof(Plant).GetField("flashCountDown", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (field != null)
			{
				try
				{
					field.SetValue(__instance, 0f);
					return;
				}
				catch
				{
					return;
				}
			}
		}
		catch
		{
		}
	}
}
