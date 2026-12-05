using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using Il2CppSystem;
using UnityEngine;

namespace MengxiLib.MelonLoader.Patch;

[HarmonyPatch(typeof(BoardAction))]
public static class BoardActionPatch
{
	[HarmonyPatch("CreateCherryExplode")]
	[HarmonyPrefix]
	public static bool PreCreateCherryExplode(Board __instance, ref Vector2 v, ref int theRow, ref CherryBombType bombType, ref int damage, ref PlantType fromType, ref Action<Zombie> action, ref bool immediately, ref BombCherry __result)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected Obj, but got Unknown
		if (CustomCore.CustomCherrys.ContainsKey(bombType) && (UnityEngine.Object)(object)__instance != null)
		{
			ParticleBridge.Spawn((ParticleType)(int)(CustomCore.CustomCherryStartID + (int)bombType), (Vector3)v, 11, true);
			ScreenShake.TriggerShake(0.15f);
			GameAPP.PlaySound(40, 0.5f, 1f);
			BombCherry val = new BombCherry();
			val.board = __instance;
			val.damageToZombie = damage;
			val.bombRow = theRow;
			val.bombType = bombType;
			val.zombieAction = action;
			val.bombPosition = v;
			val.fromType = fromType;
			val.targetPlant = null;
			if (immediately)
			{
				val.Explode(CustomDamageMaker.DamageMaker);
			}
			__result = val;
			return false;
		}
		return true;
	}
}
