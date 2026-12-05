using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppTMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UltimateStarGatling.BepInEx;

public class UltimateStarGatlingBehaviour : MonoBehaviour
{
	private enum ChargeTextDisplayMode
	{
		None,
		Fallback,
		PlantText
	}

	internal float Charge;

	internal float StarModeEndTime;

	internal float MeteorShowerTimer;

	private int _displayedCharge = int.MinValue;

	private bool _displayedStarMode;

	private bool _hasMeteorShowerBuff;

	private float _meteorBuffRecheckTimer;

	private const float MeteorBuffRecheckInterval = 0.5f;

	private const float MeteorBuffRecheckIdleInterval = 2f;

	private SuperSnowGatling _plant;

	private TextMeshPro _chargeText;

	private TextMeshPro _chargeTextShadow;

	private GameObject _fallbackTextObject;

	private ChargeTextDisplayMode _chargeTextMode;

	private float _chargeTextRetryTimer;

	private const float ChargeTextRetryInterval = 0.5f;

	private static readonly Color ChargeTextColor = new Color(1f, 0.95f, 0.35f, 1f);

	private static readonly Vector2 ChargeTextOffset = new Vector2(0f, -0.28f);

	private static readonly Vector2 ChargeTextShadowOffset = new Vector2(0.02f, -0.3f);

	private const float ChargeTextFontSize = 3.5f;

	private const float ChargeTextFallbackFontSize = 6.5f;

	private const float ChargeTextFallbackLocalY = 6.5f;

	private static bool _reflectionInitialized;

	private static PropertyInfo _cachedHealthSliderProperty;

	private static PropertyInfo _cachedTextHeadProperty;

	private static readonly Dictionary<IntPtr, UltimateStarGatlingBehaviour> ActiveBehaviours = new Dictionary<IntPtr, UltimateStarGatlingBehaviour>();

	private Mouse _cachedMouse;

	private float _mouseRefreshTimer;

	public SuperSnowGatling Plant
	{
		get
		{
			if ((UnityEngine.Object)(object)_plant == null || !(UnityEngine.Object)(object)_plant)
			{
				_plant = gameObject.GetComponent<SuperSnowGatling>();
			}
			return _plant;
		}
	}

	public bool IsStarModeActive => StarModeEndTime > Time.time;

	public UltimateStarGatlingBehaviour()
		: base(ClassInjector.DerivedConstructorPointer<UltimateStarGatlingBehaviour>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public UltimateStarGatlingBehaviour(IntPtr pointer)
		: base(pointer)
	{
	}

	internal static UltimateStarGatlingBehaviour TryGetBehaviour(Plant plant)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)plant == null || (int)plant.thePlantType != 5166)
		{
			return null;
		}
		try
		{
			UltimateStarGatlingBehaviour value;
			return ActiveBehaviours.TryGetValue(((Il2CppObjectBase)(object)plant).Pointer, out value) ? value : null;
		}
		catch
		{
			return null;
		}
	}

	internal static bool IsUncrashableInStarMode(Plant plant)
	{
		UltimateStarGatlingBehaviour ultimateStarGatlingBehaviour = TryGetBehaviour(plant);
		if (ultimateStarGatlingBehaviour != null)
		{
			return ultimateStarGatlingBehaviour.IsStarModeActive;
		}
		return false;
	}

	private void RegisterBehaviour()
	{
		try
		{
			SuperSnowGatling plant = Plant;
			if ((UnityEngine.Object)(object)plant != null)
			{
				ActiveBehaviours[((Il2CppObjectBase)(object)plant).Pointer] = this;
			}
		}
		catch
		{
		}
	}

	private void UnregisterBehaviour()
	{
		try
		{
			SuperSnowGatling plant = Plant;
			if ((UnityEngine.Object)(object)plant != null)
			{
				ActiveBehaviours.Remove(((Il2CppObjectBase)(object)plant).Pointer);
			}
		}
		catch
		{
		}
	}

	private void Awake()
	{
		try
		{
			SuperSnowGatling plant = Plant;
			if (!((UnityEngine.Object)(object)plant == null))
			{
				RegisterBehaviour();
				Transform transform = base.transform.Find("GatlingPea_head");
				if (transform == null)
				{
					transform = base.transform.GetChild(0);
				}
				Transform transform2 = ((transform != null) ? transform.Find("Shoot") : base.transform.Find("Shoot"));
				if (transform2 != null)
				{
					((Plant)plant).shoot = transform2;
				}
			}
		}
		catch
		{
		}
	}

	private void Start()
	{
		RegisterBehaviour();
		TryInitializeChargeText();
	}

	private void OnDestroy()
	{
		UnregisterBehaviour();
		DestroyFallbackChargeText();
	}

	private void Update()
	{
		SuperSnowGatling plant = Plant;
		if ((UnityEngine.Object)(object)plant == null || ((Plant)plant).dying || ((Plant)plant).thePlantHealth <= 0)
		{
			return;
		}
		float starModeEndTime = StarModeEndTime;
		if (starModeEndTime > 0f && starModeEndTime <= Time.time)
		{
			StarModeEndTime = 0f;
			_displayedCharge = int.MinValue;
		}
		_meteorBuffRecheckTimer -= Time.deltaTime;
		if (_meteorBuffRecheckTimer <= 0f)
		{
			_meteorBuffRecheckTimer = ((_hasMeteorShowerBuff || starModeEndTime > Time.time) ? 0.5f : 2f);
			_hasMeteorShowerBuff = UltimateStarGatlingCombat.HasMeteorShowerBuff();
		}
		if (_hasMeteorShowerBuff)
		{
			((Plant)plant).thePlantAttackInterval = 0.5f;
			MeteorShowerTimer += Time.deltaTime;
			if (MeteorShowerTimer >= 10f)
			{
				MeteorShowerTimer = 0f;
				UltimateStarGatlingCombat.TriggerSuperShootTimer(plant);
			}
		}
		else
		{
			MeteorShowerTimer = 0f;
		}
		bool flag = _chargeTextMode == ChargeTextDisplayMode.Fallback && (UnityEngine.Object)(object)_chargeText != null;
		if (!flag && _chargeTextMode != ChargeTextDisplayMode.PlantText)
		{
			_chargeTextRetryTimer -= Time.deltaTime;
			if (_chargeTextRetryTimer <= 0f)
			{
				_chargeTextRetryTimer = 0.5f;
				TryInitializeChargeText();
			}
		}
		else if (!flag && starModeEndTime <= 0f && !_hasMeteorShowerBuff)
		{
			return;
		}
		RefreshChargeDisplayIfNeeded();
	}

	internal bool TryActivateStarMode()
	{
		if (IsStarModeActive)
		{
			return false;
		}
		if (Charge < 30f)
		{
			return false;
		}
		Charge -= 30f;
		StarModeEndTime = Time.time + 20f;
		RefreshChargeDisplayIfNeeded(force: true);
		return true;
	}

	internal bool TryTriggerSupernova()
	{
		if (!IsStarModeActive)
		{
			return false;
		}
		if (Charge < 2000f)
		{
			return false;
		}
		SuperSnowGatling plant = Plant;
		if ((UnityEngine.Object)(object)plant == null || ((Plant)plant).dying || ((Plant)plant).isCrashed)
		{
			return false;
		}
		Charge -= 2000f;
		UltimateStarGatlingSupernova.TriggerBurst((Plant)(object)plant, this);
		RefreshChargeDisplayIfNeeded(force: true);
		return true;
	}

	internal void AddCharge(float amount)
	{
		if (!(amount <= 0f) && !IsStarModeActive)
		{
			Charge += amount;
			RefreshChargeDisplayIfNeeded(force: true);
		}
	}

	private void TryInitializeChargeText()
	{
		if (_chargeTextMode == ChargeTextDisplayMode.PlantText || !HolyStarGatling.ShowChargeTextEnabled)
		{
			return;
		}
		SuperSnowGatling plant = Plant;
		if ((UnityEngine.Object)(object)plant == null)
		{
			return;
		}
		if ((UnityEngine.Object)(object)_chargeText == null && (UnityEngine.Object)(object)_chargeTextShadow == null)
		{
			TextMeshPro val = ChargeTextBinder.Create((Plant)(object)plant, ChargeTextColor);
			if ((UnityEngine.Object)(object)val != null)
			{
				DestroyFallbackChargeText();
				_fallbackTextObject = ((Component)(object)val).gameObject;
				_chargeText = val;
				_chargeTextMode = ChargeTextDisplayMode.Fallback;
				return;
			}
		}
		Transform transform = ResolveTextHead((Plant)(object)plant);
		if (transform == null || !IsPlantTextSystemReady(transform))
		{
			return;
		}
		try
		{
			DestroyFallbackChargeText();
			if ((UnityEngine.Object)(object)_chargeText == null)
			{
				_chargeText = TrySetPlantText("UltimateStarGatlingCharge", ChargeTextColor, ChargeTextOffset, transform, "充能:0", 20);
				ApplyChargeTextStyle(_chargeText);
			}
			if ((UnityEngine.Object)(object)_chargeTextShadow == null)
			{
				_chargeTextShadow = TrySetPlantText("UltimateStarGatlingChargeShadow", Color.black, ChargeTextShadowOffset, transform, "充能:0", 19);
				ApplyChargeTextStyle(_chargeTextShadow);
			}
			if ((UnityEngine.Object)(object)_chargeText != null && (UnityEngine.Object)(object)_chargeTextShadow != null)
			{
				_chargeTextMode = ChargeTextDisplayMode.PlantText;
			}
		}
		catch
		{
		}
	}

	private static bool IsPlantTextSystemReady(Transform textHead)
	{
		try
		{
			if (textHead.childCount <= 0)
			{
				return false;
			}
			textHead.GetChild(0);
			return true;
		}
		catch
		{
			return false;
		}
	}

	private void DestroyFallbackChargeText()
	{
		if (!(_fallbackTextObject == null))
		{
			try
			{
				UnityEngine.Object.Destroy(_fallbackTextObject);
			}
			catch
			{
			}
			_fallbackTextObject = null;
			if (_chargeTextMode == ChargeTextDisplayMode.Fallback)
			{
				_chargeText = null;
			}
		}
	}

	private static Transform ResolveTextHead(Plant plant)
	{
		Transform transform = null;
		try
		{
			if (!_reflectionInitialized)
			{
				_reflectionInitialized = true;
				_cachedHealthSliderProperty = ((object)plant).GetType().GetProperty("healthSlider");
			}
			PropertyInfo cachedHealthSliderProperty = _cachedHealthSliderProperty;
			if (cachedHealthSliderProperty != null)
			{
				object value = cachedHealthSliderProperty.GetValue(plant);
				if (value != null)
				{
					if (_cachedTextHeadProperty == null)
					{
						_cachedTextHeadProperty = value.GetType().GetProperty("textHead");
					}
					PropertyInfo cachedTextHeadProperty = _cachedTextHeadProperty;
					if (cachedTextHeadProperty != null)
					{
						transform = cachedTextHeadProperty.GetValue(value) as Transform;
					}
				}
			}
		}
		catch
		{
		}
		if (transform != null)
		{
			return transform;
		}
		try
		{
			Transform transform2 = ((Component)(object)plant).transform.Find("textHead");
			if (transform2 != null)
			{
				return transform2;
			}
			return ((Component)(object)plant).transform.Find("TextHead");
		}
		catch
		{
			return null;
		}
	}

	private static void ApplyChargeTextStyle(TextMeshPro text)
	{
		if ((UnityEngine.Object)(object)text == null)
		{
			return;
		}
		try
		{
			((TMP_Text)text).fontSize = 3.5f;
			((TMP_Text)text).enableWordWrapping = false;
			((Graphic)(object)text).raycastTarget = false;
		}
		catch
		{
		}
	}

	private void RefreshChargeDisplayIfNeeded(bool force = false)
	{
		bool isStarModeActive = IsStarModeActive;
		int num = Mathf.FloorToInt(Charge);
		if (force || isStarModeActive != _displayedStarMode || num != _displayedCharge)
		{
			_displayedStarMode = isStarModeActive;
			_displayedCharge = num;
			RefreshChargeDisplay();
		}
	}

	private void RefreshChargeDisplay()
	{
		if (_chargeTextMode != ChargeTextDisplayMode.PlantText)
		{
			TryInitializeChargeText();
		}
		if (_chargeTextMode != ChargeTextDisplayMode.PlantText && (UnityEngine.Object)(object)_chargeText == null)
		{
			EnsureRuntimeFallbackChargeText();
			if ((UnityEngine.Object)(object)_chargeText != null)
			{
				_chargeTextMode = ChargeTextDisplayMode.Fallback;
			}
		}
		if ((UnityEngine.Object)(object)_chargeText == null && (UnityEngine.Object)(object)_chargeTextShadow == null)
		{
			return;
		}
		string text = BuildChargeLabel();
		try
		{
			if ((UnityEngine.Object)(object)_chargeText != null)
			{
				((TMP_Text)_chargeText).text = text;
			}
			if ((UnityEngine.Object)(object)_chargeTextShadow != null)
			{
				((TMP_Text)_chargeTextShadow).text = text;
			}
		}
		catch
		{
		}
	}

	internal string BuildChargeLabel()
	{
		if (IsStarModeActive)
		{
			return "星澜:" + Mathf.FloorToInt(Charge) + "/" + Mathf.FloorToInt(2000f);
		}
		return "充能:" + Mathf.FloorToInt(Charge);
	}

	private void EnsureRuntimeFallbackChargeText()
	{
		if (HolyStarGatling.ShowChargeTextEnabled && !((UnityEngine.Object)(object)_chargeText != null) && _chargeTextMode != ChargeTextDisplayMode.PlantText)
		{
			TextMeshPro val = ChargeTextBinder.Create((Plant)(object)Plant, ChargeTextColor);
			if (!((UnityEngine.Object)(object)val == null))
			{
				_fallbackTextObject = ((Component)(object)val).gameObject;
				_chargeText = val;
			}
		}
	}

	private Mouse GetMouseCached()
	{
		_mouseRefreshTimer -= Time.deltaTime;
		if (((UnityEngine.Object)(object)_cachedMouse == null || !(UnityEngine.Object)(object)_cachedMouse) && _mouseRefreshTimer <= 0f)
		{
			_cachedMouse = UnityEngine.Object.FindObjectOfType<Mouse>();
			_mouseRefreshTimer = 2f;
		}
		return _cachedMouse;
	}

	private void OnMouseDown()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Invalid comparison between Unknown and I4
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Invalid comparison between Unknown and I4
		try
		{
			Mouse mouseCached = GetMouseCached();
			if ((UnityEngine.Object)(object)mouseCached != null && ((UnityEngine.Object)(object)mouseCached.theCardOnMouse != null || mouseCached.theItemOnMouse != null || (int)mouseCached.thePlantTypeOnMouse >= 0 || (UnityEngine.Object)(object)mouseCached.thePlantOnGlove != null || (UnityEngine.Object)(object)mouseCached.theGardenPlantOnGlove != null || (UnityEngine.Object)(object)mouseCached.cannonPlant != null))
			{
				return;
			}
			SuperSnowGatling plant = Plant;
			if (!((UnityEngine.Object)(object)plant == null) && !((Plant)plant).dying && !((Plant)plant).isCrashed && (int)((Plant)plant).thePlantType == 5166)
			{
				if (IsStarModeActive)
				{
					TryTriggerSupernova();
				}
				else
				{
					TryActivateStarMode();
				}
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
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[UltimateStarGatling] 点击异常：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}

	[HideFromIl2Cpp]
	private TextMeshPro TrySetPlantText(string name, Color color, Vector2 offset, Transform anchor, string text, int order)
	{
		if (anchor == null)
		{
			return null;
		}
		try
		{
			Transform transform = anchor.Find(name);
			TextMeshPro val;
			if (transform != null)
			{
				val = transform.GetComponent<TextMeshPro>();
				if ((UnityEngine.Object)(object)val == null)
				{
					return null;
				}
			}
			else
			{
				GameObject gameObject = new GameObject(name);
				gameObject.transform.SetParent(anchor, worldPositionStays: false);
				val = gameObject.AddComponent<TextMeshPro>();
				((TMP_Text)val).alignment = (TextAlignmentOptions)514;
				((TMP_Text)val).fontSize = 3.5f;
			}
			((TMP_Text)val).text = text;
			((Graphic)(object)val).color = color;
			val.sortingOrder = order;
			val.transform.localPosition = new Vector3(offset.x, offset.y, val.transform.localPosition.z);
			return val;
		}
		catch
		{
			return null;
		}
	}
}
