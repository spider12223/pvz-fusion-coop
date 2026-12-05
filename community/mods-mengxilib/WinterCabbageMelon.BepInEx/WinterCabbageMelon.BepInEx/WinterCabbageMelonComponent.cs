using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace WinterCabbageMelon.BepInEx;

public class WinterCabbageMelonComponent : MonoBehaviour
{
	private IceCabbage _plant;

	private IceCabbage Plant
	{
		get
		{
			if ((UnityEngine.Object)(object)_plant == null)
			{
				_plant = gameObject.GetComponent<IceCabbage>();
			}
			return _plant;
		}
	}

	public WinterCabbageMelonComponent()
		: base(ClassInjector.DerivedConstructorPointer<WinterCabbageMelonComponent>())
	{
		ClassInjector.DerivedConstructorBody((Il2CppObjectBase)(object)this);
	}

	public WinterCabbageMelonComponent(IntPtr i)
		: base(i)
	{
	}

	private void Awake()
	{
		TryInitialize();
	}

	private void Start()
	{
		TryInitialize();
	}

	private void TryInitialize()
	{
		try
		{
			IceCabbage plant = Plant;
			if (!((UnityEngine.Object)(object)plant == null))
			{
				((Plant)plant).thePlantType = (PlantType)5103;
				if (((Plant)plant).shoot == null && ((Component)(object)plant).transform != null)
				{
					Transform transform = FindChildIgnoreCase(((Component)(object)plant).transform, "Shoot") ?? FindChildIgnoreCase(((Component)(object)plant).transform, "shoot");
					((Plant)plant).shoot = ((transform != null) ? transform : ((Component)(object)plant).transform);
				}
			}
		}
		catch (Exception ex)
		{
			ManualLogSource logger = Core.Logger;
			if (logger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(29, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[WinterCabbageMelon] 初始化组件失败：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				logger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}

	private static Transform FindChildIgnoreCase(Transform parent, string name)
	{
		if (parent == null)
		{
			return null;
		}
		try
		{
			for (int i = 0; i < parent.childCount; i++)
			{
				Transform child = parent.GetChild(i);
				if (child != null && string.Equals(child.name, name, StringComparison.OrdinalIgnoreCase))
				{
					return child;
				}
				Transform transform = ((child != null) ? FindChildIgnoreCase(child, name) : null);
				if (transform != null)
				{
					return transform;
				}
			}
		}
		catch
		{
		}
		return null;
	}
}
