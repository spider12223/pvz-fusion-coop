using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace UltimateFireHypno.BepInEx;

internal static class UltimateFireHypnoBulletUtil
{
	private const float SplashRadius = 1.05f;

	private const float CharmChance = 0.35f;

	private static readonly System.Collections.Generic.List<Zombie> SplashBuffer = new System.Collections.Generic.List<Zombie>(16);

	private static readonly System.Collections.Generic.List<Zombie> CharmBuffer = new System.Collections.Generic.List<Zombie>(8);

	internal static void HandleHitZombie(Bullet_puffLove bullet, Zombie zombie)
	{
		if (!((UnityEngine.Object)(object)bullet == null) && !((UnityEngine.Object)(object)zombie == null))
		{
			Bullet_firepuffLoveHitPatch.PreparePierceBullet((Bullet)(object)bullet);
			try
			{
				((Bullet)bullet).PlaySound(zombie);
			}
			catch
			{
			}
			try
			{
				Vector3 position = ((Component)(object)bullet).transform.position;
				global::MengxiLib.MelonLoader.ParticleBridge.SpawnLegacy(22, position, ((Bullet)bullet).theBulletRow, true);
			}
			catch
			{
			}
			try
			{
				System.Collections.Generic.HashSet<IntPtr> hitSet = Bullet_firepuffLoveHitPatch.GetHitSet((Bullet)(object)bullet);
				ProcessSplashHit((Bullet)(object)bullet, zombie.theZombieRow, GetHitCenterX((Bullet)(object)bullet), hitSet);
			}
			catch
			{
			}
			Bullet_firepuffLoveHitPatch.PreparePierceBullet((Bullet)(object)bullet);
		}
	}

	internal static void HandleHitLand(Bullet_puffLove bullet)
	{
		if ((UnityEngine.Object)(object)bullet == null)
		{
			return;
		}
		try
		{
			System.Collections.Generic.HashSet<IntPtr> hitSet = Bullet_firepuffLoveHitPatch.GetHitSet((Bullet)(object)bullet);
			ProcessSplashHit((Bullet)(object)bullet, ((Bullet)bullet).theBulletRow, GetHitCenterX((Bullet)(object)bullet), hitSet);
		}
		catch
		{
		}
		try
		{
			((Bullet)bullet).Die();
		}
		catch
		{
		}
	}

	private static float GetHitCenterX(Bullet bullet)
	{
		try
		{
			return ((Component)(object)bullet).transform.position.x;
		}
		catch
		{
			return 0f;
		}
	}

	private static void ProcessSplashHit(Bullet bullet, int row, float centerX, System.Collections.Generic.HashSet<IntPtr> hitSet)
	{
		CollectSplashTargets(row, centerX);
		if (SplashBuffer.Count == 0)
		{
			return;
		}
		CharmBuffer.Clear();
		for (int i = 0; i < SplashBuffer.Count; i++)
		{
			Zombie val = SplashBuffer[i];
			if (!((UnityEngine.Object)(object)val == null) && TryMarkZombieHit(val, hitSet))
			{
				ApplyHitEffects(bullet, val);
				if (UnityEngine.Random.value <= 0.35f)
				{
					CharmBuffer.Add(val);
				}
			}
		}
		for (int j = 0; j < CharmBuffer.Count; j++)
		{
			Zombie val2 = CharmBuffer[j];
			if (!((UnityEngine.Object)(object)val2 == null) && !val2.beforeDying && !val2.isMindControlled)
			{
				try
				{
					UltimateFireHypnoComponent.CharmZombie(val2);
				}
				catch
				{
				}
			}
		}
	}

	private static bool TryMarkZombieHit(Zombie zombie, System.Collections.Generic.HashSet<IntPtr> hitSet)
	{
		if ((UnityEngine.Object)(object)zombie == null || hitSet == null)
		{
			return false;
		}
		try
		{
			IntPtr pointer = ((Il2CppObjectBase)(object)zombie).Pointer;
			if (pointer == IntPtr.Zero)
			{
				return false;
			}
			return hitSet.Add(pointer);
		}
		catch
		{
			return false;
		}
	}

	private static void CollectSplashTargets(int row, float centerX)
	{
		SplashBuffer.Clear();
		if ((UnityEngine.Object)(object)Board.Instance == null)
		{
			return;
		}
		Il2CppSystem.Collections.Generic.List<Zombie> zombieArray = Board.Instance.zombieArray;
		if (zombieArray == null)
		{
			return;
		}
		for (int i = 0; i < zombieArray.Count; i++)
		{
			Zombie val = zombieArray[i];
			if (IsInSplashRange(val, row, centerX))
			{
				SplashBuffer.Add(val);
			}
		}
	}

	private static bool IsInSplashRange(Zombie zombie, int row, float centerX)
	{
		if ((UnityEngine.Object)(object)zombie == null)
		{
			return false;
		}
		try
		{
			if (!zombie.Alive || zombie.beforeDying || zombie.isMindControlled)
			{
				return false;
			}
			if (zombie.theZombieRow != row)
			{
				return false;
			}
			return Mathf.Abs(((((Entity)zombie).axis != null) ? ((Entity)zombie).axis.position.x : ((Component)(object)zombie).transform.position.x) - centerX) <= 1.05f;
		}
		catch
		{
			return false;
		}
	}

	private static void ApplyHitEffects(Bullet bullet, Zombie zombie)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)bullet == null || (UnityEngine.Object)(object)zombie == null)
		{
			return;
		}
		try
		{
			((Entity)zombie).TakeDamage(bullet.Damage, (IDamageMaker)null, (DamageType)0, bullet.fromType, false);
		}
		catch
		{
			try
			{
				zombie.BodyTakeDamage(bullet.Damage);
			}
			catch
			{
			}
		}
		try
		{
			zombie.SetJalaed();
		}
		catch
		{
		}
	}
}
