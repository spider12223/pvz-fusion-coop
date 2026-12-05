using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace UltimateDevourChomper.BepInEx;

internal static class DevourLaser
{
	internal static void Fire(Plant plant, DevourChomperComponent comp)
	{
		if ((UnityEngine.Object)(object)plant == null || (UnityEngine.Object)(object)((Entity)plant).board == null)
		{
			return;
		}
		try
		{
			Transform transform = ResolveOrigin(plant);
			if (transform == null)
			{
				return;
			}
			Vector3 position = transform.position;
			int num = DevourCombat.CountRowZombies(plant);
			int num2 = 1000 + 500 * num;
			if (comp != null && comp.DamageMultiplier > 1f)
			{
				num2 = (int)((float)num2 * comp.DamageMultiplier);
			}
			float x = position.x;
			List<Zombie> list = new List<Zombie>();
			List<Zombie> allZombies = Lawnf.GetAllZombies(false);
			if (allZombies != null)
			{
				int thePlantRow = plant.thePlantRow;
				for (int i = 0; i < allZombies.Count; i++)
				{
					Zombie val = allZombies[i];
					if (!((UnityEngine.Object)(object)val == null) && val.Alive && !val.beforeDying && val.theZombieRow == thePlantRow && DevourCombat.GetZombieX(val) + DevourCombat.GetZombieHalfWidth(val) >= x)
					{
						list.Add(val);
					}
				}
			}
			int count = list.Count;
			Zombie[] array = new Zombie[count];
			for (int j = 0; j < count; j++)
			{
				array[j] = list[j];
			}
			for (int k = 1; k < count; k++)
			{
				Zombie val2 = array[k];
				float zombieX = DevourCombat.GetZombieX(val2);
				int num3 = k - 1;
				while (num3 >= 0 && DevourCombat.GetZombieX(array[num3]) > zombieX)
				{
					array[num3 + 1] = array[num3];
					num3--;
				}
				array[num3 + 1] = val2;
			}
			for (int l = 0; l < count; l++)
			{
				Zombie z = array[l];
				ApplyArmorPiercingDamage(z, num2, plant);
				if (!DevourCombat.IsLeader(z))
				{
					float distance = ((l == 0) ? 1.5f : 0.25f);
					TryKnockBack(z, distance);
				}
			}
			float x2 = BeamEndX(plant, position);
			SpawnVisual(plant, position, new Vector3(x2, position.y, position.z));
		}
		catch (Exception ex)
		{
			ManualLogSource log = Core.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(14, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[究极幽噬战神] 音波异常：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}

	private static Transform ResolveOrigin(Plant plant)
	{
		try
		{
			Transform transform = DevourChomperAssets.FindDeep(((Component)(object)plant).transform, "Shoot2");
			if (transform != null)
			{
				return transform;
			}
			if (plant.shoot2 != null)
			{
				return plant.shoot2;
			}
			Transform transform2 = DevourChomperAssets.FindDeep(((Component)(object)plant).transform, "Shoot");
			if (transform2 != null)
			{
				return transform2;
			}
			if (plant.shoot != null)
			{
				return plant.shoot;
			}
			Transform axis = ((Entity)plant).axis;
			if (axis != null)
			{
				return axis;
			}
		}
		catch
		{
		}
		return ((Component)(object)plant).transform;
	}

	private static void ApplyArmorPiercingDamage(Zombie z, int damage, Plant from)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)z == null || damage <= 0)
		{
			return;
		}
		int num = 0;
		try
		{
			num = z.theFirstArmorHealth + z.theSecondArmorHealth;
		}
		catch
		{
		}
		try
		{
			((Entity)z).TakeDamage(damage, (IDamageMaker)null, (DamageType)6, (PlantType)((!((UnityEngine.Object)(object)from != null)) ? (-1) : ((int)from.thePlantType)), false);
		}
		catch (Exception ex)
		{
			ManualLogSource log = Core.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(16, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[究极幽噬战神] 音波伤害异常：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
			return;
		}
		if (num <= 0)
		{
			return;
		}
		try
		{
			int num2 = Math.Min(damage, num);
			if (z.theSecondArmorHealth > 0)
			{
				int num3 = Math.Min(num2, z.theSecondArmorHealth);
				z.theSecondArmorHealth -= num3;
				num2 -= num3;
			}
			if (num2 > 0 && z.theFirstArmorHealth > 0)
			{
				z.theFirstArmorHealth -= Math.Min(num2, z.theFirstArmorHealth);
			}
		}
		catch
		{
		}
	}

	private static void TryKnockBack(Zombie z, float distance)
	{
		try
		{
			z.KnockBack(distance, (Zombie.KnockBackReason)0);
		}
		catch
		{
			try
			{
				z.RealKnockBack(distance);
			}
			catch
			{
			}
		}
	}

	private static float BeamEndX(Plant plant, Vector3 from)
	{
		try
		{
			Camera main = Camera.main;
			if (main != null)
			{
				float z = Mathf.Abs(main.transform.position.z - from.z);
				Vector3 vector = main.ViewportToWorldPoint(new Vector3(1.05f, 0.5f, z));
				if (vector.x > from.x)
				{
					return vector.x;
				}
			}
		}
		catch
		{
		}
		Board val = null;
		try
		{
			val = (((UnityEngine.Object)(object)plant != null) ? ((Entity)plant).board : null);
		}
		catch
		{
		}
		float num = float.MinValue;
		try
		{
			if ((UnityEngine.Object)(object)val != null && val.columnNum > 0)
			{
				num = Lawnf.GetBoxXFromColumn(val.columnNum - 1) + 0.675f;
			}
		}
		catch
		{
		}
		try
		{
			if ((UnityEngine.Object)(object)val != null && val.zombieMaxX > num)
			{
				num = val.zombieMaxX;
			}
		}
		catch
		{
		}
		if (num > float.MinValue)
		{
			return num + 3f;
		}
		return from.x + 12f;
	}

	private static void SpawnVisual(Plant plant, Vector3 from, Vector3 to)
	{
		GameObject laserPrefab = DevourChomperAssets.LaserPrefab;
		if (laserPrefab == null)
		{
			Core.Log?.LogWarning("[究极幽噬战神] 缺少 DevourLaser 预制体，音波无视觉");
			return;
		}
		try
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(laserPrefab, ((Component)(object)((Entity)plant).board).transform);
			if (!(gameObject == null))
			{
				gameObject.SetActive(value: true);
				DevourLaserView devourLaserView = gameObject.GetComponent<DevourLaserView>();
				if (devourLaserView == null)
				{
					devourLaserView = gameObject.AddComponent<DevourLaserView>();
				}
				devourLaserView.Setup(from, to, plant, 0.5f);
			}
		}
		catch (Exception ex)
		{
			ManualLogSource log = Core.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(18, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[究极幽噬战神] 音波视觉生成异常：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}
}
