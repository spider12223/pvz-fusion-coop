using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace UltimateDevourChomper.BepInEx;

internal static class DevourCombat
{
	private static readonly System.Collections.Generic.Dictionary<int, float> HalfWidthCache = new System.Collections.Generic.Dictionary<int, float>(128);

	private const float CellWidth = 1.35f;

	internal static Il2CppSystem.Collections.Generic.List<Zombie> CollectTargets(Plant plant, float range)
	{
		Il2CppSystem.Collections.Generic.List<Zombie> list = new Il2CppSystem.Collections.Generic.List<Zombie>();
		if ((UnityEngine.Object)(object)plant == null || (UnityEngine.Object)(object)((Entity)plant).board == null)
		{
			return list;
		}
		try
		{
			Il2CppSystem.Collections.Generic.List<Zombie> allZombies = Lawnf.GetAllZombies(false);
			if (allZombies == null)
			{
				return list;
			}
			Transform transform = null;
			try
			{
				transform = ((Entity)plant).axis;
			}
			catch
			{
			}
			float num = ((transform != null) ? transform.position.x : ((Component)(object)plant).transform.position.x);
			int thePlantRow = plant.thePlantRow;
			float num2 = num - 0.7f;
			float num3 = range;
			try
			{
				Chomper val = ((Il2CppObjectBase)(object)plant).TryCast<Chomper>();
				if ((UnityEngine.Object)(object)val != null)
				{
					float chompRange = val.ChompRange;
					if (chompRange > num3)
					{
						num3 = chompRange;
					}
				}
			}
			catch
			{
			}
			float num4 = num + 1f + num3;
			for (int i = 0; i < allZombies.Count; i++)
			{
				Zombie val2 = allZombies[i];
				if (!((UnityEngine.Object)(object)val2 == null) && val2.Alive && !val2.beforeDying && val2.theZombieRow == thePlantRow)
				{
					float zombieX = GetZombieX(val2);
					float zombieHalfWidth = GetZombieHalfWidth(val2);
					if (zombieX + zombieHalfWidth >= num2 && zombieX - zombieHalfWidth <= num4)
					{
						list.Add(val2);
					}
				}
			}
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
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[究极幽噬战神] 索敌异常：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
		return list;
	}

	internal static float GetZombieX(Zombie z)
	{
		try
		{
			Transform axis = ((Entity)z).axis;
			if (axis != null)
			{
				return axis.position.x;
			}
		}
		catch
		{
		}
		return ((Component)(object)z).transform.position.x;
	}

	internal static float GetZombieHalfWidth(Zombie z)
	{
		if ((UnityEngine.Object)(object)z == null)
		{
			return 0f;
		}
		int instanceID = ((UnityEngine.Object)(object)z).GetInstanceID();
		if (HalfWidthCache.TryGetValue(instanceID, out var value))
		{
			return value;
		}
		float num = 0f;
		try
		{
			Collider2D component = ((Component)(object)z).GetComponent<Collider2D>();
			if (component != null)
			{
				num = component.bounds.extents.x;
			}
		}
		catch
		{
		}
		if (num <= 0f)
		{
			try
			{
				SpriteRenderer[] array = ((Component)(object)z).GetComponentsInChildren<SpriteRenderer>();
				if (array != null)
				{
					foreach (SpriteRenderer spriteRenderer in array)
					{
						if (spriteRenderer != null && spriteRenderer.bounds.extents.x > num)
						{
							num = spriteRenderer.bounds.extents.x;
						}
					}
				}
			}
			catch
			{
			}
		}
		if (num > 1.35f)
		{
			num = 1.35f;
		}
		if (num < 0f)
		{
			num = 0f;
		}
		if (HalfWidthCache.Count > 512)
		{
			HalfWidthCache.Clear();
		}
		HalfWidthCache[instanceID] = num;
		return num;
	}

	internal static void TrySelfTriggerBite(DevourChomperComponent comp)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		if (comp == null)
		{
			return;
		}
		try
		{
			Plant plant = (Plant)(object)comp.Plant;
			if ((UnityEngine.Object)(object)plant == null || (UnityEngine.Object)(object)((Entity)plant).board == null || (int)GameAPP.theGameStatus != 0)
			{
				return;
			}
			Animator anim = ((Entity)plant).anim;
			if (!(anim == null) && anim.speed != 0f && (int)plant.theStatus == 0)
			{
				Transform transform = null;
				try
				{
					transform = ((Entity)plant).axis;
				}
				catch
				{
				}
				float num = ((transform != null) ? transform.position.x : ((Component)(object)plant).transform.position.x);
				float num2 = num - 0.7f;
				float num3 = num + 1f;
				if (HasZombieInBand(plant, num2, num3))
				{
					anim.SetTrigger("bite");
					plant.theStatus = (PlantStatus)22;
					Core.Verbose($"[究极幽噬战神] 卡身位自触发开咬（列{plant.thePlantColumn} 行{plant.thePlantRow}，区间 [{num2:F2}, {num3:F2}]）");
				}
			}
		}
		catch
		{
		}
	}

	private static bool HasZombieInBand(Plant plant, float near, float far)
	{
		try
		{
			Il2CppSystem.Collections.Generic.List<Zombie> allZombies = Lawnf.GetAllZombies(false);
			if (allZombies == null)
			{
				return false;
			}
			int thePlantRow = plant.thePlantRow;
			for (int i = 0; i < allZombies.Count; i++)
			{
				Zombie val = allZombies[i];
				if (!((UnityEngine.Object)(object)val == null) && val.Alive && !val.beforeDying && val.theZombieRow == thePlantRow)
				{
					float zombieX = GetZombieX(val);
					float zombieHalfWidth = GetZombieHalfWidth(val);
					if (zombieX + zombieHalfWidth >= near && zombieX - zombieHalfWidth <= far)
					{
						return true;
					}
				}
			}
		}
		catch
		{
		}
		return false;
	}

	internal static void ResolveBite(DevourChomperComponent comp)
	{
		if (comp == null || (UnityEngine.Object)(object)comp.Plant == null)
		{
			return;
		}
		Plant plant = (Plant)(object)comp.Plant;
		Il2CppSystem.Collections.Generic.List<Zombie> list = CollectTargets(plant, 1.5f);
		if (list.Count != 0)
		{
			int num = 0;
			int num2 = (int)(1500f * comp.DamageMultiplier);
			for (int i = 0; i < list.Count; i++)
			{
				Zombie z = list[i];
				int damage = num2 + comp.CalcToughnessPercentDamage(z);
				num += ApplyDamage(z, damage, plant);
			}
			if (num > 0)
			{
				HealPlant(plant, num);
			}
			TryDevour(comp, list);
		}
	}

	internal static void FireLaser(DevourChomperComponent comp)
	{
		if (!(comp == null) && !((UnityEngine.Object)(object)comp.Plant == null))
		{
			DevourLaser.Fire((Plant)(object)comp.Plant, comp);
		}
	}

	internal static int ApplyDamage(Zombie z, int damage, Plant from)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)z == null || damage <= 0)
		{
			return 0;
		}
		long theHealth = z.theHealth;
		try
		{
			((Entity)z).TakeDamage(damage, (IDamageMaker)null, (DamageType)1, (PlantType)((!((UnityEngine.Object)(object)from != null)) ? (-1) : ((int)from.thePlantType)), false);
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
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[究极幽噬战神] 造成伤害异常：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
			return 0;
		}
		long theHealth2 = z.theHealth;
		long num = theHealth - theHealth2;
		if (num <= 0)
		{
			return 0;
		}
		if (num <= int.MaxValue)
		{
			return (int)num;
		}
		return int.MaxValue;
	}

	internal static void HealPlant(Plant plant, int amount)
	{
		if ((UnityEngine.Object)(object)plant == null || amount <= 0)
		{
			return;
		}
		try
		{
			long num = 96000L;
			long num2 = (long)plant.thePlantHealth + (long)amount;
			if (num2 > num)
			{
				num2 = num;
			}
			plant.thePlantHealth = (int)num2;
			plant.UpdateText();
		}
		catch
		{
		}
	}

	internal static void TryDevour(DevourChomperComponent comp, Il2CppSystem.Collections.Generic.List<Zombie> targets)
	{
		if (comp == null || (UnityEngine.Object)(object)comp.Plant == null || !comp.IsDevourReady || targets == null || targets.Count == 0)
		{
			return;
		}
		Plant plant = (Plant)(object)comp.Plant;
		Zombie val = null;
		for (int i = 0; i < targets.Count; i++)
		{
			Zombie val2 = targets[i];
			if (!((UnityEngine.Object)(object)val2 == null) && val2.Alive && !val2.beforeDying)
			{
				val = val2;
				break;
			}
		}
		if ((UnityEngine.Object)(object)val == null)
		{
			return;
		}
		bool flag = IsLeader(val);
		if (flag)
		{
			int damage = (int)(8000f * comp.DamageMultiplier);
			ApplyDamage(val, damage, plant);
		}
		else
		{
			try
			{
				val.Die(2);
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
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[究极幽噬战神] 吞食异常：");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
			}
		}
		DevourRow(plant, comp);
		HealPlant(plant, 96000);
		comp.FinishDevour();
		Core.Verbose($"[究极幽噬战神] 吞食触发（领袖={flag}），吞噬层数={comp.DevourStacks}，冷却 {40f}s");
	}

	private static void DevourRow(Plant plant, DevourChomperComponent comp)
	{
		try
		{
			Il2CppSystem.Collections.Generic.List<Zombie> allZombies = Lawnf.GetAllZombies(false);
			if (allZombies == null)
			{
				return;
			}
			int thePlantRow = plant.thePlantRow;
			for (int i = 0; i < allZombies.Count; i++)
			{
				Zombie val = allZombies[i];
				if ((UnityEngine.Object)(object)val == null || !val.Alive || val.beforeDying || val.theZombieRow != thePlantRow)
				{
					continue;
				}
				if (IsLeader(val))
				{
					ApplyDamage(val, (int)(8000f * comp.DamageMultiplier), plant);
					continue;
				}
				try
				{
					val.Die(2);
				}
				catch
				{
				}
			}
		}
		catch (Exception ex)
		{
			ManualLogSource log = Core.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(15, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[究极幽噬战神] 冲击波异常：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}

	internal static bool IsLeader(Zombie z)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)z == null)
		{
			return false;
		}
		try
		{
			return TypeMgr.IsBossZombie(z.theZombieType);
		}
		catch
		{
			return false;
		}
	}

	internal static bool IsGargantuar(Zombie z)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)z == null)
		{
			return false;
		}
		try
		{
			return TypeMgr.IsGargantuar(z.theZombieType);
		}
		catch
		{
			return false;
		}
	}

	internal static int CountRowZombies(Plant plant)
	{
		if ((UnityEngine.Object)(object)plant == null || (UnityEngine.Object)(object)((Entity)plant).board == null)
		{
			return 0;
		}
		int num = 0;
		try
		{
			Il2CppSystem.Collections.Generic.List<Zombie> allZombies = Lawnf.GetAllZombies(false);
			if (allZombies == null)
			{
				return 0;
			}
			int thePlantRow = plant.thePlantRow;
			for (int i = 0; i < allZombies.Count; i++)
			{
				Zombie val = allZombies[i];
				if ((UnityEngine.Object)(object)val != null && val.Alive && !val.beforeDying && val.theZombieRow == thePlantRow)
				{
					num++;
				}
			}
		}
		catch
		{
		}
		return num;
	}
}
