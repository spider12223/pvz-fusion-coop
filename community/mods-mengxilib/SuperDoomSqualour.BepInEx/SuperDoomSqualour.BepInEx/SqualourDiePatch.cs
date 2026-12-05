using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using Il2CppSystem;
using MengxiLib.MelonLoader;
using Unity.VisualScripting;
using UnityEngine;

namespace SuperDoomSqualour.BepInEx;

[HarmonyPatch(typeof(Plant), "Die")]
public static class SqualourDiePatch
{
	[HarmonyPrefix]
	public static void PreDie(Plant __instance, Plant.DieReason reason)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		Squalour val = (Squalour)(object)((__instance is Squalour) ? __instance : null);
		if (val == null || (int)((Plant)val).thePlantType != 178)
		{
			return;
		}
		for (int num = Board.Instance.zombieArray.Count - 1; num >= 0; num--)
		{
			Zombie val2 = Board.Instance.zombieArray[num];
			if (val2 != null && !val2.isMindControlled)
			{
				if (Lawnf.TravelAdvanced((AdvBuff)SuperDoomSqualour.Buff))
				{
					if (val2 != null && !((UnityEngine.Object)(object)val2).IsDestroyed())
					{
						Board.Instance.boardAction.SetDoom(Mouse.Instance.GetColumnFromX(((UnityEngine.Object)(object)val2).GameObject().transform.position.x), val2.theZombieRow, false, default(Vector2), 1, DoomCompat.Effects(false, null), true, (PlantType)(-1), (ParticleType)(25));
						val2.Die(2);
					}
				}
				else
				{
					if (val2 != null && !((UnityEngine.Object)(object)val2).IsDestroyed())
					{
						val2.TakeDamage((DamageType)10, 3600, (PlantType)(-1));
					}
					if (val2 != null && !((UnityEngine.Object)(object)val2).IsDestroyed())
					{
						val2.isDoom = true;
						val2.doomWithPit = false;
						val2.UpdateColor((Zombie.ZombieColor)4);
					}
				}
			}
		}
		Board.Instance.boardAction.SetDoom(__instance.thePlantColumn, __instance.thePlantRow, false, default(Vector2), 0, DoomCompat.Effects(false, null), true, (PlantType)(-1), (ParticleType)(25));
	}
}
