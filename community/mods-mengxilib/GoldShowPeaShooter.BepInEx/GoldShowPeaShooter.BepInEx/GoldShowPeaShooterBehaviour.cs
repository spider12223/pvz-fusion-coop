using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace GoldShowPeaShooter.BepInEx;

public class GoldShowPeaShooterBehaviour : MonoBehaviour
{
	private static readonly int ShootTriggerId = Animator.StringToHash("shoot");

	private SnowPeaShooter _plant;

	private Animator _anim;

	private GoldShowPeaShooterAnimBridge _wiredBridge;

	public GoldShowPeaShooterBehaviour()
		: base(ClassInjector.DerivedConstructorPointer<GoldShowPeaShooterBehaviour>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public GoldShowPeaShooterBehaviour(IntPtr pointer)
		: base(pointer)
	{
	}

	private void OnDestroy()
	{
		TearDownBridge();
	}

	private void Awake()
	{
		try
		{
			_plant = GetComponent<SnowPeaShooter>();
		}
		catch
		{
			_plant = null;
		}
	}

	private void Start()
	{
		try
		{
			if (!((UnityEngine.Object)(object)_plant == null))
			{
				InitCombatState(_plant);
				EnsureShootAndAnimator();
			}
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
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[GoldShowPeaShooter] Start：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}

	private void LateUpdate()
	{
		if (Time.frameCount <= 8)
		{
			EnsureShootAndAnimator();
		}
		if ((Time.frameCount & 0x7F) == 0)
		{
			ResolveAnimatorAndBridge();
		}
	}

	private void Update()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if ((UnityEngine.Object)(object)_plant == null || ((Plant)_plant).isCrashed || (UnityEngine.Object)(object)Board.Instance == null || (int)GameAPP.theGameStatus != 0)
			{
				return;
			}
			float attackInterval = GetAttackInterval(_plant);
			SnowPeaShooter plant = _plant;
			((Plant)plant).thePlantAttackCountDown = ((Plant)plant).thePlantAttackCountDown - Time.deltaTime;
			if (((Plant)_plant).thePlantAttackCountDown <= 0f)
			{
				if (_anim != null && _anim.enabled && _anim.runtimeAnimatorController != null)
				{
					TryPlayShootTrigger();
				}
				else
				{
					GoldShowPeaShooterCombat.FireGodSnowBullet(_plant);
				}
				((Plant)_plant).thePlantAttackCountDown = attackInterval;
			}
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLogger = Core.PluginLogger;
			if (pluginLogger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(28, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[GoldShowPeaShooter] Update：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}

	internal static float GetAttackInterval(SnowPeaShooter p)
	{
		try
		{
			if ((UnityEngine.Object)(object)p != null && ((Plant)p).starUp)
			{
				return 1.5f;
			}
		}
		catch
		{
		}
		return 9.99f;
	}

	internal void InitCombatState(SnowPeaShooter p)
	{
		RefreshStarGlimmerStats(p);
		try
		{
			((Plant)p).thePlantMaxHealth = 300;
			if (((Plant)p).thePlantHealth > 300 || ((Plant)p).thePlantHealth <= 0)
			{
				((Plant)p).thePlantHealth = 300;
			}
			if (((Plant)p).attackDamage <= 0)
			{
				((Plant)p).attackDamage = 200;
			}
		}
		catch
		{
		}
	}

	internal void RefreshStarGlimmerStats(SnowPeaShooter p = null)
	{
		if ((UnityEngine.Object)(object)p == null)
		{
			p = _plant;
		}
		if ((UnityEngine.Object)(object)p == null)
		{
			return;
		}
		try
		{
			float num = (((Plant)p).thePlantAttackInterval = GetAttackInterval(p));
			if (((Plant)p).thePlantAttackCountDown < 0.05f || ((Plant)p).thePlantAttackCountDown > num)
			{
				((Plant)p).thePlantAttackCountDown = num;
			}
		}
		catch
		{
		}
	}

	public void AnimShoot()
	{
		try
		{
			if (!((UnityEngine.Object)(object)_plant == null) && !((Plant)_plant).isCrashed)
			{
				GoldShowPeaShooterCombat.FireGodSnowBullet(_plant);
			}
		}
		catch
		{
		}
	}

	private void TryPlayShootTrigger()
	{
		if (_anim == null || !_anim.enabled || _anim.runtimeAnimatorController == null)
		{
			return;
		}
		try
		{
			_anim.ResetTrigger(ShootTriggerId);
			_anim.SetTrigger(ShootTriggerId);
		}
		catch
		{
			if ((UnityEngine.Object)(object)_plant != null)
			{
				GoldShowPeaShooterCombat.FireGodSnowBullet(_plant);
			}
		}
	}

	private void EnsureShootAndAnimator()
	{
		if ((UnityEngine.Object)(object)_plant == null)
		{
			return;
		}
		try
		{
			if (((Plant)_plant).shoot == null)
			{
				Transform transform = ((Component)(object)_plant).transform.Find("Shoot") ?? ((Component)(object)_plant).transform.Find("shoot");
				if (transform != null)
				{
					((Plant)_plant).shoot = transform;
				}
				else if (((Entity)_plant).axis != null)
				{
					((Plant)_plant).shoot = ((Entity)_plant).axis;
				}
			}
		}
		catch
		{
		}
		ResolveAnimatorAndBridge();
	}

	private void ResolveAnimatorAndBridge()
	{
		if ((UnityEngine.Object)(object)_plant == null)
		{
			return;
		}
		if (_anim == null)
		{
			try
			{
				_anim = ((Component)(object)_plant).GetComponentInChildren<Animator>(true);
				if (_anim != null)
				{
					((Entity)_plant).anim = _anim;
				}
			}
			catch
			{
				_anim = null;
			}
		}
		if (_anim == null || _wiredBridge != null)
		{
			return;
		}
		try
		{
			if (!(_anim.gameObject == ((Component)(object)_plant).gameObject))
			{
				GoldShowPeaShooterAnimBridge goldShowPeaShooterAnimBridge = _anim.gameObject.GetComponent<GoldShowPeaShooterAnimBridge>();
				if (goldShowPeaShooterAnimBridge == null)
				{
					goldShowPeaShooterAnimBridge = _anim.gameObject.AddComponent<GoldShowPeaShooterAnimBridge>();
				}
				goldShowPeaShooterAnimBridge.Bind(this);
				_wiredBridge = goldShowPeaShooterAnimBridge;
			}
		}
		catch
		{
		}
	}

	private void TearDownBridge()
	{
		if (_wiredBridge == null)
		{
			return;
		}
		try
		{
			if (_wiredBridge != null)
			{
				UnityEngine.Object.Destroy(_wiredBridge);
			}
		}
		catch
		{
		}
		_wiredBridge = null;
	}
}
