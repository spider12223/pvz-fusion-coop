using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using UnityEngine;

namespace UltimateIronGargantuarMod;

public class LaserBeamVisual : MonoBehaviour
{
	public IronGargantuar zombie;

	private LineRenderer lineRenderer;

	private Light laserLight;

	private const float LASER_WIDTH = 0.35f;

	private const float LASER_LENGTH = 12f;

	public void Initialize()
	{
		CreateVisuals();
	}

	private void CreateVisuals()
	{
		try
		{
			lineRenderer = gameObject.AddComponent<LineRenderer>();
			lineRenderer.startWidth = 0.35f;
			lineRenderer.endWidth = 0.24499999f;
			lineRenderer.positionCount = 2;
			if (Plugin.laserMaterial != null)
			{
				lineRenderer.material = Plugin.laserMaterial;
			}
			lineRenderer.startColor = new Color(1f, 0.3f, 0f, 0.7f);
			lineRenderer.endColor = new Color(1f, 0.5f, 0f, 0.4f);
			lineRenderer.sortingLayerName = "Row_12";
			lineRenderer.sortingOrder = 10000;
			laserLight = gameObject.AddComponent<Light>();
			laserLight.type = LightType.Point;
			laserLight.color = new Color(1f, 0.4f, 0f);
			laserLight.intensity = 3f;
			laserLight.range = 5f;
		}
		catch (Exception ex)
		{
			ManualLogSource log = Plugin.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(21, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("CreateVisuals error: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	private void Update()
	{
		if (lineRenderer == null || (UnityEngine.Object)(object)zombie == null)
		{
			return;
		}
		try
		{
			Vector3 vector = new Vector3(((Component)(object)zombie).transform.position.x - 1f, ((Component)(object)zombie).transform.position.y + 3f, ((Component)(object)zombie).transform.position.z);
			float f = transform.localRotation.eulerAngles.z * ((float)Math.PI / 180f);
			Vector3 normalized = new Vector3(-1f * Mathf.Cos(f), Mathf.Sin(f), 0f).normalized;
			Vector3 position = vector + normalized * 12f;
			lineRenderer.SetPosition(0, vector);
			lineRenderer.SetPosition(1, position);
			float num = UnityEngine.Random.Range(0.6f, 0.8f);
			lineRenderer.startColor = new Color(1f, 0.3f, 0f, num * 0.7f);
			if (laserLight != null)
			{
				laserLight.transform.position = vector;
				laserLight.intensity = UnityEngine.Random.Range(2.5f, 3.5f);
			}
		}
		catch (Exception ex)
		{
			ManualLogSource log = Plugin.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(30, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("LaserBeamVisual Update error: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}
}
