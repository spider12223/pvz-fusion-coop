using Il2Cpp;
using MelonLoader;
using CustomizeLib.MelonLoader;
using CustomizeLib.MelonLoader.ExtensionData.Basic;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;

namespace PuffUltimateGatling.BepInEx;

[HarmonyPatch(typeof(Bullet_superCherry), "HitZombie")]
public static class Bullet_superCherry_HitZombie_Patch
{
	[HarmonyPrefix]
	public static void Prefix(Bullet_superCherry __instance, ref Zombie zombie)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		if (ExtensionData.GetData((Component)(object)__instance, "PuffUltimateGatling_byPuff") == null)
		{
			return;
		}
		object data = ExtensionData.GetData((Component)(object)__instance, "PuffUltimateGatling_byPuff");
		if (!(data is bool) || !(bool)data || ((Bullet)__instance).theBulletType != (BulletType)PuffUltimateGatling.PlantID)
		{
			return;
		}
		if (zombie.isSmall)
		{
			((Bullet)__instance).Damage = ((Bullet)__instance).Damage * 2;
		}
		if (!Lawnf.TravelAdvanced(CoreTools.GetAdvBuffByString("火力全开")))
		{
			return;
		}
		Il2CppReferenceArray<Collider2D> val = Physics2D.OverlapCircleAll(((Vector2)(((Component)__instance).transform.position)), 1.5f, ((LayerMask)(((Entity)zombie).zombieLayer)));
		Zombie val2 = default;
		foreach (Collider2D item in (Il2CppArrayBase<Collider2D>)(object)val)
		{
			if (((Component)item).gameObject.TryGetComponent<Zombie>(out val2) && (Object)(object)val2 != (Object)null)
			{
				val2.BeSmall(0.7f);
			}
		}
	}
}
