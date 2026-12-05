using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace SunFlowerAngel.BepInEx;

public class SunFlowerAngelBehaviour : MonoBehaviour
{
	private float _elapsed;

	private bool _burstDone;

	public SunFlower plant => gameObject.GetComponent<SunFlower>();

	private void Start()
	{
		TryPlayPlantMusicOnPlant();
	}

	private void TryPlayPlantMusicOnPlant()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		try
		{
			SunFlower val = plant;
			if (!((UnityEngine.Object)(object)val == null) && (int)((Plant)val).thePlantType == 5141)
			{
				Core.TryPlayPlantMusicDetached();
			}
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLogger = Core.PluginLogger;
			if (pluginLogger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(22, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[SunFlowerAngel] 种植音效：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}

	public SunFlowerAngelBehaviour()
		: base(ClassInjector.DerivedConstructorPointer<SunFlowerAngelBehaviour>())
	{
		ClassInjector.DerivedConstructorBody((Il2CppObjectBase)(object)this);
	}

	public SunFlowerAngelBehaviour(IntPtr pointer)
		: base(pointer)
	{
	}

	private void Update()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Invalid comparison between Unknown and I4
		if (_burstDone)
		{
			return;
		}
		SunFlower val = plant;
		if ((UnityEngine.Object)(object)val == null || (int)((Plant)val).thePlantType != 5141)
		{
			_burstDone = true;
			return;
		}
		if (((Plant)val).dying)
		{
			_burstDone = true;
			return;
		}
		_elapsed += Time.deltaTime;
		if (!(_elapsed < 2f))
		{
			_burstDone = true;
			BurstAndExit(val);
		}
	}

	private static void BurstAndExit(SunFlower p)
	{
		try
		{
			if ((UnityEngine.Object)(object)((Entity)p).board == null || (UnityEngine.Object)(object)CreateItem.Instance == null)
			{
				TryDie(p);
				return;
			}
			int thePlantColumn = ((Plant)p).thePlantColumn;
			int thePlantRow = ((Plant)p).thePlantRow;
			Vector3 vector = ((((Entity)p).axis != null) ? ((Entity)p).axis.position : ((Component)(object)p).transform.position);
			vector.z = 0f;
			for (int i = 0; i < 12; i++)
			{
				Vector3 vector2 = UnityEngine.Random.insideUnitCircle * 0.25f;
				Vector3 vector3 = vector + vector2;
				vector3.z = 0f;
				try
				{
					CreateItem.Instance.SetCoin(thePlantColumn, thePlantRow, 1, 0, vector3, false);
				}
				catch
				{
				}
			}
			SunFlowerAngelPatches.SkyDropState.AddStack();
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLogger = Core.PluginLogger;
			if (pluginLogger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(23, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[SunFlowerAngel] Burst：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
		TryDie(p);
	}

	private static void TryDie(SunFlower p)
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
