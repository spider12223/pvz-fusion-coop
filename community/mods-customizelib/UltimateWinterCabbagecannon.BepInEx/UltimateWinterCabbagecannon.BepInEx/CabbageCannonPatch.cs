using Il2Cpp;
using MelonLoader;
using Object = UnityEngine.Object;
using Math = System.Math;
using Random = UnityEngine.Random;
using Exception = System.Exception;
using Type = System.Type;
using String = System.String;
using System;
using System.Collections.Generic;
using CustomizeLib.MelonLoader;
using HarmonyLib;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace UltimateWinterCabbagecannon.BepInEx;

[HarmonyPatch(typeof(CabbageCannon))]
public static class CabbageCannonPatch
{
	[HarmonyPatch("Shoot1")]
	[HarmonyPrefix]
	public static bool PreShoot1(CabbageCannon __instance, ref Bullet __result)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (((Plant)__instance).thePlantType != UltimateWinterCabbagecannon.PlantID)
			{
				return true;
			}
			System.Collections.Generic.List<Zombie> list = new System.Collections.Generic.List<Zombie>();
			var enumerator = ((Entity)__instance).board.zombieArray.GetEnumerator();
			while (enumerator.MoveNext())
			{
				Zombie current = enumerator.Current;
				if (Math.Abs(current.theZombieRow - ((Plant)__instance).thePlantRow) <= 1 && Thrower.ThrowSearchZombie(current) && ((Entity)current).axis.position.x > ((Entity)__instance).axis.position.x)
				{
					list.Add(current);
				}
			}
			Plant val = ((Thrower)__instance).FindUmbrella(((Vector2)(((Plant)__instance).shoot.position)));
			float flightTime = ((Thrower)__instance).flightTime;
			int attackDamage = ((Plant)__instance).attackDamage;
			PlantType thePlantType = ((Plant)__instance).thePlantType;
			foreach (Zombie item in list)
			{
				int num = item.theZombieRow;
				if ((Object)(object)val != (Object)null && ((Entity)item).axis.position.x > ((Entity)__instance).axis.position.x)
				{
					num = val.thePlantRow;
				}
				Bullet val2 = CreateBullet.Instance.SetBullet(((Plant)__instance).shoot.position.x, ((Plant)__instance).shoot.position.y, num, UltimateWinterCabbagecannon.BulletID, (BulletMoveWay)8, false);
				if ((Object)(object)val != (Object)null && ((Entity)item).axis.position.x > ((Entity)__instance).axis.position.x)
				{
					val2.ThrowTo(val, default, Il2CppExtensions.GetNullable<float>(((Thrower)__instance).flightTime));
				}
				else
				{
					val2.ThrowTo(item, default, Il2CppExtensions.GetNullable<float>(flightTime));
				}
				val2.targetZombie = item;
				val2.Damage = attackDamage;
				val2.fromType = thePlantType;
			}
			if (Random.Range(0, 100) < 5 && ((Plant)__instance).attributeCountdown <= 0f)
			{
				((Entity)__instance).anim.SetTrigger("super");
			}
			GameAPP.PlaySound(145, 0.5f, Random.Range(0.9f, 1.2f));
			return false;
		}
		catch
		{
			return true;
		}
	}
}
