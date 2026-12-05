using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace UltimateBambooSpruce;

public class Bullet_UltimateBambooSpruce : MonoBehaviour
{
	public static int BulletID = 20251;

	private bool isSplashMode;

	private float lifetime = -1f;

	private float currentLifetime;

	public Bullet? bullet => gameObject.GetComponent<Bullet>();

	public Bullet_UltimateBambooSpruce()
		: base(ClassInjector.DerivedConstructorPointer<Bullet_UltimateBambooSpruce>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public Bullet_UltimateBambooSpruce(IntPtr i)
		: base(i)
	{
	}

	public void Start()
	{
		if (!((UnityEngine.Object)(object)bullet == null))
		{
			bullet.normalSpeed *= 2f;
			currentLifetime = 0f;
		}
	}

	public void Update()
	{
		if (!((UnityEngine.Object)(object)bullet == null) && lifetime > 0f)
		{
			currentLifetime += Time.deltaTime;
			if (currentLifetime >= lifetime)
			{
				bullet.Die();
			}
		}
	}

	public void SetSplashMode(bool splash)
	{
		isSplashMode = splash;
	}

	public void SetLifetime(float time)
	{
		lifetime = time;
		currentLifetime = 0f;
	}

	public bool IsOurBullet()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)bullet == null)
		{
			return false;
		}
		if ((int)bullet.theBulletType == BulletID)
		{
			return true;
		}
		if ((UnityEngine.Object)(object)bullet.from != null && (int)bullet.from.thePlantType == UltimateBambooSpruceComponent.PlantID)
		{
			return true;
		}
		return false;
	}

	public bool HandleHitZombie(Zombie zombie)
	{
		if ((UnityEngine.Object)(object)bullet == null || (UnityEngine.Object)(object)zombie == null || zombie.isMindControlled)
		{
			return false;
		}
		UltimateBambooSpruceComponent ultimateBambooSpruceComponent = null;
		if ((UnityEngine.Object)(object)bullet.from != null)
		{
			ultimateBambooSpruceComponent = ((Component)(object)bullet.from).gameObject.GetComponent<UltimateBambooSpruceComponent>();
		}
		if (ultimateBambooSpruceComponent == null)
		{
			return false;
		}
		int amount = UnityEngine.Random.Range(500, 1001);
		ultimateBambooSpruceComponent.AddEnergy(amount);
		int num = ultimateBambooSpruceComponent.GetTotalHealth();
		if (num <= 0)
		{
			num = 1;
		}
		if (isSplashMode)
		{
			List<Zombie> list = new List<Zombie>();
			list.Add(zombie);
			zombie.BodyTakeDamage(num);
			Vector2 vector = ((!(((Entity)zombie).axis != null)) ? new Vector2(((Component)(object)zombie).transform.position.x, ((Component)(object)zombie).transform.position.y) : new Vector2(((Entity)zombie).axis.position.x, ((Entity)zombie).axis.position.y));
			float num2 = 1.5f * 1.5f;
			if ((UnityEngine.Object)(object)Board.Instance != null && Lawnf.GetAllZombies(false) != null)
			{
				foreach (Zombie allZombie in Lawnf.GetAllZombies(false))
				{
					if (!((UnityEngine.Object)(object)allZombie == null) && !((UnityEngine.Object)(object)allZombie == (UnityEngine.Object)(object)zombie) && !allZombie.isMindControlled && allZombie.theHealth > 0)
					{
						Vector2 vector2 = ((!(((Entity)allZombie).axis != null)) ? new Vector2(((Component)(object)allZombie).transform.position.x, ((Component)(object)allZombie).transform.position.y) : new Vector2(((Entity)allZombie).axis.position.x, ((Entity)allZombie).axis.position.y));
						float num3 = vector2.x - vector.x;
						float num4 = vector2.y - vector.y;
						if (num3 * num3 + num4 * num4 <= num2)
						{
							list.Add(allZombie);
							allZombie.BodyTakeDamage(num);
						}
					}
				}
			}
			ultimateBambooSpruceComponent.HandleSplashDamage(num, list);
		}
		else
		{
			zombie.BodyTakeDamage(num);
		}
		return true;
	}
}
