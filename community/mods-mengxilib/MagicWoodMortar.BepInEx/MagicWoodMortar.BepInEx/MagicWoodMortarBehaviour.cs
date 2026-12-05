using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using Il2CppInterop.Runtime.Injection;
using Il2CppTMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MagicWoodMortar.BepInEx;

public class MagicWoodMortarBehaviour : MonoBehaviour
{
	private enum ManaTextDisplayMode
	{
		None,
		PlantText,
		Fallback
	}

	private static readonly string[] ShootTransformNames = new string[5] { "Shoot", "shoot", "FirePos", "firepos", "mortar_shoot" };

	private static readonly string[] Shoot2TransformNames = new string[4] { "Shoot2", "shoot2", "FirePos2", "firepos2" };

	private static readonly Color ManaTextColor = new Color(0.35f, 0.62f, 1f, 1f);

	private static readonly Color ManaTextShadowColor = new Color(0.08f, 0.22f, 0.55f, 1f);

	private static readonly Vector2 ManaTextOffset = new Vector2(1.08f, -0.92f);

	private static readonly Vector2 ManaTextShadowOffset = new Vector2(1.1f, -0.94f);

	private const float ManaTextFontSize = 2.8f;

	private const float ManaTextFallbackFontSize = 5f;

	private const float ManaTextFallbackLocalX = 1.08f;

	private const float ManaTextFallbackLocalY = 0.22f;

	private const float ManaTextRetryInterval = 0.5f;

	private const float ClickHitRadius = 1.35f;

	private const float AnimRetryInterval = 0.5f;

	private const float LaserSuperSkillHoldNormalizedTime = 0.25f;

	private const float LaserSuperSkillLoopThreshold = 0.92f;

	private static readonly int ShootTriggerId = Animator.StringToHash("shoot");

	private static readonly int ShootStateHash = Animator.StringToHash("shoot");

	private static readonly int IdleStateHash = Animator.StringToHash("idle");

	private static readonly int SuperSkillTriggerId = Animator.StringToHash("superskill");

	private static readonly int SuperSkillStateHash = Animator.StringToHash("superskill");

	private static bool _reflectionInitialized;

	private static PropertyInfo? _cachedHealthSliderProperty;

	private static PropertyInfo? _cachedTextHeadProperty;

	private readonly List<float> _sicknessExpireTimes = new List<float>();

	private int _mana;

	private float _manaTextRetryTimer;

	private TextMeshPro? _manaText;

	private TextMeshPro? _manaTextShadow;

	private GameObject? _fallbackTextObject;

	private ManaTextDisplayMode _manaTextMode;

	private string? _lastDisplayedManaText;

	private Transform? _shoot2;

	private MagicWoodMortarLaserController? _laserController;

	private Animator? _anim;

	private MagicWoodMortarAnimBridge? _animBridge;

	private float _animRetryTimer;

	public CabbageCannon plant => gameObject.GetComponent<CabbageCannon>();

	public int Mana => _mana;

	public int SicknessStacks => _sicknessExpireTimes.Count;

	public bool IsLaserActive
	{
		get
		{
			if (_laserController != null)
			{
				return _laserController.IsActive;
			}
			return false;
		}
	}

	public Transform? Shoot2Transform => _shoot2;

	public MagicWoodMortarBehaviour()
		: base(ClassInjector.DerivedConstructorPointer<MagicWoodMortarBehaviour>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public MagicWoodMortarBehaviour(IntPtr pointer)
		: base(pointer)
	{
	}

	public int GetLaserDamagePerTick()
	{
		return Mathf.Max(0, 20 - SicknessStacks * 10);
	}

	private void Awake()
	{
		_mana = 120;
		TryAssignShoot();
		TryAssignShoot2();
		EnsureFlightTime();
		EnsureZombieLayer();
		RefreshAttackDamage();
		_laserController = gameObject.GetComponent<MagicWoodMortarLaserController>();
		if (_laserController == null)
		{
			_laserController = gameObject.AddComponent<MagicWoodMortarLaserController>();
		}
		_laserController.Initialize(this);
	}

	private void Start()
	{
		TryInitializeManaText();
		RefreshManaDisplay(force: true);
		ResolveVisualAndAnimator();
		WireAnimBridge();
	}

	private void OnDestroy()
	{
		DestroyFallbackManaText();
	}

	private void Update()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		CabbageCannon val = plant;
		if ((UnityEngine.Object)(object)val == null || (int)((Plant)val).thePlantType != 5186 || ((Plant)val).thePlantHealth <= 0 || (int)GameAPP.theGameStatus != 0)
		{
			return;
		}
		if (_manaTextMode != ManaTextDisplayMode.PlantText)
		{
			_manaTextRetryTimer -= Time.deltaTime;
			if (_manaTextRetryTimer <= 0f)
			{
				_manaTextRetryTimer = 0.5f;
				TryInitializeManaText();
			}
		}
		if (_manaTextMode != ManaTextDisplayMode.PlantText && (UnityEngine.Object)(object)_manaText == null)
		{
			EnsureRuntimeFallbackManaText();
		}
		RefreshManaDisplay(force: false);
		ExpireSickness();
		RefreshAttackDamage();
		TryHandleRightClick();
		if (IsLaserActive)
		{
			MaintainSuperSkillAnimation();
		}
		if (_anim == null)
		{
			_animRetryTimer -= Time.deltaTime;
			if (_animRetryTimer <= 0f)
			{
				_animRetryTimer = 0.5f;
				ResolveVisualAndAnimator();
				WireAnimBridge();
			}
		}
	}

	public void OnAnimShoot()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		CabbageCannon val = plant;
		if (!((UnityEngine.Object)(object)val == null) && (int)((Plant)val).thePlantType == 5186 && ((Plant)val).thePlantHealth > 0)
		{
			MagicWoodMortarPatches.TryFireMortarOnAnimShoot(val);
		}
	}

	public void TryStartLaser()
	{
		if (_mana > 0 && !IsLaserActive)
		{
			if (_shoot2 == null)
			{
				TryAssignShoot2();
			}
			if (_shoot2 == null)
			{
				Core.PluginLogger?.LogWarning("[MagicWoodMortar] Shoot2 为空，无法发射激光");
				return;
			}
			PlaySuperSkillAnimation();
			_laserController?.BeginLaser();
		}
	}

	public bool TryConsumeMana(int amount)
	{
		if (amount <= 0 || _mana < amount)
		{
			return false;
		}
		_mana -= amount;
		RefreshManaDisplay(force: true);
		return true;
	}

	public void AddMana(int amount)
	{
		if (amount <= 0)
		{
			return;
		}
		int mana = _mana;
		_mana = Mathf.Min(120, _mana + amount);
		if (_mana != mana)
		{
			RefreshManaDisplay(force: true);
			CabbageCannon val = plant;
			if (val != null)
			{
				((Plant)val).UpdateText();
			}
		}
	}

	public void AddMagicSickness()
	{
		_sicknessExpireTimes.Add(Time.time + 5f);
		RefreshAttackDamage();
		RefreshManaDisplay(force: true);
		CabbageCannon val = plant;
		if (val != null)
		{
			((Plant)val).UpdateText();
		}
	}

	public void PlaySuperSkillAnimation()
	{
		try
		{
			ResolveVisualAndAnimator();
			if (!(_anim == null) && _anim.enabled && !(_anim.runtimeAnimatorController == null))
			{
				_anim.ResetTrigger(ShootTriggerId);
				_anim.ResetTrigger(SuperSkillTriggerId);
				_anim.SetTrigger(SuperSkillTriggerId);
				_anim.Play(SuperSkillStateHash, 0, 0f);
			}
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLogger = Core.PluginLogger;
			if (pluginLogger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(32, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[MagicWoodMortar] superskill 动画：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}

	public void MaintainSuperSkillAnimation()
	{
		if (!IsLaserActive)
		{
			return;
		}
		try
		{
			ResolveVisualAndAnimator();
			if (!(_anim == null) && _anim.enabled && !(_anim.runtimeAnimatorController == null))
			{
				_anim.ResetTrigger(ShootTriggerId);
				AnimatorStateInfo currentAnimatorStateInfo = _anim.GetCurrentAnimatorStateInfo(0);
				if (currentAnimatorStateInfo.shortNameHash == ShootStateHash || currentAnimatorStateInfo.shortNameHash == IdleStateHash || currentAnimatorStateInfo.shortNameHash != SuperSkillStateHash)
				{
					_anim.Play(SuperSkillStateHash, 0, 0.25f);
				}
				else if (!currentAnimatorStateInfo.loop && currentAnimatorStateInfo.normalizedTime >= 0.92f)
				{
					_anim.Play(SuperSkillStateHash, 0, 0.25f);
				}
			}
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLogger = Core.PluginLogger;
			if (pluginLogger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(32, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[MagicWoodMortar] 维持 superskill：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}

	public void NotifyLaserEnded()
	{
		try
		{
			ResolveVisualAndAnimator();
			if (!(_anim == null) && _anim.enabled)
			{
				_anim.ResetTrigger(SuperSkillTriggerId);
				_anim.ResetTrigger(ShootTriggerId);
			}
		}
		catch
		{
		}
	}

	private void ResolveVisualAndAnimator()
	{
		CabbageCannon val = plant;
		if (!((UnityEngine.Object)(object)val == null))
		{
			if (_anim == null && ((Entity)val).anim != null && ((Entity)val).anim.enabled && ((Entity)val).anim.runtimeAnimatorController != null)
			{
				_anim = ((Entity)val).anim;
			}
			if (_anim == null)
			{
				_anim = FindAnimatorUnderPlant(transform, (Plant)(object)val);
			}
		}
	}

	private void WireAnimBridge()
	{
		if (_anim == null || _animBridge != null)
		{
			return;
		}
		try
		{
			MagicWoodMortarAnimBridge magicWoodMortarAnimBridge = _anim.gameObject.GetComponent<MagicWoodMortarAnimBridge>();
			if (magicWoodMortarAnimBridge == null)
			{
				magicWoodMortarAnimBridge = _anim.gameObject.AddComponent<MagicWoodMortarAnimBridge>();
			}
			magicWoodMortarAnimBridge.Bind(this);
			_animBridge = magicWoodMortarAnimBridge;
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLogger = Core.PluginLogger;
			if (pluginLogger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(29, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[MagicWoodMortar] AnimBridge：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}

	private static Animator? FindAnimatorUnderPlant(Transform node, Plant owner)
	{
		if (node == null)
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

	private void TryHandleRightClick()
	{
		if (Input.GetMouseButtonDown(1) && IsHitThis())
		{
			AddMana(20);
			AddMagicSickness();
		}
	}

	private void ExpireSickness()
	{
		if (_sicknessExpireTimes.Count == 0)
		{
			return;
		}
		float now = Time.time;
		if (_sicknessExpireTimes.RemoveAll((float expireTime) => expireTime <= now) > 0)
		{
			RefreshAttackDamage();
			RefreshManaDisplay(force: true);
			CabbageCannon val = plant;
			if (val != null)
			{
				((Plant)val).UpdateText();
			}
		}
	}

	private void EnsureFlightTime()
	{
		CabbageCannon val = plant;
		if ((UnityEngine.Object)(object)val != null && ((Thrower)val).flightTime <= 0f)
		{
			((Thrower)val).flightTime = 1.275f;
		}
	}

	private void EnsureZombieLayer()
	{
		CabbageCannon val = plant;
		if ((UnityEngine.Object)(object)val == null)
		{
			return;
		}
		try
		{
			if (((Entity)val).zombieLayer.m_Mask == 0)
			{
				((Entity)val).zombieLayer = LayerMask.GetMask("Zombie");
			}
		}
		catch
		{
			try
			{
				((Entity)val).zombieLayer = LayerMask.GetMask("Zombie");
			}
			catch
			{
			}
		}
	}

	private void RefreshAttackDamage()
	{
		CabbageCannon val = plant;
		if (!((UnityEngine.Object)(object)val == null))
		{
			int num = Mathf.Max(0, 80 - SicknessStacks * 10);
			if (((Plant)val).attackDamage != num)
			{
				((Plant)val).attackDamage = num;
			}
		}
	}

	private void RefreshManaDisplay(bool force)
	{
		ApplyManaTextStyle();
		string text = $"{_mana}/{120}";
		if (force || !(text == _lastDisplayedManaText))
		{
			_lastDisplayedManaText = text;
			if ((UnityEngine.Object)(object)_manaText != null)
			{
				((TMP_Text)_manaText).text = text;
			}
			if ((UnityEngine.Object)(object)_manaTextShadow != null)
			{
				((TMP_Text)_manaTextShadow).text = text;
			}
		}
	}

	private void TryInitializeManaText()
	{
		if (_manaTextMode == ManaTextDisplayMode.PlantText)
		{
			return;
		}
		CabbageCannon val = plant;
		if ((UnityEngine.Object)(object)val == null)
		{
			return;
		}
		Transform transform = ResolveTextHead((Plant)(object)val);
		if (transform == null || !IsPlantTextSystemReady(transform))
		{
			return;
		}
		try
		{
			DestroyFallbackManaText();
			if ((UnityEngine.Object)(object)_manaText == null)
			{
				_manaText = TrySetPlantText("MagicWoodMortarMana", ManaTextColor, ManaTextOffset, transform, $"{_mana}/{120}", 20);
				ApplyManaTextStyle(_manaText, 2.8f, ManaTextColor);
			}
			if ((UnityEngine.Object)(object)_manaTextShadow == null)
			{
				_manaTextShadow = TrySetPlantText("MagicWoodMortarManaShadow", ManaTextShadowColor, ManaTextShadowOffset, transform, $"{_mana}/{120}", 19);
				ApplyManaTextStyle(_manaTextShadow, 2.8f, ManaTextShadowColor);
			}
			if ((UnityEngine.Object)(object)_manaText != null && (UnityEngine.Object)(object)_manaTextShadow != null)
			{
				_manaTextMode = ManaTextDisplayMode.PlantText;
				_lastDisplayedManaText = null;
			}
		}
		catch
		{
		}
	}

	private void EnsureRuntimeFallbackManaText()
	{
		if ((UnityEngine.Object)(object)_manaText != null || _manaTextMode == ManaTextDisplayMode.PlantText)
		{
			return;
		}
		try
		{
			GameObject gameObject = new GameObject("MagicWoodMortarManaText");
			gameObject.transform.SetParent(transform, worldPositionStays: false);
			gameObject.transform.localPosition = new Vector3(1.08f, 0.22f, 0f);
			gameObject.transform.localScale = Vector3.one;
			TextMeshPro val = gameObject.AddComponent<TextMeshPro>();
			((TMP_Text)val).font = GameAPP.font;
			((TMP_Text)val).fontSize = 5f;
			((TMP_Text)val).alignment = (TextAlignmentOptions)514;
			((Graphic)(object)val).color = ManaTextColor;
			((TMP_Text)val).outlineWidth = 0.15f;
			((TMP_Text)val).outlineColor = ManaTextShadowColor;
			((Graphic)(object)val).raycastTarget = false;
			((TMP_Text)val).enableWordWrapping = false;
			MeshRenderer component = ((Component)(object)val).GetComponent<MeshRenderer>();
			if (component != null)
			{
				component.sortingLayerName = "particle11";
				component.sortingOrder = 10000;
			}
			_fallbackTextObject = gameObject;
			_manaText = val;
			_manaTextMode = ManaTextDisplayMode.Fallback;
			_lastDisplayedManaText = null;
		}
		catch
		{
		}
	}

	private void DestroyFallbackManaText()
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
			if (_manaTextMode == ManaTextDisplayMode.Fallback)
			{
				_manaText = null;
				_manaTextMode = ManaTextDisplayMode.None;
			}
		}
	}

	private static Transform? ResolveTextHead(Plant plant)
	{
		try
		{
			if (!_reflectionInitialized)
			{
				_reflectionInitialized = true;
				_cachedHealthSliderProperty = ((object)plant).GetType().GetProperty("healthSlider");
			}
			if (_cachedHealthSliderProperty != null)
			{
				object value = _cachedHealthSliderProperty.GetValue(plant);
				if (value != null)
				{
					if ((object)_cachedTextHeadProperty == null)
					{
						_cachedTextHeadProperty = value.GetType().GetProperty("textHead");
					}
					if (_cachedTextHeadProperty != null)
					{
						return _cachedTextHeadProperty.GetValue(value) as Transform;
					}
				}
			}
		}
		catch
		{
		}
		try
		{
			return ((Component)(object)plant).transform.Find("textHead") ?? ((Component)(object)plant).transform.Find("TextHead");
		}
		catch
		{
			return null;
		}
	}

	private static bool IsPlantTextSystemReady(Transform textHead)
	{
		try
		{
			return textHead.childCount > 0;
		}
		catch
		{
			return false;
		}
	}

	private static void ApplyManaTextStyle(TextMeshPro? text, float fontSize, Color color)
	{
		if ((UnityEngine.Object)(object)text == null)
		{
			return;
		}
		try
		{
			((TMP_Text)text).fontSize = fontSize;
			((Graphic)(object)text).color = color;
			((TMP_Text)text).enableWordWrapping = false;
			((Graphic)(object)text).raycastTarget = false;
		}
		catch
		{
		}
	}

	private void ApplyManaTextStyle()
	{
		if (_manaTextMode == ManaTextDisplayMode.Fallback)
		{
			if ((UnityEngine.Object)(object)_manaText != null)
			{
				ApplyManaTextStyle(_manaText, 5f, ManaTextColor);
				_manaText.transform.localPosition = new Vector3(1.08f, 0.22f, _manaText.transform.localPosition.z);
			}
			return;
		}
		if ((UnityEngine.Object)(object)_manaText != null)
		{
			ApplyManaTextStyle(_manaText, 2.8f, ManaTextColor);
			_manaText.transform.localPosition = new Vector3(ManaTextOffset.x, ManaTextOffset.y, _manaText.transform.localPosition.z);
		}
		if ((UnityEngine.Object)(object)_manaTextShadow != null)
		{
			ApplyManaTextStyle(_manaTextShadow, 2.8f, ManaTextShadowColor);
			_manaTextShadow.transform.localPosition = new Vector3(ManaTextShadowOffset.x, ManaTextShadowOffset.y, _manaTextShadow.transform.localPosition.z);
		}
	}

	private TextMeshPro? TrySetPlantText(string name, Color color, Vector2 offset, Transform anchor, string text, int order)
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
				((TMP_Text)val).fontSize = 2.8f;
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

	private void TryAssignShoot()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		try
		{
			CabbageCannon val = plant;
			if (!((UnityEngine.Object)(object)val == null) && (int)((Plant)val).thePlantType == 5186 && !(((Plant)val).shoot != null))
			{
				Transform transform = FindChildRecursive(base.transform, ShootTransformNames);
				if (transform != null)
				{
					((Plant)val).shoot = transform;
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
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[MagicWoodMortar] 发射点 Shoot：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}

	private void TryAssignShoot2()
	{
		try
		{
			_shoot2 = FindChildRecursive(transform, Shoot2TransformNames);
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLogger = Core.PluginLogger;
			if (pluginLogger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(29, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[MagicWoodMortar] 发射点 Shoot2：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}

	private static Transform? FindChildRecursive(Transform root, string[] names)
	{
		for (int i = 0; i < root.childCount; i++)
		{
			Transform child = root.GetChild(i);
			if (child == null)
			{
				continue;
			}
			foreach (string b in names)
			{
				if (string.Equals(child.name, b, StringComparison.OrdinalIgnoreCase))
				{
					return child;
				}
			}
			Transform transform = FindChildRecursive(child, names);
			if (transform != null)
			{
				return transform;
			}
		}
		return null;
	}

	public bool IsHitThis()
	{
		if ((UnityEngine.Object)(object)plant == null || Camera.main == null)
		{
			return false;
		}
		Vector3 vector = Camera.main.ScreenToWorldPoint(Input.mousePosition);
		vector.z = 0f;
		if (IsWithinClickRadius(vector))
		{
			return true;
		}
		RaycastHit2D[] array = Physics2D.RaycastAll(vector, Vector2.zero, 0f);
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].collider != null && IsPlantCollider(array[i].collider))
			{
				return true;
			}
		}
		Collider2D collider2D = Physics2D.OverlapCircle(vector, 0.4725f);
		if (collider2D != null)
		{
			return IsPlantCollider(collider2D);
		}
		return false;
	}

	private bool IsWithinClickRadius(Vector3 mouseWorld)
	{
		try
		{
			CabbageCannon val = plant;
			Vector3 vector = ((((Entity)val).axis != null) ? ((Entity)val).axis.position : ((Component)(object)val).transform.position);
			return Vector2.Distance(new Vector2(mouseWorld.x, mouseWorld.y), new Vector2(vector.x, vector.y)) <= 1.35f;
		}
		catch
		{
			return false;
		}
	}

	private bool IsPlantCollider(Collider2D collider)
	{
		if (collider == null)
		{
			return false;
		}
		if (collider.gameObject == ((Component)(object)plant).gameObject)
		{
			return true;
		}
		return (UnityEngine.Object)(object)(collider.GetComponent<Plant>() ?? collider.GetComponentInParent<Plant>()) == (UnityEngine.Object)(object)plant;
	}
}
