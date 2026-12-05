using Il2Cpp;
using MelonLoader;
using System;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace UltimateCherryGatlingBlover.BepInEx;

[HarmonyPatch(typeof(UltimateStarTorch), "OnTriggerEnter2D")]
public static class UltimateStarTorch_OnTriggerEnter2D_Patch
{
	[HarmonyPostfix]
	public static void Postfix(UltimateStarTorch __instance, Collider2D collision)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Invalid comparison between Unknown and I4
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
			Bullet val = null;
			MethodInfo method = typeof(Board).GetMethod("FirePeas", BindingFlags.Instance | BindingFlags.Public);
			if (method != null)
			{
				ParameterInfo[] parameters = method.GetParameters();
				if (parameters.Length == 5)
				{
					object? obj = method.Invoke(((Entity)__instance).board, new object[5]
					{
						component,
						__instance,
						3 * component.Damage,
						145,
						0
					});
					val = (Bullet)((obj is Bullet) ? obj : null);
				}
				else if (parameters.Length == 4)
				{
					object? obj2 = method.Invoke(((Entity)__instance).board, new object[4]
					{
						component,
						__instance,
						3 * component.Damage,
						145
					});
					val = (Bullet)((obj2 is Bullet) ? obj2 : null);
				}
			}
			else
			{
				Vector3 position = ((Component)(object)component).transform.position;
				val = CreateBullet.Instance.SetBullet(position.x, position.y, component.theBulletRow, (BulletType)145, (BulletMoveWay)3, false);
				if ((UnityEngine.Object)(object)val != null)
				{
					val.Damage = 3 * component.Damage;
					val.normalSpeed = component.normalSpeed;
					val.MoveWay = (BulletMoveWay)3;
				}
				component.Die();
			}
			if ((UnityEngine.Object)(object)val != null)
			{
				val.MoveWay = (BulletMoveWay)3;
				FieldInfo field = typeof(Bullet).GetField("torchWood", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				if (field != null)
				{
					field.SetValue(val, __instance);
				}
				FieldInfo field2 = typeof(Bullet).GetField("trackSpeed", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				if (field2 != null && (UnityEngine.Object)(object)component != null)
				{
					object value = field2.GetValue(component);
					if (value != null)
					{
						field2.SetValue(val, value);
					}
				}
			}
			FieldInfo field3 = typeof(UltimateStarTorch).GetField("fireTimes", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (!(field3 != null))
			{
				return;
			}
			int num = (int)(field3.GetValue(__instance) ?? ((object)0)) + 1;
			field3.SetValue(__instance, num);
			int num2 = 50;
			if (Lawnf.TravelUltimate((UltiBuff)6))
			{
				num2 = 25;
			}
			if (num > num2)
			{
				MethodInfo method2 = typeof(UltimateStarTorch).GetMethod("SummonPlant", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				if (method2 != null)
				{
					method2.Invoke(__instance, new object[1] { 300 });
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[UltimateCherryGatlingBlover] UltimateStarTorch转换子弹失败: " + ex.Message);
		}
	}
}
