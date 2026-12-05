using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using Il2CppInterop.Runtime.Injection;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace MoonlightGrass.BepInEx;

public class MoonlightComponent : MonoBehaviour
{
	private float _elapsed;

	private bool _done;

	public IceBean SelfPlant => gameObject.GetComponent<IceBean>();

	public MoonlightComponent()
		: base(ClassInjector.DerivedConstructorPointer<MoonlightComponent>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public MoonlightComponent(System.IntPtr pointer)
		: base(pointer)
	{
	}

	private void OnEnable()
	{
		_elapsed = 0f;
		_done = false;
	}

	private void Start()
	{
		MoonlightVisualScale.ApplyMoonInstance(transform);
	}

	private void LateUpdate()
	{
		MoonlightVisualScale.ApplyMoonInstance(transform);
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
		if ((UnityEngine.Object)(object)selfPlant == null || (int)((Plant)selfPlant).thePlantType != 5178)
		{
			_done = true;
			return;
		}
		if (((Plant)selfPlant).dying || ((Plant)selfPlant).thePlantHealth <= 0)
		{
			_done = true;
			return;
		}
		_elapsed += Time.deltaTime;
		if (!(_elapsed < 2f))
		{
			_done = true;
			ApplyBuffThenDie(selfPlant);
		}
	}

	private static void ApplyBuffThenDie(IceBean self)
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
					if (!((UnityEngine.Object)(object)val == null) && !Il2CppSystem.Object.ReferenceEquals((Il2CppSystem.Object)(object)val, (Il2CppSystem.Object)(object)self) && (int)val.thePlantType != 5178 && !val.dying && val.thePlantHealth > 0)
					{
						MoonlightBuffApplier.ApplyToPlant(val);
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
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(23, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[MoonlightGrass] 月光增益: ");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
		TryDie(self);
	}

	private static void TryDie(IceBean plant)
	{
		try
		{
			((Plant)plant).Die((Plant.DieReason)0);
		}
		catch
		{
		}
	}
}
