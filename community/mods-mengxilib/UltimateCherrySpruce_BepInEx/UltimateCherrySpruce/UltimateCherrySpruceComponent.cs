using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using Il2CppSystem.Collections.Generic;
using Il2CppTMPro;
using UnityEngine;

namespace UltimateCherrySpruce;

public class UltimateCherrySpruceComponent : MonoBehaviour
{
	private TextMeshPro energyText;

	private TextMeshPro energyTextShadow;

	public static int PlantID = 5183;

	private float energyGainTimer;

	private float energyConsumeTimer;

	private const float ENERGY_GAIN_INTERVAL = 5f;

	private const float ENERGY_CONSUME_INTERVAL = 5f;

	private const int ENERGY_THRESHOLD = 50;

	public UltimateSpruce plant => gameObject.GetComponent<UltimateSpruce>();

	public UltimateCherrySpruceComponent()
		: base(ClassInjector.DerivedConstructorPointer<UltimateCherrySpruceComponent>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public UltimateCherrySpruceComponent(IntPtr i)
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
		if (((Plant)plant).shoot == null)
		{
			UltimateSpruce val = plant;
			Transform transform = ((Component)(object)plant).gameObject.transform.FindChild("body");
			Transform shoot;
			if (transform == null)
			{
				shoot = null;
			}
			else
			{
				Transform transform2 = transform.FindChild("zi_dan");
				shoot = ((transform2 != null) ? transform2.FindChild("Shoot") : null);
			}
			((Plant)val).shoot = shoot;
		}
	}

	public void Update()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (!((UnityEngine.Object)(object)plant == null))
		{
			_ = GameAPP.theGameStatus;
		}
	}

	public void AddEnergy(int amount)
	{
		if (!((UnityEngine.Object)(object)plant == null))
		{
			UltimateSpruce val = plant;
			((Plant)val).attributeCount = ((Plant)val).attributeCount + amount;
			if (((Plant)plant).attributeCount < 0)
			{
				((Plant)plant).attributeCount = 0;
			}
			UpdateEnergyText();
		}
	}

	private void ConsumeEnergy()
	{
		if ((UnityEngine.Object)(object)plant == null || (UnityEngine.Object)(object)Board.Instance == null)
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
			List<Plant> allPlants = Lawnf.GetAllPlants();
			if (allPlants == null || allPlants.Count == 0)
			{
				return;
			}
			int num = 0;
			foreach (Plant item in allPlants)
			{
				if (!((UnityEngine.Object)(object)item == null) && !item.isCrashed)
				{
					num++;
				}
			}
			if (num == 0)
			{
				return;
			}
			float num2 = (float)attributeCount / (float)num * 10f;
			foreach (Plant item2 in allPlants)
			{
				if (!((UnityEngine.Object)(object)item2 == null) && !item2.isCrashed)
				{
					int num3 = Mathf.RoundToInt(num2);
					float num4 = num2;
					item2.theShieldHealth += num3;
					item2.Recover(num4, (DamageType)0, true, false);
				}
			}
		}
		else
		{
			List<Plant> list = Lawnf.Get3x3Plants(((Plant)plant).thePlantColumn, ((Plant)plant).thePlantRow);
			if (list == null || list.Count == 0)
			{
				return;
			}
			int count = list.Count;
			float num5 = (float)attributeCount / (float)count;
			foreach (Plant item3 in list)
			{
				if (!((UnityEngine.Object)(object)item3 == null) && !item3.isCrashed)
				{
					int num6 = Mathf.RoundToInt(num5);
					float num7 = num5;
					item3.theShieldHealth += num6;
					item3.Recover(num7, (DamageType)0, true, false);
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
			Transform transform2 = ((transform != null) ? transform.FindChild("energy") : null);
			Transform transform3 = ((transform != null) ? transform.FindChild("energyShadow") : null);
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

	public Bullet AnimShoot_UltimateCherrySpruce()
	{
		return AnimShoot();
	}

	public Bullet AnimShoot_UltimateCherrySpruceComponent()
	{
		return AnimShoot();
	}

	private Bullet AnimShoot()
	{
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		UltimateSpruce component = gameObject.GetComponent<UltimateSpruce>();
		if ((UnityEngine.Object)(object)component == null)
		{
			return null;
		}
		Transform transform = null;
		if (((Plant)component).shoot != null)
		{
			transform = ((Plant)component).shoot;
		}
		else
		{
			Transform transform2 = ((Component)(object)component).gameObject.transform.FindChild("body");
			if (transform2 != null)
			{
				Transform transform3 = transform2.FindChild("zi_dan");
				if (transform3 != null)
				{
					transform = transform3.FindChild("Shoot");
					if (transform == null)
					{
						transform = transform3;
					}
				}
			}
			if (transform == null)
			{
				transform = ((Component)(object)component).gameObject.transform.FindChild("Shoot");
			}
			if (transform == null)
			{
				Transform transform4 = ((Component)(object)component).gameObject.transform.FindChild("body");
				transform = ((!(transform4 != null)) ? ((Component)(object)component).gameObject.transform : transform4);
			}
			((Plant)component).shoot = transform;
		}
		Vector3 position = transform.position;
		BulletType val = (BulletType)142;
		Bullet val2 = CreateBullet.Instance.SetBullet(position.x + 0.1f, position.y, ((Plant)component).thePlantRow, val, (BulletMoveWay)13, false);
		if ((UnityEngine.Object)(object)val2 == null)
		{
			Debug.LogError("[UltimateCherrySpruce] Failed to create bullet! CreateBullet.Instance: " + ((UnityEngine.Object)(object)CreateBullet.Instance != null));
			return null;
		}
		val2.Damage = ((Plant)component).attackDamage;
		val2.from = (Plant)(object)component;
		Bullet_shulkLeaf_ultimate component2 = ((Component)(object)val2).gameObject.GetComponent<Bullet_shulkLeaf_ultimate>();
		if ((UnityEngine.Object)(object)component2 != null)
		{
			((Bullet)component2).maxHitCount = int.MaxValue;
		}
		Bullet_CherrySpruce bullet_CherrySpruce = ((Component)(object)val2).gameObject.GetComponent<Bullet_CherrySpruce>();
		if (bullet_CherrySpruce == null)
		{
			bullet_CherrySpruce = ((Component)(object)val2).gameObject.AddComponent<Bullet_CherrySpruce>();
		}
		if (Core.HasWord1Buff())
		{
			bullet_CherrySpruce.SetLifetime(15f);
		}
		else
		{
			bullet_CherrySpruce.SetLifetime(5f);
		}
		GameAPP.PlaySound(UnityEngine.Random.Range(3, 5), 0.5f, 1f);
		return val2;
	}

	private void LogTransformHierarchy(Transform transform, int depth)
	{
		Debug.Log(new string(' ', depth * 2) + "- " + transform.name);
		for (int i = 0; i < transform.childCount; i++)
		{
			LogTransformHierarchy(transform.GetChild(i), depth + 1);
		}
	}
}
