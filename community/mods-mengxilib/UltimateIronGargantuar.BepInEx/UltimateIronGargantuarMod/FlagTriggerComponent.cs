using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using UnityEngine;

namespace UltimateIronGargantuarMod;

public class FlagTriggerComponent : MonoBehaviour
{
	public UltimateIronGargantuar owner;

	public int flagIndex;

	private bool hasTriggered;

	private HashSet<Zombie> reinforcedZombies = new HashSet<Zombie>();

	public Vector2 detectionSize = new Vector2(0.6f, 1.25f);

	private void Update()
	{
		try
		{
			SyncColliderSize();
			DetectZombiesInRange();
		}
		catch (Exception ex)
		{
			ManualLogSource log = Plugin.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(20, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("FlagTrigger.Update: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	private void DetectZombiesInRange()
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		Vector2 currentDetectionSize = GetCurrentDetectionSize();
		Collider2D[] array = Physics2D.OverlapBoxAll(transform.position, currentDetectionSize, 0f);
		foreach (Collider2D collider2D in array)
		{
			if (!(collider2D == null) && !(collider2D.gameObject == null))
			{
				Zombie component = collider2D.GetComponent<Zombie>();
				if (!((UnityEngine.Object)(object)component == null) && !component.beforeDying && !component.isMindControlled && component.theZombieType != Plugin.theNewZombieType_a && component.theZombieType != Plugin.theNewZombieType_b && !reinforcedZombies.Contains(component))
				{
					reinforcedZombies.Add(component);
					ReinforceZombie(component);
				}
			}
		}
	}

	private Vector2 GetCurrentDetectionSize()
	{
		if (!(owner != null) || !owner.flag2Used)
		{
			return detectionSize;
		}
		return new Vector2(1.2f, 2.5f);
	}

	private void SyncColliderSize()
	{
		BoxCollider2D component = GetComponent<BoxCollider2D>();
		if (!(component == null))
		{
			Vector2 currentDetectionSize = GetCurrentDetectionSize();
			if (component.size != currentDetectionSize)
			{
				component.size = currentDetectionSize;
			}
			component.isTrigger = true;
		}
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (other == null || other.gameObject == null)
			{
				return;
			}
			Zombie component = other.GetComponent<Zombie>();
			if ((UnityEngine.Object)(object)component == null || component.beforeDying)
			{
				return;
			}
			_ = component.theZombieRow;
			if (!((UnityEngine.Object)(object)component != null) || component.beforeDying || component.isMindControlled)
			{
				return;
			}
			Mouse.Instance.GetBoxXFromColumn(component.Column);
			if (!reinforcedZombies.Contains(component))
			{
				reinforcedZombies.Add(component);
				ReinforceZombie(component);
			}
			if (owner == null)
			{
				DestroyFlagGameObject();
			}
			else if (((Zombie)owner.zombie).theHealth <= 0)
			{
				float num = UnityEngine.Random.Range(0f, 1f);
				if (component.theZombieType == Plugin.theNewZombieType_b && num >= 0.5f)
				{
					owner.Recover();
					DestroyFlagGameObject();
				}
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
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("FlagTrigger.OnTriggerEnter2D: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	public void ReinforceZombie(Zombie currentZombie)
	{
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)currentZombie == null)
		{
			return;
		}
		int theAttackDamage = currentZombie.theAttackDamage;
		float targetMean = UnityEngine.Random.Range(1f, 1.5f);
		float max = 2.2f;
		float targetMean2 = UnityEngine.Random.Range(1f, 1.5f);
		float min = 1.2f;
		float max2 = 2f;
		float targetMean3 = UnityEngine.Random.Range(1f, 1.5f);
		float min2 = 1.2f;
		float max3 = 2.2f;
		float targetMean4 = UnityEngine.Random.Range(1f, 1.3f);
		float min3 = 1.1f;
		float max4 = 2f;
		float randomWithMean = Plugin.GetRandomWithMean(1.2f, max, targetMean);
		Lawnf.SetZombieHealth(currentZombie, randomWithMean);
		currentZombie.theFirstArmorHealth = currentZombie.theFirstArmorMaxHealth;
		currentZombie.theSecondArmorHealth = currentZombie.theSecondArmorMaxHealth;
		currentZombie.UpdateHealthText();
		float randomWithMean2 = Plugin.GetRandomWithMean(min, max2, targetMean2);
		currentZombie.theAttackDamage = (int)((float)currentZombie.theAttackDamage * randomWithMean2);
		if (currentZombie.theAttackDamage > theAttackDamage && currentZombie.theZombieType != Plugin.theNewZombieType_b)
		{
			LaserSweepController.UpdateZombieAttackBoostText(currentZombie, theAttackDamage);
		}
		float randomWithMean3 = Plugin.GetRandomWithMean(min2, max3, targetMean3);
		currentZombie.theOriginSpeed *= randomWithMean3;
		currentZombie.theSpeed *= randomWithMean3;
		Transform axis = ((Entity)currentZombie).axis;
		if (axis == null)
		{
			return;
		}
		Vector3 position = axis.position;
		Transform transform = ((Component)(object)currentZombie).transform;
		if (!(transform == null))
		{
			currentZombie.FlashUpdate(UnityEngine.Time.deltaTime);
			if (currentZombie.theZombieType != Plugin.theNewZombieType_b)
			{
				Vector3 localScale = transform.localScale;
				float randomWithMean4 = Plugin.GetRandomWithMean(min3, max4, targetMean4);
				Vector3 localScale2 = new Vector3(localScale.x * randomWithMean4, localScale.y * randomWithMean4, localScale.z * randomWithMean4);
				((Component)(object)currentZombie).transform.localScale = localScale2;
				currentZombie.AdjustPosition(position);
			}
		}
	}

	private void DestroyFlagGameObject()
	{
		try
		{
			if (gameObject != null)
			{
				UnityEngine.Object.Destroy(gameObject);
			}
		}
		catch (Exception ex)
		{
			ManualLogSource log = Plugin.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(35, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("FlagTrigger.DestroyFlagGameObject: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}
}
