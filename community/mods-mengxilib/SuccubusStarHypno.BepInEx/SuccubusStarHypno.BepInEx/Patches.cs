using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace SuccubusStarHypno.BepInEx;

public static class Patches
{
	[HarmonyPatch(typeof(StarHypno), "OnEat")]
	private static class StarHypno_OnEat_Patch
	{
		[HarmonyPrefix]
		private static bool Prefix(StarHypno __instance, Zombie zombie, ref bool __result)
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Invalid comparison between Unknown and I4
			if ((UnityEngine.Object)(object)__instance == null)
			{
				return true;
			}
			if ((int)((Plant)__instance).thePlantType != 4058)
			{
				return true;
			}
			if ((UnityEngine.Object)(object)zombie == null || zombie.beforeDying)
			{
				__result = false;
				return false;
			}
			SuccubusStarHypnoComponent component = ((Component)(object)__instance).gameObject.GetComponent<SuccubusStarHypnoComponent>();
			if (component != null && component.IsDemonKingActive())
			{
				SuccubusStarHypnoHelper.ConvertToMinion(zombie);
				if (component != null)
				{
					component.ExtendDemonKing(3f);
				}
				__result = false;
				return false;
			}
			try
			{
				zombie.SetMindControl(0);
				SuccubusStarHypnoHelper.StartBarrage(zombie, 6f, 1f, permanent: false);
			}
			catch
			{
			}
			__result = false;
			return false;
		}
	}

	[HarmonyPatch(typeof(Plant), "TakeDamage")]
	private static class SuccubusStarHypno_DamageLimit_Patch
	{
		[HarmonyPrefix]
		private static void Prefix(Plant __instance, ref int damage, DamageType damageType)
		{
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Invalid comparison between Unknown and I4
			try
			{
				if (!((UnityEngine.Object)(object)__instance == null) && (int)__instance.thePlantType == 4058)
				{
					SuccubusStarHypnoComponent component = ((Component)(object)__instance).gameObject.GetComponent<SuccubusStarHypnoComponent>();
					if (component != null && component.IsDemonKingActive())
					{
						damage = 0;
					}
					else if (damage > 30)
					{
						damage = 30;
					}
				}
			}
			catch
			{
			}
		}
	}

	[HarmonyPatch(typeof(Zombie), "TakeDamage")]
	private static class Zombie_TakeDamage_JoyLink_Patch
	{
		private static bool _reentryGuard;

		[HarmonyPrefix]
		private static void Prefix(Zombie __instance, DamageType theDamageType, int theDamage, PlantType reportType = (PlantType)(-1), bool fix = false)
		{
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			if (_reentryGuard || (UnityEngine.Object)(object)__instance == null || !__instance.isMindControlled || Core.BuffJoyDamageLinkId < 0 || !Lawnf.TravelAdvanced((AdvBuff)Core.BuffJoyDamageLinkId) || (UnityEngine.Object)(object)Board.Instance == null || __instance.beforeDying)
			{
				return;
			}
			try
			{
				Zombie val = null;
				float num = float.MaxValue;
				foreach (Zombie allZombie in Lawnf.GetAllZombies(false))
				{
					if (!((UnityEngine.Object)(object)allZombie == null) && !allZombie.beforeDying && !(((Il2CppObjectBase)(object)allZombie).Pointer == ((Il2CppObjectBase)(object)__instance).Pointer))
					{
						float num2 = Vector3.Distance(((Component)(object)allZombie).transform.position, ((Component)(object)__instance).transform.position);
						if (num2 < num)
						{
							num = num2;
							val = allZombie;
						}
					}
				}
				if (!((UnityEngine.Object)(object)val == null))
				{
					_reentryGuard = true;
					val.TakeDamage(theDamageType, theDamage, reportType, fix);
				}
			}
			catch
			{
			}
			finally
			{
				_reentryGuard = false;
			}
		}
	}

	[HarmonyPatch(typeof(Board), "Update")]
	private static class Board_Update_Heavenfall_Patch
	{
		private static float _heavenfallTimer = 15f;

		private static readonly HashSet<IntPtr> _buffedMindZombies = new HashSet<IntPtr>();

		[HarmonyPostfix]
		private static void Postfix(Board __instance)
		{
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			if ((UnityEngine.Object)(object)__instance == null || Core.BuffHeavenfallId < 0 || !Lawnf.TravelAdvanced((AdvBuff)Core.BuffHeavenfallId))
			{
				return;
			}
			try
			{
				foreach (Zombie item in __instance.zombieArray)
				{
					if ((UnityEngine.Object)(object)item == null || item.beforeDying || !item.isMindControlled)
					{
						continue;
					}
					IntPtr intPtr = IntPtr.Zero;
					try
					{
						intPtr = ((Il2CppObjectBase)(object)item).Pointer;
					}
					catch
					{
					}
					if (!(intPtr != IntPtr.Zero) || !_buffedMindZombies.Contains(intPtr))
					{
						item.theHealth *= 3;
						item.theMaxHealth *= 3;
						item.theFirstArmorHealth *= 3;
						item.theFirstArmorMaxHealth *= 3;
						item.theSecondArmorHealth *= 3;
						item.theSecondArmorMaxHealth *= 3;
						item.theAttackDamage *= 3;
						if (intPtr != IntPtr.Zero)
						{
							_buffedMindZombies.Add(intPtr);
						}
						try
						{
							item.UpdateHealthText();
						}
						catch
						{
						}
					}
				}
				_ = GameAPP.theGameStatus;
			}
			catch
			{
			}
		}
	}

	[HarmonyPatch(typeof(HypnoEmperor), "Update")]
	private static class HypnoEmperor_Update_Heavenfall_Patch
	{
		[HarmonyPostfix]
		private static void Postfix(HypnoEmperor __instance)
		{
			if ((UnityEngine.Object)(object)__instance == null || Core.BuffHeavenfallId < 0)
			{
				return;
			}
			try
			{
				Lawnf.TravelAdvanced((AdvBuff)Core.BuffHeavenfallId);
			}
			catch
			{
			}
		}
	}

	private static readonly object _faultedLock = new object();

	private static readonly HashSet<IntPtr> _faultedBullets = new HashSet<IntPtr>();

	private static readonly HashSet<IntPtr> _faultedLogged = new HashSet<IntPtr>();
}
