using Il2Cpp;
using MelonLoader;
using System.Collections;
using BepInEx.Unity.IL2CPP.Utils;
using UnityEngine;
using UnityEngine.Rendering;

namespace UltimateIronGargantuarMod;

public class TurtleShieldComponent : MonoBehaviour
{
	public class ShieldTriggerHelper : MonoBehaviour
	{
		public TurtleShieldComponent owner;

		private void OnTriggerEnter2D(Collider2D other)
		{
			if (!(owner == null))
			{
				owner.OnBulletEnter(other);
			}
		}

		private void OnTriggerStay2D(Collider2D other)
		{
			if (!(owner == null))
			{
				owner.OnBulletEnter(other);
			}
		}
	}

	private Zombie owner;

	private GameObject shieldInstance;

	private CircleCollider2D shieldCollider;

	private float lifeTimer;

	private const float TOTAL_LIFE = 30f;

	private const float FULL_BLOCK_TIME = 20f;

	private const float PARTIAL_BLOCK_TIME = 10f;

	private const float PASS_PROBABILITY = 0.05f;

	private const float SHIELD_RADIUS = 1.2f;

	private LayerMask bulletLayer;

	private float pulseTimer;

	private UltimateIronGargantuar ultimateComponent;

	public void Initialize(Zombie z)
	{
		owner = z;
		bulletLayer = LayerMask.GetMask("Bullet");
		if ((Object)(object)owner != null)
		{
			ultimateComponent = ((Component)(object)owner).GetComponent<UltimateIronGargantuar>();
		}
		CreateShieldVisual();
		CreateShieldCollider();
	}

	private void CreateShieldVisual()
	{
		if (Plugin.shieldPrefab == null)
		{
			return;
		}
		Vector3 position = transform.position;
		position.x--;
		shieldInstance = Object.Instantiate(Plugin.shieldPrefab, position, Quaternion.identity, transform);
		if (shieldInstance == null)
		{
			Plugin.Log?.LogError("TurtleShieldComponent: 护盾实例化失败");
			return;
		}
		shieldInstance.transform.localPosition = Vector3.zero;
		shieldInstance.transform.localScale = Vector3.one * 7.5f;
		foreach (Renderer componentsInChild in shieldInstance.GetComponentsInChildren<Renderer>())
		{
			if (componentsInChild != null && componentsInChild.material != null)
			{
				componentsInChild.material.SetInt("_SrcBlend", 5);
				componentsInChild.material.SetInt("_DstBlend", 10);
				componentsInChild.material.SetInt("_ZWrite", 0);
				componentsInChild.material.DisableKeyword("_ALPHATEST_ON");
				componentsInChild.material.EnableKeyword("_ALPHABLEND_ON");
				componentsInChild.material.DisableKeyword("_ALPHAPREMULTIPLY_ON");
				componentsInChild.material.renderQueue = 3000;
				componentsInChild.material.color = new Color(0.75f, 0.8f, 0.85f, 0.5f);
			}
		}
		SortingGroup sortingGroup = shieldInstance.gameObject.GetComponent<SortingGroup>();
		if (sortingGroup == null)
		{
			sortingGroup = shieldInstance.gameObject.AddComponent<SortingGroup>();
		}
		if (sortingGroup != null)
		{
			_ = $"Row{owner.theZombieRow}";
			sortingGroup.sortingOrder = 10000;
		}
	}

	private void CreateShieldCollider()
	{
		GameObject gameObject = new GameObject("ShieldCollider");
		gameObject.transform.SetParent(transform, worldPositionStays: false);
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.layer = LayerMask.NameToLayer("Default");
		shieldCollider = gameObject.AddComponent<CircleCollider2D>();
		shieldCollider.isTrigger = true;
		shieldCollider.radius = 1.2f;
		gameObject.AddComponent<ShieldTriggerHelper>().owner = this;
	}

	public void OnBulletEnter(Collider2D other)
	{
		if (!(other == null) && other.TryGetComponent<Bullet>(out var component) && !((Object)(object)component == null) && !(((Component)(object)component).gameObject == null) && lifeTimer < 30f)
		{
			component.Die();
			CreateBlockEffect(((Component)(object)component).transform.position);
		}
	}

	private void Update()
	{
		if ((Object)(object)owner == null || owner.beforeDying)
		{
			Object.Destroy(gameObject);
			return;
		}
		lifeTimer += Time.deltaTime;
		if (shieldInstance != null)
		{
			pulseTimer += Time.deltaTime * 2f;
			float num = Mathf.Sin(pulseTimer) * 0.05f + 1f;
			shieldInstance.transform.localScale = Vector3.one * 4.5f * num;
		}
		if (lifeTimer >= 30f)
		{
			DestroyShield();
		}
		UpdateAlpha();
	}

	private void CreateBlockEffect(Vector3 position)
	{
		GameObject gameObject = new GameObject("ShieldBlockEffect");
		gameObject.transform.position = position;
		gameObject.AddComponent<SpriteRenderer>().color = new Color(1f, 0.7f, 0.3f, 0.8f);
		gameObject.gameObject.AddComponent<SortingGroup>().sortingOrder = 10000;
		MelonCoroutines.Start(FadeOutEffect(gameObject, 0.2f));
	}

	private IEnumerator FadeOutEffect(GameObject obj, float duration)
	{
		if (obj == null)
		{
			yield break;
		}
		float elapsed = 0f;
		SpriteRenderer sr = obj.GetComponent<SpriteRenderer>();
		Vector3 startScale = obj.transform.localScale;
		while (elapsed < duration && obj != null)
		{
			elapsed += Time.deltaTime;
			float t = elapsed / duration;
			if (sr != null)
			{
				Color color = sr.color;
				color.a = Mathf.Lerp(0.8f, 0f, t);
				sr.color = color;
			}
			obj.transform.localScale = startScale * Mathf.Lerp(1f, 2f, t);
			yield return null;
		}
		if (obj != null)
		{
			Object.Destroy(obj);
		}
	}

	private void UpdateAlpha()
	{
		if (shieldInstance == null)
		{
			return;
		}
		float num = 1f;
		if (lifeTimer < 20f)
		{
			num = 0.5f;
		}
		else if (lifeTimer < 10f)
		{
			float t = (lifeTimer - 20f) / -10f;
			num = Mathf.Lerp(0.5f, 0.2f, t);
		}
		else
		{
			float t2 = (lifeTimer - 10f) / 20f;
			num = Mathf.Lerp(0.2f, 0f, t2);
		}
		foreach (Renderer componentsInChild in shieldInstance.GetComponentsInChildren<Renderer>())
		{
			if (componentsInChild != null && componentsInChild.material != null)
			{
				Color color = componentsInChild.material.color;
				color.r = 0.75f;
				color.g = 0.8f;
				color.b = 0.85f;
				color.a = num;
				componentsInChild.material.color = color;
			}
		}
	}

	private void DestroyShield()
	{
		Object.Destroy(gameObject);
	}

	private void OnDestroy()
	{
		if (ultimateComponent != null)
		{
			ultimateComponent.activeShield = null;
			Plugin.Log?.LogInfo("TurtleShieldComponent: 已通知UltimateIronGargantuar护盾销毁，恢复激光攻击");
		}
		if (shieldInstance != null)
		{
			Object.Destroy(shieldInstance);
		}
	}
}
