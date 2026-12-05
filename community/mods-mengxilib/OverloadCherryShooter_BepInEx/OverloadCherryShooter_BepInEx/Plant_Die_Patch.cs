using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using Il2CppSystem;
using UnityEngine;

namespace OverloadCherryShooter_BepInEx;

[HarmonyPatch(typeof(Plant), "Die")]
public class Plant_Die_Patch
{
	private static bool Prefix(Plant __instance, Plant.DieReason reason)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		if ((int)__instance.thePlantType == OverloadCherryShooter.PlantID)
		{
			if ((int)reason == 2 || (int)reason == 3)
			{
				return true;
			}
			Board.Instance.boardAction.CreateCherryExplode(new Vector2(((Component)(object)__instance).transform.position.x, ((Component)(object)__instance).transform.position.y), __instance.thePlantRow, (CherryBombType)0, 200, (PlantType)(-1), (Action<Zombie>)null, true);
			Vector2 vector = new Vector3(__instance.startPos.x, __instance.startPos.y);
			foreach (Collider2D item in Physics2D.OverlapAreaAll(vector - new Vector2(1.5f, 1.5f), vector + new Vector2(1.5f, 1.5f)))
			{
				if (item != null && item.gameObject.TryGetComponent<Zombie>(out var component) && !component.isMindControlled)
				{
					component.SetJalaed();
				}
			}
		}
		return true;
	}
}
