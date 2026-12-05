using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;

namespace GarlicBoom.BepInEx;

[HarmonyPatch(typeof(CherryBomb), "Bomb")]
public static class CherryBombGarlicBoomPatch
{
	[HarmonyPrefix]
	public static void Prefix(CherryBomb __instance)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if ((Object)(object)__instance == null || (int)((Plant)__instance).thePlantType != 5136)
		{
			return;
		}
		Vector3 position = ((Component)(object)__instance).transform.position;
		Il2CppReferenceArray<Collider2D> il2CppReferenceArray = Physics2D.OverlapCircleAll(new Vector2(position.x, position.y + 0.8f), 3f);
		int thePlantRow = ((Plant)__instance).thePlantRow;
		foreach (Collider2D item in il2CppReferenceArray)
		{
			if (item == null || !item.TryGetComponent<Zombie>(out var component) || (Object)(object)component == null)
			{
				continue;
			}
			int theZombieRow = component.theZombieRow;
			if (theZombieRow != thePlantRow && theZombieRow != thePlantRow + 1 && theZombieRow != thePlantRow - 1)
			{
				continue;
			}
			try
			{
				for (int i = 0; i < 9; i++)
				{
					component.AddPoisonLevel();
				}
				component.Garliced(false, false);
			}
			catch
			{
			}
		}
	}
}
