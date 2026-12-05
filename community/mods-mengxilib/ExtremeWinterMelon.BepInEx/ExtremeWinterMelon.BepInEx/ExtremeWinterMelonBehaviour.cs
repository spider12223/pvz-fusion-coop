using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace ExtremeWinterMelon.BepInEx;

public class ExtremeWinterMelonBehaviour : MonoBehaviour
{
	private float _auraTimer;

	public WinterMelon plant
	{
		get
		{
			try
			{
				return gameObject.GetComponent<WinterMelon>();
			}
			catch
			{
				return null;
			}
		}
	}

	public ExtremeWinterMelonBehaviour()
		: base(ClassInjector.DerivedConstructorPointer<ExtremeWinterMelonBehaviour>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public ExtremeWinterMelonBehaviour(IntPtr pointer)
		: base(pointer)
	{
	}

	private void Update()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		WinterMelon val = plant;
		if (!((UnityEngine.Object)(object)val == null) && (int)((Plant)val).thePlantType == 5154 && !((Plant)val).isCrashed && ((Plant)val).thePlantHealth > 0)
		{
			_auraTimer += Time.deltaTime;
			if (!(_auraTimer < 1f))
			{
				_auraTimer = 0f;
				TryApplyColdAura3x3(val);
			}
		}
	}

	private static void TryApplyColdAura3x3(WinterMelon p)
	{
		Board board = ((Entity)p).board;
		if ((((UnityEngine.Object)(object)board != null) ? board.zombieArray : null) == null)
		{
			return;
		}
		int thePlantColumn = ((Plant)p).thePlantColumn;
		int thePlantRow = ((Plant)p).thePlantRow;
		try
		{
			foreach (Zombie item in ((Entity)p).board.zombieArray)
			{
				if ((UnityEngine.Object)(object)item == null)
				{
					continue;
				}
				try
				{
					if (item.Alive && Mathf.Abs(item.theZombieRow - thePlantRow) <= 1 && Mathf.Abs(item.Column - thePlantColumn) <= 1)
					{
						item.SetCold(3f, 1, false);
						if (UnityEngine.Random.Range(1, 101) <= 20)
						{
							item.SetFreeze(4f, 0);
						}
					}
				}
				catch
				{
				}
			}
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLogger = Core.PluginLogger;
			if (pluginLogger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(26, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[ExtremeWinterMelon] 寒冷光环：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}
}
