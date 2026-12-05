using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using Il2CppCore;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppTMPro;
using UnityEngine;

namespace UltimateStarGatling.BepInEx;

public class HolyStarGatlingBehaviour : MonoBehaviour
{
	private static readonly Dictionary<IntPtr, HolyStarGatlingBehaviour> ActiveBehaviours = new Dictionary<IntPtr, HolyStarGatlingBehaviour>();

	private static readonly Color ChargeTextColor = new Color(1f, 0.95f, 0.35f, 1f);

	private SuperSnowGatling _plant;

	private bool _chargeTextBound;

	private TextMeshPro _fallbackText;

	private bool _supercharged;

	private float _physicsAcc;

	private float _appliedBrightness = 1f;

	private SpriteRenderer[] _brightnessRenderers;

	private int _revives;

	private GameObject _chargeTextObject;

	private string _chargeLabelCache;

	private int _chargeLabelValue = int.MinValue;

	private Mouse _cachedMouse;

	private float _mouseRefreshTimer;

	private float _satelliteTimer;

	private float _meteorShowerTimer;

	private float _buffRecheckTimer;

	private bool _hasMeteorShowerBuff;

	private int _displayedCharge = int.MinValue;

	private float _textRetryTimer;

	private bool _particleLayerBound;

	private int _particleLayerAttempts;

	internal float Charge;

	private float _spawnTime = -1f;

	private static int _lastClickFrame = -1;

	private static float _chargeShortLogAt = -99f;

	internal float SpawnTime => _spawnTime;

	internal float AliveSeconds
	{
		get
		{
			try
			{
				return (_spawnTime >= 0f) ? (Time.time - _spawnTime) : 0f;
			}
			catch
			{
				return 0f;
			}
		}
	}

	internal SuperSnowGatling Self
	{
		get
		{
			try
			{
				if ((UnityEngine.Object)(object)_plant == null)
				{
					_plant = gameObject.GetComponent<SuperSnowGatling>();
				}
			}
			catch
			{
			}
			return _plant;
		}
	}

	public HolyStarGatlingBehaviour()
		: base(ClassInjector.DerivedConstructorPointer<HolyStarGatlingBehaviour>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public HolyStarGatlingBehaviour(IntPtr pointer)
		: base(pointer)
	{
	}

	internal static HolyStarGatlingBehaviour TryGetBehaviour(Plant plant)
	{
		if ((UnityEngine.Object)(object)plant == null)
		{
			return null;
		}
		try
		{
			if (ActiveBehaviours.TryGetValue(((Il2CppObjectBase)(object)plant).Pointer, out var value))
			{
				return value;
			}
		}
		catch
		{
		}
		return null;
	}

	private void Register()
	{
		try
		{
			SuperSnowGatling self = Self;
			if ((UnityEngine.Object)(object)self != null)
			{
				ActiveBehaviours[((Il2CppObjectBase)(object)self).Pointer] = this;
			}
		}
		catch
		{
		}
	}

	private void Unregister()
	{
		try
		{
			SuperSnowGatling self = Self;
			if ((UnityEngine.Object)(object)self != null)
			{
				ActiveBehaviours.Remove(((Il2CppObjectBase)(object)self).Pointer);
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
			if (_spawnTime < 0f)
			{
				_spawnTime = Time.time;
			}
			SuperSnowGatling self = Self;
			if (!((UnityEngine.Object)(object)self == null))
			{
				Register();
				Transform transform = base.transform.Find("GatlingPea_head");
				if (transform == null)
				{
					transform = ((base.transform.childCount > 0) ? base.transform.GetChild(0) : null);
				}
				Transform transform2 = ((transform != null) ? transform.Find("Shoot") : base.transform.Find("Shoot"));
				if (transform2 != null)
				{
					((Plant)self).shoot = transform2;
				}
			}
		}
		catch (Exception ex)
		{
			HolyStarGatling.LogWarn("[终焉·撰星极帝机枪射手] Awake 异常：" + ex.Message);
		}
	}

	private void Start()
	{
		if (_spawnTime < 0f)
		{
			_spawnTime = Time.time;
		}
		Register();
		EnsureText();
		EnsureParticleLayer();
	}

	private void OnDestroy()
	{
		Unregister();
		ApplyBrightness(1f);
		try
		{
			if (_chargeTextObject != null)
			{
				UnityEngine.Object.Destroy(_chargeTextObject);
			}
		}
		catch
		{
		}
		_chargeTextObject = null;
	}

	private void Update()
	{
		SuperSnowGatling self = Self;
		if ((UnityEngine.Object)(object)self == null || ((Plant)self).dying || ((Plant)self).thePlantHealth <= 0)
		{
			return;
		}
		float deltaTime = Time.deltaTime;
		_satelliteTimer += deltaTime;
		if (_satelliteTimer >= 5f)
		{
			_satelliteTimer = 0f;
			HolyStarCombat.SpawnSatellite((Plant)(object)self);
		}
		_buffRecheckTimer -= deltaTime;
		if (_buffRecheckTimer <= 0f)
		{
			_buffRecheckTimer = (_hasMeteorShowerBuff ? 0.5f : 2f);
			_hasMeteorShowerBuff = HolyStarCombat.HasMeteorShowerBuff();
		}
		if (_hasMeteorShowerBuff)
		{
			_meteorShowerTimer += deltaTime;
			if (_meteorShowerTimer >= 10f)
			{
				_meteorShowerTimer = 0f;
				HolyStarCombat.TriggerSuperShoot(self);
			}
		}
		else
		{
			_meteorShowerTimer = 0f;
		}
		TickSuperCharge(self, deltaTime);
		EnsureText();
		RefreshText(force: false);
		EnsureParticleLayer();
	}

	private void EnsureParticleLayer()
	{
		if (_particleLayerBound)
		{
			return;
		}
		try
		{
			SuperSnowGatling self = Self;
			switch (ParticleLayerBinder.Ensure(((UnityEngine.Object)(object)self != null) ? ((Entity)self).anim : null))
			{
			case ParticleLayerBinder.Result.Ready:
				_particleLayerBound = true;
				HolyStarGatling.LogVerbose("[终焉·撰星极帝机枪射手] particle 层已激活（开大附属动画 Hide/HP1/HP2 生效）");
				return;
			case ParticleLayerBinder.Result.Missing:
				_particleLayerBound = true;
				HolyStarGatling.LogVerbose("[终焉·撰星极帝机枪射手] 控制器无 particle 层，跳过开大附属动画");
				return;
			}
			_particleLayerAttempts++;
			if (_particleLayerAttempts >= 600)
			{
				_particleLayerBound = true;
				HolyStarGatling.LogWarn("[终焉·撰星极帝机枪射手] particle 层激活失败：Animator 一直不可用（开大附属动画不会显示）");
			}
		}
		catch
		{
		}
	}

	internal void AddCharge(float amount)
	{
		if (!(amount <= 0f))
		{
			Charge += amount;
			RefreshText(force: true);
		}
	}

	internal void ResetAllState()
	{
		Charge = 0f;
		_satelliteTimer = 0f;
		_meteorShowerTimer = 0f;
		_buffRecheckTimer = 0f;
		_hasMeteorShowerBuff = false;
		_displayedCharge = int.MinValue;
		_supercharged = false;
		_physicsAcc = 0f;
		ApplyBrightness(1f);
		RefreshText(force: true);
	}

	internal bool TryConsumeRevive()
	{
		if (_revives >= 1)
		{
			return false;
		}
		_revives++;
		return true;
	}

	private void TickSuperCharge(SuperSnowGatling plant, float dt)
	{
		try
		{
			if (Charge < 10000f)
			{
				if (_supercharged)
				{
					ExitSuperCharge();
				}
				return;
			}
			float num = Mathf.Clamp01((Charge - 10000f) / 90000f);
			if (!_supercharged)
			{
				_supercharged = true;
				_physicsAcc = 0f;
				HolyStarGatling.LogVerbose("[终焉·撰星极帝机枪射手] 进入超充能（充能 ≥ " + 10000 + "）：亮度提升、每 0.02 秒范围打击、能量自增");
			}
			ApplyBrightness(1f + num * 3f);
			_physicsAcc += dt;
			int num2 = 0;
			while (_physicsAcc >= 0.02f && num2 < 16)
			{
				_physicsAcc -= 0.02f;
				num2++;
				HolyStarCombat.SuperChargeStrike((Plant)(object)plant);
				Charge += Charge / 2000f;
			}
			if (Charge >= 100000f)
			{
				HolyStarGatling.LogVerbose("[终焉·撰星极帝机枪射手] 充能达 " + 100000 + "：过载湮灭");
				Charge = 0f;
				ExitSuperCharge();
				Vector3 position = ((Component)(object)plant).transform.position;
				HolyStarSupernova.Begin((Plant)(object)plant, new Vector2(position.x, position.y), ((Plant)plant).thePlantRow);
				RefreshText(force: true);
			}
		}
		catch (Exception ex)
		{
			HolyStarGatling.LogWarn("[终焉·撰星极帝机枪射手] 超充能异常：" + ex.Message);
		}
	}

	private void ExitSuperCharge()
	{
		_supercharged = false;
		_physicsAcc = 0f;
		ApplyBrightness(1f);
	}

	private void ApplyBrightness(float brightness)
	{
		if (Mathf.Abs(brightness - _appliedBrightness) < 0.001f)
		{
			return;
		}
		_appliedBrightness = brightness;
		try
		{
			if (_brightnessRenderers == null)
			{
				_brightnessRenderers = GetComponentsInChildren<SpriteRenderer>(includeInactive: true);
			}
			SpriteRenderer[] brightnessRenderers = _brightnessRenderers;
			if (brightnessRenderers == null)
			{
				return;
			}
			foreach (SpriteRenderer spriteRenderer in brightnessRenderers)
			{
				if (!(spriteRenderer == null))
				{
					GameMaterial.SetBrightness(spriteRenderer, brightness);
				}
			}
		}
		catch
		{
		}
	}

	private Mouse GetMouse()
	{
		_mouseRefreshTimer -= Time.deltaTime;
		if ((UnityEngine.Object)(object)_cachedMouse == null && _mouseRefreshTimer <= 0f)
		{
			try
			{
				_cachedMouse = UnityEngine.Object.FindObjectOfType<Mouse>();
			}
			catch
			{
			}
			_mouseRefreshTimer = 2f;
		}
		return _cachedMouse;
	}

	private void OnMouseDown()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Invalid comparison between Unknown and I4
		try
		{
			Mouse mouse = GetMouse();
			if (!((UnityEngine.Object)(object)mouse != null) || (!((UnityEngine.Object)(object)mouse.theCardOnMouse != null) && !(mouse.theItemOnMouse != null) && (int)mouse.thePlantTypeOnMouse < 0 && !((UnityEngine.Object)(object)mouse.thePlantOnGlove != null) && !((UnityEngine.Object)(object)mouse.theGardenPlantOnGlove != null) && !((UnityEngine.Object)(object)mouse.cannonPlant != null)))
			{
				TryClickAction();
			}
		}
		catch (Exception ex)
		{
			HolyStarGatling.LogWarn("[终焉·撰星极帝机枪射手] 点击异常：" + ex.Message);
		}
	}

	private void LogChargeShort()
	{
		if (HolyStarGatling.VerboseRuntimeLog && !(Time.time - _chargeShortLogAt < 2f))
		{
			_chargeShortLogAt = Time.time;
			HolyStarGatling.LogInfo("[终焉·撰星极帝机枪射手] 点击命中本植物，但充能不足：" + Mathf.FloorToInt(Charge) + " < " + 1000);
		}
	}

	internal bool TryClickAction()
	{
		try
		{
			SuperSnowGatling self = Self;
			if ((UnityEngine.Object)(object)self == null || ((Plant)self).dying || ((Plant)self).isCrashed)
			{
				return false;
			}
			if (Time.frameCount == _lastClickFrame)
			{
				return false;
			}
			if (Charge < 1000f)
			{
				LogChargeShort();
				return false;
			}
			_lastClickFrame = Time.frameCount;
			Charge -= 1000f;
			HolyStarCombat.TriggerSupernova((Plant)(object)self);
			RefreshText(force: true);
			return true;
		}
		catch (Exception ex)
		{
			HolyStarGatling.LogWarn("[终焉·撰星极帝机枪射手] 超新星异常：" + ex.Message);
			return false;
		}
	}

	private void EnsureText()
	{
		if (_chargeTextBound || (UnityEngine.Object)(object)_fallbackText != null)
		{
			return;
		}
		_textRetryTimer -= Time.deltaTime;
		if (_textRetryTimer > 0f)
		{
			return;
		}
		_textRetryTimer = 0.5f;
		SuperSnowGatling self = Self;
		if ((UnityEngine.Object)(object)self == null)
		{
			return;
		}
		if (!HolyStarGatling.ShowChargeTextEnabled)
		{
			_chargeTextBound = true;
			return;
		}
		TextMeshPro val = ChargeTextBinder.Create((Plant)(object)self, ChargeTextColor);
		if (!((UnityEngine.Object)(object)val == null))
		{
			_fallbackText = val;
			_chargeTextObject = ((Component)(object)val).gameObject;
			_chargeTextBound = true;
		}
	}

	private string ChargeLabel()
	{
		int num = Mathf.FloorToInt(Charge);
		if (_chargeLabelCache == null || num != _chargeLabelValue)
		{
			_chargeLabelValue = num;
			_chargeLabelCache = "充能:" + num + "/" + 1000;
		}
		return _chargeLabelCache;
	}

	private void RefreshText(bool force)
	{
		if ((UnityEngine.Object)(object)_fallbackText == null)
		{
			EnsureText();
			if ((UnityEngine.Object)(object)_fallbackText == null)
			{
				return;
			}
		}
		int num = Mathf.FloorToInt(Charge);
		if (!force && num == _displayedCharge)
		{
			return;
		}
		_displayedCharge = num;
		try
		{
			((TMP_Text)_fallbackText).text = ChargeLabel();
		}
		catch
		{
		}
	}
}
