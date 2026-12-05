using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace ObsidianCaltropFortress.BepInEx;

[HarmonyPatch(typeof(Plant), "Crashed")]
internal static class PlantCrashedPatch
{
	private const int VEHICLE_CRASH_DAMAGE = 500;

	private static readonly System.Collections.Generic.HashSet<int> VehicleZombieIds = new System.Collections.Generic.HashSet<int>
	{
		16, 18, 20, 31, 112, 201, 216, 321, 322, 333,
		334
	};

	[HarmonyPrefix]
	public static bool Prefix(Plant __instance, ref Zombie zombie)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)__instance == null)
		{
			return true;
		}
		if ((UnityEngine.Object)(object)zombie == null)
		{
			return true;
		}
		if ((int)__instance.thePlantType != 1742)
		{
			return true;
		}
		bool flag = false;
		Zombie val = null;
		if ((UnityEngine.Object)(object)zombie != null && IsVehicleZombie(zombie) && IsZombieAtPlantPosition(zombie, __instance))
		{
			flag = true;
			val = zombie;
		}
		if (!flag)
		{
			val = FindVehicleAtPlantPosition(__instance);
			if ((UnityEngine.Object)(object)val != null)
			{
				flag = true;
			}
		}
		if (flag && (UnityEngine.Object)(object)val != null)
		{
			((Entity)__instance).TakeDamage(500, (IDamageMaker)null, (DamageType)0, (PlantType)(-1), false);
			KillVehicleInstantly(val);
			GameAPP.PlaySound(58, 0.5f, 1f);
			return false;
		}
		if ((UnityEngine.Object)(object)zombie != null)
		{
			if (IsVehicleZombie(zombie) && IsZombieAtPlantPosition(zombie, __instance))
			{
				((Entity)__instance).TakeDamage(500, (IDamageMaker)null, (DamageType)0, (PlantType)(-1), false);
				KillVehicleInstantly(zombie);
				GameAPP.PlaySound(58, 0.5f, 1f);
				return false;
			}
			PushBackZombie(zombie);
		}
		return false;
	}

	[HarmonyPostfix]
	public static void Postfix(Plant __instance, int level, int soundID, Zombie zombie)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)__instance == null || (int)__instance.thePlantType != 1742)
		{
			return;
		}
		bool flag = false;
		Zombie val = null;
		if ((UnityEngine.Object)(object)zombie != null && IsVehicleZombie(zombie) && IsZombieAtPlantPosition(zombie, __instance))
		{
			flag = true;
			val = zombie;
		}
		if (!flag)
		{
			val = FindVehicleAtPlantPosition(__instance);
			if ((UnityEngine.Object)(object)val != null)
			{
				flag = true;
			}
		}
		if (flag && (UnityEngine.Object)(object)val != null)
		{
			KillVehicleInstantly(val);
			GameAPP.PlaySound(58, 0.5f, 1f);
		}
	}

	private static bool IsZombieAtPlantPosition(Zombie zombie, Plant plant)
	{
		if ((UnityEngine.Object)(object)zombie == null || (UnityEngine.Object)(object)plant == null)
		{
			return false;
		}
		try
		{
			if (zombie.theZombieRow != plant.thePlantRow)
			{
				return false;
			}
			int zombieColumn = GetZombieColumn(zombie);
			int thePlantColumn = plant.thePlantColumn;
			return zombieColumn == thePlantColumn + 1 || zombieColumn == thePlantColumn + 2;
		}
		catch
		{
			return false;
		}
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

	private static Zombie FindVehicleAtPlantPosition(Plant plant)
	{
		if ((UnityEngine.Object)(object)plant == null || (UnityEngine.Object)(object)Board.Instance == null)
		{
			return null;
		}
		try
		{
			Il2CppSystem.Collections.Generic.List<Zombie> allZombies = Lawnf.GetAllZombies(false);
			if (allZombies == null)
			{
				return null;
			}
			foreach (Zombie item in allZombies)
			{
				if (!((UnityEngine.Object)(object)item == null) && !item.beforeDying && !item.isMindControlled && ((Component)(object)item).gameObject.activeInHierarchy && IsVehicleZombie(item) && IsZombieAtPlantPosition(item, plant))
				{
					return item;
				}
			}
		}
		catch
		{
		}
		return null;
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
			bool flag = false;
			if ((UnityEngine.Object)(object)Board.Instance != null && Lawnf.GetAllPlants() != null)
			{
				foreach (Plant allPlant in Lawnf.GetAllPlants())
				{
					if ((UnityEngine.Object)(object)allPlant == null || ((Component)(object)allPlant).gameObject == null || !((Component)(object)allPlant).gameObject.activeInHierarchy)
					{
						continue;
					}
					Type type = ((object)allPlant).GetType();
					string name = type.Name;
					if (!name.Contains("Caltrop") && !name.Contains("SpikeRock") && !name.Contains("Spike"))
					{
						continue;
					}
					try
					{
						MethodInfo method = type.GetMethod("KillCar", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
						if (method != null)
						{
							method.Invoke(allPlant, null);
							flag = true;
							break;
						}
					}
					catch
					{
					}
				}
			}
			if (flag)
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
			if ((UnityEngine.Object)(object)zombie != null && ((Component)(object)zombie).gameObject != null && ((Component)(object)zombie).gameObject.activeInHierarchy && !zombie.beforeDying && zombie.theHealth > 0)
			{
				try
				{
					zombie.BodyTakeDamage(999999);
				}
				catch
				{
				}
			}
			if ((UnityEngine.Object)(object)zombie != null && ((Component)(object)zombie).gameObject != null && ((Component)(object)zombie).gameObject.activeInHierarchy && !zombie.beforeDying && zombie.theHealth > 0)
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
		catch
		{
		}
	}

	private static void PushBackZombie(Zombie zombie)
	{
		if ((UnityEngine.Object)(object)zombie == null || ((Component)(object)zombie).transform == null)
		{
			return;
		}
		try
		{
			Vector3 position = ((Component)(object)zombie).transform.position;
			Vector3 position2 = new Vector3(position.x - 0.5f, position.y, position.z);
			((Component)(object)zombie).transform.position = position2;
		}
		catch
		{
		}
	}
}
