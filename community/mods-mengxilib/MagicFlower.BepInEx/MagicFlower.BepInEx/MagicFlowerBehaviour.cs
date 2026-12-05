using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.Injection;
using Il2CppTMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MagicFlower.BepInEx;

public class MagicFlowerBehaviour : MonoBehaviour
{
	private enum ManaTextDisplayMode
	{
		None,
		PlantText,
		Fallback
	}

	private static readonly string[] ShootTransformNames = new string[6] { "Shoot", "shoot", "FirePos", "firepos", "Cabbagepult_cabbage _2", "mortar_shoot" };

	private static readonly Color ManaTextColor = new Color(0.35f, 0.62f, 1f, 1f);

	private static readonly Color ManaTextShadowColor = new Color(0.08f, 0.22f, 0.55f, 1f);

	private static readonly Vector2 ManaTextOffset = new Vector2(1.08f, -0.92f);

	private static readonly Vector2 ManaTextShadowOffset = new Vector2(1.1f, -0.94f);

	private const float ManaTextFontSize = 2.8f;

	private const float ManaTextFallbackFontSize = 5f;

	private const float ManaTextFallbackLocalX = 1.08f;

	private const float ManaTextFallbackLocalY = 0.22f;

	private const float ManaTextRetryInterval = 0.5f;

	private static bool _reflectionInitialized;

	private static PropertyInfo? _cachedHealthSliderProperty;

	private static PropertyInfo? _cachedTextHeadProperty;

	private readonly List<float> _sicknessExpireTimes = new List<float>();

	private int _mana;

	private float _manaRegenTimer;

	private float _manaTextRetryTimer;

	private TextMeshPro? _manaText;

	private TextMeshPro? _manaTextShadow;

	private GameObject? _fallbackTextObject;

	private ManaTextDisplayMode _manaTextMode;

	private string? _lastDisplayedManaText;

	public CabbageCannon plant => gameObject.GetComponent<CabbageCannon>();

	public int Mana => _mana;

	public int SicknessStacks => _sicknessExpireTimes.Count;

	public MagicFlowerBehaviour()
		: base(ClassInjector.DerivedConstructorPointer<MagicFlowerBehaviour>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public MagicFlowerBehaviour(IntPtr pointer)
		: base(pointer)
	{
	}

	private void Awake()
	{
		_mana = 40;
		TryAssignShoot();
		EnsureFlightTime();
		RefreshAttackDamage();
	}

	private void Start()
	{
		TryInitializeManaText();
		RefreshManaDisplay(force: true);
	}

	private void OnDestroy()
	{
		DestroyFallbackManaText();
	}

	private void Update()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		CabbageCannon val = plant;
		if ((UnityEngine.Object)(object)val == null || (int)((Plant)val).thePlantType != 5185 || ((Plant)val).thePlantHealth <= 0)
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
		_manaRegenTimer += Time.deltaTime;
		if (_manaRegenTimer >= 1.5f)
		{
			_manaRegenTimer -= 1.5f;
			AddMana(1);
		}
		ExpireSickness();
		RefreshAttackDamage();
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
		_mana = Mathf.Min(40, _mana + amount);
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

	private void RefreshManaDisplay(bool force)
	{
		ApplyManaTextStyle();
		string text = $"{_mana}/{40}";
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
				_manaText = TrySetPlantText("MagicFlowerMana", ManaTextColor, ManaTextOffset, transform, $"{_mana}/{40}", 20);
				ApplyManaTextStyle(_manaText, 2.8f, ManaTextColor);
			}
			if ((UnityEngine.Object)(object)_manaTextShadow == null)
			{
				_manaTextShadow = TrySetPlantText("MagicFlowerManaShadow", ManaTextShadowColor, ManaTextShadowOffset, transform, $"{_mana}/{40}", 19);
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
			GameObject gameObject = new GameObject("MagicFlowerManaText");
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

	private static Transform ResolveTextHead(Plant plant)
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
					if (_cachedTextHeadProperty == null)
					{
						_cachedTextHeadProperty = value.GetType().GetProperty("textHead");
					}
					if (_cachedTextHeadProperty != null)
					{
						Transform transform = _cachedTextHeadProperty.GetValue(value) as Transform;
						if (transform != null)
						{
							return transform;
						}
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

	private static void ApplyManaTextStyle(TextMeshPro text, float fontSize, Color color)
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

	private void RefreshAttackDamage()
	{
		CabbageCannon val = plant;
		if (!((UnityEngine.Object)(object)val == null))
		{
			int num = Mathf.Max(0, 150 - SicknessStacks * 10);
			if (((Plant)val).attackDamage != num)
			{
				((Plant)val).attackDamage = num;
			}
		}
	}

	private void TryAssignShoot()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		try
		{
			CabbageCannon val = plant;
			if ((UnityEngine.Object)(object)val == null || (int)((Plant)val).thePlantType != 5185 || ((Plant)val).shoot != null)
			{
				return;
			}
			string[] shootTransformNames = ShootTransformNames;
			foreach (string n in shootTransformNames)
			{
				Transform transform = base.transform.FindChild(n);
				if (transform != null)
				{
					((Plant)val).shoot = transform;
					return;
				}
			}
			Transform transform2 = FindChildRecursive(base.transform, ShootTransformNames);
			if (transform2 != null)
			{
				((Plant)val).shoot = transform2;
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
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[MagicFlower] 发射点：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}

	private static Transform FindChildRecursive(Transform root, string[] names)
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
}
