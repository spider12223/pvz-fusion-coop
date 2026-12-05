using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using UnityEngine;

namespace WildSuperCaltrop.BepInEx;

public class WildSuperCaltropCornSquashButter : MonoBehaviour
{
	public LittleSquash squash;

	public float hitRadius = 0.4f;

	public float butterDuration = 1f;

	private readonly HashSet<int> _butteredZombieIds = new HashSet<int>();

	private void Awake()
	{
		try
		{
			if ((UnityEngine.Object)(object)squash == null)
			{
				squash = GetComponent<LittleSquash>();
			}
		}
		catch
		{
		}
	}

	private void Update()
	{
		try
		{
			if ((UnityEngine.Object)(object)squash == null)
			{
				return;
			}
			Board instance = Board.Instance;
			if ((UnityEngine.Object)(object)instance == null)
			{
				return;
			}
			int theRow = squash.theRow;
			Vector3 position = transform.position;
			foreach (Zombie item in instance.zombieArray)
			{
				if (!((UnityEngine.Object)(object)item == null) && item.theZombieRow == theRow)
				{
					int instanceID = ((UnityEngine.Object)(object)item).GetInstanceID();
					if (!_butteredZombieIds.Contains(instanceID) && Mathf.Abs(((Component)(object)item).transform.position.x - position.x) <= hitRadius)
					{
						TryButterZombie(item);
						_butteredZombieIds.Add(instanceID);
					}
				}
			}
		}
		catch
		{
		}
	}

	private void TryButterZombie(Zombie zombie)
	{
		if ((UnityEngine.Object)(object)zombie == null)
		{
			return;
		}
		try
		{
			zombie.Buttered(4f, true);
		}
		catch (Exception ex)
		{
			ManualLogSource logger = Core.Logger;
			if (logger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(31, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[WildSuperCaltrop] 玉米小窝施加黄油失败: ");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				logger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}
}
