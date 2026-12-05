using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace Emerald.BepInEx;

public class EmeraldComponent : MonoBehaviour
{
	private Mouse _cachedMouse;

	private float _mouseRefreshTimer;

	private const float MouseRefreshInterval = 2f;

	public Apple Apple => gameObject.GetComponent<Apple>();

	public Plant Plant => gameObject.GetComponent<Plant>();

	public EmeraldComponent()
		: base(ClassInjector.DerivedConstructorPointer<EmeraldComponent>())
	{
		ClassInjector.DerivedConstructorBody((Il2CppObjectBase)(object)this);
	}

	public EmeraldComponent(IntPtr ptr)
		: base(ptr)
	{
	}

	private Mouse GetMouseCached()
	{
		_mouseRefreshTimer -= Time.deltaTime;
		if (((UnityEngine.Object)(object)_cachedMouse == null || !(UnityEngine.Object)(object)_cachedMouse) && _mouseRefreshTimer <= 0f)
		{
			_cachedMouse = UnityEngine.Object.FindObjectOfType<Mouse>();
			_mouseRefreshTimer = 2f;
		}
		return _cachedMouse;
	}

	private void OnMouseDown()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Invalid comparison between Unknown and I4
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Invalid comparison between Unknown and I4
		try
		{
			Mouse mouseCached = GetMouseCached();
			if (!((UnityEngine.Object)(object)mouseCached != null) || (!((UnityEngine.Object)(object)mouseCached.theCardOnMouse != null) && !(mouseCached.theItemOnMouse != null) && (int)mouseCached.thePlantTypeOnMouse < 0 && !((UnityEngine.Object)(object)mouseCached.thePlantOnGlove != null) && !((UnityEngine.Object)(object)mouseCached.theGardenPlantOnGlove != null) && !((UnityEngine.Object)(object)mouseCached.cannonPlant != null)))
			{
				Plant plant = Plant;
				if (!((UnityEngine.Object)(object)plant == null) && !plant.isCrashed && !((UnityEngine.Object)(object)((Entity)plant).board == null) && (int)plant.thePlantType == 5132)
				{
					EmeraldGameplay.TrySunClickExchange(plant, Apple);
				}
			}
		}
		catch (Exception ex)
		{
			ManualLogSource logger = Core.Logger;
			if (logger != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(26, 2, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[Emerald] OnMouseDown 异常：");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("\n");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.StackTrace);
				}
				logger.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}
}
