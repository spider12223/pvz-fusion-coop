using Il2Cpp;
using MelonLoader;
using System;
using System.Reflection;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace SuperHelmetGatling.BepInEx;

[HarmonyPatch(typeof(Bullet_helmetPea), "HitZombie")]
internal static class BulletHelmetPeaHitZombiePatch
{
	[HarmonyPrefix]
	public static bool Prefix(Bullet_helmetPea __instance, ref Zombie zombie)
	{
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Invalid comparison between Unknown and I4
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Invalid comparison between Unknown and I4
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)__instance == null || (UnityEngine.Object)(object)zombie == null)
		{
			return true;
		}
		Plant val = null;
		try
		{
			if ((UnityEngine.Object)(object)((Bullet)__instance).from != null && (int)((Bullet)__instance).from.thePlantType == 4079)
			{
				val = ((Bullet)__instance).from;
			}
			else
			{
				List<Plant> allPlants = Lawnf.GetAllPlants();
				if (allPlants != null)
				{
					foreach (Plant item in allPlants)
					{
						if (!((UnityEngine.Object)(object)item == null) && !item.isCrashed && (int)item.thePlantType == 4079)
						{
							bool flag = item.thePlantRow == ((Bullet)__instance).theBulletRow;
							float num = Vector3.Distance(((Component)(object)__instance).transform.position, ((Component)(object)item).transform.position);
							if (flag || num < 15f)
							{
								val = item;
								break;
							}
						}
					}
				}
			}
		}
		catch
		{
		}
		if ((UnityEngine.Object)(object)val == null || (int)val.thePlantType != 4079)
		{
			return true;
		}
		if (((Component)(object)val).gameObject.GetComponent<SuperHelmetGatlingComponent>() == null)
		{
			return true;
		}
		if (!IsHelmetZombie(zombie))
		{
			try
			{
				((Bullet)__instance).Die();
			}
			catch
			{
			}
			return false;
		}
		TryScare(zombie);
		zombie.TakeDamage(DmgType.Normal, ((Bullet)__instance).Damage, (PlantType)(-1));
		((Bullet)__instance).PlaySound(zombie);
		((Bullet)__instance).Die();
		return false;
	}

	private static bool IsHelmetZombie(Zombie zombie)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected I4, but got Unknown
		if ((UnityEngine.Object)(object)zombie == null)
		{
			return false;
		}
		int num = (int)zombie.theZombieType;
		if (num == 9 || num == 61 || num == 66 || num == 70 || num == 109 || num == 204 || num == 225 || num == 230 || num == 303 || num == 304 || num == 305 || num == 306 || num == 151 || num == 152 || num == 254 || num == 257 || num == 259)
		{
			return true;
		}
		try
		{
			string text = ((object)zombie).GetType().Name ?? "";
			if (text.IndexOf("Football", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return true;
			}
			if (text.IndexOf("BlackFootball", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return true;
			}
			if (text.IndexOf("GatlingFootball", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return true;
			}
			if (text.IndexOf("Helmet", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return true;
			}
			if (text.IndexOf("Olive", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	private static void TryScare(Zombie zombie)
	{
		if ((UnityEngine.Object)(object)zombie == null)
		{
			return;
		}
		try
		{
			MethodInfo method = ((object)zombie).GetType().GetMethod("Scared", BindingFlags.Instance | BindingFlags.Public);
			if (method != null && method.GetParameters().Length == 0)
			{
				method.Invoke(zombie, null);
				return;
			}
		}
		catch
		{
		}
		try
		{
			((Component)(object)zombie).transform.rotation = Quaternion.Euler(0f, 180f, 0f);
		}
		catch
		{
		}
		try
		{
			zombie.theOriginSpeed += zombie.theOriginSpeed;
		}
		catch
		{
		}
		try
		{
			FieldInfo field = ((object)zombie).GetType().GetField("towards", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (field != null)
			{
				object value = ((field.FieldType == typeof(bool)) ? ((object)true) : ((object)1));
				field.SetValue(zombie, value);
			}
		}
		catch
		{
		}
	}
}
