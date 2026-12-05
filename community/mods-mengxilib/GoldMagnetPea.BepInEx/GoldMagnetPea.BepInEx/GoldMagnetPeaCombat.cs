using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace GoldMagnetPea.BepInEx;

internal static class GoldMagnetPeaCombat
{
	private const float DiagonalAngleDegrees = 15f;

	private const float MinVolleyGapSeconds = 0.08f;

	private static readonly Dictionary<IntPtr, float> LastVolleyTimeByPlant = new Dictionary<IntPtr, float>();

	public static Bullet FireTripleGoldCoin(PeaShooter shooter)
	{
		if ((UnityEngine.Object)(object)shooter == null || (UnityEngine.Object)(object)CreateBullet.Instance == null)
		{
			return null;
		}
		try
		{
			float time = Time.time;
			IntPtr pointer = ((Il2CppObjectBase)(object)shooter).Pointer;
			if (LastVolleyTimeByPlant.TryGetValue(pointer, out var value) && time - value < 0.08f)
			{
				return null;
			}
			LastVolleyTimeByPlant[pointer] = time;
		}
		catch
		{
		}
		Transform transform = ((((Plant)shooter).shoot != null) ? ((Plant)shooter).shoot : ((Entity)shooter).axis);
		if (transform == null)
		{
			transform = ((Component)(object)shooter).transform;
		}
		Vector3 position = transform.position;
		int thePlantRow = ((Plant)shooter).thePlantRow;
		int damage = ((((Plant)shooter).attackDamage > 0) ? ((Plant)shooter).attackDamage : 200);
		Bullet val = null;
		val = SpawnCoinBullet(position, thePlantRow, (BulletMoveWay)0, 0f, shooter, damage) ?? val;
		SpawnCoinBullet(position, thePlantRow, (BulletMoveWay)5, 15f, shooter, damage);
		SpawnCoinBullet(position, thePlantRow, (BulletMoveWay)5, -15f, shooter, damage);
		return val;
	}

	private static Bullet SpawnCoinBullet(Vector3 pos, int row, BulletMoveWay moveWay, float zRotationDegrees, PeaShooter shooter, int damage)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Invalid comparison between Unknown and I4
		Bullet val;
		try
		{
			val = CreateBullet.Instance.SetBullet(pos.x + 0.1f, pos.y, row, Core.BulletTypeId, moveWay, false);
		}
		catch
		{
			return null;
		}
		if ((UnityEngine.Object)(object)val == null)
		{
			return null;
		}
		try
		{
			val.Damage = damage;
			val.from = (Plant)(object)shooter;
			val.fromType = (PlantType)5167;
			if ((int)moveWay == 5 && ((Component)(object)val).transform != null)
			{
				((Component)(object)val).transform.rotation = Quaternion.Euler(0f, 0f, zRotationDegrees);
			}
			GoldMagnetPeaBulletTag goldMagnetPeaBulletTag = ((Component)(object)val).gameObject.GetComponent<GoldMagnetPeaBulletTag>();
			if (goldMagnetPeaBulletTag == null)
			{
				goldMagnetPeaBulletTag = ((Component)(object)val).gameObject.AddComponent<GoldMagnetPeaBulletTag>();
			}
			goldMagnetPeaBulletTag.BaseDamage = damage;
		}
		catch
		{
		}
		return val;
	}

	internal static bool ZombieHasArmor(Zombie zombie)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)zombie == null)
		{
			return false;
		}
		try
		{
			_ = zombie.theFirstArmorType;
			return true;
		}
		catch
		{
			return false;
		}
	}

	internal static int GetBulletBaseDamage(Bullet bullet)
	{
		try
		{
			GoldMagnetPeaBulletTag component = ((Component)(object)bullet).gameObject.GetComponent<GoldMagnetPeaBulletTag>();
			if (component != null && component.BaseDamage > 0)
			{
				return component.BaseDamage;
			}
		}
		catch
		{
		}
		try
		{
			if (bullet.Damage > 0)
			{
				return bullet.Damage;
			}
		}
		catch
		{
		}
		return 200;
	}

	internal static int ComputeHitDamage(int baseDamage, Zombie zombie)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if (!ZombieHasArmor(zombie))
		{
			return baseDamage;
		}
		int num = 0;
		try
		{
			_ = zombie.theFirstArmorType;
			num += Math.Max(0, zombie.theFirstArmorHealth);
			_ = zombie.theSecondArmorType;
			num += Math.Max(0, zombie.theSecondArmorHealth);
		}
		catch
		{
		}
		int num2 = (int)((float)num * 0.8f);
		return 2000 + num2;
	}

	internal static void DropSunAndDiamond(Plant plant)
	{
		if ((UnityEngine.Object)(object)plant == null || plant.isCrashed || (UnityEngine.Object)(object)CreateItem.Instance == null)
		{
			return;
		}
		Vector3 vector = ((((Entity)plant).axis != null) ? ((Entity)plant).axis.position : ((Component)(object)plant).transform.position);
		vector.z = 0f;
		try
		{
			CreateItem.Instance.SetCoin(0, 0, 1, 0, vector, false);
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLogger = Core.PluginLogger;
			if (pluginLogger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(24, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[GoldMagnetPea] 掉落大阳光失败：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
		try
		{
			CreateItem.Instance.SetCoin(plant.thePlantColumn, plant.thePlantRow, 36, 0, vector, false);
		}
		catch (Exception ex2)
		{
			ManualLogSource pluginLogger2 = Core.PluginLogger;
			if (pluginLogger2 != null)
			{
				bool isEnabled2 = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler2 = new BepInExWarningLogInterpolatedStringHandler(23, 1, ref isEnabled2);
				if (isEnabled2)
				{
					bepInExWarningLogInterpolatedStringHandler2.AppendLiteral("[GoldMagnetPea] 掉落钻石失败：");
					bepInExWarningLogInterpolatedStringHandler2.AppendFormatted(ex2.Message);
				}
				pluginLogger2.LogWarning(bepInExWarningLogInterpolatedStringHandler2);
			}
		}
	}
}
