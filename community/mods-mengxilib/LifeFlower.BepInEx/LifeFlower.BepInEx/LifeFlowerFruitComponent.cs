using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using Il2CppInterop.Runtime.Injection;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace LifeFlower.BepInEx;

public class LifeFlowerFruitComponent : MonoBehaviour
{
	private GoldSunflower _plant;

	private float _timer;

	private bool _applied;

	private GoldSunflower Plant
	{
		get
		{
			if ((UnityEngine.Object)(object)_plant == null)
			{
				_plant = gameObject.GetComponent<GoldSunflower>();
			}
			return _plant;
		}
	}

	public LifeFlowerFruitComponent()
		: base(ClassInjector.DerivedConstructorPointer<LifeFlowerFruitComponent>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public LifeFlowerFruitComponent(IntPtr ptr)
		: base(ptr)
	{
	}

	private void OnEnable()
	{
		_timer = 0f;
		_applied = false;
	}

	private void Update()
	{
		if (_applied)
		{
			return;
		}
		GoldSunflower plant = Plant;
		if (!((UnityEngine.Object)(object)plant == null) && !((Plant)plant).isCrashed && ((Plant)plant).thePlantHealth > 0)
		{
			_timer += Time.deltaTime;
			if (!(_timer < 2f))
			{
				_applied = true;
				TryApplyBuffAndDie((Plant)(object)plant);
			}
		}
	}

	private void TryApplyBuffAndDie(Plant selfPlant)
	{
		try
		{
			int thePlantColumn = selfPlant.thePlantColumn;
			int thePlantRow = selfPlant.thePlantRow;
			List<Plant> list = Lawnf.Get1x1Plants(thePlantColumn, thePlantRow);
			if (list != null)
			{
				for (int i = 0; i < list.Count; i++)
				{
					Plant val = list[i];
					if (!((UnityEngine.Object)(object)val == null) && !((UnityEngine.Object)(object)val == (UnityEngine.Object)(object)selfPlant))
					{
						LifeFlowerFruitBuffManager.ApplyBuff(val);
					}
				}
			}
		}
		catch (Exception ex)
		{
			BasePlugin instance = Core.Instance;
			if (instance != null)
			{
				ManualLogSource log = instance.Log;
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(22, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[LifeFlower] 生命果加成失败: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
		try
		{
			selfPlant.Die((Plant.DieReason)2);
		}
		catch
		{
		}
	}
}
