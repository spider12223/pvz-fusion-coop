using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace BonkChoy2.BepInEx;

public class BonkChoyComponent : MonoBehaviour
{
	private static readonly int ShootTriggerId = Animator.StringToHash("shoot");

	private static readonly int SuperSkillTriggerId = Animator.StringToHash("superskill");

	private static readonly int ShootStateHash = Animator.StringToHash("shoot");

	private static readonly int SuperSkillStateHash = Animator.StringToHash("superskill");

	private Plant _plant;

	private Animator _anim;

	private Transform _visual;

	private BonkChoyAnimBridge _bridge;

	private float _baseScaleX = 1f;

	private bool _facingLeft;

	private bool _superSkillActive;

	private bool _superSkillAnimSeen;

	private readonly Dictionary<int, float> _tauntSavedSpeeds = new Dictionary<int, float>();

	public BonkChoyComponent()
		: base(ClassInjector.DerivedConstructorPointer<BonkChoyComponent>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public BonkChoyComponent(IntPtr ptr)
		: base(ptr)
	{
	}

	private void OnDestroy()
	{
		BonkChoySuperSkill.RestoreAll(_tauntSavedSpeeds, _plant);
		TearDownBridge();
	}

	private void Awake()
	{
		try
		{
			_plant = GetComponent<Plant>();
			if ((UnityEngine.Object)(object)_plant != null)
			{
				BonkChoyPlantSetup.EnsureTargetable(_plant);
			}
		}
		catch
		{
		}
	}

	private void Start()
	{
		try
		{
			if (!((UnityEngine.Object)(object)_plant == null))
			{
				if (_plant.thePlantAttackInterval < 0.05f)
				{
					_plant.thePlantAttackInterval = 0.75f;
				}
				if (_plant.attackDamage <= 0)
				{
					_plant.attackDamage = 15;
				}
				ResolveVisualAndAnimator();
				ApplyFacing(faceLeft: false);
			}
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLogger = Core.PluginLogger;
			if (pluginLogger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(18, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[BonkChoy2] Start：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}

	private void LateUpdate()
	{
		if (Time.frameCount <= 8 || (Time.frameCount & 0x7F) == 0)
		{
			ResolveVisualAndAnimator();
		}
	}

	private void Update()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if ((UnityEngine.Object)(object)_plant == null || _plant.isCrashed || _plant.thePlantHealth <= 0 || (UnityEngine.Object)(object)Board.Instance == null || (int)GameAPP.theGameStatus != 0 || HandleSuperSkillUpdate() || IsInShootAnimation())
			{
				return;
			}
			float thePlantAttackCountDown = ((_plant.thePlantAttackInterval > 0.05f) ? _plant.thePlantAttackInterval : 0.75f);
			Plant plant = _plant;
			plant.thePlantAttackCountDown -= Time.deltaTime;
			if (!(_plant.thePlantAttackCountDown <= 0f))
			{
				return;
			}
			if (!BonkChoyCombat.HasAdjacentTarget(_plant))
			{
				_plant.thePlantAttackCountDown = 0.1f;
				return;
			}
			ApplyFacing(BonkChoyCombat.ScanAdjacentTargets(_plant).PreferredSide == BonkChoyCombat.Side.Left);
			if (_anim != null && _anim.enabled && _anim.runtimeAnimatorController != null)
			{
				TryPlayShootTrigger();
			}
			else
			{
				AnimShoot();
			}
			_plant.thePlantAttackCountDown = thePlantAttackCountDown;
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLogger = Core.PluginLogger;
			if (pluginLogger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(19, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[BonkChoy2] Update：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}

	internal bool CanStartSuperSkill()
	{
		if (!((UnityEngine.Object)(object)_plant == null) && !_plant.isCrashed && _plant.thePlantHealth > 0 && !_superSkillActive && !_superSkillAnimSeen)
		{
			return !IsInSuperSkillAnimation();
		}
		return false;
	}

	internal void StartSuperSkill()
	{
		try
		{
			if (CanStartSuperSkill())
			{
				_superSkillActive = true;
				_superSkillAnimSeen = false;
				ResolveVisualAndAnimator();
				if (_anim != null && _anim.enabled && _anim.runtimeAnimatorController != null)
				{
					_anim.ResetTrigger(SuperSkillTriggerId);
					_anim.SetTrigger(SuperSkillTriggerId);
				}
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
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[BonkChoy2] StartSuperSkill：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}

	internal void AnimShoot()
	{
		try
		{
			if (!((UnityEngine.Object)(object)_plant == null) && !_plant.isCrashed)
			{
				if (_superSkillActive || IsInSuperSkillAnimation())
				{
					BonkChoyCombat.DealArea3x3Damage(_plant);
				}
				else
				{
					BonkChoyCombat.DealSingleMeleeDamage(_plant);
				}
				BonkChoyCombat.PlayBonkSound();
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
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[BonkChoy2] AnimShoot：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}

	private bool HandleSuperSkillUpdate()
	{
		if (!_superSkillActive && !_superSkillAnimSeen)
		{
			return false;
		}
		if (IsInSuperSkillAnimation())
		{
			_superSkillAnimSeen = true;
			_superSkillActive = true;
			BonkChoySuperSkill.TickAttract(_plant, _tauntSavedSpeeds);
			return true;
		}
		if (_superSkillActive && !_superSkillAnimSeen)
		{
			if (_anim == null || !_anim.enabled || _anim.runtimeAnimatorController == null)
			{
				EndSuperSkill();
				return false;
			}
			return true;
		}
		if (_superSkillActive && _superSkillAnimSeen)
		{
			EndSuperSkill();
		}
		return false;
	}

	private void EndSuperSkill()
	{
		_superSkillActive = false;
		_superSkillAnimSeen = false;
		BonkChoySuperSkill.RestoreAll(_tauntSavedSpeeds, _plant);
		if (_anim != null && _anim.enabled)
		{
			try
			{
				_anim.ResetTrigger(SuperSkillTriggerId);
			}
			catch
			{
			}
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
		catch (Exception ex)
		{
			ManualLogSource pluginLogger = Core.PluginLogger;
			if (pluginLogger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(30, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[BonkChoy2] SetTrigger(shoot)：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}

	private bool IsInShootAnimation()
	{
		if (_anim == null || !_anim.enabled)
		{
			return false;
		}
		try
		{
			return _anim.GetCurrentAnimatorStateInfo(0).shortNameHash == ShootStateHash;
		}
		catch
		{
			return false;
		}
	}

	private bool IsInSuperSkillAnimation()
	{
		if (_anim == null || !_anim.enabled)
		{
			return false;
		}
		try
		{
			return _anim.GetCurrentAnimatorStateInfo(0).shortNameHash == SuperSkillStateHash;
		}
		catch
		{
			return false;
		}
	}

	private void ApplyFacing(bool faceLeft)
	{
		if (!(_visual == null) && (_facingLeft != faceLeft || !(Mathf.Abs(_visual.localScale.x) > 0.001f)))
		{
			_facingLeft = faceLeft;
			float x = (faceLeft ? (0f - Mathf.Abs(_baseScaleX)) : Mathf.Abs(_baseScaleX));
			Vector3 localScale = _visual.localScale;
			localScale.x = x;
			_visual.localScale = localScale;
		}
	}

	private void ResolveVisualAndAnimator()
	{
		if ((UnityEngine.Object)(object)_plant == null)
		{
			return;
		}
		if (_anim == null)
		{
			_anim = FindAnimatorUnderPlant(((Component)(object)_plant).transform, _plant);
			if (_anim != null)
			{
				((Entity)_plant).anim = _anim;
			}
		}
		if (_visual == null)
		{
			_visual = ((_anim != null) ? _anim.transform : ((Component)(object)_plant).transform);
			_baseScaleX = Mathf.Abs(_visual.localScale.x);
			if (_baseScaleX < 0.001f)
			{
				_baseScaleX = 1f;
			}
		}
		WireAnimBridge();
	}

	private static Animator FindAnimatorUnderPlant(Transform node, Plant owner)
	{
		if (node == null || (UnityEngine.Object)(object)owner == null)
		{
			return null;
		}
		Plant component = node.GetComponent<Plant>();
		if ((UnityEngine.Object)(object)component != null && (UnityEngine.Object)(object)component != (UnityEngine.Object)(object)owner)
		{
			return null;
		}
		Animator component2 = node.GetComponent<Animator>();
		if (component2 != null && component2.enabled && component2.runtimeAnimatorController != null)
		{
			return component2;
		}
		for (int i = 0; i < node.childCount; i++)
		{
			Animator animator = FindAnimatorUnderPlant(node.GetChild(i), owner);
			if (animator != null)
			{
				return animator;
			}
		}
		return null;
	}

	private void WireAnimBridge()
	{
		if (_anim == null || _bridge != null || _anim.gameObject == gameObject)
		{
			return;
		}
		try
		{
			BonkChoyAnimBridge bonkChoyAnimBridge = _anim.gameObject.GetComponent<BonkChoyAnimBridge>();
			if (bonkChoyAnimBridge == null)
			{
				bonkChoyAnimBridge = _anim.gameObject.AddComponent<BonkChoyAnimBridge>();
			}
			bonkChoyAnimBridge.Bind(this);
			_bridge = bonkChoyAnimBridge;
		}
		catch
		{
		}
	}

	private void TearDownBridge()
	{
		if (!(_bridge == null))
		{
			try
			{
				UnityEngine.Object.Destroy(_bridge);
			}
			catch
			{
			}
			_bridge = null;
		}
	}
}
