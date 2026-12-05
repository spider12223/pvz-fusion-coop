using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace SichuanCabbagePult.BepInEx;

public class SichuanCabbagePultBehaviour : MonoBehaviour
{
	public Cabbage plant
	{
		get
		{
			try
			{
				return gameObject.GetComponent<Cabbage>();
			}
			catch
			{
				return null;
			}
		}
	}

	public SichuanCabbagePultBehaviour()
		: base(ClassInjector.DerivedConstructorPointer<SichuanCabbagePultBehaviour>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public SichuanCabbagePultBehaviour(IntPtr pointer)
		: base(pointer)
	{
	}

	public Bullet Shoot()
	{
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			Cabbage val = plant;
			if ((UnityEngine.Object)(object)val == null || (UnityEngine.Object)(object)CreateBullet.Instance == null)
			{
				return null;
			}
			Transform transform = base.transform.Find("Shoot");
			if (transform == null)
			{
				return null;
			}
			Vector3 position = transform.position;
			Vector2 startPos = new Vector2(position.x + UnityEngine.Random.Range(-0.3f, 0.3f), position.y + UnityEngine.Random.Range(-0.3f, 0.3f));
			Plant val2 = SichuanCabbagePultUmbrellaTarget.FindForwardUmbrella(val);
			Zombie val3 = null;
			Vector2 targetVelocity = Vector2.zero;
			Vector2 targetPos = new Vector2(startPos.x + 6f, startPos.y);
			int num = ((Plant)val).thePlantRow;
			if ((UnityEngine.Object)(object)val2 != null && SichuanCabbagePultUmbrellaTarget.TryGetUmbrellaTargetPos(val2, out var targetPos2))
			{
				targetPos = targetPos2;
			}
			else
			{
				try
				{
					val3 = ((Thrower)val).ThrowerSearchZombie();
				}
				catch
				{
					val3 = null;
				}
				if ((UnityEngine.Object)(object)val3 != null)
				{
					try
					{
						targetVelocity = val3.Velocity;
					}
					catch
					{
						targetVelocity = Vector2.zero;
					}
					try
					{
						targetPos = val3.ColliderPosition;
					}
					catch
					{
					}
					try
					{
						num = val3.theZombieRow;
					}
					catch
					{
						num = ((Plant)val).thePlantRow;
					}
				}
				else if ((UnityEngine.Object)(object)((Entity)val).board != null && (UnityEngine.Object)(object)Mouse.Instance != null)
				{
					try
					{
						float boxXFromColumn = Mouse.Instance.GetBoxXFromColumn(((Entity)val).board.columnNum - 1);
						float landY = Mouse.Instance.GetLandY(boxXFromColumn, ((Plant)val).thePlantRow);
						targetPos = new Vector2(boxXFromColumn, landY);
					}
					catch
					{
					}
				}
			}
			float flightTime = 0.9f;
			try
			{
				flightTime = ((Thrower)val).flightTime;
			}
			catch
			{
			}
			Bullet val4 = CreateBullet.Instance.SetBullet(startPos.x, startPos.y, num, Core.BulletTypeId, (BulletMoveWay)8, false);
			if ((UnityEngine.Object)(object)val4 == null)
			{
				return null;
			}
			SichuanCabbagePultVisual.ApplyBulletSpriteScale(val4);
			val4.Damage = ((((Plant)val).attackDamage > 0) ? ((Plant)val).attackDamage : 1200);
			val4.from = (Plant)(object)val;
			val4.fromType = ((Plant)val).thePlantType;
			val4.targetPlant = (Plant)(((UnityEngine.Object)(object)val2 != null) ? ((object)val2) : ((object)val));
			if ((UnityEngine.Object)(object)val3 != null)
			{
				try
				{
					val4.targetZombie = val3;
				}
				catch
				{
				}
			}
			ApplyProjectileTrajectory(val4, startPos, targetVelocity, targetPos, flightTime);
			return val4;
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLogger = Core.PluginLogger;
			if (pluginLogger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(27, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[SichuanCabbagePult] Shoot：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
			return null;
		}
	}

	private static void ApplyProjectileTrajectory(Bullet bullet, Vector2 startPos, Vector2 targetVelocity, Vector2 targetPos, float flightTime)
	{
		if ((UnityEngine.Object)(object)bullet == null || flightTime <= 0f)
		{
			return;
		}
		try
		{
			bullet.SetSpeed(startPos, targetVelocity, targetPos, flightTime);
		}
		catch
		{
			float num = targetPos.x - startPos.x;
			float num2 = targetPos.y - startPos.y;
			bullet.velocity = new Vector2(targetVelocity.x + num / flightTime, bullet.velocity.y);
			bullet.velocity = new Vector2(bullet.velocity.x, (num2 + 2f * flightTime * flightTime) / flightTime);
			bullet.acceleration = new Vector2(bullet.acceleration.x, -4f);
		}
	}
}
