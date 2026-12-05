using Il2Cpp;
using MelonLoader;
using System.Collections;
using System.Collections.Generic;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP.Utils;
using UnityEngine;
using UnityEngine.Rendering;

namespace UltimateIronGargantuarMod;

public class GodzillaBeamWaveEffect : MonoBehaviour
{
	private LineRenderer beam;

	private readonly List<GameObject> particles = new List<GameObject>();

	private float waveTimer;

	private const float WAVE_INTERVAL = 0.05f;

	private static readonly Color CORE = new Color(0.4f, 1f, 0.2f, 1f);

	private static readonly Color GLOW = new Color(0.6f, 1f, 0.3f, 0.8f);

	public void Initialize()
	{
		ManualLogSource log = Plugin.Log;
		if (log != null)
		{
			bool isEnabled = true;
			BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(33, 0, ref isEnabled);
			if (isEnabled)
			{
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("GodzillaBeamWaveEffect Initialize");
			}
			log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
		}
		LineRenderer lineRenderer = gameObject.GetComponent<LineRenderer>();
		if (lineRenderer == null)
		{
			lineRenderer = gameObject.AddComponent<LineRenderer>();
		}
		beam = lineRenderer;
		beam.positionCount = 12;
		beam.startWidth = 0.35f;
		beam.endWidth = 0.12f;
		beam.useWorldSpace = true;
		beam.alignment = LineAlignment.View;
		beam.shadowCastingMode = ShadowCastingMode.Off;
		beam.receiveShadows = false;
		Shader shader = Shader.Find("Sprites/Default") ?? Shader.Find("Unlit/Color");
		if (shader != null)
		{
			Material material = new Material(shader)
			{
				renderQueue = 3001
			};
			if (material.HasProperty("_SrcBlend"))
			{
				material.SetInt("_SrcBlend", 5);
			}
			if (material.HasProperty("_DstBlend"))
			{
				material.SetInt("_DstBlend", 1);
			}
			if (material.HasProperty("_ZWrite"))
			{
				material.SetInt("_ZWrite", 0);
			}
			if (material.HasProperty("_Color"))
			{
				material.SetColor("_Color", CORE);
			}
			beam.material = material;
		}
		beam.startColor = CORE;
		beam.endColor = new Color(CORE.r, CORE.g, CORE.b, 0.3f);
		SortingGroup sortingGroup = gameObject.AddComponent<SortingGroup>();
		sortingGroup.sortingLayerName = "particle11";
		sortingGroup.sortingOrder = 9999;
		SetActive(v: false);
	}

	public void SetActive(bool v)
	{
		if (beam != null)
		{
			beam.enabled = v;
		}
		if (!v)
		{
			ClearParticles();
		}
	}

	public void UpdateBeam(Vector3 start, Vector3 end)
	{
		if (beam == null || !beam.enabled)
		{
			return;
		}
		int positionCount = beam.positionCount;
		for (int i = 0; i < positionCount; i++)
		{
			float num = (float)i / (float)(positionCount - 1);
			Vector3 position = Vector3.Lerp(start, end, num);
			if (i > 0 && i < positionCount - 1)
			{
				float num2 = Mathf.PerlinNoise(num * 4f + Time.time * 8f, Time.time * 5f) - 0.5f;
				Vector3 normalized = Vector3.Cross((end - start).normalized, Vector3.forward).normalized;
				position += normalized * num2 * 0.18f;
			}
			beam.SetPosition(i, position);
		}
		float t = Mathf.PingPong(Time.time * 6f, 1f);
		beam.startWidth = Mathf.Lerp(0.28f, 0.42f, t);
		beam.endWidth = Mathf.Lerp(0.08f, 0.16f, t);
		waveTimer += Time.deltaTime;
		if (waveTimer >= 0.05f)
		{
			waveTimer = 0f;
			SpawnParticle(start, end);
		}
		particles.RemoveAll((GameObject p) => p == null);
	}

	private void SpawnParticle(Vector3 s, Vector3 e)
	{
		float t = Random.Range(0.05f, 0.95f);
		Vector3 position = Vector3.Lerp(s, e, t);
		position.z = -10f;
		GameObject gameObject = new GameObject("BW");
		gameObject.transform.position = position;
		gameObject.transform.localScale = Vector3.one * Random.Range(0.08f, 0.22f);
		gameObject.AddComponent<SpriteRenderer>().color = GLOW;
		SortingGroup sortingGroup = gameObject.AddComponent<SortingGroup>();
		sortingGroup.sortingLayerName = "particle11";
		sortingGroup.sortingOrder = 9998;
		particles.Add(gameObject);
		MelonCoroutines.Start(FadeParticle(gameObject, Random.Range(0.08f, 0.18f)));
	}

	private IEnumerator FadeParticle(GameObject obj, float dur)
	{
		if (obj == null)
		{
			yield break;
		}
		float elapsed = 0f;
		SpriteRenderer sr = obj.GetComponent<SpriteRenderer>();
		Vector3 initScale = obj.transform.localScale;
		while (elapsed < dur && obj != null)
		{
			elapsed += Time.deltaTime;
			float t = elapsed / dur;
			if (sr != null)
			{
				Color color = sr.color;
				color.a = Mathf.Lerp(0.8f, 0f, t);
				sr.color = color;
			}
			obj.transform.localScale = initScale * Mathf.Lerp(1f, 2.5f, t);
			yield return null;
		}
		if (obj != null)
		{
			particles.Remove(obj);
			Object.Destroy(obj);
		}
	}

	private void ClearParticles()
	{
		foreach (GameObject particle in particles)
		{
			if (particle != null)
			{
				Object.Destroy(particle);
			}
		}
		particles.Clear();
	}

	private void OnDestroy()
	{
		ClearParticles();
		if (beam?.material != null)
		{
			Object.Destroy(beam.material);
		}
	}
}
