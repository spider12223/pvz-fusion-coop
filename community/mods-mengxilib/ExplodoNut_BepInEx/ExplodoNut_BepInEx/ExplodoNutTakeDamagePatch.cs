using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using Il2CppSystem;
using UnityEngine;

namespace ExplodoNut_BepInEx;

[HarmonyPatch(typeof(WallNut), "TakeDamage")]
public static class ExplodoNutTakeDamagePatch
{
	[HarmonyPrefix]
	public static void Prefix(WallNut __instance, ref int damage, DamageType damageType)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if ((int)((Plant)__instance).thePlantType == 808)
			{
				float num = damage;
				damage = Mathf.RoundToInt((float)damage * 0.5f);
				int damage2 = (int)Mathf.Floor(num * 0.5f);
				if ((int)damageType == 0)
				{
					ApplyExplosionReflect(__instance, 1000);
				}
				else
				{
					ShootCherryBullet(__instance, damage2);
				}
			}
		}
		catch (System.Exception ex)
		{
			Core instance = Core.Instance;
			if (instance != null)
			{
				ManualLogSource log = instance.Log;
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(38, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("ExplodoNut_BepInEx: TakeDamage补丁执行失败: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	private static void ApplyExplosionReflect(WallNut plant, int damage)
	{
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			Vector3 position = ((Component)(object)plant).transform.position;
			foreach (Collider2D item in Physics2D.OverlapCircleAll(position, 1.5f))
			{
				if (item != null && item.TryGetComponent<Zombie>(out var component) && component.theZombieRow == ((Plant)plant).thePlantRow && !component.isMindControlled && ((Component)(object)component).gameObject.activeInHierarchy && !component.beforeDying && Mathf.Abs(((Component)(object)component).transform.position.x - position.x) < 1.5f)
				{
					component.BodyTakeDamage(damage);
				}
			}
			try
			{
				Board.Instance.boardAction.CreateCherryExplode((Vector2)position, ((Plant)plant).thePlantRow, (CherryBombType)0, damage, ((Plant)plant).thePlantType, (Il2CppSystem.Action<Zombie>)null, true);
			}
			catch
			{
			}
		}
		catch (System.Exception ex)
		{
			Core instance = Core.Instance;
			if (instance != null)
			{
				ManualLogSource log = instance.Log;
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(30, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("ExplodoNut_BepInEx: 应用爆炸反伤失败: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	private static void ShootCherryBullet(WallNut plant, int damage)
	{
		try
		{
			Vector3 vector = ((Component)(object)plant).transform.position + new Vector3(0.8f, 1.1f, 0f);
			Bullet val = ((Component)(object)Board.Instance).GetComponent<CreateBullet>().SetBullet(vector.x, vector.y, ((Plant)plant).thePlantRow, (BulletType)3, (BulletMoveWay)0, false);
			if ((UnityEngine.Object)(object)val != null)
			{
				val.Damage = damage;
				val.from = (Plant)(object)plant;
			}
		}
		catch (System.Exception ex)
		{
			Core instance = Core.Instance;
			if (instance != null)
			{
				ManualLogSource log = instance.Log;
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(30, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("ExplodoNut_BepInEx: 发射樱桃子弹失败: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}
}
