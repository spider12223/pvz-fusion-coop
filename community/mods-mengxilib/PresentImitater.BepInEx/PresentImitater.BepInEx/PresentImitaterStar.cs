using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace PresentImitater.BepInEx;

internal static class PresentImitaterStar
{
	public const int StarChancePercent = 10;

	public static bool Roll()
	{
		try
		{
			return UnityEngine.Random.Range(1, 101) <= 10;
		}
		catch
		{
			return false;
		}
	}

	public static bool IsStar(Plant plant)
	{
		if ((UnityEngine.Object)(object)plant == null)
		{
			return false;
		}
		try
		{
			if (plant.starUp)
			{
				return true;
			}
			Imitater val = ((Il2CppObjectBase)(object)plant).TryCast<Imitater>();
			return (UnityEngine.Object)(object)val != null && val.star;
		}
		catch
		{
			return false;
		}
	}

	public static void Apply(Plant plant)
	{
		if ((UnityEngine.Object)(object)plant == null)
		{
			return;
		}
		try
		{
			if (IsStar(plant))
			{
				return;
			}
			try
			{
				plant.StarUp();
			}
			catch (Exception ex)
			{
				LogWarning("[礼盒模仿者] Plant.StarUp() 抛异常（已忽略）: " + ex.Message);
			}
			plant.starUp = true;
			try
			{
				Imitater val = ((Il2CppObjectBase)(object)plant).TryCast<Imitater>();
				if ((UnityEngine.Object)(object)val != null)
				{
					val.star = true;
				}
			}
			catch
			{
			}
			EnableStarVisualNodes(plant);
			try
			{
				plant.UpdateStarIcon();
			}
			catch
			{
			}
			try
			{
				plant.UpdateText();
			}
			catch
			{
			}
		}
		catch (Exception ex2)
		{
			LogWarning("[礼盒模仿者] 施加星辉状态失败: " + ex2.Message);
		}
	}

	public static void DropCard(Vector2 position, PlantType type, bool star, bool refundSun)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			DroppedCard val = Lawnf.SetDroppedCard(position, type, 0);
			if (star && (UnityEngine.Object)(object)val != null)
			{
				try
				{
					((CardUI)val).plantAction = (Action<Plant>)OnMimickedPlantPlanted;
				}
				catch (Exception ex)
				{
					LogWarning("[礼盒模仿者] 挂星辉 plantAction 失败: " + ex.Message);
				}
			}
			if (refundSun)
			{
				PresentImitaterPatches.SetNextPlantRefundSun(75);
			}
		}
		catch (Exception ex2)
		{
			LogWarning("[礼盒模仿者] 掉落卡片失败: " + ex2.Message);
		}
	}

	private static void OnMimickedPlantPlanted(Plant plant)
	{
		try
		{
			Apply(plant);
		}
		catch (Exception ex)
		{
			LogWarning("[礼盒模仿者] 种植回调上星失败: " + ex.Message);
		}
	}

	public static void KillMimic(Plant plant)
	{
		try
		{
			if ((UnityEngine.Object)(object)plant != null)
			{
				plant.Die((Plant.DieReason)2);
			}
		}
		catch (Exception ex)
		{
			LogWarning("[礼盒模仿者] Die 失败: " + ex.Message);
		}
	}

	private static void EnableStarVisualNodes(Plant plant)
	{
		try
		{
			Transform transform = ((Component)(object)plant).transform;
			if (transform == null)
			{
				return;
			}
			int childCount = transform.childCount;
			for (int i = 0; i < childCount; i++)
			{
				Transform child = transform.GetChild(i);
				if (child == null)
				{
					continue;
				}
				string name = child.name;
				if (!string.IsNullOrEmpty(name) && (name.StartsWith("Star", StringComparison.OrdinalIgnoreCase) || name.IndexOf("星辉", StringComparison.Ordinal) >= 0))
				{
					try
					{
						child.gameObject.SetActive(value: true);
					}
					catch
					{
					}
				}
			}
		}
		catch
		{
		}
	}

	internal static void LogInfo(string message)
	{
	}

	internal static void LogWarning(string message)
	{
		((Core.Instance != null) ? Core.Instance.Log : null)?.LogWarning(message);
	}
}
