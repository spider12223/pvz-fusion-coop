using Il2Cpp;
using MelonLoader;
using HarmonyLib;

namespace SuperDoomSqualour.BepInEx;

[HarmonyPatch(typeof(Squalour), "LourDie")]
public static class SqualourPatch
{
	public static bool Prefix(Squalour __instance)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if ((int)((Plant)__instance).thePlantType == 164)
		{
			((Plant)__instance).Die((Plant.DieReason)0);
			return false;
		}
		return true;
	}
}
