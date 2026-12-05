using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Computer.BepInEx;

internal static class ComputerZombieFreeze
{
	private struct SavedSpeed
	{
		internal float OriginSpeed;

		internal float Speed;

		internal float AnimSpeed;
	}

	private static readonly System.Collections.Generic.Dictionary<IntPtr, SavedSpeed> SavedByZombie = new System.Collections.Generic.Dictionary<IntPtr, SavedSpeed>();

	internal static void ResetLevel()
	{
		SavedByZombie.Clear();
	}

	internal static void ReleaseOnDeath(Zombie zombie)
	{
		if (!((UnityEngine.Object)(object)zombie == null) && SavedByZombie.TryGetValue(((Il2CppObjectBase)(object)zombie).Pointer, out var value))
		{
			RestoreSpeed(zombie, value);
			SavedByZombie.Remove(((Il2CppObjectBase)(object)zombie).Pointer);
		}
	}

	internal static void Tick()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		if (!((UnityEngine.Object)(object)Board.Instance == null))
		{
			_ = GameAPP.theGameStatus;
		}
		RestoreAllAndClear();
	}

	private static void TryRestoreStaleZombie(IntPtr key, SavedSpeed saved)
	{
		Board instance = Board.Instance;
		Il2CppSystem.Collections.Generic.List<Zombie> list = (((UnityEngine.Object)(object)instance != null) ? instance.zombieArray : null);
		if (list == null)
		{
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			Zombie val = list[i];
			if (!((UnityEngine.Object)(object)val == null) && !(((Il2CppObjectBase)(object)val).Pointer != key))
			{
				RestoreSpeed(val, saved);
				break;
			}
		}
	}

	private static bool AnyComputerAlive()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Invalid comparison between Unknown and I4
		try
		{
			Il2CppSystem.Collections.Generic.List<Plant> allPlants = Lawnf.GetAllPlants();
			if (allPlants == null)
			{
				return false;
			}
			for (int i = 0; i < allPlants.Count; i++)
			{
				Plant val = allPlants[i];
				if (!((UnityEngine.Object)(object)val == null) && (int)val.thePlantType == 5161 && !val.dying && val.thePlantHealth > 0)
				{
					return true;
				}
			}
		}
		catch
		{
		}
		return false;
	}

	private static bool CanFreeze(Zombie zombie)
	{
		try
		{
			if (zombie.beforeDying || zombie.isMindControlled)
			{
				return false;
			}
			if (!zombie.Alive || zombie.theHealth <= 0)
			{
				return false;
			}
		}
		catch
		{
			return false;
		}
		return true;
	}

	private static SavedSpeed CaptureSpeed(Zombie zombie)
	{
		SavedSpeed result = default;
		try
		{
			result.OriginSpeed = zombie.theOriginSpeed;
			result.Speed = zombie.theSpeed;
		}
		catch
		{
		}
		try
		{
			if (((Entity)zombie).anim != null)
			{
				result.AnimSpeed = ((Entity)zombie).anim.GetFloat("Speed");
			}
		}
		catch
		{
			result.AnimSpeed = ((result.Speed > 0.001f) ? result.Speed : 1f);
		}
		return result;
	}

	private static void EnforceFrozen(Zombie zombie, SavedSpeed saved)
	{
		try
		{
			zombie.theSpeed = 0f;
			zombie.theOriginSpeed = 0f;
		}
		catch
		{
		}
		try
		{
			if (((Entity)zombie).anim != null)
			{
				((Entity)zombie).anim.SetFloat("Speed", 0f);
			}
		}
		catch
		{
		}
		try
		{
			if (zombie.rb != null)
			{
				zombie.rb.velocity = Vector2.zero;
			}
		}
		catch
		{
		}
	}

	private static void RestoreAllAndClear()
	{
		if (SavedByZombie.Count != 0)
		{
			Board instance = Board.Instance;
			if ((((UnityEngine.Object)(object)instance != null) ? instance.zombieArray : null) != null)
			{
				Il2CppSystem.Collections.Generic.List<Zombie> zombieArray = Board.Instance.zombieArray;
				for (int i = 0; i < zombieArray.Count; i++)
				{
					Zombie val = zombieArray[i];
					if (!((UnityEngine.Object)(object)val == null) && SavedByZombie.TryGetValue(((Il2CppObjectBase)(object)val).Pointer, out var value))
					{
						RestoreSpeed(val, value);
					}
				}
				SavedByZombie.Clear();
				return;
			}
		}
		SavedByZombie.Clear();
	}

	private static void RestoreSpeed(Zombie zombie, SavedSpeed saved)
	{
		try
		{
			zombie.theOriginSpeed = saved.OriginSpeed;
			zombie.theSpeed = saved.Speed;
		}
		catch
		{
		}
		try
		{
			if (((Entity)zombie).anim != null)
			{
				float num = saved.AnimSpeed;
				if (num <= 0.001f)
				{
					num = ((saved.Speed > 0.001f) ? saved.Speed : saved.OriginSpeed);
				}
				if (num <= 0.001f)
				{
					num = 1f;
				}
				((Entity)zombie).anim.SetFloat("Speed", num);
			}
		}
		catch
		{
		}
	}
}
