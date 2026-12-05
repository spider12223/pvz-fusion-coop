using Il2Cpp;
using MelonLoader;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using UnityEngine;

namespace UltimateIronGargantuarMod;

public class LaserBulletKiller : MonoBehaviour
{
	private BoxCollider2D laserCollider;

	private bool isActive;

	private const float COLLIDER_HEIGHT = 0.5f;

	private GameObject colliderNode;

	public bool IsActive => isActive;

	public int CurrentDamage { get; set; }

	public void Initialize()
	{
		colliderNode = new GameObject("LaserColliderNode");
		colliderNode.transform.SetParent(null);
		colliderNode.layer = gameObject.layer;
		laserCollider = colliderNode.AddComponent<BoxCollider2D>();
		laserCollider.isTrigger = true;
		laserCollider.enabled = false;
		colliderNode.AddComponent<LaserBulletKillerTrigger>().owner = this;
		Plugin.Log?.LogInfo("LaserBulletKiller Initialize");
	}

	public void SetActive(bool v)
	{
		isActive = v;
		if (laserCollider != null)
		{
			laserCollider.enabled = v;
		}
	}

	public void UpdateCollider(Vector3 start, Vector3 end)
	{
		if (isActive && !(laserCollider == null) && !(colliderNode == null))
		{
			Vector3 position = (start + end) * 0.5f;
			float x = Vector3.Distance(start, end);
			Vector3 normalized = (end - start).normalized;
			float z = Mathf.Atan2(normalized.y, normalized.x) * 57.29578f;
			colliderNode.transform.position = position;
			colliderNode.transform.rotation = Quaternion.Euler(0f, 0f, z);
			laserCollider.size = new Vector2(x, 0.5f);
			laserCollider.offset = Vector2.zero;
		}
	}

	private void OnDestroy()
	{
		if (colliderNode != null)
		{
			Object.Destroy(colliderNode);
		}
	}

	private void OnTriggerStay2D(Collider2D other)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Invalid comparison between Unknown and I4
		if (!other.TryGetComponent<Plant>(out var component) || !((Object)(object)component != null) || component.dying || (int)component.thePlantType != 970)
		{
			return;
		}
		Physics2D.IgnoreCollision(GetComponent<Collider2D>(), other, ignore: false);
		ManualLogSource log = Plugin.Log;
		if (log != null)
		{
			bool isEnabled = true;
			BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(44, 0, ref isEnabled);
			if (isEnabled)
			{
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("LaserBulletKiller: 穿过 PlantType.SuperCaltrop");
			}
			log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
		}
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		if (isActive && !(other == null))
		{
			if (other.TryGetComponent<Zombie>(out var component) && (Object)(object)component != null && !component.beforeDying && component.isMindControlled)
			{
				component.Die(0);
				Plugin.Log?.LogInfo("对被魅惑的僵尸造成激光伤害 1");
			}
			if (other.TryGetComponent<Bullet>(out var component2) && !((Object)(object)component2 == null) && !(((Component)(object)component2).gameObject == null))
			{
				component2.Die();
			}
		}
	}
}
