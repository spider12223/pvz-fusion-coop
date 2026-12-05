using Il2Cpp;
using MelonLoader;
using System;
using System.Reflection;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace Obsidianzilla.BepInEx;

public class ObsidianzillaBehaviour : MonoBehaviour
{
	private static readonly MethodInfo DisableMixPlantsMethod = typeof(UltimateChomper).GetMethod("DisableMixPlants", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

	public float hpRegenCountdown = 15f;

	public UltimateChomper plant => gameObject.GetComponent<UltimateChomper>();

	public ObsidianzillaBehaviour()
		: base(ClassInjector.DerivedConstructorPointer<ObsidianzillaBehaviour>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public ObsidianzillaBehaviour(IntPtr pointer)
		: base(pointer)
	{
	}

	public void Awake()
	{
		MethodInfo disableMixPlantsMethod = DisableMixPlantsMethod;
		if (disableMixPlantsMethod != null)
		{
			disableMixPlantsMethod.Invoke(plant, null);
		}
		((Plant)plant).shoot = transform.FindChild("Shoot") ?? transform.FindChild("shoot");
		hpRegenCountdown = 15f;
	}

	public void Update()
	{
		if (!((UnityEngine.Object)(object)plant == null))
		{
			if ((UnityEngine.Object)(object)((Plant)plant).targetZombie == null)
			{
				((Chomper)plant).ChomperSearchZombie((Collider2D)null);
			}
			hpRegenCountdown -= Time.deltaTime;
			if (hpRegenCountdown <= 0f)
			{
				RegenHP();
			}
		}
	}

	public void RegenHP()
	{
		hpRegenCountdown = 15f;
		int num = ((((Plant)plant).thePlantHealth > ((Plant)plant).thePlantMaxHealth) ? 800 : 0);
		((Plant)plant).Recover((float)(1500 + num), (DamageType)0, true, false);
	}
}
