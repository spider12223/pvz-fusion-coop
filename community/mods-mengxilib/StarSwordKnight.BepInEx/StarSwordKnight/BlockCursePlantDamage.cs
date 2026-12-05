using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using UnityEngine;

namespace StarSwordKnight;

[HarmonyPatch(typeof(Plant), "TakeDamage")]
public static class BlockCursePlantDamage
{
	private static bool Prefix(Plant __instance, object[] __args)
	{
		try
		{
			int dmg = 0;
			try
			{
				object obj = ((__args != null && __args.Length != 0) ? __args[0] : null);
				if (obj != null)
				{
					dmg = Mathf.RoundToInt((float)Convert.ToDouble(obj));
				}
			}
			catch
			{
				try
				{
					if (__args != null && __args.Length != 0 && __args[0] is int num)
					{
						dmg = num;
					}
				}
				catch
				{
				}
			}
			Zombie val = null;
			if (__args != null && __args.Length > 1 && __args[1] != null)
			{
				try
				{
					object obj4 = __args[1];
					Zombie val2 = (Zombie)((obj4 is Zombie) ? obj4 : null);
					if ((UnityEngine.Object)(object)val2 != null)
					{
						val = val2;
					}
					else
					{
						object obj5 = __args[1];
						Bullet val3 = (Bullet)((obj5 is Bullet) ? obj5 : null);
						if ((UnityEngine.Object)(object)val3 != null && (UnityEngine.Object)(object)val3.from_zombie != null)
						{
							val = val3.from_zombie;
						}
					}
				}
				catch
				{
				}
			}
			if ((UnityEngine.Object)(object)val != null && CurseState.IsCursed(val))
			{
				CurseState.OnCurseHitPlant(val, dmg, __instance);
				return false;
			}
			foreach (Zombie item in CurseState.Cursed)
			{
				if (!((UnityEngine.Object)(object)item == null) && !(((Component)(object)item).gameObject == null) && ((Component)(object)item).gameObject.activeInHierarchy && Vector3.Distance(((Component)(object)item).transform.position, ((Component)(object)__instance).transform.position) < 2.5f)
				{
					int dmg2 = 0;
					try
					{
						dmg2 = item.theAttackDamage;
					}
					catch
					{
					}
					CurseState.OnCurseHitPlant(item, dmg2, __instance);
					return false;
				}
			}
		}
		catch
		{
		}
		return true;
	}
}
