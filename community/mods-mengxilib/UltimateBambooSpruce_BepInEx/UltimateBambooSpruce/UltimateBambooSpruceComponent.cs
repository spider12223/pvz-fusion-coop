using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem.Collections.Generic;
using Il2CppTMPro;
using UnityEngine;

namespace UltimateBambooSpruce;

public class UltimateBambooSpruceComponent : MonoBehaviour
{
	public static int PlantID = 685;

	private const float SHOOT_INTERVAL = 1f;

	private const float ENERGY_GAIN_INTERVAL = 5f;

	private const float ENERGY_CONSUME_INTERVAL = 5f;

	private const int ENERGY_THRESHOLD = 50;

	private const float MIN_HEALTH_THRESHOLD = 1000f;

	private const float TOUGHNESS_BASE = 1f;

	private const float TOUGHNESS_PER_ENERGY = 2f;

	private const float TOUGHNESS_PER_BAMBOO = 1.5f;

	private float currentToughness = 1f;

	private int consumedEnergyForToughness;

	private bool hasSplashDamagedThisFrame;

	private const float CRASH_COOLDOWN = 0.5f;

	private System.Collections.Generic.Dictionary<IntPtr, float> lastCrashTime = new System.Collections.Generic.Dictionary<IntPtr, float>();

	private bool isCrashDamage;

	private TextMeshPro? energyText;

	private TextMeshPro? energyTextShadow;

	public UltimateSpruce? plant => gameObject.GetComponent<UltimateSpruce>();

	public UltimateBambooSpruceComponent()
		: base(ClassInjector.DerivedConstructorPointer<UltimateBambooSpruceComponent>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public UltimateBambooSpruceComponent(IntPtr i)
		: base(i)
	{
	}

	public void Start()
	{
		if ((UnityEngine.Object)(object)plant == null)
		{
			return;
		}
		((Plant)plant).attributeCount = 0;
		((Plant)plant).attributeCountdown = 5f;
		InitializeEnergyDisplay();
		UpdateEnergyText();
		currentToughness = 1f;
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
		Collider2D collider2D = ((Component)(object)plant).gameObject.GetComponent<Collider2D>();
		if (collider2D == null)
		{
			collider2D = ((Component)(object)plant).gameObject.GetComponentInChildren<Collider2D>();
		}
		if (collider2D != null)
		{
			collider2D.isTrigger = true;
		}
	}

	public void Update()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)plant == null || (int)GameAPP.theGameStatus != 0 || ((Plant)plant).isCrashed || ((Plant)plant).thePlantHealth <= 0)
		{
			return;
		}
		hasSplashDamagedThisFrame = false;
		float time = Time.time;
		System.Collections.Generic.List<IntPtr> list = new System.Collections.Generic.List<IntPtr>();
		foreach (System.Collections.Generic.KeyValuePair<IntPtr, float> item in lastCrashTime)
		{
			if (time - item.Value > 5f)
			{
				list.Add(item.Key);
			}
		}
		foreach (IntPtr item2 in list)
		{
			lastCrashTime.Remove(item2);
		}
		UpdateToughness();
		try
		{
			FieldInfo field = ((object)plant).GetType().GetField("field_Public_Single_0", BindingFlags.Instance | BindingFlags.Public);
			if (field != null && (float)(field.GetValue(plant) ?? ((object)1f)) != 1f)
			{
				field.SetValue(plant, 1f);
			}
			FieldInfo field2 = ((object)plant).GetType().GetField("thePlantAttackInterval", BindingFlags.Instance | BindingFlags.Public);
			if (field2 != null && (float)(field2.GetValue(plant) ?? ((object)1f)) != 1f)
			{
				field2.SetValue(plant, 1f);
			}
		}
		catch
		{
		}
	}

	private void OnTriggerStay2D(Collider2D collision)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)plant == null || ((Plant)plant).isCrashed || ((Plant)plant).thePlantHealth <= 0 || collision == null)
		{
			return;
		}
		Zombie component = collision.gameObject.GetComponent<Zombie>();
		if ((UnityEngine.Object)(object)component == null || component.isMindControlled || component.theHealth <= 0 || component.theZombieRow != ((Plant)plant).thePlantRow || !Lawnf.InLandStatus(component.theStatus))
		{
			return;
		}
		IntPtr pointer = ((Il2CppObjectBase)(object)component).Pointer;
		float time = Time.time;
		if (lastCrashTime.ContainsKey(pointer))
		{
			float num = lastCrashTime[pointer];
			if (time - num < 0.5f)
			{
				return;
			}
		}
		lastCrashTime[pointer] = time;
		HandleCrashWithZombie(component);
	}

	public void HandleAttributeEvent()
	{
		if (!((UnityEngine.Object)(object)plant == null))
		{
			AddEnergy(1);
			((Plant)plant).attributeCountdown = 5f;
			if (((Plant)plant).attributeCount > 50)
			{
				ConsumeEnergy();
			}
		}
	}

	private void UpdateToughness()
	{
		if (!((UnityEngine.Object)(object)plant == null))
		{
			float num = 1f;
			num += (float)consumedEnergyForToughness * 2f;
			int num2 = CountNearbyBambooPlants();
			num += (float)num2 * 1.5f;
			currentToughness = num;
		}
	}

	private void ConsumeEnergyForToughness()
	{
		if (!((UnityEngine.Object)(object)plant == null) && ((Plant)plant).attributeCount > 0)
		{
			UltimateSpruce? val = plant;
			int attributeCount = ((Plant)val).attributeCount;
			((Plant)val).attributeCount = attributeCount - 1;
			consumedEnergyForToughness++;
			UpdateEnergyText();
			UpdateToughness();
		}
	}

	private int CountNearbyBambooPlants()
	{
		if ((UnityEngine.Object)(object)plant == null || (UnityEngine.Object)(object)Board.Instance == null)
		{
			return 0;
		}
		int num = 0;
		int thePlantColumn = ((Plant)plant).thePlantColumn;
		int thePlantRow = ((Plant)plant).thePlantRow;
		int[] array = new int[4] { 0, 0, -1, 1 };
		int[] array2 = new int[4] { -1, 1, 0, 0 };
		for (int i = 0; i < 4; i++)
		{
			int num2 = thePlantColumn + array[i];
			int num3 = thePlantRow + array2[i];
			if (num2 < 0 || num2 >= 9 || num3 < 0 || num3 >= 5)
			{
				continue;
			}
			try
			{
				Il2CppSystem.Collections.Generic.List<Plant> list = Lawnf.Get1x1Plants(num2, num3);
				if (list == null)
				{
					continue;
				}
				foreach (Plant item in list)
				{
					if ((UnityEngine.Object)(object)item != null && !item.isCrashed && IsBambooPlant(item))
					{
						num++;
						break;
					}
				}
			}
			catch
			{
			}
		}
		return num;
	}

	private bool IsBambooPlant(Plant p)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected I4, but got Unknown
		if ((UnityEngine.Object)(object)p == null)
		{
			return false;
		}
		if (p is BambooSpruce)
		{
			return true;
		}
		int num = (int)p.thePlantType;
		int[] array = new int[5] { 39, 1260, 1264, 1217, 268 };
		foreach (int num2 in array)
		{
			if (num == num2)
			{
				return true;
			}
		}
		return false;
	}

	public void AddEnergy(int amount)
	{
		if (!((UnityEngine.Object)(object)plant == null))
		{
			UltimateSpruce? val = plant;
			((Plant)val).attributeCount = ((Plant)val).attributeCount + amount;
			if (((Plant)plant).attributeCount < 0)
			{
				((Plant)plant).attributeCount = 0;
			}
			UpdateEnergyText();
		}
	}

	public void ConsumeEnergy()
	{
		if ((UnityEngine.Object)(object)plant == null || (UnityEngine.Object)(object)Board.Instance == null || ((Plant)plant).isCrashed || ((Plant)plant).thePlantHealth <= 0)
		{
			return;
		}
		int attributeCount = ((Plant)plant).attributeCount;
		if (attributeCount <= 50)
		{
			return;
		}
		if (Core.HasWord2Buff())
		{
			Il2CppSystem.Collections.Generic.List<Plant> allPlants = Lawnf.GetAllPlants();
			if (allPlants == null || allPlants.Count == 0)
			{
				return;
			}
			float f = (float)attributeCount * 0.3f;
			float num = (float)attributeCount * 0.7f;
			foreach (Plant item in allPlants)
			{
				if (!((UnityEngine.Object)(object)item == null) && !item.isCrashed)
				{
					int num2 = Mathf.RoundToInt(f);
					if (num2 > 0)
					{
						item.theShieldHealth += num2;
					}
					if (num > 0f)
					{
						item.Recover(num, (DamageType)0, false, false);
					}
					item.UpdateText();
				}
			}
		}
		else
		{
			Il2CppSystem.Collections.Generic.List<Plant> list = Lawnf.Get3x3Plants(((Plant)plant).thePlantColumn, ((Plant)plant).thePlantRow);
			if (list == null || list.Count == 0)
			{
				return;
			}
			int count = list.Count;
			float num3 = (float)attributeCount / (float)count;
			float f2 = num3 * 0.3f;
			float num4 = num3 * 0.7f;
			foreach (Plant item2 in list)
			{
				if (!((UnityEngine.Object)(object)item2 == null) && !item2.isCrashed)
				{
					int num5 = Mathf.RoundToInt(f2);
					if (num5 > 0)
					{
						item2.theShieldHealth += num5;
					}
					if (num4 > 0f)
					{
						item2.Recover(num4, (DamageType)0, false, false);
					}
					item2.UpdateText();
				}
			}
		}
		((Plant)plant).attributeCount = 0;
		UpdateEnergyText();
	}

	private void UpdateEnergyText()
	{
		if ((UnityEngine.Object)(object)plant == null)
		{
			return;
		}
		if ((UnityEngine.Object)(object)energyText == null || (UnityEngine.Object)(object)energyTextShadow == null)
		{
			InitializeEnergyDisplay();
		}
		if ((UnityEngine.Object)(object)energyText != null)
		{
			if (!((Component)(object)energyText).gameObject.activeSelf)
			{
				((Component)(object)energyText).gameObject.SetActive(value: true);
			}
			((TMP_Text)energyText).text = ((Plant)plant).attributeCount.ToString();
		}
		if ((UnityEngine.Object)(object)energyTextShadow != null)
		{
			if (!((Component)(object)energyTextShadow).gameObject.activeSelf)
			{
				((Component)(object)energyTextShadow).gameObject.SetActive(value: true);
			}
			((TMP_Text)energyTextShadow).text = ((Plant)plant).attributeCount.ToString();
		}
	}

	private void InitializeEnergyDisplay()
	{
		if (!((UnityEngine.Object)(object)plant == null))
		{
			Transform transform = ((Component)(object)plant).gameObject.transform.FindChild("textHead");
			Transform transform2 = transform?.FindChild("energy");
			Transform transform3 = transform?.FindChild("energyShadow");
			if (transform2 != null)
			{
				transform2.gameObject.SetActive(value: true);
				energyText = transform2.GetComponent<TextMeshPro>();
			}
			if (transform3 != null)
			{
				transform3.gameObject.SetActive(value: true);
				energyTextShadow = transform3.GetComponent<TextMeshPro>();
			}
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

	public float GetToughness()
	{
		return currentToughness;
	}

	public bool IsCrashDamage()
	{
		return isCrashDamage;
	}

	public Bullet? AnimShoot_UltimateBambooSpruce()
	{
		return Shoot();
	}

	public Bullet? AnimShoot_UltimateBambooSpruceComponent()
	{
		return Shoot();
	}

	private Bullet? Shoot()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)plant == null)
		{
			return null;
		}
		if (((Plant)plant).isCrashed)
		{
			return null;
		}
		if (((Plant)plant).thePlantHealth <= 0)
		{
			return null;
		}
		if ((int)GameAPP.theGameStatus != 0)
		{
			return null;
		}
		if ((UnityEngine.Object)(object)CreateBullet.Instance == null)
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
		bool isEnabled = true;
		try
		{
			val = CreateBullet.Instance.SetBullet(position.x + 0.1f, position.y, ((Plant)plant).thePlantRow, (BulletType)Bullet_UltimateBambooSpruce.BulletID, (BulletMoveWay)0, false);
		}
		catch (Exception ex)
		{
			try
			{
				val = CreateBullet.Instance.SetBullet(position.x + 0.1f, position.y, ((Plant)plant).thePlantRow, (BulletType)127, (BulletMoveWay)0, false);
			}
			catch (Exception ex2)
			{
				ManualLogSource logger = Core.Logger;
				if (logger != null)
				{
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(30, 2, ref isEnabled);
					if (isEnabled)
					{
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[究极冬笋云杉] 子弹创建失败: 自定义子弹=");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral(", 备用子弹=");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex2.Message);
					}
					logger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
				return null;
			}
		}
		if ((UnityEngine.Object)(object)val == null || ((Component)(object)val).gameObject == null)
		{
			Core.Logger?.LogWarning("[究极冬笋云杉] 子弹创建返回null");
			return null;
		}
		try
		{
			val.Damage = ((Plant)plant).attackDamage;
			val.from = (Plant)(object)plant;
			val.normalSpeed *= 2f;
			Bullet_UltimateBambooSpruce bullet_UltimateBambooSpruce = ((Component)(object)val).gameObject.GetComponent<Bullet_UltimateBambooSpruce>();
			if (bullet_UltimateBambooSpruce == null)
			{
				bullet_UltimateBambooSpruce = ((Component)(object)val).gameObject.AddComponent<Bullet_UltimateBambooSpruce>();
			}
			if (Core.HasWord1Buff())
			{
				val.maxHitCount = 3;
				bullet_UltimateBambooSpruce.SetLifetime(15f);
			}
			else
			{
				val.maxHitCount = 1;
			}
			bullet_UltimateBambooSpruce.SetSplashMode(splash: true);
			GameAPP.PlaySound(UnityEngine.Random.Range(3, 5), 0.5f, 1f);
		}
		catch (Exception ex3)
		{
			ManualLogSource logger = Core.Logger;
			if (logger != null)
			{
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(17, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[究极冬笋云杉] 子弹配置失败: ");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex3.Message);
				}
				logger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
		return val;
	}

	public bool HandleCrashWithZombie(Zombie zombie)
	{
		if ((UnityEngine.Object)(object)plant == null || (UnityEngine.Object)(object)zombie == null)
		{
			return false;
		}
		ConsumeEnergyForToughness();
		int totalHealth = GetTotalHealth();
		int num = (int)(zombie.theHealth + zombie.theFirstArmorHealth + zombie.theSecondArmorHealth);
		Core.HasWord2Buff();
		if (totalHealth > num)
		{
			int damage = Mathf.RoundToInt((float)num * 0.4f);
			zombie.theHealth = 0L;
			zombie.theFirstArmorHealth = 0;
			zombie.theSecondArmorHealth = 0;
			zombie.BodyTakeDamage(1);
			zombie.Die(0);
			isCrashDamage = true;
			TakeDamageToPlant(damage);
			isCrashDamage = false;
		}
		else
		{
			int num2 = totalHealth;
			zombie.BodyTakeDamage(num2);
			int num3 = Mathf.Max(0, ((Plant)plant).thePlantHealth - 1000);
			if (num3 > 0)
			{
				isCrashDamage = true;
				TakeDamageToPlant(num3);
				isCrashDamage = false;
			}
			((Plant)plant).theShieldHealth = 0;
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
				UltimateSpruce? val = plant;
				((Plant)val).theShieldHealth = ((Plant)val).theShieldHealth - damage;
				((Plant)plant).UpdateText();
				return;
			}
			damage -= ((Plant)plant).theShieldHealth;
			((Plant)plant).theShieldHealth = 0;
		}
		((Entity)plant).TakeDamage(damage, (IDamageMaker)null, (DamageType)0, (PlantType)(-1), false);
		((Plant)plant).UpdateText();
	}

	public void HandleSplashDamage(int damagePerZombie, System.Collections.Generic.List<Zombie> hitZombies)
	{
		if (!((UnityEngine.Object)(object)plant == null) && !hasSplashDamagedThisFrame)
		{
			hasSplashDamagedThisFrame = true;
			int num = Mathf.RoundToInt((float)damagePerZombie * 0.1f);
			if (num > 0)
			{
				TakeDamageToPlant(num);
			}
		}
	}
}
