using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using Il2CppInterop.Runtime.Injection;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace CoffeeBeanSale.BepInEx;

public class CoffeeBeanSaleBehaviour : MonoBehaviour
{
	private float _elapsed;

	private bool _done;

	private IceBean SelfPlant => gameObject.GetComponent<IceBean>();

	public CoffeeBeanSaleBehaviour()
		: base(ClassInjector.DerivedConstructorPointer<CoffeeBeanSaleBehaviour>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public CoffeeBeanSaleBehaviour(System.IntPtr pointer)
		: base(pointer)
	{
	}

	private void Update()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Invalid comparison between Unknown and I4
		if (_done)
		{
			return;
		}
		IceBean selfPlant = SelfPlant;
		if ((UnityEngine.Object)(object)selfPlant == null || (int)((Plant)selfPlant).thePlantType != 5147)
		{
			_done = true;
			return;
		}
		if (((Plant)selfPlant).dying)
		{
			_done = true;
			return;
		}
		_elapsed += Time.deltaTime;
		if (!(_elapsed < 2f))
		{
			_done = true;
			ApplyDiscountThenDie(selfPlant);
		}
	}

	private static void ApplyDiscountThenDie(IceBean self)
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Invalid comparison between Unknown and I4
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			int thePlantColumn = ((Plant)self).thePlantColumn;
			int thePlantRow = ((Plant)self).thePlantRow;
			List<Plant> list = Lawnf.Get1x1Plants(thePlantColumn, thePlantRow);
			if (list == null)
			{
				TryDie(self);
				return;
			}
			Plant val = null;
			for (int i = 0; i < list.Count; i++)
			{
				Plant val2 = list[i];
				if (!((UnityEngine.Object)(object)val2 == null) && !Il2CppSystem.Object.ReferenceEquals((Il2CppSystem.Object)(object)val2, (Il2CppSystem.Object)(object)self) && (int)val2.thePlantType != 5147 && !val2.dying && !CoffeeBeanSaleSunDiscount.IsTypeAlreadyDiscounted(val2.thePlantType))
				{
					val = val2;
					break;
				}
			}
			if ((UnityEngine.Object)(object)val != null)
			{
				CoffeeBeanSaleSunDiscount.AddDiscountForPlantType(val.thePlantType, 50);
			}
		}
		catch (System.Exception ex)
		{
			ManualLogSource pluginLogger = Core.PluginLogger;
			if (pluginLogger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(20, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[CoffeeBeanSale] 折扣：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
		TryDie(self);
	}

	private static void TryDie(IceBean p)
	{
		try
		{
			((Plant)p).Die((Plant.DieReason)0);
		}
		catch
		{
		}
	}
}
