using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;

namespace SuccubusStarHypno.BepInEx;

internal static class SuccubusStarHypnoHelper
{
	private static readonly object _bulletInitLock = new object();

	private static readonly HashSet<IntPtr> _bulletInitDone = new HashSet<IntPtr>();

	public static int GetZombieTotalHealth(Zombie z)
	{
		if ((UnityEngine.Object)(object)z == null)
		{
			return 0;
		}
		int num = 0;
		try
		{
			num += (int)z.theHealth;
		}
		catch
		{
		}
		try
		{
			num += z.theFirstArmorHealth;
		}
		catch
		{
		}
		try
		{
			num += z.theSecondArmorHealth;
		}
		catch
		{
		}
		return num;
	}

	public static int GetZombieTotalMaxHealth(Zombie z)
	{
		if ((UnityEngine.Object)(object)z == null)
		{
			return 0;
		}
		int num = 0;
		try
		{
			num += (int)z.theMaxHealth;
		}
		catch
		{
		}
		try
		{
			num += z.theFirstArmorMaxHealth;
		}
		catch
		{
		}
		try
		{
			num += z.theSecondArmorMaxHealth;
		}
		catch
		{
		}
		return num;
	}

	public static bool IsZombieBelowHalfHP(Zombie z)
	{
		int zombieTotalMaxHealth = GetZombieTotalMaxHealth(z);
		if (zombieTotalMaxHealth > 0)
		{
			return (float)GetZombieTotalHealth(z) <= (float)zombieTotalMaxHealth * 0.5f;
		}
		return false;
	}

	public static int GetSuccubusPlantCount()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)Board.Instance == null)
			{
				return 1;
			}
			int num = 0;
			Il2CppArrayBase<Plant> componentsInChildren = ((Component)(object)Board.Instance).GetComponentsInChildren<Plant>();
			if (componentsInChildren != null)
			{
				foreach (Plant item in componentsInChildren)
				{
					if (!((UnityEngine.Object)(object)item == null) && (int)item.thePlantType == 4058)
					{
						num++;
					}
				}
			}
			return Math.Max(1, num);
		}
		catch
		{
			return 1;
		}
	}

	public static void StartBarrage(Zombie z, float duration, float multiplier, bool permanent, bool requirePlantPresence = false)
	{
		if (!((UnityEngine.Object)(object)z == null))
		{
			SuccubusMinionShooter succubusMinionShooter = ((Component)(object)z).gameObject.GetComponent<SuccubusMinionShooter>() ?? ((Component)(object)z).gameObject.AddComponent<SuccubusMinionShooter>();
			succubusMinionShooter.zombie = z;
			succubusMinionShooter.StartBarrage(duration, multiplier, permanent, requirePlantPresence);
		}
	}

	public static void ConvertToMinion(Zombie z, bool requirePlantPresence = false)
	{
		if ((UnityEngine.Object)(object)z == null)
		{
			return;
		}
		try
		{
			z.SetMindControl(0);
		}
		catch
		{
		}
		float multiplier = 2f;
		try
		{
			if (Core.BuffHeavenfallId >= 0 && Lawnf.TravelAdvanced((AdvBuff)Core.BuffHeavenfallId))
			{
				multiplier = 2.5f;
			}
		}
		catch
		{
		}
		StartBarrage(z, 999999f, multiplier, permanent: true, requirePlantPresence);
	}

	public static void SummonUltimateMindZombiesGlobal()
	{
		try
		{
			if ((UnityEngine.Object)(object)Board.Instance == null || (UnityEngine.Object)(object)CreateZombie.Instance == null)
			{
				return;
			}
			int rowNum = Board.Instance.rowNum;
			for (int i = 0; i < rowNum; i++)
			{
				int randomUltimateZombieId = GetRandomUltimateZombieId();
				float num = UnityEngine.Random.Range(-5f, 7f);
				try
				{
					Zombie val = CreateZombie.Instance.SetZombieWithMindControl(i, (ZombieType)randomUltimateZombieId, num, false);
					if ((UnityEngine.Object)(object)val != null)
					{
						Zombie component = ((Component)(object)val).GetComponent<Zombie>();
						if ((UnityEngine.Object)(object)component != null)
						{
							ConvertToMinion(component, requirePlantPresence: true);
						}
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

	private static int GetRandomUltimateZombieId()
	{
		int num = UnityEngine.Random.Range(0, 76);
		if (num < 11)
		{
			return 200 + num;
		}
		num -= 11;
		if (num < 12)
		{
			return 212 + num;
		}
		num -= 12;
		if (num < 3)
		{
			return 225 + num;
		}
		num -= 3;
		if (num < 14)
		{
			return 229 + num;
		}
		num -= 14;
		return 300 + num;
	}

	public static void SafeInitBullet(Bullet b)
	{
		if ((UnityEngine.Object)(object)b == null)
		{
			return;
		}
		IntPtr intPtr = IntPtr.Zero;
		try
		{
			intPtr = ((Il2CppObjectBase)(object)b).Pointer;
		}
		catch
		{
		}
		try
		{
			if ((UnityEngine.Object)(object)b.board == null && (UnityEngine.Object)(object)Board.Instance != null)
			{
				b.board = Board.Instance;
			}
		}
		catch
		{
		}
		try
		{
			try
			{
				if (((Component)(object)b).gameObject.GetComponent<Rigidbody2D>() == null)
				{
					Rigidbody2D rigidbody2D = ((Component)(object)b).gameObject.AddComponent<Rigidbody2D>();
					rigidbody2D.gravityScale = 0f;
					rigidbody2D.drag = 0f;
					rigidbody2D.angularDrag = 0f;
					rigidbody2D.constraints = RigidbodyConstraints2D.FreezeRotation;
					rigidbody2D.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
					rigidbody2D.interpolation = RigidbodyInterpolation2D.Interpolate;
					rigidbody2D.isKinematic = true;
				}
			}
			catch
			{
			}
			if (b is Bullet_ultimateStar)
			{
				if (((Component)(object)b).transform.childCount == 0)
				{
					GameObject gameObject = new GameObject("star");
					gameObject.transform.SetParent(((Component)(object)b).transform, worldPositionStays: false);
					gameObject.transform.localPosition = Vector3.zero;
					gameObject.transform.localRotation = Quaternion.identity;
					gameObject.transform.localScale = Vector3.one;
				}
				Transform child = ((Component)(object)b).transform.GetChild(0);
				if (child != null)
				{
					while (child.childCount < 2)
					{
						GameObject gameObject2 = new GameObject((child.childCount == 0) ? "skin0" : "skin1");
						gameObject2.transform.SetParent(child, worldPositionStays: false);
						gameObject2.transform.localPosition = Vector3.zero;
						gameObject2.transform.localRotation = Quaternion.identity;
						gameObject2.transform.localScale = Vector3.one;
					}
				}
			}
			else if (b is Bullet_star)
			{
				if (((Component)(object)b).transform.childCount == 0)
				{
					GameObject gameObject3 = new GameObject("star");
					gameObject3.transform.SetParent(((Component)(object)b).transform, worldPositionStays: false);
					gameObject3.transform.localPosition = Vector3.zero;
					gameObject3.transform.localRotation = Quaternion.identity;
					gameObject3.transform.localScale = Vector3.one;
				}
				else
				{
					Transform transform = ((Component)(object)b).transform.Find("star");
					if (transform != null && transform.GetSiblingIndex() != 0)
					{
						transform.SetAsFirstSibling();
					}
				}
			}
			else
			{
				if (((Component)(object)b).transform.Find("axis") == null)
				{
					GameObject gameObject4 = new GameObject("axis");
					gameObject4.transform.SetParent(((Component)(object)b).transform, worldPositionStays: false);
					gameObject4.transform.localPosition = Vector3.zero;
					gameObject4.transform.localRotation = Quaternion.identity;
					gameObject4.transform.localScale = Vector3.one;
				}
				if (((Component)(object)b).transform.Find("shadow") == null)
				{
					GameObject gameObject5 = new GameObject("shadow");
					gameObject5.transform.SetParent(((Component)(object)b).transform, worldPositionStays: false);
					gameObject5.transform.localPosition = Vector3.zero;
					gameObject5.transform.localRotation = Quaternion.identity;
					gameObject5.transform.localScale = Vector3.one;
				}
			}
		}
		catch
		{
		}
		try
		{
			if (intPtr != IntPtr.Zero)
			{
				lock (_bulletInitLock)
				{
					if (_bulletInitDone.Contains(intPtr))
					{
						return;
					}
					_bulletInitDone.Add(intPtr);
				}
			}
			b.InitData();
		}
		catch
		{
		}
	}

	public static void AttachStarMover(Bullet b, float speed, float lifeTime = 5f)
	{
		if ((UnityEngine.Object)(object)b == null)
		{
			return;
		}
		try
		{
			SuccubusStarBulletMover succubusStarBulletMover = ((Component)(object)b).gameObject.GetComponent<SuccubusStarBulletMover>() ?? ((Component)(object)b).gameObject.AddComponent<SuccubusStarBulletMover>();
			succubusStarBulletMover.bullet = b;
			succubusStarBulletMover.lifeTime = lifeTime;
			succubusStarBulletMover.speed = speed;
			Vector3 vector = ((Component)(object)b).transform.up;
			if (vector.sqrMagnitude < 0.0001f)
			{
				vector = Vector3.right;
			}
			succubusStarBulletMover.velocity = new Vector2(vector.x, vector.y).normalized * speed;
		}
		catch
		{
		}
	}

	public static Zombie FindBitingZombieNearPlant(Plant plant, float maxDx = 0.9f, float maxDy = 0.9f)
	{
		if ((UnityEngine.Object)(object)plant == null || (UnityEngine.Object)(object)((Entity)plant).board == null)
		{
			return null;
		}
		if ((UnityEngine.Object)(object)Board.Instance == null)
		{
			return null;
		}
		Zombie result = null;
		float num = float.MaxValue;
		foreach (Zombie item in Lawnf.GetZombiesByRow(plant.thePlantRow, false))
		{
			if ((UnityEngine.Object)(object)item == null || item.beforeDying || !item.isAttacking)
			{
				continue;
			}
			float num2 = Mathf.Abs(((Component)(object)item).transform.position.x - ((Component)(object)plant).transform.position.x);
			float num3 = Mathf.Abs(((Component)(object)item).transform.position.y - ((Component)(object)plant).transform.position.y);
			if (num2 <= maxDx && num3 <= maxDy)
			{
				float num4 = num2 + num3 * 0.5f;
				if (num4 < num)
				{
					num = num4;
					result = item;
				}
			}
		}
		return result;
	}
}
