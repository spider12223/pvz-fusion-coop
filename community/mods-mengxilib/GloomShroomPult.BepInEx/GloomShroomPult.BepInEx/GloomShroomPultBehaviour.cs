using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace GloomShroomPult.BepInEx;

public class GloomShroomPultBehaviour : MonoBehaviour
{
	private int _pendingAnimShootMode;

	private Transform _shoot2;

	private GloomShroomPultAnimBridge _animBridge;

	public int CurrentMode { get; private set; }

	public GloomShroom plant
	{
		get
		{
			try
			{
				return gameObject.GetComponent<GloomShroom>();
			}
			catch
			{
				return null;
			}
		}
	}

	public GloomShroomPultBehaviour()
		: base(ClassInjector.DerivedConstructorPointer<GloomShroomPultBehaviour>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public GloomShroomPultBehaviour(IntPtr pointer)
		: base(pointer)
	{
	}

	private void Awake()
	{
		EnsureGloomFields();
		CacheShoot2();
	}

	private void Start()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		GloomShroom val = plant;
		if ((UnityEngine.Object)(object)val != null && (int)((Plant)val).thePlantType == 5155)
		{
			InitCombatState(val);
		}
		EnsureGloomFields();
		CacheShoot2();
	}

	internal void InitCombatState(GloomShroom p)
	{
		try
		{
			((Plant)p).thePlantMaxHealth = 300;
			if (((Plant)p).thePlantHealth > 300 || ((Plant)p).thePlantHealth <= 0)
			{
				((Plant)p).thePlantHealth = 300;
			}
			if (((Plant)p).thePlantAttackInterval < 0.05f)
			{
				((Plant)p).thePlantAttackInterval = 1.5f;
			}
			if (((Plant)p).thePlantAttackCountDown < 0.05f)
			{
				((Plant)p).thePlantAttackCountDown = Mathf.Min(0.2f, ((Plant)p).thePlantAttackInterval);
			}
			if (((Plant)p).thePlantSpeed <= 0.001f)
			{
				((Plant)p).thePlantSpeed = ((((Plant)p).theOriginSpeed > 0.001f) ? ((Plant)p).theOriginSpeed : 1f);
			}
			try
			{
				if ((UnityEngine.Object)(object)((Entity)p).board != null && ((Entity)p).board.columnNum > 0)
				{
					((Plant)p).vision = 9.5f * (float)((Entity)p).board.columnNum;
				}
				else if (((Plant)p).vision <= 0.1f)
				{
					((Plant)p).vision = 80f;
				}
			}
			catch
			{
			}
			GloomShroomPultAnim.BindPlantFields(p, this);
		}
		catch
		{
		}
	}

	public void RefreshAttackMode()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		GloomShroom val = plant;
		if ((UnityEngine.Object)(object)val == null || (int)((Plant)val).thePlantType != 5155)
		{
			CurrentMode = 0;
			return;
		}
		EnsureGloomFields(val);
		if (GloomShroomPultTargeting.HasNearbyZombie(val))
		{
			CurrentMode = 1;
		}
		else if (GloomShroomPultTargeting.HasAheadZombie(val))
		{
			CurrentMode = 2;
		}
		else
		{
			CurrentMode = 0;
		}
	}

	internal void RegisterAnimBridge(GloomShroomPultAnimBridge bridge)
	{
		_animBridge = bridge;
	}

	public void TriggerMeleeAnimation(GloomShroom p = null)
	{
		if ((UnityEngine.Object)(object)p == null)
		{
			p = plant;
		}
		if (!((UnityEngine.Object)(object)p == null))
		{
			_pendingAnimShootMode = 1;
			EnsureGloomFields(p);
			GloomShroomPultAnim.PlayMeleeTrigger(p);
		}
	}

	public void TriggerRangedAnimation()
	{
		GloomShroom val = plant;
		if (!((UnityEngine.Object)(object)val == null))
		{
			_pendingAnimShootMode = 2;
			EnsureGloomFields(val);
			GloomShroomPultAnim.PlayRangedTrigger(val);
		}
	}

	internal void SetPendingAnimShootMode(int mode)
	{
		_pendingAnimShootMode = mode;
	}

	internal int PeekPendingAnimShootMode()
	{
		return _pendingAnimShootMode;
	}

	internal void ClearPendingAnimShootMode()
	{
		_pendingAnimShootMode = 0;
	}

	public Bullet? ShootRangedBullet()
	{
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		GloomShroom val = plant;
		if ((UnityEngine.Object)(object)val == null || (UnityEngine.Object)(object)CreateBullet.Instance == null)
		{
			return null;
		}
		Transform rangedShootTransform = GetRangedShootTransform(val);
		if (rangedShootTransform == null)
		{
			return null;
		}
		Vector3 position = rangedShootTransform.position;
		Vector2 startPos = new Vector2(position.x + UnityEngine.Random.Range(-0.2f, 0.2f), position.y + UnityEngine.Random.Range(-0.2f, 0.2f));
		Zombie val2 = GloomShroomPultTargeting.FindAheadZombie(val);
		Vector2 targetVelocity = Vector2.zero;
		Vector2 targetPos = new Vector2(startPos.x + 6f, startPos.y);
		int num = ((Plant)val).thePlantRow;
		if ((UnityEngine.Object)(object)val2 != null)
		{
			try
			{
				targetVelocity = val2.Velocity;
			}
			catch
			{
				targetVelocity = Vector2.zero;
			}
			try
			{
				targetPos = val2.ColliderPosition;
			}
			catch
			{
			}
			try
			{
				num = val2.theZombieRow;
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
		Bullet val3;
		bool isEnabled = true;
		try
		{
			val3 = CreateBullet.Instance.SetBullet(startPos.x, startPos.y, num, Core.BulletTypeId, (BulletMoveWay)8, false);
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLogger = Core.PluginLogger;
			if (pluginLogger != null)
			{
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(28, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[GloomShroomPult] SetBullet：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
			return null;
		}
		if ((UnityEngine.Object)(object)val3 == null)
		{
			return null;
		}
		try
		{
			int num2 = ((((Plant)val).attackDamage > 0) ? ((Plant)val).attackDamage : 200);
			if (num2 > 0)
			{
				val3.Damage = num2;
			}
			val3.from = (Plant)(object)val;
			val3.fromType = ((Plant)val).thePlantType;
			if ((UnityEngine.Object)(object)val2 != null)
			{
				val3.targetZombie = val2;
			}
			ApplyProjectileTrajectory(val3, startPos, targetVelocity, targetPos, 0.9f);
		}
		catch (Exception ex2)
		{
			ManualLogSource pluginLogger = Core.PluginLogger;
			if (pluginLogger != null)
			{
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(24, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[GloomShroomPult] 子弹初始化：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex2.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
		return val3;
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
			bullet.velocity = new Vector2(num / flightTime, bullet.velocity.y);
			bullet.velocity = new Vector2(bullet.velocity.x, (num2 + 2f * flightTime * flightTime) / flightTime);
			bullet.acceleration = new Vector2(bullet.acceleration.x, -4f);
		}
	}

	private Transform? GetRangedShootTransform(GloomShroom p)
	{
		CacheShoot2();
		if (_shoot2 != null)
		{
			return _shoot2;
		}
		try
		{
			if (((Plant)p).shoot != null)
			{
				return ((Plant)p).shoot;
			}
		}
		catch
		{
		}
		return transform;
	}

	private void CacheShoot2()
	{
		if (_shoot2 != null)
		{
			return;
		}
		try
		{
			_shoot2 = transform.Find("Shoot2");
			if (_shoot2 == null)
			{
				_shoot2 = transform.Find("shoot2");
			}
		}
		catch
		{
			_shoot2 = null;
		}
	}

	public void EnsureGloomFields(GloomShroom p = null)
	{
		if ((UnityEngine.Object)(object)p == null)
		{
			p = plant;
		}
		if ((UnityEngine.Object)(object)p == null)
		{
			return;
		}
		GloomShroomPultAnim.BindPlantFields(p, this);
		try
		{
			if (p.Range <= 0.1f)
			{
				p.Range = 3f;
			}
		}
		catch
		{
		}
		try
		{
			if (p.MaxRow <= 0)
			{
				p.MaxRow = 1;
			}
		}
		catch
		{
		}
	}
}
