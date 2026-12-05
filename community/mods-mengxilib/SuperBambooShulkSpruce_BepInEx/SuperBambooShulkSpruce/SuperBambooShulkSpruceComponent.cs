using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace SuperBambooShulkSpruce;

public class SuperBambooShulkSpruceComponent : MonoBehaviour
{
	public static int PlantID = 268;

	private const float SHIELD_INTERVAL = 1.5f;

	private const int SHIELD_AMOUNT = 100;

	private const int MAX_SHIELD_MULTIPLIER = 2;

	private const int MIN_HEALTH_THRESHOLD = 300;

	private float shieldTimer;

	public BambooSpruce? plant => gameObject.GetComponent<BambooSpruce>();

	public SuperBambooShulkSpruceComponent()
		: base(ClassInjector.DerivedConstructorPointer<SuperBambooShulkSpruceComponent>())
	{
		ClassInjector.DerivedConstructorBody((Il2CppObjectBase)(object)this);
	}

	public SuperBambooShulkSpruceComponent(IntPtr i)
		: base(i)
	{
	}

	public void Start()
	{
		if ((UnityEngine.Object)(object)plant == null)
		{
			return;
		}
		if (((Plant)plant).shoot == null)
		{
			((Plant)plant).shoot = ((Component)(object)plant).gameObject.transform.FindChild("shoot");
			if (((Plant)plant).shoot == null)
			{
				((Plant)plant).shoot = ((Component)(object)plant).gameObject.transform.FindChild("Shoot");
			}
			if (((Plant)plant).shoot == null)
			{
				Transform transform = ((Component)(object)plant).gameObject.transform.FindChild("body");
				if (transform != null)
				{
					((Plant)plant).shoot = transform.FindChild("shoot") ?? transform.FindChild("Shoot");
				}
			}
		}
		((Plant)plant).UpdateText();
	}

	public void Update()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (!((UnityEngine.Object)(object)plant == null) && (int)GameAPP.theGameStatus == 0 && !((Plant)plant).isCrashed)
		{
			shieldTimer += Time.deltaTime;
			if (shieldTimer >= 1.5f)
			{
				shieldTimer = 0f;
				AddShield();
			}
		}
	}

	private void AddShield()
	{
		if ((UnityEngine.Object)(object)plant == null)
		{
			return;
		}
		int num = ((Plant)plant).thePlantMaxHealth * 2;
		if (((Plant)plant).theShieldHealth < num)
		{
			BambooSpruce? val = plant;
			((Plant)val).theShieldHealth = ((Plant)val).theShieldHealth + 100;
			if (((Plant)plant).theShieldHealth > num)
			{
				((Plant)plant).theShieldHealth = num;
			}
			((Plant)plant).UpdateText();
		}
	}

	public int GetTotalHealth()
	{
		if ((UnityEngine.Object)(object)plant == null)
		{
			return 0;
		}
		return ((Plant)plant).thePlantHealth + ((Plant)plant).theShieldHealth;
	}

	public bool IsLowHealth()
	{
		if ((UnityEngine.Object)(object)plant == null)
		{
			return false;
		}
		return ((Plant)plant).thePlantHealth <= 300;
	}

	public bool HandleCrashWithZombie(Zombie zombie)
	{
		if ((UnityEngine.Object)(object)plant == null || (UnityEngine.Object)(object)zombie == null)
		{
			return false;
		}
		int totalHealth = GetTotalHealth();
		int num = (int)(zombie.theHealth + zombie.theFirstArmorHealth + zombie.theSecondArmorHealth);
		if (IsLowHealth())
		{
			int theShieldHealth = ((Plant)plant).theShieldHealth;
			zombie.TakeDamage(DmgType.Normal, theShieldHealth, (PlantType)(-1));
			((Plant)plant).theShieldHealth = 0;
			((Plant)plant).FlashOnce();
			((Plant)plant).UpdateText();
			return true;
		}
		if (totalHealth > num)
		{
			int damage = num;
			zombie.theHealth = 0L;
			zombie.theFirstArmorHealth = 0;
			zombie.theSecondArmorHealth = 0;
			zombie.TakeDamage(DmgType.Normal, 1, (PlantType)(-1));
			zombie.Die(0);
			TakeDamageToPlant(damage);
		}
		else
		{
			int theDamage = Math.Max(0, ((Plant)plant).thePlantHealth - 300) + ((Plant)plant).theShieldHealth;
			zombie.TakeDamage(DmgType.Normal, theDamage, (PlantType)(-1));
			((Plant)plant).theShieldHealth = 0;
			if (((Plant)plant).thePlantHealth > 300)
			{
				((Plant)plant).thePlantHealth = 300;
			}
		}
		((Plant)plant).FlashOnce();
		((Plant)plant).UpdateText();
		return true;
	}

	private void TakeDamageToPlant(int damage)
	{
		if ((UnityEngine.Object)(object)plant == null || damage <= 0)
		{
			return;
		}
		if (((Plant)plant).theShieldHealth > 0)
		{
			if (((Plant)plant).theShieldHealth >= damage)
			{
				BambooSpruce? val = plant;
				((Plant)val).theShieldHealth = ((Plant)val).theShieldHealth - damage;
				((Plant)plant).UpdateText();
				return;
			}
			damage -= ((Plant)plant).theShieldHealth;
			((Plant)plant).theShieldHealth = 0;
		}
		((Plant)(object)plant).TakeDamage(damage);
		((Plant)plant).UpdateText();
	}

	public Bullet? AnimShoot_SuperBambooShulkSpruce()
	{
		return Shoot();
	}

	public Bullet? AnimShoot_SuperBambooShulkSpruceComponent()
	{
		return Shoot();
	}

	private Bullet? Shoot()
	{
		if ((UnityEngine.Object)(object)plant == null)
		{
			return null;
		}
		Transform shoot = ((Plant)plant).shoot;
		if (shoot == null)
		{
			shoot = ((Component)(object)plant).gameObject.transform;
		}
		Vector3 position = shoot.position;
		Bullet val = null;
		try
		{
			val = CreateBullet.Instance.SetBullet(position.x + 0.1f, position.y, ((Plant)plant).thePlantRow, (BulletType)Bullet_SuperBambooShulkSpruce.BulletID, (BulletMoveWay)0, false);
		}
		catch
		{
			val = CreateBullet.Instance.SetBullet(position.x + 0.1f, position.y, ((Plant)plant).thePlantRow, (BulletType)127, (BulletMoveWay)0, false);
		}
		if ((UnityEngine.Object)(object)val != null)
		{
			val.Damage = ((Plant)plant).attackDamage;
			val.from = (Plant)(object)plant;
			val.normalSpeed *= 2f;
			Bullet_SuperBambooShulkSpruce bullet_SuperBambooShulkSpruce = ((Component)(object)val).gameObject.GetComponent<Bullet_SuperBambooShulkSpruce>();
			if (bullet_SuperBambooShulkSpruce == null)
			{
				bullet_SuperBambooShulkSpruce = ((Component)(object)val).gameObject.AddComponent<Bullet_SuperBambooShulkSpruce>();
			}
			if (IsLowHealth())
			{
				val.maxHitCount = 2;
				bullet_SuperBambooShulkSpruce.SetLowHealthMode(lowHealth: true);
				ShootShulkLeaf(position);
			}
			else
			{
				val.maxHitCount = 1;
				bullet_SuperBambooShulkSpruce.SetLowHealthMode(lowHealth: false);
			}
		}
		GameAPP.PlaySound(UnityEngine.Random.Range(3, 5), 0.5f, 1f);
		return val;
	}

	private void ShootShulkLeaf(Vector3 shootPos)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)plant == null)
		{
			return;
		}
		try
		{
			Bullet val = CreateBullet.Instance.SetBullet(shootPos.x + 0.1f, shootPos.y, ((Plant)plant).thePlantRow, (BulletType)94, (BulletMoveWay)0, false);
			if ((UnityEngine.Object)(object)val != null)
			{
				val.Damage = 75;
				val.from = (Plant)(object)plant;
				val.fromType = ((Plant)plant).thePlantType;
				val.maxHitCount = 10000;
			}
		}
		catch (Exception ex)
		{
			ManualLogSource logger = Core.Logger;
			if (logger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(22, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[超级钢木云杉冬笋] 发射旋钢钢叶片失败: ");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				logger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}
}
