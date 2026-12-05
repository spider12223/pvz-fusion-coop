using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using UnityEngine;

namespace WinterMelonPuff.BepInEx;

[HarmonyPatch]
public static class Patches
{
	[HarmonyPatch(typeof(Plant), "Awake")]
	public static class Plant_Awake_Patch
	{
		[HarmonyPostfix]
		public static void Postfix(Plant __instance)
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Invalid comparison between Unknown and I4
			try
			{
				if (!((UnityEngine.Object)(object)__instance == null) && (int)__instance.thePlantType == 5112)
				{
					__instance.isShort = true;
				}
			}
			catch
			{
			}
		}
	}

	[HarmonyPatch(typeof(MelonPuff), "GetBulletType")]
	public static class MelonPuff_GetBulletType_Patch
	{
		[HarmonyPostfix]
		public static void Postfix(MelonPuff __instance, ref BulletType __result)
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Invalid comparison between Unknown and I4
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Expected I4, but got Unknown
			if (!((UnityEngine.Object)(object)__instance == null) && (int)((Plant)__instance).thePlantType == 5112)
			{
				__result = (BulletType)(int)Core.BulletID;
			}
		}
	}

	[HarmonyPatch(typeof(Bullet_melon_small), "HitZombie", new Type[] { typeof(Zombie) })]
	public static class BulletMelonSmall_HitZombie_Patch
	{
		[HarmonyPostfix]
		public static void Postfix(Bullet_melon_small __instance, Zombie zombie)
		{
			try
			{
				if (!IsOurBullet((Bullet)(object)__instance) || (UnityEngine.Object)(object)zombie == null)
				{
					return;
				}
				try
				{
					zombie.SetCold(3f, 1, false);
				}
				catch
				{
				}
				try
				{
					zombie.AddfreezeLevel(50, 0);
				}
				catch
				{
				}
				try
				{
					if (((Component)(object)__instance).transform != null)
					{
						Vector3 position = ((Component)(object)__instance).transform.position;
						global::MengxiLib.MelonLoader.ParticleBridge.SpawnLegacy(56, position, zombie.theZombieRow, true);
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

	[HarmonyPatch(typeof(Bullet_melon), "AttackOtherZombie", new Type[]
	{
		typeof(Zombie),
		typeof(MelonSputterType)
	})]
	public static class BulletMelon_AttackOtherZombie_Patch
	{
		[HarmonyPostfix]
		public static void Postfix(Bullet_melon __instance, Zombie targetZombie, MelonSputterType damageType)
		{
			try
			{
				if (IsOurBullet((Bullet)(object)__instance) && !((UnityEngine.Object)(object)targetZombie == null) && !targetZombie.isMindControlled && targetZombie.theHealth > 0)
				{
					try
					{
						targetZombie.SetCold(3f, 1, false);
					}
					catch
					{
					}
					try
					{
						targetZombie.AddfreezeLevel(5, 0);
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
	}

	[HarmonyPatch(typeof(Bullet_melon_small), "HitLand")]
	public static class BulletMelonSmall_HitLand_Patch
	{
		[HarmonyPostfix]
		public static void Postfix(Bullet_melon_small __instance)
		{
			try
			{
				if (IsOurBullet((Bullet)(object)__instance) && !(((Component)(object)__instance).transform == null))
				{
					Vector3 position = ((Component)(object)__instance).transform.position;
					int theBulletRow = ((Bullet)__instance).theBulletRow;
					global::MengxiLib.MelonLoader.ParticleBridge.SpawnLegacy(56, position, theBulletRow, true);
				}
			}
			catch
			{
			}
		}
	}

	private static bool IsOurBullet(Bullet bullet)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (!((UnityEngine.Object)(object)bullet == null))
		{
			return bullet.theBulletType == Core.BulletID;
		}
		return false;
	}
}
