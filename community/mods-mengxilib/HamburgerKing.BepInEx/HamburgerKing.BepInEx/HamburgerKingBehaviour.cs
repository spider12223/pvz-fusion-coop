using Il2Cpp;
using MelonLoader;
using System;
using System.Collections;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP.Utils;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace HamburgerKing.BepInEx;

public class HamburgerKingBehaviour : MonoBehaviour
{
	private Hamburger _plant;

	private Animator _anim;

	private HamburgerKingAnimBridge _wiredBridge;

	private float _sunTimer;

	private Coroutine _burstCoroutine;

	public HamburgerKingBehaviour()
		: base(ClassInjector.DerivedConstructorPointer<HamburgerKingBehaviour>())
	{
		ClassInjector.DerivedConstructorBody((Il2CppObjectBase)(object)this);
	}

	public HamburgerKingBehaviour(IntPtr pointer)
		: base(pointer)
	{
	}

	private void OnDestroy()
	{
		StopBurstCoroutine();
		TearDownBridge();
	}

	private void Awake()
	{
		try
		{
			_plant = GetComponent<Hamburger>();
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
				_sunTimer = 5f;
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
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[HamburgerKing] Start：");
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
			if (!((UnityEngine.Object)(object)_plant == null) && !((Plant)_plant).isCrashed && !((UnityEngine.Object)(object)Board.Instance == null) && (int)GameAPP.theGameStatus == 0)
			{
				_sunTimer -= Time.deltaTime;
				if (_sunTimer <= 0f)
				{
					_sunTimer = 5f;
					HamburgerKingCombat.DropBigSun((Plant)(object)_plant);
				}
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
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[HamburgerKing] Update：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}

	internal void InitPlantState(Hamburger plant)
	{
		try
		{
			((Plant)plant).thePlantMaxHealth = 32000;
			if (((Plant)plant).thePlantHealth > 32000 || ((Plant)plant).thePlantHealth <= 0)
			{
				((Plant)plant).thePlantHealth = 32000;
			}
			((Plant)plant).thePlantAttackInterval = 1.5f;
			if (((Plant)plant).attackDamage <= 0)
			{
				((Plant)plant).attackDamage = 888;
			}
		}
		catch
		{
		}
	}

	internal void StartAttackBurst()
	{
		if (!((UnityEngine.Object)(object)_plant == null) && !((Plant)_plant).isCrashed)
		{
			StopBurstCoroutine();
			_burstCoroutine = MonoBehaviourExtensions.StartCoroutine(this, AttackBurstCoroutine());
		}
	}

	[HideFromIl2Cpp]
	private IEnumerator AttackBurstCoroutine()
	{
		if ((UnityEngine.Object)(object)_plant == null)
		{
			yield break;
		}
		for (int i = 0; i < 6; i++)
		{
			if ((UnityEngine.Object)(object)_plant == null || ((Plant)_plant).isCrashed)
			{
				yield break;
			}
			HamburgerKingCombat.FireOneVolleyRound(_plant);
			if (i < 5)
			{
				yield return new WaitForSeconds(0.1f);
			}
		}
		_burstCoroutine = null;
	}

	private void StopBurstCoroutine()
	{
		if (_burstCoroutine != null)
		{
			try
			{
				StopCoroutine(_burstCoroutine);
			}
			catch
			{
			}
			_burstCoroutine = null;
		}
	}

	public void AnimShoot()
	{
		try
		{
			if (!((UnityEngine.Object)(object)_plant == null) && !((Plant)_plant).isCrashed)
			{
				HamburgerKingCombat.FireAttackVolley(_plant);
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
				HamburgerKingAnimBridge hamburgerKingAnimBridge = _anim.gameObject.GetComponent<HamburgerKingAnimBridge>();
				if (hamburgerKingAnimBridge == null)
				{
					hamburgerKingAnimBridge = _anim.gameObject.AddComponent<HamburgerKingAnimBridge>();
				}
				hamburgerKingAnimBridge.Bind(this);
				_wiredBridge = hamburgerKingAnimBridge;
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
