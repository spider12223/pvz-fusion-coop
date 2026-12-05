using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace IFVPotatoPumpkin.BepInEx;

[HarmonyPatch]
internal static class ZombieOnTriggerStay2DPatch
{
	private static bool Prepare()
	{
		return false;
	}

	[HarmonyPostfix]
	public static void Postfix(Zombie __instance, Collider2D collision)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Invalid comparison between Unknown and I4
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Invalid comparison between Unknown and I4
		try
		{
			if ((Object)(object)__instance == null || collision == null || __instance is Pickaxe_b || __instance is MinerZombie || (!(__instance is Pickaxe_a) && !(__instance is PickaxeZombie) && !(__instance is HypnoJalapenoPickaxeZombie)) || (int)__instance.theStatus != 12)
			{
				return;
			}
			Plant component = collision.GetComponent<Plant>();
			if ((Object)(object)component == null || component.thePlantRow != __instance.theZombieRow || (int)component.thePlantType != 1791)
			{
				return;
			}
			try
			{
				HypnoJalapenoPickaxeZombie val = (HypnoJalapenoPickaxeZombie)(object)((__instance is HypnoJalapenoPickaxeZombie) ? __instance : null);
				if ((Object)(object)val != null)
				{
					((Pickaxe_b)val).Rise();
				}
				else
				{
					if (!(__instance is Pickaxe_a) && !(__instance is PickaxeZombie))
					{
						return;
					}
					__instance.ChangeStatus((ZombieStatus)13);
					try
					{
						if (((Entity)__instance).anim != null)
						{
							((Entity)__instance).anim.SetTrigger("Rise");
						}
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
		catch
		{
		}
	}
}
