using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using Il2CppSystem;
using MengxiLib.MelonLoader;
using Unity.VisualScripting;
using UnityEngine;

namespace IceDoomCherryJalapeno.BepInEx;

[HarmonyPatch(typeof(CherryJalapeno), "OnTriggerStay2D")]
public static class CherryJalapenoPatch
{
	public static bool Prefix(CherryJalapeno __instance, ref Collider2D collision)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if ((int)((Plant)__instance).thePlantType == 177 && ((UnityEngine.Object)(object)__instance).GameObject().TryGetComponent<IceDoomCherryJalapeno>(out var component) && (object)component != null && collision.gameObject.TryGetComponent<Zombie>(out var component2) && component2 != null && !((UnityEngine.Object)(object)component2).IsDestroyed() && component2.theZombieRow == ((Plant)__instance).thePlantRow)
		{
			component2.TakeDamage(DmgType.Normal, ((Plant)__instance).attackDamage, (PlantType)(-1));
			global::MengxiLib.MelonLoader.ParticleBridge.SpawnLegacy(203, ((Component)(object)__instance).transform.position, ((Plant)__instance).thePlantRow, true);
			GameAPP.PlaySound(40, 0.2f, 1f);
			component2.KnockBack(0.5f, (Zombie.KnockBackReason)2);
			component2.SetFreeze(10f, 0);
			if (!component.ZombiesHash.Contains(((Il2CppSystem.Object)(object)component2).GetHashCode()))
			{
				component.ZombiesHash.Add(((Il2CppSystem.Object)(object)component2).GetHashCode());
			}
			if (component.ZombiesHash.Count % 5 == 0)
			{
				Board.Instance.boardAction.SetDoom(Mouse.Instance.GetColumnFromX(((Component)(object)__instance).transform.position.x), ((Plant)__instance).thePlantRow, false, default(Vector2), 1800, DoomCompat.Effects(true, null), true, (PlantType)(-1), (ParticleType)(25));
			}
			return false;
		}
		return true;
	}
}
