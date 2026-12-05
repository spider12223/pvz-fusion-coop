using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace WinterCabbageMelon.BepInEx;

public static class Patches
{
	[HarmonyPatch(typeof(IceCabbage), "GetBulletType")]
	public static class IceCabbage_GetBulletType_Patch
	{
		[HarmonyPostfix]
		public static void Postfix(IceCabbage __instance, ref BulletType __result)
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Invalid comparison between Unknown and I4
			if (!((UnityEngine.Object)(object)__instance == null) && (int)((Plant)__instance).thePlantType == 5103)
			{
				__result = (BulletType)2900;
			}
		}
	}

	[HarmonyPatch(typeof(IceCabbage), "UniqueEffect", new Type[] { typeof(Bullet) })]
	public static class IceCabbage_UniqueEffect_Patch
	{
		[HarmonyPostfix]
		public static void Postfix(IceCabbage __instance, Bullet bullet)
		{
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Invalid comparison between Unknown and I4
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Invalid comparison between Unknown and I4
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				if (!((UnityEngine.Object)(object)__instance == null) && !((UnityEngine.Object)(object)bullet == null) && (int)((Plant)__instance).thePlantType == 5103 && (int)bullet.theBulletType == 2900)
				{
					bullet.from = (Plant)(object)__instance;
					bullet.fromType = ((Plant)__instance).thePlantType;
					int num = ((Plant)__instance).attackDamage;
					if (num <= 0)
					{
						num = 100;
					}
					bullet.Damage = num;
				}
			}
			catch (Exception ex)
			{
				ManualLogSource logger = Core.Logger;
				if (logger != null)
				{
					bool isEnabled = true;
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(38, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[WinterCabbageMelon] UniqueEffect补丁异常：");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					logger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
			}
		}
	}

	[HarmonyPatch(typeof(Bullet_cabbageMelon), "HitZombie", new Type[] { typeof(Zombie) })]
	public static class BulletCabbageMelon_HitZombie_Patch
	{
		[HarmonyPostfix]
		public static void Postfix(Bullet_cabbageMelon __instance, Zombie zombie)
		{
			try
			{
				if (!IsOurBullet((Bullet)(object)__instance) || (UnityEngine.Object)(object)zombie == null)
				{
					return;
				}
				ApplyColdAndFreeze(zombie);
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
				bool flag = false;
				try
				{
					flag = zombie.GetAttrTimers().freezeTimer > 0f;
				}
				catch
				{
				}
				if (flag)
				{
					Plant val = ((Bullet)__instance).from;
					TryProcFastShoot((IceCabbage)(object)((val is IceCabbage) ? val : null));
				}
			}
			catch (Exception ex)
			{
				ManualLogSource logger = Core.Logger;
				if (logger != null)
				{
					bool isEnabled = true;
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(35, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[WinterCabbageMelon] HitZombie补丁异常：");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					logger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
			}
		}
	}

	[HarmonyPatch(typeof(Bullet_cabbageMelon), "HitLand")]
	public static class BulletCabbageMelon_HitLand_Patch
	{
		[HarmonyPostfix]
		public static void Postfix(Bullet_cabbageMelon __instance)
		{
			try
			{
				if (IsOurBullet((Bullet)(object)__instance) && ((Component)(object)__instance).transform != null)
				{
					Vector3 position = ((Component)(object)__instance).transform.position;
					int theBulletRow = ((Bullet)__instance).theBulletRow;
					global::MengxiLib.MelonLoader.ParticleBridge.SpawnLegacy(56, position, theBulletRow, true);
				}
			}
			catch (Exception ex)
			{
				ManualLogSource logger = Core.Logger;
				if (logger != null)
				{
					bool isEnabled = true;
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(33, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[WinterCabbageMelon] HitLand补丁异常：");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					logger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
			}
		}
	}

	[HarmonyPatch(typeof(Bullet_cabbageMelon), "AttackOtherZombie", new Type[]
	{
		typeof(Zombie),
		typeof(int)
	})]
	public static class BulletCabbageMelon_AttackOtherZombie_Patch
	{
		[HarmonyPostfix]
		public static void Postfix(Bullet_cabbageMelon __instance, Zombie targetZombie, int damageType)
		{
			try
			{
				if (!IsOurBullet((Bullet)(object)__instance) || ((Component)(object)__instance).transform == null)
				{
					return;
				}
				Vector3 position = ((Component)(object)__instance).transform.position;
				Vector2 point = new Vector2(position.x, position.y - 0.5f);
				int theBulletRow = ((Bullet)__instance).theBulletRow;
				float radius = 1.5f;
				LayerMask zombieLayer = ((Bullet)__instance).zombieLayer;
				Il2CppReferenceArray<Collider2D> il2CppReferenceArray = Physics2D.OverlapCircleAll(point, radius, zombieLayer);
				if (il2CppReferenceArray == null)
				{
					return;
				}
				foreach (Collider2D item in il2CppReferenceArray)
				{
					if (!(item == null) && item.TryGetComponent<Zombie>(out var component) && !((UnityEngine.Object)(object)component == null) && !((UnityEngine.Object)(object)component == (UnityEngine.Object)(object)targetZombie) && !component.isMindControlled && component.theHealth > 0 && Mathf.Abs(component.theZombieRow - theBulletRow) <= 1)
					{
						ApplySplashColdAndFreeze(component);
					}
				}
			}
			catch (Exception ex)
			{
				ManualLogSource logger = Core.Logger;
				if (logger != null)
				{
					bool isEnabled = true;
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(43, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[WinterCabbageMelon] AttackOtherZombie补丁异常：");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					logger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
			}
		}
	}

	private static readonly Dictionary<IntPtr, float> _fastShootLastTimeByPlant = new Dictionary<IntPtr, float>();

	private const float FastShootCooldownSeconds = 1.5f;

	private const float FastShootDurationSeconds = 3f;

	private const float SplashRadiusWorld = 1.5f;

	private static bool IsOurBullet(Bullet bullet)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if (!((UnityEngine.Object)(object)bullet == null))
		{
			return (int)bullet.theBulletType == 2900;
		}
		return false;
	}

	private static void ApplyColdAndFreeze(Zombie zombie)
	{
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
	}

	private static void ApplySplashColdAndFreeze(Zombie zombie)
	{
		try
		{
			zombie.SetCold(3f, 1, false);
		}
		catch
		{
		}
		try
		{
			zombie.AddfreezeLevel(5, 0);
		}
		catch
		{
		}
	}

	private static void TryProcFastShoot(IceCabbage plant)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)plant == null)
		{
			return;
		}
		try
		{
			if ((int)((Plant)plant).thePlantType == 5103)
			{
				IntPtr pointer = ((Il2CppObjectBase)(object)plant).Pointer;
				float time = Time.time;
				if (!_fastShootLastTimeByPlant.TryGetValue(pointer, out var value) || time - value >= 1.5f)
				{
					plant.FastShoot();
					_fastShootLastTimeByPlant[pointer] = time;
				}
			}
		}
		catch (Exception ex)
		{
			ManualLogSource logger = Core.Logger;
			if (logger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(30, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[WinterCabbageMelon] 触发快速射击失败：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				logger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}
}
