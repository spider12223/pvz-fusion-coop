using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;

namespace MoonlightGrass.BepInEx;

public class MoonlightGrassComponent : MonoBehaviour
{
	private static readonly int ProduceTriggerId = Animator.StringToHash("produce");

	private SunFlower _plant;

	private Animator _anim;

	private float _produceTimer;

	public MoonlightGrassComponent(IntPtr ptr)
		: base(ptr)
	{
	}

	private void Awake()
	{
		try
		{
			_plant = GetComponent<SunFlower>();
		}
		catch
		{
		}
	}

	private void OnEnable()
	{
		_produceTimer = 0f;
	}

	private void Start()
	{
		ResolveAnimator();
		MoonlightVisualScale.ApplyGrassInstance(transform);
	}

	private void LateUpdate()
	{
		MoonlightVisualScale.ApplyGrassInstance(transform);
	}

	private void Update()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (!((UnityEngine.Object)(object)_plant == null) && !((Plant)_plant).isCrashed && ((Plant)_plant).thePlantHealth > 0 && !((UnityEngine.Object)(object)Board.Instance == null) && (int)GameAPP.theGameStatus == 0)
			{
				if (_anim == null || !_anim.enabled)
				{
					ResolveAnimator();
				}
				_produceTimer += Time.deltaTime;
				if (!(_produceTimer < 30f))
				{
					_produceTimer = 0f;
					TryPlayProduceTrigger();
					DropMoonlightCard();
				}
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
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[MoonlightGrass] Update: ");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}

	private void ResolveAnimator()
	{
		if ((UnityEngine.Object)(object)_plant == null)
		{
			return;
		}
		try
		{
			Il2CppArrayBase<Animator> componentsInChildren = ((Component)(object)_plant).GetComponentsInChildren<Animator>(true);
			if (componentsInChildren == null || componentsInChildren.Length == 0)
			{
				_anim = null;
				return;
			}
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				Animator animator = componentsInChildren[i];
				if (animator != null && animator.enabled && animator.runtimeAnimatorController != null)
				{
					_anim = animator;
					return;
				}
			}
			_anim = componentsInChildren[0];
		}
		catch
		{
			_anim = null;
		}
	}

	private void TryPlayProduceTrigger()
	{
		if (_anim == null || !_anim.enabled || _anim.runtimeAnimatorController == null)
		{
			return;
		}
		try
		{
			_anim.ResetTrigger(ProduceTriggerId);
			_anim.SetTrigger(ProduceTriggerId);
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLogger = Core.PluginLogger;
			if (pluginLogger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(34, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[MoonlightGrass] produce trigger: ");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}

	private void DropMoonlightCard()
	{
		if ((UnityEngine.Object)(object)_plant == null)
		{
			return;
		}
		try
		{
			Vector3 vector = ((((Entity)_plant).axis != null) ? ((Entity)_plant).axis.transform.position : ((Component)(object)_plant).transform.position);
			Lawnf.SetDroppedCard(new Vector2(vector.x, vector.y), (PlantType)5178, 0);
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLogger = Core.PluginLogger;
			if (pluginLogger != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(27, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[MoonlightGrass] 掉落月光卡片失败: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}
}
