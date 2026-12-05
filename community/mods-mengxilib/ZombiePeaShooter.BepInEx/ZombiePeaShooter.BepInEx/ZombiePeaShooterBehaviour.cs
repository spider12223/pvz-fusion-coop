using Il2Cpp;
using MelonLoader;
using System;
using System.Reflection;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace ZombiePeaShooter.BepInEx;

public class ZombiePeaShooterBehaviour : MonoBehaviour
{
	private PeaShooter _plant;

	private Animator _anim;

	private ZombiePeaShooterAnimBridge _wiredBridge;

	private float _summonTimer;

	private static FieldInfo _originSpeedField;

	public ZombiePeaShooterBehaviour()
		: base(ClassInjector.DerivedConstructorPointer<ZombiePeaShooterBehaviour>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public ZombiePeaShooterBehaviour(IntPtr pointer)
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
			_plant = GetComponent<PeaShooter>();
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
				InitPlantState(_plant);
				EnsureShootAndAnimator();
				_summonTimer = 15f;
			}
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLogger = Core.PluginLogger;
			if (pluginLogger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(25, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[ZombiePeaShooter] Start：");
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
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (!((UnityEngine.Object)(object)_plant == null) && !((Plant)_plant).isCrashed && !((UnityEngine.Object)(object)Board.Instance == null))
			{
				_ = GameAPP.theGameStatus;
			}
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLogger = Core.PluginLogger;
			if (pluginLogger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(26, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[ZombiePeaShooter] Update：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}

	internal void InitPlantState(PeaShooter plant)
	{
		try
		{
			((Plant)plant).thePlantMaxHealth = 300;
			if (((Plant)plant).thePlantHealth > 300 || ((Plant)plant).thePlantHealth <= 0)
			{
				((Plant)plant).thePlantHealth = 300;
			}
			((Plant)plant).thePlantAttackInterval = 1.5f;
			if (((Plant)plant).attackDamage <= 0)
			{
				((Plant)plant).attackDamage = 100;
			}
		}
		catch
		{
		}
	}

	internal void AnimShoot()
	{
		try
		{
			if (!((UnityEngine.Object)(object)_plant == null) && !((Plant)_plant).isCrashed)
			{
				ZombiePeaShooterCombat.FireZombieHeadBullet(_plant);
			}
		}
		catch
		{
		}
	}

	internal static void StripSilenceDebuffs(Plant plant)
	{
		if ((UnityEngine.Object)(object)plant == null)
		{
			return;
		}
		try
		{
			if (plant.disableCount > 0)
			{
				plant.disableCount = 0;
			}
			if (plant.attackSpeedAdder < 0f)
			{
				plant.attackSpeedAdder = 0f;
			}
			float num = ReadOriginSpeed(plant);
			if (plant.thePlantSpeed > 0.001f && plant.thePlantSpeed < num * 0.95f)
			{
				plant.thePlantSpeed = num;
			}
		}
		catch
		{
		}
	}

	private static float ReadOriginSpeed(Plant target)
	{
		try
		{
			if (_originSpeedField == null)
			{
				_originSpeedField = typeof(Plant).GetField("theOriginSpeed", BindingFlags.Instance | BindingFlags.NonPublic);
			}
			if (_originSpeedField != null && _originSpeedField.GetValue(target) is float num && num > 0.01f)
			{
				return num;
			}
		}
		catch
		{
		}
		return 1f;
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
				if (transform == null)
				{
					Transform transform2 = ((((Component)(object)_plant).transform.childCount > 0) ? ((Component)(object)_plant).transform.GetChild(0) : null);
					if (transform2 != null)
					{
						transform = transform2.Find("Shoot") ?? transform2.Find("shoot");
					}
				}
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
				ZombiePeaShooterAnimBridge zombiePeaShooterAnimBridge = _anim.gameObject.GetComponent<ZombiePeaShooterAnimBridge>();
				if (zombiePeaShooterAnimBridge == null)
				{
					zombiePeaShooterAnimBridge = _anim.gameObject.AddComponent<ZombiePeaShooterAnimBridge>();
				}
				zombiePeaShooterAnimBridge.Bind(this);
				_wiredBridge = zombiePeaShooterAnimBridge;
			}
		}
		catch
		{
		}
	}

	private void TearDownBridge()
	{
		if (!(_wiredBridge == null))
		{
			try
			{
				UnityEngine.Object.Destroy(_wiredBridge);
			}
			catch
			{
			}
			_wiredBridge = null;
		}
	}
}
