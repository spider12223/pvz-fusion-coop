using Il2Cpp;
using MelonLoader;
using UnityEngine;

namespace UltimateIronGargantuarMod;

public class FlameZoneVisual : MonoBehaviour
{
	private SpriteRenderer spriteRenderer;

	public FlameZone parentFlame;

	private float pulseTimer;

	private float pulseSpeed = 2f;

	private float particleTimer;

	private const float PARTICLE_SPAWN_INTERVAL = 0.15f;

	public void Initialize()
	{
		CreateSprite();
	}

	private void CreateSprite()
	{
		spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
		Sprite sprite = Sprite.Create(CreateCircleTexture(128), new Rect(0f, 0f, 128f, 128f), new Vector2(0.5f, 0.5f), 100f);
		spriteRenderer.sprite = sprite;
		spriteRenderer.material = Plugin.flameMaterial;
		spriteRenderer.sortingOrder = -1;
		transform.localScale = Vector3.one * parentFlame.range;
	}

	private void Update()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		if ((int)GameAPP.theGameStatus == 0)
		{
			ApplyPulseEffect();
			SimulateParticles();
		}
	}

	private void ApplyPulseEffect()
	{
		pulseTimer += Time.deltaTime * pulseSpeed;
		float num = Mathf.Sin(pulseTimer) * 0.1f + 1f;
		float num2 = 1f + (float)parentFlame.intensity * 0.05f;
		transform.localScale = Vector3.one * parentFlame.range * num * num2;
	}

	private void SimulateParticles()
	{
		particleTimer += Time.deltaTime;
		if (particleTimer >= 0.15f)
		{
			particleTimer = 0f;
			float num = Random.Range(0.9f, 1.2f);
			Color color = new Color(1f, 0.6f, 0f, spriteRenderer.color.a);
			spriteRenderer.color = color * num;
		}
	}

	public void UpdateAlpha(float alpha)
	{
		if (spriteRenderer != null)
		{
			Color color = spriteRenderer.color;
			color.a = Mathf.Clamp01(alpha * 0.9f);
			spriteRenderer.color = color;
		}
	}

	public void OnIntensityBoost(int newIntensity)
	{
		spriteRenderer.color = Color.white;
		pulseSpeed += 0.2f;
	}

	private Texture2D CreateCircleTexture(int resolution)
	{
		Texture2D texture2D = new Texture2D(resolution, resolution, TextureFormat.RGBA32, 1, linear: false);
		Color[] array = new Color[resolution * resolution];
		Vector2 b = new Vector2((float)resolution / 2f, (float)resolution / 2f);
		float num = (float)resolution / 2f;
		for (int i = 0; i < resolution; i++)
		{
			for (int j = 0; j < resolution; j++)
			{
				float num2 = Vector2.Distance(new Vector2(j, i), b);
				float f = 1f - Mathf.Clamp01(num2 / num);
				f = Mathf.Pow(f, 1.2f);
				array[i * resolution + j] = new Color(1f, 0.7f, 0.1f, f * 0.95f);
			}
		}
		texture2D.SetPixels(array);
		texture2D.Apply();
		return texture2D;
	}
}
