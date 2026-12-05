using Il2Cpp;
using MelonLoader;
using System;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppTMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MengxiLib.MelonLoader;

public static class PlantExtensions
{
	public static void TakeDamage(this Zombie zombie, DmgType theDamageType, int theDamage, PlantType reportType = (PlantType)(-1), bool fix = false)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		((Entity)zombie).TakeDamage(theDamage, CustomDamageMaker.DamageMaker, (DamageType)theDamageType, reportType, fix);
	}

	public static void TakeDamage(this Plant plant, int damage, int damageType = 0)
	{
		((Entity)plant).TakeDamage(damage, CustomDamageMaker.DamageMaker, (DamageType)damageType, (PlantType)(-1), false);
	}

	public static void DisableDisMix(this Plant plant)
	{
		plant.firstParent = (PlantType)(-1);
		plant.secondParent = (PlantType)(-1);
	}

	public static void FindShoot(this Plant plant, Transform parent)
	{
		string text = parent.name.ToLower();
		if (text == "shoot" || text == "shoot1")
		{
			plant.shoot = parent;
		}
		if (text == "shoot2")
		{
			plant.shoot2 = parent;
		}
		for (int i = 0; i < parent.childCount; i++)
		{
			plant.FindShoot(parent.GetChild(i));
		}
	}

	public static int GetTotalMaxHealth(this Zombie zombie)
	{
		return (int)zombie.theMaxHealth + zombie.theFirstArmorMaxHealth + zombie.theSecondArmorMaxHealth;
	}

	public static int GetTotalHealth(this Zombie zombie)
	{
		return (int)zombie.theHealth + zombie.theFirstArmorHealth + zombie.theSecondArmorHealth;
	}

	public static TextMeshProUGUI RegisterText(this Plant plant, Color color, System.Func<string> func, Vector2? size = null)
	{
		if (func == null)
		{
			return null;
		}
		if ((UnityEngine.Object)(object)plant == null || (UnityEngine.Object)(object)plant.healthSlider == null)
		{
			return null;
		}
		GameObject gameObject = plant.healthSlider.healthTextContainer.gameObject;
		CustomHealthText customHealthText = gameObject.GetComponent<CustomHealthText>() ?? gameObject.AddComponent<CustomHealthText>();
		TextMeshProUGUI component = ((Component)(object)UnityEngine.Object.Instantiate<TextMeshProUGUI>(plant.healthSlider.healthText, (Transform)plant.healthSlider.healthTextContainer)).GetComponent<TextMeshProUGUI>();
		((Graphic)(object)component).color = color;
		((Component)(object)component).gameObject.SetActive(value: true);
		((TMP_Text)component).text = func();
		customHealthText.registedTexts.Add(component, func);
		if (size.HasValue)
		{
			((Component)(object)component).GetComponent<RectTransform>().sizeDelta = size.Value;
		}
		return component;
	}

	public static void ClearAllText(this Plant plant)
	{
		if (!((UnityEngine.Object)(object)plant.healthSlider == null))
		{
			foreach (KeyValuePair<TextMeshProUGUI, Il2CppSystem.Func<string>> registedText in plant.healthSlider.registedTexts)
			{
				UnityEngine.Object.Destroy(((Component)(object)registedText.Key).gameObject);
			}
			plant.healthSlider.registedTexts.Clear();
		}
	}
}
