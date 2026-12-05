using Il2Cpp;
using MelonLoader;
using System;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace SunnyCommando_BepInEx;

[HarmonyPatch(typeof(SuperSnowGatling))]
internal static class SuperSnowGatlingShoot1Patch
{
	private static readonly MethodInfo SuperShootTimerMethod = AccessTools.Method(typeof(SuperSnowGatling), "SuperShoot", new Type[1] { typeof(float) });

	[HarmonyPrefix]
	[HarmonyPatch("Shoot1")]
	private static bool OverrideShoot1(SuperSnowGatling __instance, ref Bullet __result)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)__instance == null || (int)((Plant)__instance).thePlantType != 806)
		{
			return true;
		}
		try
		{
			EnsureShoot(__instance);
			if ((UnityEngine.Object)(object)((Entity)__instance).board == null && (UnityEngine.Object)(object)Board.Instance != null)
			{
				((Entity)__instance).board = Board.Instance;
			}
			float num = 2f;
			try
			{
				if (Lawnf.TravelUltimate((UltiBuff)50))
				{
					num = 6f;
				}
			}
			catch
			{
			}
			bool flag = (float)UnityEngine.Random.Range(0, 100) < num;
			try
			{
				if (((Plant)__instance).keepShooting)
				{
					flag = true;
				}
			}
			catch
			{
			}
			try
			{
				Board board = ((Entity)__instance).board;
				if ((UnityEngine.Object)(object)board != null && board.boardTag.rogueShooting && (float)((Plant)__instance).attributeCount > 100f - ((Plant)__instance).attributeFloat)
				{
					flag = true;
				}
			}
			catch
			{
			}
			if (flag && TryStartUltimate(__instance))
			{
				__result = null;
				return false;
			}
			try
			{
				int attributeCount = ((Plant)__instance).attributeCount;
				((Plant)__instance).attributeCount = attributeCount + 1;
			}
			catch
			{
			}
			__result = FireSunBullet(__instance);
			return false;
		}
		catch (Exception ex)
		{
			Debug.LogWarning("SunnyCommando_BepInEx: Shoot1 安全覆写异常：" + ex.Message);
			__result = null;
			return false;
		}
	}

	private static bool TryStartUltimate(SuperSnowGatling plant)
	{
		if ((UnityEngine.Object)(object)plant == null || SuperShootTimerMethod == null)
		{
			return false;
		}
		try
		{
			if (((Entity)plant).anim == null)
			{
				return false;
			}
		}
		catch
		{
			return false;
		}
		try
		{
			SuperShootTimerMethod.Invoke(plant, new object[1] { 5f });
			return true;
		}
		catch (Exception ex)
		{
			Debug.LogWarning("SunnyCommando_BepInEx: 触发大招失败：" + ex.Message);
			return false;
		}
	}

	private static Bullet FireSunBullet(SuperSnowGatling plant)
	{
		EnsureShoot(plant);
		Transform shoot = ((Plant)plant).shoot;
		if (shoot == null)
		{
			return null;
		}
		CreateBullet val = CreateBullet.Instance;
		if ((UnityEngine.Object)(object)val == null && (UnityEngine.Object)(object)Board.Instance != null)
		{
			val = ((Component)(object)Board.Instance).GetComponent<CreateBullet>();
		}
		if ((UnityEngine.Object)(object)val == null)
		{
			return null;
		}
		Vector3 position = shoot.position;
		Bullet val2 = val.SetBullet(position.x + 0.1f, position.y, ((Plant)plant).thePlantRow, (BulletType)8, (BulletMoveWay)0, false);
		if ((UnityEngine.Object)(object)val2 == null)
		{
			return null;
		}
		int damage = ((((Plant)plant).attackDamage > 0) ? ((Plant)plant).attackDamage : 100);
		val2.Damage = damage;
		val2.from = (Plant)(object)plant;
		val2.fromType = (PlantType)806;
		val2.theBulletRow = ((Plant)plant).thePlantRow;
		try
		{
			GameAPP.PlaySound(UnityEngine.Random.Range(3, 5), 0.5f, 1f);
		}
		catch
		{
		}
		return val2;
	}

	private static void EnsureShoot(SuperSnowGatling plant)
	{
		if ((UnityEngine.Object)(object)plant == null)
		{
			return;
		}
		try
		{
			if (((Plant)plant).shoot != null)
			{
				return;
			}
		}
		catch
		{
		}
		Transform transform = SunnyCommandoBehaviour.TryResolveShoot(((Component)(object)plant).transform);
		if (transform == null)
		{
			transform = SunnyCommandoBehaviour.CreateFallbackShoot(((Component)(object)plant).transform);
		}
		((Plant)plant).shoot = transform;
	}
}
