using Il2Cpp;
using MelonLoader;
using System.Collections.Generic;
using System.Linq;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace UltimateIronGargantuarMod;

public class FlameZone : MonoBehaviour
{
	public int theRow;

	public bool isLaserFlame = true;

	public bool isBigFlame;

	public float range = 0.375f;

	private float lifeTimer;

	private float totalLifeTimer;

	public float damageTimer;

	public float maxDamageTimer = 0.5f;

	public int damagePerTick = 30;

	private Vector3 randomDriftVector;

	private float driftSpeed = 0.15f;

	public int intensity = 1;

	private float intensityGrowth;

	public static readonly List<FlameZone> activeFlames = new List<FlameZone>();

	private const int MAX_FLAME_COUNT = 30;

	private const float MERGE_SEARCH_RADIUS = 0.5f;

	private const float INTENSITY_BOOST_RADIUS = 0.05f;

	private const float INTENSITY_BOOST_TIME = 0.2f;

	private LayerMask plantLayer;

	private FlameZoneVisual visualComponent;

	public float currentTime => lifeTimer;

	private void Awake()
	{
		plantLayer = LayerMask.GetMask("Plant", "TorchWood");
	}

	private void Start()
	{
		activeFlames.Add(this);
		randomDriftVector = new Vector3(Random.Range(-1f, 1f), Random.Range(-1f, 1f), Random.Range(-0.2f, 0.2f)).normalized;
		totalLifeTimer = (isBigFlame ? 6f : 4f);
		lifeTimer = 0f;
		damageTimer = maxDamageTimer;
		CreateVisualEffects();
	}

	private void Update()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		if ((int)GameAPP.theGameStatus == 0)
		{
			ApplyDriftMovement();
			ApplyPeriodicDamage();
			CheckLifeTime();
			UpdateVisualEffects();
		}
	}

	private void OnDestroy()
	{
		activeFlames.Remove(this);
	}

	private void ApplyDriftMovement()
	{
		transform.position += randomDriftVector * Time.deltaTime * driftSpeed;
		float num = 1f / (1f + (float)intensity * 0.1f);
		driftSpeed = 0.15f * num;
	}

	private void ApplyPeriodicDamage()
	{
		damageTimer -= Time.deltaTime;
		if (!(damageTimer <= 0f))
		{
			return;
		}
		damageTimer = maxDamageTimer;
		Collider2D[] array = Physics2D.OverlapCircleAll(transform.position, range, plantLayer);
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].TryGetComponent<Plant>(out var component) && component.thePlantRow == theRow && !component.dying)
			{
				int damage = CalculateDamage();
				component.TakeDamage(damage);
				component.FlashOnce();
				if (Random.value < 0.3f)
				{
					GameAPP.PlaySound(Random.Range(54, 56), 0.4f, 1f);
				}
			}
		}
	}

	private int CalculateDamage()
	{
		float num = 1f + (float)(intensity - 1) * 0.2f;
		return Mathf.RoundToInt((float)damagePerTick * num);
	}

	private void CheckLifeTime()
	{
		lifeTimer += Time.deltaTime;
		if (lifeTimer >= totalLifeTimer)
		{
			Object.Destroy(gameObject);
		}
	}

	public void BoostIntensity()
	{
		intensity++;
		intensityGrowth += 0.05f;
		totalLifeTimer += 0.2f;
		range += 0.05f;
		if (visualComponent != null)
		{
			visualComponent.OnIntensityBoost(intensity);
		}
	}

	private static FlameZone FindNearbyFlame(Vector2 position, int row, float searchRadius)
	{
		foreach (FlameZone activeFlame in activeFlames)
		{
			if (!(activeFlame == null) && activeFlame.theRow == row && Vector2.Distance(new Vector2(activeFlame.transform.position.x, activeFlame.transform.position.y), position) < searchRadius)
			{
				return activeFlame;
			}
		}
		return null;
	}

	private static FlameZone GetOldestFlame()
	{
		return activeFlames.OrderByDescending((FlameZone f) => f.lifeTimer).FirstOrDefault();
	}

	private void CreateVisualEffects()
	{
		GameObject gameObject = new GameObject("FlameVisual");
		gameObject.transform.SetParent(transform);
		gameObject.transform.localPosition = Vector3.zero;
		visualComponent = gameObject.AddComponent<FlameZoneVisual>();
		visualComponent.parentFlame = this;
		visualComponent.Initialize();
	}

	private void UpdateVisualEffects()
	{
		if (visualComponent != null)
		{
			float alpha = 1f - lifeTimer / totalLifeTimer;
			visualComponent.UpdateAlpha(alpha);
		}
	}

	private void OnDrawGizmos()
	{
		Gizmos.color = new Color(1f, 0.5f, 0f, 0.3f);
		Gizmos.DrawWireSphere(transform.position, range);
	}
}
