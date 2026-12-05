using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using UnityEngine;
using UnityEngine.Rendering;

namespace UltimateIronGargantuarMod;

public class KickedZombieBoostComponent : MonoBehaviour
{
	private Zombie zombie;

	private float originalSpeed;

	private float currentSpeedMultiplier = 1f;

	private float currentAttackMultiplier = 1f;

	private bool isFlying;

	private float targetX;

	private float flyDirection;

	private const float FLY_SPEED = 8f;

	private const float INVINCIBLE_TIME = 1.5f;

	private float invincibleTimer;

	private int storedHealth;

	private bool useProjectile;

	private float vx;

	private float vy;

	private float detaVy;

	private float currentVy;

	private int targetRow = -1;

	private float targetRowY;

	private float savedSpeed;

	private Vector2 projectileStart = Vector2.zero;

	private Vector2 projectileEnd = Vector2.zero;

	private float projectileElapsed;

	private float projectileDuration = 1.2f;

	private float projectileArcHeight = 1.8f;

	private void Start()
	{
		zombie = GetComponent<Zombie>();
		if ((UnityEngine.Object)(object)zombie != null)
		{
			originalSpeed = zombie.theSpeed;
		}
	}

	private void Update()
	{
		if ((UnityEngine.Object)(object)zombie == null)
		{
			UnityEngine.Object.Destroy(this);
		}
		else
		{
			if (zombie.beforeDying)
			{
				return;
			}
			try
			{
				if (!isFlying)
				{
					return;
				}
				if (useProjectile)
				{
					if (float.IsNaN(vx) || float.IsNaN(currentVy) || float.IsNaN(detaVy))
					{
						isFlying = false;
						useProjectile = false;
						EndInvincibility();
						return;
					}
					if (float.IsInfinity(vx) || float.IsInfinity(currentVy))
					{
						isFlying = false;
						useProjectile = false;
						EndInvincibility();
						return;
					}
					projectileElapsed += Time.deltaTime;
					float num = ((projectileDuration > 0.01f) ? Mathf.Clamp01(projectileElapsed / projectileDuration) : 1f);
					float x = Mathf.Lerp(projectileStart.x, projectileEnd.x, num);
					float y = Mathf.Lerp(projectileStart.y, projectileEnd.y, num) + Mathf.Sin(num * (float)Math.PI) * projectileArcHeight;
					Vector3 position = ((Component)(object)zombie).transform.position;
					((Component)(object)zombie).transform.position = new Vector3(x, y, position.z);
					if (!(num >= 1f))
					{
						return;
					}
					if (float.IsNaN(targetX) || float.IsNaN(targetRowY))
					{
						isFlying = false;
						useProjectile = false;
						EndInvincibility();
						return;
					}
					((Component)(object)zombie).transform.position = new Vector3(projectileEnd.x, projectileEnd.y, position.z);
					if (targetRow >= 0)
					{
						zombie.theZombieRow = targetRow;
					}
					isFlying = false;
					useProjectile = false;
					invincibleTimer = 0f;
					EndInvincibility();
					if (!float.IsNaN(savedSpeed))
					{
						_ = savedSpeed;
						_ = 0f;
					}
					zombie.theSpeed = savedSpeed * currentSpeedMultiplier;
					return;
				}
				if (float.IsNaN(8f) || float.IsNaN(flyDirection))
				{
					isFlying = false;
					EndInvincibility();
					return;
				}
				float num2 = ((Component)(object)zombie).transform.position.x + 8f * flyDirection * Time.deltaTime;
				((Component)(object)zombie).transform.position = new Vector3(num2, ((Component)(object)zombie).transform.position.y, ((Component)(object)zombie).transform.position.z);
				if ((flyDirection > 0f) ? (num2 >= targetX) : (num2 <= targetX))
				{
					isFlying = false;
					invincibleTimer = 0f;
					EndInvincibility();
					if (float.IsNaN(savedSpeed) || savedSpeed <= 0f)
					{
						savedSpeed = ((originalSpeed > 0f) ? originalSpeed : 0.05f);
					}
					zombie.theSpeed = savedSpeed * currentSpeedMultiplier;
				}
			}
			catch (Exception)
			{
				isFlying = false;
				useProjectile = false;
				try
				{
					EndInvincibility();
					if ((UnityEngine.Object)(object)zombie != null && originalSpeed > 0f)
					{
						zombie.theSpeed = originalSpeed;
					}
				}
				catch (Exception)
				{
				}
			}
		}
	}

	public void ApplyBoostWithProjectile(float speedMultiplier, float attackMultiplier, Vector2 startPosition, float targetPosition, float direction, float velocityX, float velocityY, float deltaVy, int row, float flightDuration = 1.2f)
	{
		try
		{
			if ((UnityEngine.Object)(object)zombie == null)
			{
				zombie = GetComponent<Zombie>();
				if ((UnityEngine.Object)(object)zombie == null)
				{
					return;
				}
				originalSpeed = zombie.theSpeed;
			}
			if (float.IsNaN(velocityX) || float.IsNaN(velocityY) || float.IsNaN(deltaVy))
			{
				ApplyBoost(speedMultiplier, attackMultiplier, targetPosition, direction);
			}
			else if (!float.IsNaN(targetPosition) && !float.IsNaN(startPosition.x) && !float.IsNaN(startPosition.y))
			{
				currentSpeedMultiplier *= speedMultiplier;
				currentAttackMultiplier *= attackMultiplier;
				savedSpeed = ((zombie.theSpeed > 0f) ? zombie.theSpeed : originalSpeed);
				zombie.theSpeed = 0f;
				((Component)(object)zombie).transform.position = new Vector3(startPosition.x, startPosition.y, ((Component)(object)zombie).transform.position.z);
				isFlying = true;
				useProjectile = true;
				targetX = targetPosition;
				flyDirection = direction;
				targetRow = row;
				targetRowY = Mouse.Instance.GetLandY(targetPosition, row);
				projectileStart = startPosition;
				projectileEnd = new Vector2(targetPosition, targetRowY);
				projectileElapsed = 0f;
				projectileDuration = Mathf.Max(0.1f, flightDuration);
				projectileArcHeight = Mathf.Max(1f, Mathf.Abs(targetPosition - startPosition.x) * 0.28f);
				vx = velocityX;
				vy = velocityY;
				currentVy = vy;
				detaVy = deltaVy;
				invincibleTimer = 1.5f;
				StartInvincibility();
			}
		}
		catch (Exception ex)
		{
			ManualLogSource log = Plugin.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(47, 2, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[KickedBoost] ApplyBoostWithProjectile error: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("\n");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.StackTrace);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	public void ApplyBoost(float speedMultiplier, float attackMultiplier, float targetPosition, float direction)
	{
		bool isEnabled = true;
		try
		{
			if (float.IsNaN(targetPosition) || float.IsNaN(direction))
			{
				ManualLogSource log = Plugin.Log;
				if (log != null)
				{
					BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(34, 0, ref isEnabled);
					if (isEnabled)
					{
						bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[KickedBoost] ApplyBoost 参数含NaN，跳过");
					}
					log.LogError(bepInExErrorLogInterpolatedStringHandler);
				}
			}
			else
			{
				currentSpeedMultiplier *= speedMultiplier;
				currentAttackMultiplier *= attackMultiplier;
				savedSpeed = ((zombie.theSpeed > 0f) ? zombie.theSpeed : originalSpeed);
				zombie.theSpeed = originalSpeed * currentSpeedMultiplier;
				isFlying = true;
				useProjectile = false;
				targetX = targetPosition;
				flyDirection = direction;
				invincibleTimer = 1.5f;
				StartInvincibility();
			}
		}
		catch (Exception ex)
		{
			ManualLogSource log = Plugin.Log;
			if (log != null)
			{
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(33, 2, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[KickedBoost] ApplyBoost error: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("\n");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.StackTrace);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	private void StartInvincibility()
	{
		if (!((UnityEngine.Object)(object)zombie == null))
		{
			UltimateIronGargantuar.SetAllChildCollidersEnabled(((Component)(object)zombie).gameObject, enabled: false);
		}
	}

	private void EndInvincibility()
	{
		if (!((UnityEngine.Object)(object)zombie == null))
		{
			UltimateIronGargantuar.SetAllChildCollidersEnabled(((Component)(object)zombie).gameObject, enabled: true);
		}
	}

	private void SetZombieSortingOrder(int order)
	{
		if ((UnityEngine.Object)(object)zombie == null)
		{
			return;
		}
		try
		{
			SortingGroup sortingGroup = ((Component)(object)zombie).gameObject.GetComponent<SortingGroup>();
			if (sortingGroup == null)
			{
				sortingGroup = ((Component)(object)zombie).gameObject.AddComponent<SortingGroup>();
			}
			sortingGroup.sortingOrder = order;
			SetChildrenSortingOrder(((Component)(object)zombie).transform, order);
		}
		catch (Exception ex)
		{
			ManualLogSource log = Plugin.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(43, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[KickedBoost] SetZombieSortingOrder error: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	private void SetChildrenSortingOrder(Transform parent, int sortingOrder)
	{
		SpriteRenderer component = parent.GetComponent<SpriteRenderer>();
		if (component != null)
		{
			component.sortingOrder = sortingOrder;
		}
		for (int i = 0; i < parent.childCount; i++)
		{
			SetChildrenSortingOrder(parent.GetChild(i), sortingOrder);
		}
	}
}
