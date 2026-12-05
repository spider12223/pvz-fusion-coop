using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using UnityEngine;

namespace TopScorerSunFlower.BepInEx;

public class TopScorerSunFlowerComponent : MonoBehaviour
{
	private SunFlower _plant;

	private float _produceTimer;

	public TopScorerSunFlowerComponent(IntPtr ptr)
		: base(ptr)
	{
	}

	private void Awake()
	{
		try
		{
			_plant = GetComponent<SunFlower>();
		}
		catch
		{
		}
	}

	private void OnEnable()
	{
		_produceTimer = 0f;
	}

	private void Update()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (!((UnityEngine.Object)(object)_plant == null) && !((Plant)_plant).isCrashed && ((Plant)_plant).thePlantHealth > 0 && !((UnityEngine.Object)(object)Board.Instance == null) && (int)GameAPP.theGameStatus == 0)
			{
				_produceTimer += Time.deltaTime;
				if (_produceTimer >= 5f)
				{
					_produceTimer = 0f;
					TryProduceMediumSun();
				}
			}
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLogger = Core.PluginLogger;
			if (pluginLogger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(28, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[TopScorerSunFlower] Update：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}

	private void TryProduceMediumSun()
	{
		if ((UnityEngine.Object)(object)_plant == null || (UnityEngine.Object)(object)CreateItem.Instance == null)
		{
			return;
		}
		try
		{
			int thePlantColumn = ((Plant)_plant).thePlantColumn;
			int thePlantRow = ((Plant)_plant).thePlantRow;
			Vector3 vector = ((((Entity)_plant).axis != null) ? ((Entity)_plant).axis.position : ((Component)(object)_plant).transform.position);
			vector.z = 0f;
			vector += (Vector3)UnityEngine.Random.insideUnitCircle * 0.2f;
			CreateItem.Instance.SetCoin(thePlantColumn, thePlantRow, 1, 0, vector, false);
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLogger = Core.PluginLogger;
			if (pluginLogger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(25, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[TopScorerSunFlower] 产阳光：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}
}
