using Il2Cpp;
using MelonLoader;
using HarmonyLib;

namespace HypnoDoomGatling.BepInEx;

[HarmonyPatch(typeof(BoardAction), "SetDoom")]
public static class Board_SetDoom_NoPit_ForHypnoDoom_Patch
{
	public static void Prefix(object[] __args)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Invalid comparison between Unknown and I4
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Invalid comparison between Unknown and I4
		try
		{
			if (__args == null || __args.Length < 3)
			{
				return;
			}
			bool flag = false;
			for (int i = 0; i < __args.Length; i++)
			{
				if (__args[i] is PlantType val && ((int)val == 928 || (int)val == HypnoDoomGatling.PlantID))
				{
					flag = true;
					break;
				}
			}
			if (flag && __args[2] is bool)
			{
				__args[2] = false;
			}
		}
		catch
		{
		}
	}
}
