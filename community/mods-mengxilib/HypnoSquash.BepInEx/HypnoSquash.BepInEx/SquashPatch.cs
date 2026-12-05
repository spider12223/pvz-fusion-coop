using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace HypnoSquash.BepInEx;

[HarmonyPatch(typeof(Squash), "AttackZombie")]
public static class SquashPatch
{
	public static bool Prefix(Squash __instance)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		if ((int)((Plant)__instance).thePlantType == 5302)
		{
			foreach (Collider2D item in Physics2D.OverlapBoxAll(((Component)(object)__instance).transform.position, new Vector2(1f, 1f), 0f))
			{
				if ((object)item != null && item.gameObject.TryGetComponent<Zombie>(out var component) && !TypeMgr.IsAirZombie(component.theZombieType) && component.theZombieRow == ((Plant)__instance).thePlantRow)
				{
					component.SetMindControl(0);
					if (!component.isMindControlled)
					{
						component.TakeDamage(DmgType.Squash, 1800, (PlantType)(-1));
					}
				}
			}
			GameAPP.PlaySound(74, 0.5f, 1f);
			ScreenShake.shakeDuration = 0.05f;
			return false;
		}
		return true;
	}
}
