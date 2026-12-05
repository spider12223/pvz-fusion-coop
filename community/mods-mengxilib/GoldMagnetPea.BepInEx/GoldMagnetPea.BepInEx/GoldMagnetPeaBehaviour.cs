using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace GoldMagnetPea.BepInEx;

public class GoldMagnetPeaBehaviour : MonoBehaviour
{
	private PeaShooter _plant;

	private Animator _anim;

	private GoldMagnetPeaAnimBridge _wiredBridge;

	private float _dropTimer;

	public GoldMagnetPeaBehaviour()
		: base(ClassInjector.DerivedConstructorPointer<GoldMagnetPeaBehaviour>())
	{
		ClassInjector.DerivedConstructorBody((Il2CppObjectBase)(object)this);
	}

	public GoldMagnetPeaBehaviour(IntPtr pointer)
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
				_dropTimer = 5f;
			}
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLogger = Core.PluginLogger;
			if (pluginLogger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(22, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[GoldMagnetPea] Start：");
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
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(23, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[GoldMagnetPea] Update：");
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
			((Plant)plant).thePlantMaxHealth = 1000;
			if (((Plant)plant).thePlantHealth > 1000 || ((Plant)plant).thePlantHealth <= 0)
			{
				((Plant)plant).thePlantHealth = 1000;
			}
			((Plant)plant).thePlantAttackInterval = 1.5f;
			if (((Plant)plant).attackDamage <= 0)
			{
				((Plant)plant).attackDamage = 200;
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
				GoldMagnetPeaCombat.FireTripleGoldCoin(_plant);
			}
		}
		catch
		{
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
				GoldMagnetPeaAnimBridge goldMagnetPeaAnimBridge = _anim.gameObject.GetComponent<GoldMagnetPeaAnimBridge>();
				if (goldMagnetPeaAnimBridge == null)
				{
					goldMagnetPeaAnimBridge = _anim.gameObject.AddComponent<GoldMagnetPeaAnimBridge>();
				}
				goldMagnetPeaAnimBridge.Bind(this);
				_wiredBridge = goldMagnetPeaAnimBridge;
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
