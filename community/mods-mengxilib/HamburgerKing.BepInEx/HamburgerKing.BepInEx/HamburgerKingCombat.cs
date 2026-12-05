using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace HamburgerKing.BepInEx;

internal static class HamburgerKingCombat
{
	private const float MinVolleyGapSeconds = 0.08f;

	private static readonly float[] DiagonalAngles = new float[8] { 15f, -15f, 30f, -30f, 45f, -45f, 60f, -60f };

	private static readonly System.Random Rng = new System.Random();

	private static readonly HashSet<IntPtr> PierceBullets = new HashSet<IntPtr>();

	private static readonly Dictionary<IntPtr, float> LastVolleyTimeByPlant = new Dictionary<IntPtr, float>();

	internal static bool IsStarGlimmer(Plant plant)
	{
		if ((UnityEngine.Object)(object)plant == null)
		{
			return false;
		}
		try
		{
			return plant.starUp;
		}
		catch
		{
			return false;
		}
	}

	internal static bool IsPierceBullet(Bullet bullet)
	{
		if ((UnityEngine.Object)(object)bullet == null)
		{
			return false;
		}
		try
		{
			return ((Il2CppObjectBase)(object)bullet).Pointer != IntPtr.Zero && PierceBullets.Contains(((Il2CppObjectBase)(object)bullet).Pointer);
		}
		catch
		{
			return false;
		}
	}

	internal static void TrackPierceBullet(Bullet bullet)
	{
		if ((UnityEngine.Object)(object)bullet == null)
		{
			return;
		}
		try
		{
			if (((Il2CppObjectBase)(object)bullet).Pointer != IntPtr.Zero)
			{
				PierceBullets.Add(((Il2CppObjectBase)(object)bullet).Pointer);
			}
		}
		catch
		{
		}
	}

	internal static void ForgetPierceBullet(Bullet bullet)
	{
		if ((UnityEngine.Object)(object)bullet == null)
		{
			return;
		}
		try
		{
			if (((Il2CppObjectBase)(object)bullet).Pointer != IntPtr.Zero)
			{
				PierceBullets.Remove(((Il2CppObjectBase)(object)bullet).Pointer);
			}
		}
		catch
		{
		}
	}

	public static Bullet FireAttackVolley(Hamburger shooter)
	{
		if ((UnityEngine.Object)(object)shooter == null || ((Plant)shooter).isCrashed || (UnityEngine.Object)(object)CreateBullet.Instance == null)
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
		try
		{
			HamburgerKingBehaviour component = ((Component)(object)shooter).GetComponent<HamburgerKingBehaviour>();
			if (component != null)
			{
				component.StartAttackBurst();
				return null;
			}
		}
		catch
		{
		}
		return FireOneVolleyRound(shooter);
	}

	internal static Bullet FireOneVolleyRound(Hamburger shooter)
	{
		if ((UnityEngine.Object)(object)shooter == null || ((Plant)shooter).isCrashed || (UnityEngine.Object)(object)CreateBullet.Instance == null)
		{
			return null;
		}
		Transform transform;
		try
		{
			transform = ((((Plant)shooter).shoot != null) ? ((Plant)shooter).shoot : ((Entity)shooter).axis);
			if (transform == null)
			{
				transform = ((Component)(object)shooter).transform;
			}
		}
		catch
		{
			return null;
		}
		Vector3 position = transform.position;
		int thePlantRow = ((Plant)shooter).thePlantRow;
		int damage = ((((Plant)shooter).attackDamage > 0) ? ((Plant)shooter).attackDamage : 888);
		Bullet val = null;
		val = SpawnRandomBullet(position, thePlantRow, (BulletMoveWay)0, 0f, shooter, damage) ?? val;
		for (int i = 0; i < DiagonalAngles.Length; i++)
		{
			SpawnRandomBullet(position, thePlantRow, (BulletMoveWay)5, DiagonalAngles[i], shooter, damage);
		}
		return val;
	}

	private static Bullet SpawnRandomBullet(Vector3 pos, int row, BulletMoveWay moveWay, float zRotationDegrees, Hamburger shooter, int damage)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Invalid comparison between Unknown and I4
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Invalid comparison between Unknown and I4
		BulletType val = PickRandomBulletType();
		Bullet val2;
		try
		{
			val2 = CreateBullet.Instance.SetBullet(pos.x + 0.1f, pos.y, row, val, moveWay, false);
		}
		catch
		{
			return null;
		}
		if ((UnityEngine.Object)(object)val2 == null)
		{
			return null;
		}
		try
		{
			val2.Damage = damage;
			val2.from = (Plant)(object)shooter;
			val2.fromType = (PlantType)5172;
			if ((int)moveWay == 2)
			{
				if ((int)val2.MoveWay != 2)
				{
					val2.MoveWay = (BulletMoveWay)5;
				}
				if (((Component)(object)val2).transform != null)
				{
					((Component)(object)val2).transform.rotation = Quaternion.Euler(0f, 0f, zRotationDegrees);
				}
			}
			if (IsStarGlimmer((Plant)(object)shooter))
			{
				ConfigurePierceBullet(val2);
			}
		}
		catch
		{
		}
		return val2;
	}

	public static Bullet FireRandomPierceBullet(Hamburger shooter)
	{
		return FireAttackVolley(shooter);
	}

	private static BulletType PickRandomBulletType()
	{
		BulletType[] randomBulletTypes = Core.RandomBulletTypes;
		if (randomBulletTypes != null && randomBulletTypes.Length != 0)
		{
			return randomBulletTypes[Rng.Next(0, randomBulletTypes.Length)];
		}
		return (BulletType)0;
	}

	internal static void ConfigurePierceBullet(Bullet bullet)
	{
		if ((UnityEngine.Object)(object)bullet == null)
		{
			return;
		}
		try
		{
			bullet.hitCount = 0;
			bullet.maxHitCount = int.MaxValue;
			TrackPierceBullet(bullet);
		}
		catch
		{
		}
	}

	internal static void ApplyPierceHit(Bullet bullet, Zombie zombie)
	{
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Invalid comparison between Unknown and I4
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Invalid comparison between Unknown and I4
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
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
			num = 888;
		}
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
			try
			{
				zombie.BodyTakeDamage(num);
			}
			catch
			{
			}
		}
		try
		{
			if ((int)bullet.theBulletType == 55)
			{
				zombie.Buttered(4f, true);
			}
		}
		catch
		{
		}
		try
		{
			if ((int)bullet.theBulletType == 60)
			{
				zombie.SetCold(3f, 1, false);
				zombie.AddfreezeLevel(50, 0);
			}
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

	internal static void DropBigSun(Plant plant)
	{
		if ((UnityEngine.Object)(object)plant == null || plant.isCrashed || (UnityEngine.Object)(object)CreateItem.Instance == null)
		{
			return;
		}
		Vector3 vector = ((((Entity)plant).axis != null) ? ((Entity)plant).axis.position : ((Component)(object)plant).transform.position);
		vector.z = 0f;
		try
		{
			CreateItem.Instance.SetCoin(plant.thePlantColumn, plant.thePlantRow, 1, 0, vector, false);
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
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[HamburgerKing] 掉落大阳光失败：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}
}
