using Il2Cpp;
using MelonLoader;
using System;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace HolographicCard.BepInEx;

public class HolographicCardBehaviour : MonoBehaviour
{
	private SunFlower _plant;

	private int _lastAuraCount = -1;

	public HolographicCardBehaviour()
		: base(ClassInjector.DerivedConstructorPointer<HolographicCardBehaviour>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public HolographicCardBehaviour(IntPtr pointer)
		: base(pointer)
	{
	}

	private void Awake()
	{
		try
		{
			_plant = GetComponent<SunFlower>();
		}
		catch
		{
			_plant = null;
		}
		HolographicCardUntargetable.ApplyToPlant((Plant)(object)_plant);
	}

	private void Start()
	{
		InitPlantState();
		RefreshAuraIfNeeded(force: true);
	}

	private void OnDestroy()
	{
		RefreshAuraIfNeeded(force: true);
	}

	private void Update()
	{
		if (!((UnityEngine.Object)(object)_plant == null) && !((Plant)_plant).isCrashed)
		{
			try
			{
				((Plant)_plant).TryBeActive(false);
			}
			catch
			{
			}
			if ((Time.frameCount & 0xF) == 0)
			{
				HolographicCardUntargetable.ApplyToPlant((Plant)(object)_plant);
			}
			if ((Time.frameCount & 0x1F) == 0)
			{
				RefreshAuraIfNeeded(force: false);
			}
		}
	}

	internal void InitPlantState()
	{
		SunFlower plant = _plant;
		if ((UnityEngine.Object)(object)plant == null || !HolographicCardField.IsOurPlant((Plant)(object)plant))
		{
			return;
		}
		try
		{
			((Plant)plant).thePlantMaxHealth = 300;
			if (((Plant)plant).thePlantHealth > 300 || ((Plant)plant).thePlantHealth <= 0)
			{
				((Plant)plant).thePlantHealth = 300;
			}
			if (((Plant)plant).attackDamage != 0)
			{
				((Plant)plant).attackDamage = 0;
			}
			((Plant)plant).thePlantProduceInterval = 0f;
			((Plant)plant).thePlantProduceCountDown = 99999f;
		}
		catch
		{
		}
		HolographicCardUntargetable.ApplyToPlant((Plant)(object)plant);
	}

	private void RefreshAuraIfNeeded(bool force)
	{
		int num = HolographicCardField.CountOnField();
		if (force || num != _lastAuraCount)
		{
			_lastAuraCount = num;
			HolographicCardCardCostSync.RefreshAllCards();
		}
	}
}
