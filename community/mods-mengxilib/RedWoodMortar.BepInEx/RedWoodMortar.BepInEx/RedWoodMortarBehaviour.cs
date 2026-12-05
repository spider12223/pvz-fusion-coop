using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace RedWoodMortar.BepInEx;

public class RedWoodMortarBehaviour : MonoBehaviour
{
	private static readonly string[] ShootTransformNames = new string[6] { "Shoot", "shoot", "FirePos", "firepos", "Cabbagepult_cabbage _2", "mortar_shoot" };

	public CabbageCannon plant => gameObject.GetComponent<CabbageCannon>();

	public RedWoodMortarBehaviour()
		: base(ClassInjector.DerivedConstructorPointer<RedWoodMortarBehaviour>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public RedWoodMortarBehaviour(IntPtr pointer)
		: base(pointer)
	{
	}

	private void Awake()
	{
		TryAssignShoot();
		EnsureFlightTime();
	}

	private void EnsureFlightTime()
	{
		CabbageCannon val = plant;
		if ((UnityEngine.Object)(object)val != null && ((Thrower)val).flightTime <= 0f)
		{
			((Thrower)val).flightTime = 1.275f;
		}
	}

	private void TryAssignShoot()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		try
		{
			CabbageCannon val = plant;
			if ((UnityEngine.Object)(object)val == null || (int)((Plant)val).thePlantType != 5143 || ((Plant)val).shoot != null)
			{
				return;
			}
			string[] shootTransformNames = ShootTransformNames;
			foreach (string n in shootTransformNames)
			{
				Transform transform = base.transform.FindChild(n);
				if (transform != null)
				{
					((Plant)val).shoot = transform;
					return;
				}
			}
			Transform transform2 = FindChildRecursive(base.transform, ShootTransformNames);
			if (transform2 != null)
			{
				((Plant)val).shoot = transform2;
			}
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLogger = Core.PluginLogger;
			if (pluginLogger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(20, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[RedWoodMortar] 发射点：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}

	private static Transform FindChildRecursive(Transform root, string[] names)
	{
		for (int i = 0; i < root.childCount; i++)
		{
			Transform child = root.GetChild(i);
			if (child == null)
			{
				continue;
			}
			foreach (string b in names)
			{
				if (string.Equals(child.name, b, StringComparison.OrdinalIgnoreCase))
				{
					return child;
				}
			}
			Transform transform = FindChildRecursive(child, names);
			if (transform != null)
			{
				return transform;
			}
		}
		return null;
	}
}
