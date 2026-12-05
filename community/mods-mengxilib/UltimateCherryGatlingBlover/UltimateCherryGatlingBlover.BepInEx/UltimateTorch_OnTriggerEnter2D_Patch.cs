using Il2Cpp;
using MelonLoader;
using System;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace UltimateCherryGatlingBlover.BepInEx;

[HarmonyPatch(typeof(UltimateTorch), "OnTriggerEnter2D")]
public static class UltimateTorch_OnTriggerEnter2D_Patch
{
	[HarmonyPostfix]
	public static void Postfix(UltimateTorch __instance, Collider2D collision)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Invalid comparison between Unknown and I4
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)__instance == null || collision == null || (UnityEngine.Object)(object)((Entity)__instance).board == null)
		{
			return;
		}
		Bullet component = collision.GetComponent<Bullet>();
		if ((UnityEngine.Object)(object)component == null || (component.theBulletType != Bullet_UltimateCherryGatlingBlover.BulletID && (!((UnityEngine.Object)(object)component.from != null) || (int)component.from.thePlantType != 1722)) || (UnityEngine.Object)(object)component == null || !((Component)(object)component).gameObject.activeInHierarchy)
		{
			return;
		}
		try
		{
			int num = 0;
			if (Lawnf.TravelAdvanced((AdvBuff)68))
			{
				num = (int)((float)component.Damage * 0.5f);
			}
			MethodInfo method = typeof(Board).GetMethod("FirePeas", BindingFlags.Instance | BindingFlags.Public);
			if (method != null)
			{
				ParameterInfo[] parameters = method.GetParameters();
				if (parameters.Length == 5)
				{
					method.Invoke(((Entity)__instance).board, new object[5]
					{
						component,
						__instance,
						num + 2 * component.Damage + component.Damage,
						36,
						0
					});
				}
				else if (parameters.Length == 4)
				{
					method.Invoke(((Entity)__instance).board, new object[4]
					{
						component,
						__instance,
						num + 2 * component.Damage + component.Damage,
						36
					});
				}
			}
			else
			{
				Vector3 position = ((Component)(object)component).transform.position;
				Bullet val = CreateBullet.Instance.SetBullet(position.x, position.y, component.theBulletRow, (BulletType)36, component.MoveWay, false);
				if ((UnityEngine.Object)(object)val != null)
				{
					val.Damage = num + 2 * component.Damage + component.Damage;
					val.normalSpeed = component.normalSpeed;
				}
				component.Die();
			}
			FieldInfo field = typeof(UltimateTorch).GetField("fireTimes", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (!(field != null))
			{
				return;
			}
			int num2 = (int)(field.GetValue(__instance) ?? ((object)0)) + 1;
			field.SetValue(__instance, num2);
			int num3 = 20;
			if (Lawnf.TravelUltimate((UltiBuff)6))
			{
				num3 = 10;
			}
			if (num2 > num3)
			{
				MethodInfo method2 = typeof(UltimateTorch).GetMethod("SummonPlant", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				if (method2 != null)
				{
					method2.Invoke(__instance, new object[1] { 300 });
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[UltimateCherryGatlingBlover] UltimateTorch转换子弹失败: " + ex.Message);
		}
	}
}
