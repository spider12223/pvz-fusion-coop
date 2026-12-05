using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using Il2CppInterop.Runtime.Injection;
using Il2CppSystem.Collections.Generic;
using Il2CppTMPro;
using UnityEngine;

namespace UltimateWaterBallista;

public class UltimateWaterBallistaComponent : MonoBehaviour
{
	private const float ENERGY_GAIN_INTERVAL = 5f;

	private const int ENERGY_THRESHOLD = 30;

	private TextMeshPro energyText;

	private TextMeshPro energyTextShadow;

	public static int PlantID => 5201;

	public UltimateSpruce Plant => gameObject.GetComponent<UltimateSpruce>();

	public UltimateWaterBallistaComponent()
		: base(ClassInjector.DerivedConstructorPointer<UltimateWaterBallistaComponent>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public UltimateWaterBallistaComponent(IntPtr ptr)
		: base(ptr)
	{
	}

	public void Start()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		UltimateSpruce plant = Plant;
		if ((UnityEngine.Object)(object)plant == null)
		{
			return;
		}
		((Plant)plant).attributeCount = 0;
		((Plant)plant).attributeCountdown = 5f;
		InitializeEnergyDisplay();
		UpdateEnergyText();
		try
		{
			Plant.PlantTag plantTag = ((Plant)Plant).plantTag;
			plantTag.doubleBoxPlant = true;
			((Plant)Plant).plantTag = plantTag;
			((Plant)Plant).isConnected = true;
		}
		catch
		{
		}
		if (!(((Plant)plant).shoot == null))
		{
			return;
		}
		Transform transform = null;
		try
		{
			Transform transform2 = ((Component)(object)plant).gameObject.transform.FindChild("z2");
			Transform transform3 = ((transform2 != null) ? transform2.FindChild("z1") : null);
			Transform transform4 = ((transform3 != null) ? transform3.FindChild("图层13") : null);
			transform = ((transform4 != null) ? transform4.FindChild("Shoot") : null);
		}
		catch
		{
			transform = null;
		}
		if (transform == null)
		{
			transform = ((Component)(object)plant).gameObject.transform.FindChild("Shoot");
		}
		if (transform == null)
		{
			Transform transform5 = ((Component)(object)plant).gameObject.transform.FindChild("body");
			if (transform5 != null)
			{
				transform = transform5.FindChild("Shoot") ?? transform5.FindChild("shoot");
			}
		}
		if (transform != null)
		{
			((Plant)plant).shoot = transform;
		}
		else
		{
			((Plant)plant).shoot = ((Component)(object)plant).transform;
		}
	}

	public void Update()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		UltimateSpruce plant = Plant;
		if (!((UnityEngine.Object)(object)plant == null))
		{
			_ = GameAPP.theGameStatus;
		}
	}

	public void HandleAttributeEvent()
	{
		UltimateSpruce plant = Plant;
		if (!((UnityEngine.Object)(object)plant == null) && !((Plant)plant).isCrashed && ((Plant)plant).thePlantHealth > 0)
		{
			AddEnergy(1);
			((Plant)plant).attributeCountdown = 5f;
			if (((Plant)plant).attributeCount > 30)
			{
				ConsumeEnergyForHeal();
			}
		}
	}

	public Bullet AnimShoot_UltimateWaterBallista()
	{
		return Shoot();
	}

	public Bullet AnimShoot_UltimateWaterBallistaComponent()
	{
		return Shoot();
	}

	private Bullet Shoot()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		UltimateSpruce plant = Plant;
		if ((UnityEngine.Object)(object)plant == null)
		{
			return null;
		}
		if (((Plant)plant).isCrashed || ((Plant)plant).thePlantHealth <= 0)
		{
			return null;
		}
		_ = GameAPP.theGameStatus;
		return null;
	}

	public void AddEnergy(int amount)
	{
		UltimateSpruce plant = Plant;
		if (!((UnityEngine.Object)(object)plant == null))
		{
			((Plant)plant).attributeCount = ((Plant)plant).attributeCount + amount;
			if (((Plant)plant).attributeCount < 0)
			{
				((Plant)plant).attributeCount = 0;
			}
			UpdateEnergyText();
		}
	}

	private void ConsumeEnergyForHeal()
	{
		UltimateSpruce plant = Plant;
		if ((UnityEngine.Object)(object)plant == null || (UnityEngine.Object)(object)Board.Instance == null || ((Plant)plant).isCrashed || ((Plant)plant).thePlantHealth <= 0)
		{
			return;
		}
		int attributeCount = ((Plant)plant).attributeCount;
		if (attributeCount <= 30)
		{
			return;
		}
		System.Collections.Generic.List<Plant> list = new System.Collections.Generic.List<Plant>();
		int thePlantColumn = ((Plant)plant).thePlantColumn;
		int thePlantRow = ((Plant)plant).thePlantRow;
		for (int i = -1; i <= 2; i++)
		{
			int num = thePlantColumn + i;
			if (num < 0 || num >= 9)
			{
				continue;
			}
			for (int j = -1; j <= 1; j++)
			{
				int num2 = thePlantRow + j;
				if (num2 < 0 || num2 >= 5)
				{
					continue;
				}
				try
				{
					Il2CppSystem.Collections.Generic.List<Plant> list2 = Lawnf.Get1x1Plants(num, num2);
					if (list2 == null)
					{
						continue;
					}
					foreach (Plant item in list2)
					{
						if (!((UnityEngine.Object)(object)item == null) && !item.isCrashed && !list.Contains(item))
						{
							list.Add(item);
						}
					}
				}
				catch
				{
				}
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		float f;
		float num3;
		if (Core.HasWord2Buff())
		{
			f = (float)attributeCount * 0.5f;
			num3 = (float)attributeCount * 1f;
		}
		else
		{
			float num4 = (float)attributeCount / (float)list.Count;
			f = num4 * 0.5f;
			num3 = num4 * 1f;
		}
		foreach (Plant item2 in list)
		{
			if (!((UnityEngine.Object)(object)item2 == null) && !item2.isCrashed)
			{
				int num5 = Mathf.RoundToInt(f);
				if (num5 > 0)
				{
					item2.theShieldHealth += num5;
				}
				if (num3 > 0f)
				{
					item2.Recover(num3, (DamageType)0, false, false);
				}
				item2.UpdateText();
			}
		}
		((Plant)plant).attributeCount = 0;
		UpdateEnergyText();
	}

	private void InitializeEnergyDisplay()
	{
		UltimateSpruce plant = Plant;
		if ((UnityEngine.Object)(object)plant == null)
		{
			return;
		}
		try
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
		catch
		{
		}
	}

	private void UpdateEnergyText()
	{
		UltimateSpruce plant = Plant;
		if ((UnityEngine.Object)(object)plant == null)
		{
			return;
		}
		if ((UnityEngine.Object)(object)energyText == null || (UnityEngine.Object)(object)energyTextShadow == null)
		{
			InitializeEnergyDisplay();
		}
		string text = ((Plant)plant).attributeCount.ToString();
		if ((UnityEngine.Object)(object)energyText != null)
		{
			if (!((Component)(object)energyText).gameObject.activeSelf)
			{
				((Component)(object)energyText).gameObject.SetActive(value: true);
			}
			((TMP_Text)energyText).text = text;
		}
		if ((UnityEngine.Object)(object)energyTextShadow != null)
		{
			if (!((Component)(object)energyTextShadow).gameObject.activeSelf)
			{
				((Component)(object)energyTextShadow).gameObject.SetActive(value: true);
			}
			((TMP_Text)energyTextShadow).text = text;
		}
	}
}
