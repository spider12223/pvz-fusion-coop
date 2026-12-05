using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Logging;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace SuperCherryGatling;

internal static class SuperCherryGatlingExtra
{
	internal const int ScatterCount = 8;

	internal const int SuperChancePercent = 10;

	internal const float NativeSuperChancePercent = 2f;

	internal const float NativeSuperChanceTravelPercent = 6f;

	private const int SuperChanceTravelBuff = 50;

	internal const int DamageTypeCherryExplode = 15;

	internal const float SinCosPhaseOffset = 0.5f;

	internal const float SuperWindowFallbackSeconds = 5f;

	internal static readonly bool EnableRightProtect = true;

	private const float ScatterJitter = 0.2f;

	private static readonly ManualLogSource Log = new BepInEx.Logging.ManualLogSource("SuperCherryGatling");

	private const float SuperShootTimer = 5f;

	private const int SuperBulletBonusType = 25;

	private const int SuperBulletBonusDamage = 20;

	private const int MultiBulletBonusType = 153;

	private const int MultiBulletBonusDamage = 10;

	private const float Shoot1LogThrottleSeconds = 5f;

	private static float _lastShoot1LogTime = -999f;

	internal static Bullet RunShoot1(SuperSnowGatling plant)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected I4, but got Unknown
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		float num = ResolveSuperChancePercent();
		int num2 = UnityEngine.Random.RandomRangeInt(0, 100);
		bool flag = !(num <= (float)num2) || ((Plant)plant).keepShooting;
		Board board = ((Entity)plant).board;
		bool flag2 = false;
		try
		{
			flag2 = (UnityEngine.Object)(object)board != null && board.boardTag.rogueShooting && (float)((Plant)plant).attributeCount > 100f - ((Plant)plant).attributeFloat;
		}
		catch (Exception e)
		{
			LogShoot1Failure(e);
		}
		if (flag2 | flag)
		{
			plant.SuperShoot(5f);
			return null;
		}
		int attributeCount = ((Plant)plant).attributeCount + 1;
		((Plant)plant).attributeCount = attributeCount;
		Transform shoot = ((Plant)plant).shoot;
		if (shoot == null)
		{
			return null;
		}
		if ((UnityEngine.Object)(object)CreateBullet.Instance == null)
		{
			return null;
		}
		Vector3 position = shoot.position;
		Bullet val = CreateBullet.Instance.SetBullet(position.x + 0.1f, position.y, ((Plant)plant).thePlantRow, ((Shooter)plant).GetBulletType(), (BulletMoveWay)0, false);
		if ((UnityEngine.Object)(object)val == null)
		{
			return null;
		}
		val.Damage = ((Plant)plant).attackDamage;
		switch ((int)val.theBulletType)
		{
		case 25:
			val.Damage += 20;
			break;
		case 153:
			val.Damage += 10;
			break;
		}
		val.fromType = ((Plant)plant).thePlantType;
		try
		{
			GameAPP.PlaySound(UnityEngine.Random.RandomRangeInt(3, 5), 0.5f, 1f);
		}
		catch (Exception e2)
		{
			LogShoot1Failure(e2);
		}
		return val;
	}

	internal static void LogShoot1Failure(Exception e)
	{
		try
		{
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			if (!(realtimeSinceStartup - _lastShoot1LogTime < 5f))
			{
				_lastShoot1LogTime = realtimeSinceStartup;
				Log.LogWarning("[SuperCherryGatling] 接管版 Shoot1 异常（已吞掉、未放行原生）：" + e);
			}
		}
		catch
		{
		}
	}

	internal static float ResolveSuperChancePercent()
	{
		float num = 10f;
		try
		{
			if (Lawnf.TravelUltimate((UltiBuff)50))
			{
				return num * 3f;
			}
		}
		catch
		{
		}
		return num;
	}

	internal static bool IsOurs(Plant plant)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		try
		{
			return (UnityEngine.Object)(object)plant != null && (int)plant.thePlantType == SuperCherryGatling.PlantID;
		}
		catch
		{
			return false;
		}
	}

	internal static bool IsSuperActive(SuperSnowGatling plant)
	{
		if ((UnityEngine.Object)(object)plant == null)
		{
			return false;
		}
		try
		{
			return plant.timer > 0f;
		}
		catch
		{
			return false;
		}
	}

	internal static SuperSnowGatling AsGatling(Plant plant)
	{
		if ((UnityEngine.Object)(object)plant == null)
		{
			return null;
		}
		try
		{
			return ((Il2CppObjectBase)(object)plant).TryCast<SuperSnowGatling>() ?? ((Component)(object)plant).GetComponent<SuperSnowGatling>();
		}
		catch
		{
			return null;
		}
	}

	internal static Plant FindRightNeighbour(Plant self)
	{
		if ((UnityEngine.Object)(object)self == null)
		{
			return null;
		}
		int thePlantRow;
		int thePlantColumn;
		try
		{
			thePlantRow = self.thePlantRow;
			thePlantColumn = self.thePlantColumn;
		}
		catch
		{
			return null;
		}
		Plant result = null;
		int num = int.MaxValue;
		try
		{
			foreach (Plant allPlant in Lawnf.GetAllPlants())
			{
				if (!((UnityEngine.Object)(object)allPlant == null) && allPlant != self && allPlant.thePlantRow == thePlantRow)
				{
					int thePlantColumn2 = allPlant.thePlantColumn;
					if (thePlantColumn2 > thePlantColumn && thePlantColumn2 < num)
					{
						result = allPlant;
						num = thePlantColumn2;
					}
				}
			}
		}
		catch
		{
		}
		return result;
	}

	internal static int RestoreHealthToMax(Plant target)
	{
		if ((UnityEngine.Object)(object)target == null)
		{
			return 0;
		}
		try
		{
			int thePlantMaxHealth = target.thePlantMaxHealth;
			int thePlantHealth = target.thePlantHealth;
			if (thePlantHealth >= thePlantMaxHealth)
			{
				return 0;
			}
			target.thePlantHealth = thePlantMaxHealth;
			target.UpdateText();
			return thePlantMaxHealth - thePlantHealth;
		}
		catch
		{
			return 0;
		}
	}

	internal static bool IsProtectedByOurGuardian(Plant victim)
	{
		if ((UnityEngine.Object)(object)victim == null || !EnableRightProtect)
		{
			return false;
		}
		if (IsOurs(victim))
		{
			return false;
		}
		try
		{
			foreach (Plant allPlant in Lawnf.GetAllPlants())
			{
				if (!((UnityEngine.Object)(object)allPlant == null) && IsOurs(allPlant) && IsSuperActive(AsGatling(allPlant)))
				{
					Plant val = FindRightNeighbour(allPlant);
					if ((UnityEngine.Object)(object)val != null && val == victim)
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

	internal static Plant FindOurGuardianOf(Plant victim)
	{
		if ((UnityEngine.Object)(object)victim == null || !EnableRightProtect)
		{
			return null;
		}
		if (IsOurs(victim))
		{
			return null;
		}
		try
		{
			foreach (Plant allPlant in Lawnf.GetAllPlants())
			{
				if (!((UnityEngine.Object)(object)allPlant == null) && IsOurs(allPlant) && IsSuperActive(AsGatling(allPlant)))
				{
					Plant val = FindRightNeighbour(allPlant);
					if ((UnityEngine.Object)(object)val != null && val == victim)
					{
						return allPlant;
					}
				}
			}
		}
		catch
		{
		}
		return null;
	}

	internal static void FireExtras(SuperSnowGatling plant, Bullet src)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)plant == null)
		{
			return;
		}
		CreateBullet val;
		try
		{
			val = CreateBullet.Instance;
		}
		catch
		{
			val = null;
		}
		if ((UnityEngine.Object)(object)val == null)
		{
			return;
		}
		Vector3 vector = ResolveOrigin(plant, src);
		int thePlantRow = ((Plant)plant).thePlantRow;
		BulletType val2 = (BulletType)SuperCherryGatling.BulletID;
		int damage = 300;
		float num = 0f;
		try
		{
			if ((UnityEngine.Object)(object)src != null)
			{
				damage = src.Damage;
				num = src.normalSpeed;
			}
			else if (((Plant)plant).attackDamage > 0)
			{
				damage = ((Plant)plant).attackDamage;
			}
		}
		catch
		{
		}
		for (int i = 0; i < 8; i++)
		{
			try
			{
				Vector3 vector2 = vector + new Vector3(UnityEngine.Random.Range(-0.2f, 0.2f), UnityEngine.Random.Range(-0.2f, 0.2f));
				Bullet val3 = val.SetBullet(vector2.x, vector2.y, thePlantRow, val2, (BulletMoveWay)5, false);
				if (!((UnityEngine.Object)(object)val3 == null))
				{
					val3.from = (Plant)(object)plant;
					val3.fromType = ((Plant)plant).thePlantType;
					val3.theBulletRow = thePlantRow;
					if (num > 0f)
					{
						val3.normalSpeed = num;
					}
					val3.Damage = damage;
					((Component)(object)val3).transform.Rotate(0f, 0f, UnityEngine.Random.Range(-7.5f, 8f));
				}
			}
			catch
			{
			}
		}
		SpawnSinCos(plant, val, vector, val2, damage, thePlantRow - 1);
		SpawnSinCos(plant, val, vector, val2, damage, thePlantRow + 1);
	}

	private static void SpawnSinCos(SuperSnowGatling plant, CreateBullet creator, Vector3 pos, BulletType type, int damage, int row)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		int num = 5;
		try
		{
			if ((UnityEngine.Object)(object)((Entity)plant).board != null)
			{
				num = ((Entity)plant).board.rowNum;
			}
		}
		catch
		{
		}
		if (row < 0 || row >= num)
		{
			return;
		}
		try
		{
			Bullet val = creator.SetBullet(pos.x, pos.y, row, type, (BulletMoveWay)13, false);
			if ((UnityEngine.Object)(object)val != null)
			{
				val.Damage = damage;
				val.from = (Plant)(object)plant;
				val.fromType = ((Plant)plant).thePlantType;
				val.theBulletRow = row;
			}
			Bullet val2 = creator.SetBullet(pos.x, pos.y, row, type, (BulletMoveWay)13, false);
			if ((UnityEngine.Object)(object)val2 != null)
			{
				val2.Damage = damage;
				val2.theExistTime = 0.5f;
				val2.from = (Plant)(object)plant;
				val2.fromType = ((Plant)plant).thePlantType;
				val2.theBulletRow = row;
			}
		}
		catch
		{
		}
	}

	private static Vector3 ResolveOrigin(SuperSnowGatling plant, Bullet src)
	{
		try
		{
			if ((UnityEngine.Object)(object)src != null)
			{
				return ((Component)(object)src).transform.position;
			}
		}
		catch
		{
		}
		try
		{
			if (((Plant)plant).shoot != null)
			{
				return ((Plant)plant).shoot.position;
			}
		}
		catch
		{
		}
		return ((Component)(object)plant).transform.position;
	}

	internal static void EnsureShoot(Plant plant)
	{
		if ((UnityEngine.Object)(object)plant == null)
		{
			return;
		}
		try
		{
			if (plant.shoot != null)
			{
				return;
			}
			Transform transform = FindDeep(((Component)(object)plant).transform, "Shoot");
			if (transform != null)
			{
				plant.shoot = transform;
				return;
			}
			if (((Component)(object)plant).transform.childCount > 0)
			{
				Transform child = ((Component)(object)plant).transform.GetChild(0);
				if (child != null && child.childCount > 3)
				{
					plant.shoot = child.GetChild(3);
					return;
				}
			}
			Log.LogWarning("[SuperCherryGatling] 未找到出弹点节点 \"Shoot\"，本株将无法发射");
		}
		catch (Exception ex)
		{
			Log.LogWarning("[SuperCherryGatling] 出弹点定位失败：" + ex.Message);
		}
	}

	private static Transform FindDeep(Transform root, string name)
	{
		if (root == null)
		{
			return null;
		}
		if (root.name == name)
		{
			return root;
		}
		int childCount = root.childCount;
		for (int i = 0; i < childCount; i++)
		{
			Transform transform = FindDeep(root.GetChild(i), name);
			if (transform != null)
			{
				return transform;
			}
		}
		return null;
	}
}
