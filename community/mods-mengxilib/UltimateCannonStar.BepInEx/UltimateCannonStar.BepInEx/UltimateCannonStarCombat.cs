using Lawnf = Il2Cpp.Lawnf;
using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using Il2CppCore;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace UltimateCannonStar.BepInEx;

internal static class UltimateCannonStarCombat
{
	public static bool IsBuffBossActive()
	{
		if (Core.BuffBossId >= 0)
		{
			return Lawnf.TravelAdvanced((AdvBuff)Core.BuffBossId);
		}
		return false;
	}

	public static int GetDamageForZombie(int baseDamage, Zombie zombie)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)zombie == null || !IsBuffBossActive())
		{
			return baseDamage;
		}
		try
		{
			if (TypeMgr.IsLeaderZombie(zombie.theZombieType))
			{
				return Mathf.RoundToInt((float)baseDamage * 2.5f);
			}
			if (TypeMgr.UltimateZombie(zombie.theZombieType))
			{
				return Mathf.RoundToInt((float)baseDamage * 1.2f);
			}
		}
		catch
		{
		}
		return baseDamage;
	}

	public static void ConfigureCannonBullet(Bullet bullet, UltimateStar plant, int damage)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)bullet == null)
		{
			return;
		}
		try
		{
			bullet.Damage = damage;
			bullet.from = (Plant)(object)plant;
			bullet.fromType = (PlantType)5160;
			bullet.hitCount = 0;
			bullet.maxHitCount = int.MaxValue;
			if ((int)bullet.MoveWay != 3)
			{
				bullet.MoveWay = (BulletMoveWay)3;
			}
			if ((UnityEngine.Object)(object)bullet.board == null && (UnityEngine.Object)(object)Board.Instance != null)
			{
				bullet.board = Board.Instance;
			}
		}
		catch
		{
		}
		UltimateCannonStarPatches.SafeInitBullet(bullet);
		AttachBulletDriver(bullet);
	}

	public static Bullet FireBullet(UltimateStar plant, Transform shootPoint, int damage)
	{
		if ((UnityEngine.Object)(object)plant == null || (UnityEngine.Object)(object)CreateBullet.Instance == null)
		{
			return null;
		}
		Transform transform = ((shootPoint != null) ? shootPoint : ((Entity)plant).axis);
		if (transform == null)
		{
			transform = ((Component)(object)plant).transform;
		}
		Vector3 position = transform.position;
		Bullet val;
		try
		{
			val = CreateBullet.Instance.SetBullet(position.x, position.y, ((Plant)plant).thePlantRow, (BulletType)51601, (BulletMoveWay)3, false);
		}
		catch
		{
			return null;
		}
		if ((UnityEngine.Object)(object)val == null)
		{
			return null;
		}
		if (shootPoint != null && ((Component)(object)val).transform != null)
		{
			try
			{
				((Component)(object)val).transform.rotation = Quaternion.Euler(0f, 0f, GetShootDirection(shootPoint));
			}
			catch
			{
			}
		}
		ConfigureCannonBullet(val, plant, damage);
		return val;
	}

	public static void ApplyBulletHit(Bullet bullet, Zombie zombie)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)bullet == null || (UnityEngine.Object)(object)zombie == null)
		{
			return;
		}
		try
		{
			if (zombie.isMindControlled || zombie.beforeDying)
			{
				return;
			}
		}
		catch
		{
			return;
		}
		try
		{
			bullet.hitCount = 0;
			bullet.maxHitCount = int.MaxValue;
		}
		catch
		{
		}
		int num = bullet.Damage;
		if (num <= 0)
		{
			num = 54;
		}
		num = GetDamageForZombie(num, zombie);
		try
		{
			if ((UnityEngine.Object)(object)bullet.from != null)
			{
				_ = bullet.from.thePlantType;
			}
		}
		catch
		{
		}
		try
		{
			zombie.BodyTakeDamage(num);
		}
		catch
		{
		}
		try
		{
			bullet.PlaySound(zombie);
		}
		catch
		{
		}
	}

	public static void SpawnMeteor(Zombie preferredTarget = null, bool playSummonAnim = true)
	{
		if (Core.MeteorPrefab == null || (UnityEngine.Object)(object)Board.Instance == null)
		{
			return;
		}
		if (playSummonAnim)
		{
			PlaySummonOnAllPlants();
		}
		try
		{
			Zombie val = preferredTarget ?? PickRandomZombie();
			Vector2 zombieTargetPosition = GetZombieTargetPosition(val);
			GameObject gameObject = UnityEngine.Object.Instantiate(Core.MeteorPrefab, ((Component)(object)Board.Instance).transform);
			if (!(gameObject == null))
			{
				gameObject.name = "UltimateCannonStarMeteorite";
				DisableVanillaBigStar(gameObject);
				CannonStarMeteorBehaviour cannonStarMeteorBehaviour = gameObject.GetComponent<CannonStarMeteorBehaviour>();
				if (cannonStarMeteorBehaviour == null)
				{
					cannonStarMeteorBehaviour = gameObject.AddComponent<CannonStarMeteorBehaviour>();
				}
				cannonStarMeteorBehaviour.Init(zombieTargetPosition, val);
			}
		}
		catch (Exception ex)
		{
			Core instance = Core.Instance;
			if (instance != null)
			{
				ManualLogSource log = instance.Log;
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(29, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[UltimateCannonStar] 召唤坠星失败: ");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}

	public static void SpawnMeteors(int count)
	{
		if (count > 0)
		{
			PlaySummonOnAllPlants();
			for (int i = 0; i < count; i++)
			{
				SpawnMeteor(null, playSummonAnim: false);
			}
		}
	}

	public static void PlaySummonOnAllPlants()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Invalid comparison between Unknown and I4
		try
		{
			Il2CppSystem.Collections.Generic.List<Plant> allPlants = Lawnf.GetAllPlants();
			if (allPlants == null)
			{
				return;
			}
			for (int i = 0; i < allPlants.Count; i++)
			{
				Plant val = allPlants[i];
				if ((UnityEngine.Object)(object)val == null || (int)val.thePlantType != 5160)
				{
					continue;
				}
				UltimateStar val2 = (UltimateStar)(object)((val is UltimateStar) ? val : null);
				if ((UnityEngine.Object)(object)val2 != null)
				{
					try
					{
						if (((Entity)val2).anim != null)
						{
							((Entity)val2).anim.SetTrigger("summon");
						}
					}
					catch
					{
					}
				}
				try
				{
					UltimateCannonStarComponent component = ((Component)(object)val).GetComponent<UltimateCannonStarComponent>();
					if (component != null)
					{
						component.PlaySummonAnimatorLayer();
					}
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
	}

	private static void DisableVanillaBigStar(GameObject go)
	{
		if (go == null)
		{
			return;
		}
		try
		{
			BigStar component = go.GetComponent<BigStar>();
			if ((UnityEngine.Object)(object)component != null)
			{
				((Behaviour)(object)component).enabled = false;
			}
		}
		catch
		{
		}
	}

	public static void OnMeteorCrash(Vector3 crashPos, Zombie preferredTarget = null)
	{
		try
		{
			global::MengxiLib.MelonLoader.ParticleBridge.SpawnLegacy(49, crashPos, 2, true);
		}
		catch
		{
		}
		Zombie val = ResolveMeteorDamageTarget(crashPos, preferredTarget);
		if ((UnityEngine.Object)(object)val == null)
		{
			return;
		}
		try
		{
			if (!val.isMindControlled && !val.beforeDying)
			{
				int damageForZombie = GetDamageForZombie(2000, val);
				val.BodyTakeDamage(damageForZombie);
			}
		}
		catch
		{
			try
			{
				val.BodyTakeDamage(2000);
			}
			catch
			{
			}
		}
	}

	private static Zombie ResolveMeteorDamageTarget(Vector3 crashPos, Zombie preferredTarget)
	{
		if (IsValidMeteorTarget(preferredTarget))
		{
			return preferredTarget;
		}
		Zombie val = FindNearestZombieAt(crashPos, 1.5f);
		if (IsValidMeteorTarget(val))
		{
			return val;
		}
		return PickRandomZombie();
	}

	private static bool IsValidMeteorTarget(Zombie zombie)
	{
		if ((UnityEngine.Object)(object)zombie == null)
		{
			return false;
		}
		try
		{
			return ((Component)(object)zombie).gameObject != null && ((Component)(object)zombie).gameObject.activeInHierarchy && !zombie.isMindControlled && !zombie.beforeDying;
		}
		catch
		{
			return false;
		}
	}

	private static Zombie FindNearestZombieAt(Vector3 pos, float maxDistance)
	{
		Board instance = Board.Instance;
		Il2CppSystem.Collections.Generic.List<Zombie> list = (((UnityEngine.Object)(object)instance != null) ? instance.zombieArray : null);
		if (list == null)
		{
			return null;
		}
		Zombie result = null;
		float num = maxDistance * maxDistance;
		for (int i = 0; i < list.Count; i++)
		{
			Zombie val = list[i];
			if (IsValidMeteorTarget(val))
			{
				Vector3 position = ((Component)(object)val).transform.position;
				float num2 = position.x - pos.x;
				float num3 = position.y - pos.y;
				float num4 = num2 * num2 + num3 * num3;
				if (num4 <= num)
				{
					num = num4;
					result = val;
				}
			}
		}
		return result;
	}

	public static void HandlePlantDeath(UltimateStar plant)
	{
		if ((UnityEngine.Object)(object)plant == null || (UnityEngine.Object)(object)Board.Instance == null)
		{
			return;
		}
		try
		{
			if (Board.Instance.theMoney >= 591601)
			{
				Board.Instance.UseMoney(591601);
			}
		}
		catch
		{
		}
		try
		{
			if (Board.Instance.theSun >= 53)
			{
				Board.Instance.UseSun(53f);
			}
		}
		catch
		{
		}
		try
		{
			if ((UnityEngine.Object)(object)InGameText.Instance != null)
			{
				InGameText.Instance.ShowText("Oops, I don't have any slime ang!", 3f, false, -400f);
			}
		}
		catch
		{
		}
		ApplyDeathEffectsToAllZombies();
	}

	private static void ApplyDeathEffectsToAllZombies()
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
			if (!((UnityEngine.Object)(object)val == null) && ((Component)(object)val).gameObject.activeInHierarchy && !val.beforeDying)
			{
				try
				{
					DamageSecondArmorPercent(val, 0.1f);
					TryKillHorseMount(val);
				}
				catch
				{
				}
			}
		}
	}

	private static void DamageSecondArmorPercent(Zombie zombie, float percent)
	{
		if ((UnityEngine.Object)(object)zombie == null)
		{
			return;
		}
		int num = 0;
		try
		{
			num = zombie.theSecondArmorHealth;
		}
		catch
		{
			return;
		}
		if (num <= 0)
		{
			return;
		}
		int num2 = Mathf.Max(1, Mathf.CeilToInt((float)num * percent));
		try
		{
			zombie.theSecondArmorHealth = Mathf.Max(0, num - num2);
		}
		catch
		{
		}
	}

	private static void TryKillHorseMount(Zombie zombie)
	{
		if ((UnityEngine.Object)(object)zombie == null)
		{
			return;
		}
		try
		{
			HorseZombie val = (HorseZombie)(object)((zombie is HorseZombie) ? zombie : null);
			if ((UnityEngine.Object)(object)val != null && (UnityEngine.Object)(object)val.superHorse != null)
			{
				SuperHorse superHorse = val.superHorse;
				if (!((Zombie)superHorse).beforeDying)
				{
					((Zombie)superHorse).Die(0);
				}
				return;
			}
		}
		catch
		{
		}
		try
		{
			Component componentInChildren = ((Component)(object)zombie).gameObject.GetComponentInChildren(Il2CppType.Of<SuperHorse>());
			if (componentInChildren != null)
			{
				SuperHorse val2 = ((Il2CppObjectBase)componentInChildren).TryCast<SuperHorse>();
				if ((UnityEngine.Object)(object)val2 != null && !((Zombie)val2).beforeDying)
				{
					((Zombie)val2).Die(0);
				}
			}
		}
		catch
		{
		}
	}

	public static Zombie PickRandomZombie()
	{
		Board instance = Board.Instance;
		Il2CppSystem.Collections.Generic.List<Zombie> list = (((UnityEngine.Object)(object)instance != null) ? instance.zombieArray : null);
		if (list == null || list.Count == 0)
		{
			return null;
		}
		System.Collections.Generic.List<Zombie> list2 = new System.Collections.Generic.List<Zombie>();
		for (int i = 0; i < list.Count; i++)
		{
			Zombie val = list[i];
			if (!((UnityEngine.Object)(object)val == null) && ((Component)(object)val).gameObject.activeInHierarchy && !val.isMindControlled && !val.beforeDying)
			{
				list2.Add(val);
			}
		}
		if (list2.Count == 0)
		{
			return null;
		}
		return list2[UnityEngine.Random.Range(0, list2.Count)];
	}

	public static Vector2 GetZombieTargetPosition(Zombie zombie)
	{
		if ((UnityEngine.Object)(object)zombie == null)
		{
			return GetRandomBoardPosition();
		}
		try
		{
			if (zombie.col != null && zombie.col.bounds.size.sqrMagnitude > 0f)
			{
				return new Vector2(zombie.col.bounds.center.x, zombie.col.bounds.center.y);
			}
		}
		catch
		{
		}
		return new Vector2(((Component)(object)zombie).transform.position.x, ((Component)(object)zombie).transform.position.y);
	}

	public static Vector2 GetRandomBoardPosition()
	{
		try
		{
			if ((UnityEngine.Object)(object)Board.Instance != null && (UnityEngine.Object)(object)Mouse.Instance != null)
			{
				int num = UnityEngine.Random.Range(0, Board.Instance.columnNum);
				int num2 = UnityEngine.Random.Range(0, Board.Instance.rowNum);
				return new Vector2(Mouse.Instance.GetBoxXFromColumn(num), Mouse.Instance.GetBoxYFromRow(num2));
			}
		}
		catch
		{
		}
		return Vector2.zero;
	}

	private static float GetShootDirection(Transform shootPoint)
	{
		if (shootPoint == null)
		{
			return 0f;
		}
		return shootPoint.name switch
		{
			"Shoot5" => 315f, 
			"Shoot4" => 0f, 
			"Shoot3" => 180f, 
			"Shoot2" => 225f, 
			"Shoot1" => 90f, 
			_ => shootPoint.eulerAngles.z, 
		};
	}

	private static void AttachBulletDriver(Bullet bullet)
	{
		if ((UnityEngine.Object)(object)bullet == null)
		{
			return;
		}
		try
		{
			CannonStarBulletDriver cannonStarBulletDriver = ((Component)(object)bullet).gameObject.GetComponent<CannonStarBulletDriver>();
			if (cannonStarBulletDriver == null)
			{
				cannonStarBulletDriver = ((Component)(object)bullet).gameObject.AddComponent<CannonStarBulletDriver>();
			}
			cannonStarBulletDriver.Bind(bullet);
		}
		catch
		{
		}
	}
}
