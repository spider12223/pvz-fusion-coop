using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using Il2CppInterop.Runtime.Injection;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace CoffeeBean.BepInEx;

public class CoffeeBeanBehaviour : MonoBehaviour
{
	private float _elapsed;

	private bool _done;

	public IceBean plant => gameObject.GetComponent<IceBean>();

	public CoffeeBeanBehaviour()
		: base(ClassInjector.DerivedConstructorPointer<CoffeeBeanBehaviour>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public CoffeeBeanBehaviour(System.IntPtr pointer)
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
		IceBean val = plant;
		if ((UnityEngine.Object)(object)val == null || (int)((Plant)val).thePlantType != 5142)
		{
			_done = true;
			return;
		}
		if (((Plant)val).dying)
		{
			_done = true;
			return;
		}
		_elapsed += Time.deltaTime;
		if (!(_elapsed < 1f))
		{
			_done = true;
			BuffOthersThenDie(val);
		}
	}

	private static void BuffOthersThenDie(IceBean self)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Invalid comparison between Unknown and I4
		try
		{
			int thePlantColumn = ((Plant)self).thePlantColumn;
			int thePlantRow = ((Plant)self).thePlantRow;
			List<Plant> list = Lawnf.Get1x1Plants(thePlantColumn, thePlantRow);
			if (list != null)
			{
				for (int i = 0; i < list.Count; i++)
				{
					Plant val = list[i];
					if ((UnityEngine.Object)(object)val == null || Il2CppSystem.Object.ReferenceEquals((Il2CppSystem.Object)(object)val, (Il2CppSystem.Object)(object)self) || (int)val.thePlantType == 5142 || val.dying)
					{
						continue;
					}
					int num = val.theLevel + 1;
					try
					{
						if (val.Upgrade(num, true, false))
						{
							val.UpgradeEvent(num);
						}
					}
					catch
					{
					}
				}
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
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[CoffeeBean] 升级本格植物：");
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
