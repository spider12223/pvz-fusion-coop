using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using UnityEngine;

namespace UltimateIronGargantuarMod;

public class GodzillaLaserComponent : MonoBehaviour
{
	public IronGargantuar zombie;

	private GodzillaBeamWaveEffect beamEffect;

	private LaserSweepController sweepCtrl;

	private bool initialized;

	public Zombie HealHitZombie => sweepCtrl?._healHitZombie;

	public bool IsEnhancedMode
	{
		get
		{
			if (sweepCtrl != null)
			{
				return sweepCtrl.IsEnhancedModeEnabled();
			}
			return false;
		}
	}

	public void Initialize()
	{
		ManualLogSource log = Plugin.Log;
		bool isEnabled = true;
		if (log != null)
		{
			BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(33, 0, ref isEnabled);
			if (isEnabled)
			{
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("GodzillaLaserComponent Initialize");
			}
			log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
		}
		sweepCtrl = gameObject.AddComponent<LaserSweepController>();
		sweepCtrl.zombie = zombie;
		sweepCtrl.Initialize(300);
		gameObject.layer = LayerMask.NameToLayer("Default");
		initialized = true;
		log = Plugin.Log;
		if (log != null)
		{
			BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(34, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("GodzillaLaserComponent ready on [");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(gameObject.name);
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("]");
			}
			log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
		}
	}

	public void FireLaser(float duration, Action onComplete)
	{
		if (initialized)
		{
			sweepCtrl.StartSweep(duration, onComplete);
		}
	}

	public void StopLaser()
	{
		sweepCtrl?.StopSweep();
	}

	public void SetDamage(int d)
	{
		sweepCtrl?.SetDamage(d);
	}

	public Vector2 GetLaserEndPos()
	{
		return sweepCtrl?.GetLaserEndPosition() ?? Vector2.zero;
	}

	public void SetHealMode(bool heal)
	{
		if (sweepCtrl != null)
		{
			sweepCtrl.SetHealMode(heal);
		}
	}

	public void SetTargetMode(bool enabled, Transform headBone)
	{
		if (sweepCtrl != null)
		{
			sweepCtrl.SetTargetMode(enabled, headBone);
		}
	}

	public void SetIgnoreRotation(bool ignore)
	{
		if (sweepCtrl != null)
		{
			sweepCtrl.SetIgnoreRotation(ignore);
		}
	}

	private void OnDestroy()
	{
		StopLaser();
	}
}
