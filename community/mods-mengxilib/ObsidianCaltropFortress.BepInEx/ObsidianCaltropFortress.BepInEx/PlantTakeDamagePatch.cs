using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace ObsidianCaltropFortress.BepInEx;

[HarmonyPatch(typeof(Plant), "TakeDamage")]
internal static class PlantTakeDamagePatch
{
	private const int DamageCap = 1000;

	private static readonly System.Collections.Generic.HashSet<int> VehicleZombieIds = new System.Collections.Generic.HashSet<int>
	{
		16, 18, 20, 31, 112, 201, 216, 321, 322, 333,
		334
	};

	[HarmonyPrefix]
	public static bool Prefix(Plant __instance, ref int damage, ref int __state)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Invalid comparison between Unknown and I4
		__state = damage;
		if ((UnityEngine.Object)(object)__instance == null || (int)__instance.thePlantType != 1742)
		{
			return true;
		}
		if (damage > 1000)
		{
			damage = 1000;
		}
		return true;
	}

	[HarmonyPostfix]
	public static void Postfix(Plant __instance, int damage, DamageType damageType, int __state)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if ((int)__instance.thePlantType == 1742)
		{
			if (damage == 500)
			{
				HandlePossibleVehicleCrash(__instance);
			}
			ReflectDamageToAttackingZombies(__instance, __state);
		}
	}

	private static void HandlePossibleVehicleCrash(Plant plant)
	{
		if ((UnityEngine.Object)(object)plant == null || (UnityEngine.Object)(object)Board.Instance == null)
		{
			return;
		}
		try
		{
			Il2CppSystem.Collections.Generic.List<Zombie> allZombies = Lawnf.GetAllZombies(false);
			if (allZombies == null)
			{
				return;
			}
			int thePlantColumn = plant.thePlantColumn;
			int thePlantRow = plant.thePlantRow;
			foreach (Zombie item in allZombies)
			{
				if (!((UnityEngine.Object)(object)item == null) && !item.beforeDying && !item.isMindControlled && ((Component)(object)item).gameObject.activeInHierarchy && item.theZombieRow == thePlantRow && IsVehicleZombie(item))
				{
					int zombieColumn = GetZombieColumn(item);
					if (zombieColumn == thePlantColumn + 1 || zombieColumn == thePlantColumn + 2)
					{
						KillVehicleInstantly(item);
						GameAPP.PlaySound(58, 0.5f, 1f);
						break;
					}
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[玄钢堡垒坚果] 处理车辆碾压失败：" + ex.Message);
		}
	}

	private static bool IsVehicleZombie(Zombie zombie)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected I4, but got Unknown
		if ((UnityEngine.Object)(object)zombie == null)
		{
			return false;
		}
		if (TypeMgr.IsBossZombie(zombie.theZombieType))
		{
			return false;
		}
		if (TypeMgr.IsLeaderZombie(zombie.theZombieType))
		{
			return false;
		}
		ZombieType theZombieType = zombie.theZombieType;
		return VehicleZombieIds.Contains((int)theZombieType);
	}

	private static int GetZombieColumn(Zombie zombie)
	{
		if ((UnityEngine.Object)(object)zombie == null || (UnityEngine.Object)(object)Mouse.Instance == null)
		{
			return -1;
		}
		try
		{
			return Mouse.Instance.GetColumnFromX(((Component)(object)zombie).transform.position.x);
		}
		catch
		{
			return -1;
		}
	}

	private static void KillVehicleInstantly(Zombie zombie)
	{
		if ((UnityEngine.Object)(object)zombie == null || ((Component)(object)zombie).gameObject == null || !((Component)(object)zombie).gameObject.activeInHierarchy)
		{
			return;
		}
		try
		{
			if (zombie.beforeDying || zombie.theHealth <= 0)
			{
				return;
			}
			zombie.theHealth = 0L;
			zombie.beforeDying = true;
			try
			{
				zombie.Die(2);
			}
			catch
			{
			}
			if (((Component)(object)zombie).gameObject.activeInHierarchy && !zombie.beforeDying && zombie.theHealth > 0)
			{
				try
				{
					zombie.BodyTakeDamage(999999);
				}
				catch
				{
				}
			}
			if (((Component)(object)zombie).gameObject.activeInHierarchy && !zombie.beforeDying && zombie.theHealth > 0)
			{
				try
				{
					UnityEngine.Object.Destroy(((Component)(object)zombie).gameObject);
					return;
				}
				catch
				{
					return;
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[玄钢堡垒坚果] 秒杀车辆失败：" + ex.Message);
		}
	}

	private static void ReflectDamageToAttackingZombies(Plant plant, int damage)
	{
		if (damage <= 0)
		{
			return;
		}
		Vector3 position = ((Component)(object)plant).transform.position;
		foreach (Collider2D item in Physics2D.OverlapCircleAll(position, 1.5f))
		{
			if (item != null && item.TryGetComponent<Zombie>(out var component) && component.theZombieRow == plant.thePlantRow && !component.isMindControlled && ((Component)(object)component).gameObject.activeInHierarchy && !component.beforeDying && Mathf.Abs(((Component)(object)component).transform.position.x - position.x) < 1.5f)
			{
				component.BodyTakeDamage(damage);
			}
		}
	}
}
