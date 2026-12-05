using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace UltimateCherrySpruce;

public class Bullet_CherrySpruce : MonoBehaviour
{
	public static int BulletID = 1991;

	private float lifetime = 5f;

	private float currentLifetime;

	private float explosionTimer;

	private const float DEFAULT_EXPLOSION_INTERVAL = 1f;

	private bool isInitialized;

	public Bullet_shulkLeaf_ultimate bullet => gameObject.GetComponent<Bullet_shulkLeaf_ultimate>();

	public Bullet_CherrySpruce()
		: base(ClassInjector.DerivedConstructorPointer<Bullet_CherrySpruce>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public Bullet_CherrySpruce(IntPtr i)
		: base(i)
	{
	}

	public void Start()
	{
		Initialize();
	}

	public void OnEnable()
	{
		Initialize();
	}

	private void Initialize()
	{
		if (!isInitialized && !((UnityEngine.Object)(object)bullet == null))
		{
			if (!IsCherrySpruceBullet())
			{
				UnityEngine.Object.Destroy(this);
				return;
			}
			((Bullet)bullet).maxHitCount = int.MaxValue;
			currentLifetime = 0f;
			explosionTimer = 0f;
			isInitialized = true;
		}
	}

	public void Update()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)bullet == null)
		{
			UnityEngine.Object.Destroy(this);
			return;
		}
		if (!IsCherrySpruceBullet())
		{
			UnityEngine.Object.Destroy(this);
			return;
		}
		if (!isInitialized)
		{
			Initialize();
		}
		_ = GameAPP.theGameStatus;
	}

	private void TriggerCherryExplosion()
	{
		if ((UnityEngine.Object)(object)bullet == null || ((Component)(object)bullet).gameObject == null)
		{
			return;
		}
		Vector3 position = ((Component)(object)bullet).transform.position;
		bool flag = false;
		Zombie val = null;
		float num = float.MaxValue;
		if ((UnityEngine.Object)(object)Board.Instance != null && Lawnf.GetAllZombies(false) != null)
		{
			foreach (Zombie allZombie in Lawnf.GetAllZombies(false))
			{
				if (!((UnityEngine.Object)(object)allZombie == null) && !allZombie.isMindControlled && allZombie.theHealth > 0)
				{
					float num2 = Vector3.Distance(position, ((Component)(object)allZombie).transform.position);
					if (num2 < num)
					{
						num = num2;
						val = allZombie;
						flag = true;
					}
				}
			}
		}
		if (flag && (UnityEngine.Object)(object)val != null)
		{
			Bullet_CherrySpruce_HitZombie_Patch.CreateCherryExplosion(bullet, position);
		}
	}

	public void SetLifetime(float time)
	{
		lifetime = time;
		currentLifetime = 0f;
	}

	private float GetExplosionInterval()
	{
		if (!IsWord1Active())
		{
			return 1f;
		}
		return 0.5f;
	}

	private bool IsCherrySpruceBullet()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between Unknown and I4
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Invalid comparison between Unknown and I4
		if (!((UnityEngine.Object)(object)bullet == null))
		{
			if ((int)((Bullet)bullet).theBulletType != BulletID)
			{
				if ((UnityEngine.Object)(object)((Bullet)bullet).from != null)
				{
					return (int)((Bullet)bullet).from.thePlantType == UltimateCherrySpruceComponent.PlantID;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	internal static bool IsWord1Active()
	{
		return Core.HasWord1Buff();
	}
}
