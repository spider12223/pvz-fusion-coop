using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;
using UnityEngine.UI;

namespace UltimateStarGatling.BepInEx;

internal sealed class StarBulletCapPanel : MonoBehaviour
{
	private sealed class Hit
	{
		internal RectTransform Rt;

		internal Action OnClick;

		internal Action<bool> OnHover;

		internal bool Hovered;
	}

	private sealed class StarTwinkle
	{
		internal RectTransform Rt;

		internal Image Img;

		internal float BaseAlpha;

		internal float Speed;

		internal float Phase;

		internal float Spin;
	}

	private sealed class Meteor
	{
		internal RectTransform Rt;

		internal Image Img;

		internal Vector2 Pos;

		internal Vector2 Dir;

		internal float Speed;
	}

	private sealed class Burst
	{
		internal RectTransform Rt;

		internal Image Img;

		internal float T;
	}

	private sealed class Portrait
	{
		internal RectTransform Rt;

		internal float X;

		internal float Phase;
	}

	internal static StarBulletCapPanel Current;

	private const float CardW = 660f;

	private const float CardH = 600f;

	private const int TwinkleStars = 44;

	private const int MeteorCount = 7;

	private const int MeterStarCount = 24;

	private const float OptionW = 84f;

	private const float OptionH = 56f;

	private const float OptionGap = 8f;

	private const float AutoCloseSeconds = 30f;

	private const float FadeSeconds = 0.45f;

	private const float RingOuterRadius = 430f;

	private const float RingInnerRadius = 330f;

	private const float PortraitW = 190f;

	private const float PortraitH = 172f;

	private const float PortraitX = 440f;

	private const float PortraitY = 30f;

	private const int SfxOpen = 117;

	private const int SfxConfirm = 29;

	private const int SfxCancel = 28;

	private const int SfxToggle = 20;

	private GameObject _canvasGo;

	private RectTransform _card;

	private Image _glowRed;

	private Image _glowGold;

	private RectTransform _ringOuter;

	private RectTransform _ringInner;

	private Image _titleShine;

	private RectTransform _shineRt;

	private Text _hintText;

	private Text _toggleLabel;

	private Image _toggleBox;

	private Image _toggleTick;

	private RectTransform _burstRoot;

	private readonly List<int> _values = new List<int>();

	private readonly List<Graphic> _graphics = new List<Graphic>();

	private readonly List<Color> _fadeBase = new List<Color>();

	private readonly List<Hit> _hits = new List<Hit>();

	private readonly List<StarTwinkle> _stars = new List<StarTwinkle>();

	private readonly List<Meteor> _meteors = new List<Meteor>();

	private readonly List<Burst> _bursts = new List<Burst>();

	private readonly List<Portrait> _portraits = new List<Portrait>();

	private readonly List<Image> _meterStars = new List<Image>();

	private static Sprite _optionSprite;

	private static Sprite _boxSprite;

	private static Sprite _toggleSprite;

	private static Font _font;

	private float _t;

	private float _openT;

	private int _hoverValue = -1;

	private int _currentValue;

	private bool _dontAskAgain;

	private bool _closing;

	private float _closeT;

	private float _rivalCheckT = 999f;

	private bool _rivalCached;

	public StarBulletCapPanel()
		: base(ClassInjector.DerivedConstructorPointer<StarBulletCapPanel>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public StarBulletCapPanel(IntPtr pointer)
		: base(pointer)
	{
	}

	internal static StarBulletCapPanel Show()
	{
		if (Current != null)
		{
			return Current;
		}
		try
		{
			GameObject gameObject = new GameObject("HolyStarCapPanel");
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
			return Current = gameObject.AddComponent<StarBulletCapPanel>();
		}
		catch (Exception ex)
		{
			HolyStarGatling.LogWarn("[终焉·撰星极帝机枪射手] 上限选择面板创建失败：" + ex.Message);
			return null;
		}
	}

	private void Awake()
	{
		try
		{
			BuildAll();
			Sfx(117, 0.55f);
		}
		catch (Exception ex)
		{
			HolyStarGatling.LogWarn("[终焉·撰星极帝机枪射手] 上限选择面板构建失败：" + ex.Message);
			FinishDestroy();
		}
	}

	private static void Sfx(int soundId, float volume)
	{
		try
		{
			GameAPP.PlaySound(soundId, volume, 1f);
		}
		catch
		{
		}
	}

	private void OnDestroy()
	{
		if (Current == this)
		{
			Current = null;
		}
	}

	private void Update()
	{
		try
		{
			float num = Time.unscaledDeltaTime;
			if (num <= 0f || num > 0.5f)
			{
				num = 1f / 60f;
			}
			_t += num;
			_openT += num;
			StarBulletCapIntro.NoteFrame();
			_rivalCheckT += num;
			if (_rivalCheckT >= 0.35f)
			{
				_rivalCheckT = 0f;
				_rivalCached = StarBulletCapIntro.RivalOverlayUp();
			}
			bool flag = _rivalCached || StarBulletCapIntro.TimeFrozenHard();
			if (_canvasGo != null && _canvasGo.activeSelf == flag)
			{
				_canvasGo.SetActive(!flag);
			}
			if (_closing)
			{
				StepBursts(num);
				StepFade(num);
				return;
			}
			AnimateAmbient(num);
			StepBursts(num);
			HandleHover();
			HandleClicks();
			HandleKeys();
			if (_openT >= 30f)
			{
				BeginClose(applied: false, _currentValue, "超时");
			}
		}
		catch (Exception ex)
		{
			HolyStarGatling.LogWarn("[终焉·撰星极帝机枪射手] 上限选择面板异常：" + ex.Message);
			FinishDestroy();
		}
	}

	private void BuildAll()
	{
		_currentValue = StarBulletCapSettings.CurrentCap();
		List<int> list = StarBulletCapSettings.OptionValues();
		_values.Clear();
		for (int i = 0; i < list.Count; i++)
		{
			_values.Add(list[i]);
		}
		_canvasGo = new GameObject("HolyStarCapCanvas");
		_canvasGo.transform.SetParent(transform, worldPositionStays: false);
		Canvas canvas = _canvasGo.AddComponent<Canvas>();
		canvas.renderMode = RenderMode.ScreenSpaceOverlay;
		canvas.sortingOrder = 32766;
		CanvasScaler canvasScaler = _canvasGo.AddComponent<CanvasScaler>();
		canvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
		float num = StarBulletCapSettings.PanelScale();
		canvasScaler.referenceResolution = new Vector2(1920f / num, 1080f / num);
		canvasScaler.matchWidthOrHeight = 0.5f;
		_canvasGo.AddComponent<GraphicRaycaster>();
		Transform parent = _canvasGo.transform;
		RectTransform rectTransform = NewUI("Backdrop", parent);
		Stretch(rectTransform);
		Image image = rectTransform.gameObject.AddComponent<Image>();
		image.color = new Color(0.035f, 0.014f, 0.018f, 0.78f);
		image.raycastTarget = true;
		_graphics.Add(image);
		RectTransform rectTransform2 = NewUI("Decoration", parent);
		Stretch(rectTransform2);
		BuildGlows(rectTransform2);
		BuildRings(rectTransform2);
		BuildStarfield(rectTransform2);
		BuildMeteors(rectTransform2);
		_card = NewUI("Card", parent);
		_card.anchorMin = new Vector2(0.5f, 0.5f);
		_card.anchorMax = new Vector2(0.5f, 0.5f);
		_card.pivot = new Vector2(0.5f, 0.5f);
		_card.sizeDelta = new Vector2(660f, 600f);
		_card.anchoredPosition = Vector2.zero;
		RectTransform rectTransform3 = NewUI("CardBorder", _card);
		rectTransform3.sizeDelta = new Vector2(668f, 608f);
		Image image2 = rectTransform3.gameObject.AddComponent<Image>();
		image2.sprite = StarIntroArt.CardBorder();
		image2.color = StarIntroArt.BorderDim;
		image2.raycastTarget = false;
		_graphics.Add(image2);
		RectTransform rectTransform4 = NewUI("CardFill", _card);
		rectTransform4.sizeDelta = new Vector2(660f, 600f);
		Image image3 = rectTransform4.gameObject.AddComponent<Image>();
		image3.sprite = StarIntroArt.CardFill();
		image3.color = StarIntroArt.VoidDark;
		image3.raycastTarget = false;
		_graphics.Add(image3);
		BuildCardContent(list);
		BuildPortraits(parent);
		_burstRoot = NewUI("BurstLayer", _card);
		Stretch(_burstRoot);
		HolyStarGatling.LogVerbose("[终焉·撰星极帝机枪射手] 上限选择面板已构建：当前 " + _currentValue + "，可选值 " + _values.Count + " 个");
	}

	private void BuildGlows(Transform parent)
	{
		_glowRed = NewUI("GlowRed", parent).gameObject.AddComponent<Image>();
		RectTransform rectTransform = _glowRed.rectTransform;
		rectTransform.sizeDelta = new Vector2(1500f, 1500f);
		rectTransform.anchoredPosition = new Vector2(-120f, 40f);
		_glowRed.sprite = StarIntroArt.Glow();
		_glowRed.color = new Color(0.92f, 0.22f, 0.2f, 0.3f);
		_glowRed.raycastTarget = false;
		_graphics.Add(_glowRed);
		_glowGold = NewUI("GlowGold", parent).gameObject.AddComponent<Image>();
		RectTransform rectTransform2 = _glowGold.rectTransform;
		rectTransform2.sizeDelta = new Vector2(1000f, 1000f);
		rectTransform2.anchoredPosition = new Vector2(180f, -60f);
		_glowGold.sprite = StarIntroArt.Glow();
		_glowGold.color = new Color(1f, 0.78f, 0.32f, 0.16f);
		_glowGold.raycastTarget = false;
		_graphics.Add(_glowGold);
	}

	private void BuildRings(Transform parent)
	{
		_ringOuter = NewUI("RingOuter", parent);
		_ringOuter.sizeDelta = new Vector2(860f, 860f);
		AddRing(_ringOuter, 430f, 10, StarIntroArt.Crimson, 0.13f, 15f);
		_ringInner = NewUI("RingInner", parent);
		_ringInner.sizeDelta = new Vector2(660f, 660f);
		AddRing(_ringInner, 330f, 7, StarIntroArt.Gold, 0.12f, 12f);
	}

	private void AddRing(RectTransform host, float radius, int nodes, Color color, float ringAlpha, float nodeSize)
	{
		RectTransform rectTransform = NewUI("RingLine", host);
		rectTransform.sizeDelta = new Vector2(radius * 2f, radius * 2f);
		Image image = rectTransform.gameObject.AddComponent<Image>();
		image.sprite = StarIntroArt.Ring();
		image.color = new Color(color.r, color.g, color.b, ringAlpha);
		image.raycastTarget = false;
		_graphics.Add(image);
		for (int i = 0; i < nodes; i++)
		{
			float f = (float)Math.PI * 2f / (float)nodes * (float)i;
			RectTransform rectTransform2 = NewUI("RingStar" + i, host);
			rectTransform2.sizeDelta = new Vector2(nodeSize, nodeSize);
			rectTransform2.anchoredPosition = new Vector2(Mathf.Cos(f) * radius, Mathf.Sin(f) * radius);
			Image image2 = rectTransform2.gameObject.AddComponent<Image>();
			image2.sprite = StarIntroArt.Star4();
			image2.color = new Color(color.r, color.g, color.b, 0.55f);
			image2.raycastTarget = false;
			_graphics.Add(image2);
		}
	}

	private void BuildStarfield(Transform parent)
	{
		for (int i = 0; i < 44; i++)
		{
			RectTransform rectTransform = NewUI("Star" + i, parent);
			float num = UnityEngine.Random.Range(8f, 26f);
			rectTransform.sizeDelta = new Vector2(num, num);
			rectTransform.anchoredPosition = new Vector2(UnityEngine.Random.Range(-1150f, 1150f), UnityEngine.Random.Range(-620f, 620f));
			Image image = rectTransform.gameObject.AddComponent<Image>();
			image.sprite = StarIntroArt.Star4();
			bool flag = UnityEngine.Random.value < 0.45f;
			float r = (flag ? 1f : 0.82f);
			float g = (flag ? 0.85f : 0.72f);
			float b = (flag ? 0.42f : 1f);
			float num2 = UnityEngine.Random.Range(0.22f, 0.85f);
			image.color = new Color(r, g, b, num2);
			image.raycastTarget = false;
			_graphics.Add(image);
			rectTransform.localRotation = Quaternion.Euler(0f, 0f, UnityEngine.Random.Range(0f, 360f));
			_stars.Add(new StarTwinkle
			{
				Rt = rectTransform,
				Img = image,
				BaseAlpha = num2,
				Speed = UnityEngine.Random.Range(0.7f, 2.4f),
				Phase = UnityEngine.Random.Range(0f, (float)Math.PI * 2f),
				Spin = UnityEngine.Random.Range(-16f, 16f)
			});
		}
	}

	private void BuildMeteors(Transform parent)
	{
		for (int i = 0; i < 7; i++)
		{
			RectTransform rectTransform = NewUI("Meteor" + i, parent);
			float num = UnityEngine.Random.Range(0.5f, 1.15f);
			rectTransform.sizeDelta = new Vector2(220f * num, 26f * num);
			Image image = rectTransform.gameObject.AddComponent<Image>();
			image.sprite = StarIntroArt.Meteor();
			bool flag = UnityEngine.Random.value < 0.6f;
			image.color = (flag ? new Color(1f, 0.86f, 0.45f, UnityEngine.Random.Range(0.45f, 0.85f)) : new Color(1f, 0.64f, 0.58f, UnityEngine.Random.Range(0.4f, 0.75f)));
			image.raycastTarget = false;
			_graphics.Add(image);
			Meteor meteor = new Meteor
			{
				Rt = rectTransform,
				Img = image
			};
			RespawnMeteor(meteor, anywhere: true);
			_meteors.Add(meteor);
		}
	}

	private void RespawnMeteor(Meteor m, bool anywhere)
	{
		float num = UnityEngine.Random.Range(205f, 235f);
		float f = num * ((float)Math.PI / 180f);
		m.Dir = new Vector2(Mathf.Cos(f), Mathf.Sin(f));
		m.Speed = UnityEngine.Random.Range(240f, 470f);
		m.Pos = (anywhere ? new Vector2(UnityEngine.Random.Range(-1100f, 1300f), UnityEngine.Random.Range(-500f, 700f)) : new Vector2(UnityEngine.Random.Range(400f, 1400f), UnityEngine.Random.Range(380f, 760f)));
		m.Rt.anchoredPosition = m.Pos;
		m.Rt.localRotation = Quaternion.Euler(0f, 0f, num);
	}

	private void BuildCardContent(List<int> values)
	{
		MakeText(_card, "Title", "Finale Star Emperor Gatling", 34, StarIntroArt.TextMain, FontStyle.Bold, TextAnchor.MiddleCenter, new Vector2(0f, 248f), new Vector2(604f, 46f));
		_shineRt = NewUI("TitleShine", _card);
		_shineRt.sizeDelta = new Vector2(160f, 56f);
		_shineRt.anchoredPosition = new Vector2(-330f, 248f);
		_titleShine = _shineRt.gameObject.AddComponent<Image>();
		_titleShine.sprite = StarIntroArt.Shine();
		_titleShine.color = new Color(1f, 0.95f, 0.8f, 0f);
		_titleShine.raycastTarget = false;
		_graphics.Add(_titleShine);
		MakeText(_card, "Subtitle", "Emperor bullet cap · startup setting", 20, StarIntroArt.TextSub, FontStyle.Normal, TextAnchor.MiddleCenter, new Vector2(0f, 208f), new Vector2(604f, 30f));
		RectTransform rectTransform = NewUI("Divider", _card);
		rectTransform.sizeDelta = new Vector2(560f, 2f);
		rectTransform.anchoredPosition = new Vector2(0f, 186f);
		Image image = rectTransform.gameObject.AddComponent<Image>();
		image.sprite = StarIntroArt.Rounded(560, 2, 1);
		image.color = new Color(StarIntroArt.BorderBright.r, StarIntroArt.BorderBright.g, StarIntroArt.BorderBright.b, 0.45f);
		image.raycastTarget = false;
		_graphics.Add(image);
		MakeText(_card, "Body", "Emperor bullets (Supreme Star / Ultimate Star) are heavy on performance: too many can make the game lag.\nAt the cap, new ones stop spawning and their damage goes into this plant's next bullet (none is lost).\nLower cap: smoother, stronger single shots. Higher cap: closer to the original.", 18, StarIntroArt.TextSub, FontStyle.Normal, TextAnchor.UpperLeft, new Vector2(0f, 119f), new Vector2(636f, 130f)).lineSpacing = 1.1f;
		MakeText(_card, "Section", "Most Emperor bullets on the lawn (in effect now)", 17, StarIntroArt.GoldSoft, FontStyle.Normal, TextAnchor.MiddleLeft, new Vector2(-6f, 34f), new Vector2(584f, 26f));
		BuildOptionRow(values);
		float num = (0f - 360f) * 0.5f + 7.5f;
		for (int i = 0; i < 24; i++)
		{
			RectTransform rectTransform2 = NewUI("MeterStar" + i, _card);
			rectTransform2.sizeDelta = new Vector2(12f, 12f);
			rectTransform2.anchoredPosition = new Vector2(num + (float)i * 15f, -58f);
			Image image2 = rectTransform2.gameObject.AddComponent<Image>();
			image2.sprite = StarIntroArt.Star4();
			image2.color = new Color(1f, 1f, 1f, 0.1f);
			image2.raycastTarget = false;
			_graphics.Add(image2);
			_meterStars.Add(image2);
		}
		RefreshMeter(_currentValue);
		_hintText = MakeText(_card, "Hint", "", 16, StarIntroArt.TextDim, FontStyle.Normal, TextAnchor.MiddleCenter, new Vector2(0f, -84f), new Vector2(600f, 26f));
		RefreshHint();
		BuildToggle();
		RectTransform rectTransform3 = NewUI("CloseButton", _card);
		rectTransform3.sizeDelta = new Vector2(252f, 62f);
		rectTransform3.anchoredPosition = new Vector2(0f, -186f);
		Image closeImg = rectTransform3.gameObject.AddComponent<Image>();
		closeImg.sprite = StarIntroArt.ButtonSmall();
		closeImg.color = StarIntroArt.ButtonFill;
		closeImg.raycastTarget = false;
		_graphics.Add(closeImg);
		MakeText(rectTransform3, "CloseLabel", "Later (keep current)", 20, StarIntroArt.TextMain, FontStyle.Normal, TextAnchor.MiddleCenter, Vector2.zero, new Vector2(240f, 32f));
		int keepValue = _currentValue;
		AddHit(rectTransform3, () =>
		{
			BeginClose(applied: false, keepValue, "玩家选择稍后再选");
		}, (bool on) =>
		{
			if (closeImg != null)
			{
				closeImg.color = (on ? StarIntroArt.ButtonFillHot : StarIntroArt.ButtonFill);
			}
		});
		MakeText(_card, "Footer", "Click a number to apply · keys 1-9 pick one · Esc or 30 s keeps the current value", 14, StarIntroArt.TextDim, FontStyle.Normal, TextAnchor.MiddleCenter, new Vector2(0f, -248f), new Vector2(620f, 22f));
	}

	private void BuildOptionRow(List<int> values)
	{
		if (values == null || values.Count == 0)
		{
			return;
		}
		float num = (0f - ((float)values.Count * 84f + (float)(values.Count - 1) * 8f)) * 0.5f + 42f;
		for (int i = 0; i < values.Count; i++)
		{
			int num2 = values[i];
			bool isCurrent = num2 == _currentValue;
			float x = num + (float)i * 92f;
			RectTransform rt = NewUI("Option" + num2, _card);
			rt.sizeDelta = new Vector2(84f, 56f);
			rt.anchoredPosition = new Vector2(x, -16f);
			Image bg = rt.gameObject.AddComponent<Image>();
			bg.sprite = OptionSprite();
			bg.color = (isCurrent ? StarIntroArt.ConfirmFill : StarIntroArt.ButtonFill);
			bg.raycastTarget = false;
			_graphics.Add(bg);
			Text label = MakeText(rt, "Label", num2.ToString(), isCurrent ? 19 : 18, isCurrent ? StarIntroArt.Gold : StarIntroArt.TextMain, FontStyle.Bold, TextAnchor.MiddleCenter, Vector2.zero, new Vector2(80f, 50f));
			if (isCurrent)
			{
				RectTransform rectTransform = NewUI("CurrentMark", rt);
				rectTransform.sizeDelta = new Vector2(14f, 14f);
				rectTransform.anchoredPosition = new Vector2(0f, 37f);
				Image image = rectTransform.gameObject.AddComponent<Image>();
				image.sprite = StarIntroArt.Star4();
				image.color = StarIntroArt.Gold;
				image.raycastTarget = false;
				_graphics.Add(image);
			}
			Color baseFill = (isCurrent ? StarIntroArt.ConfirmFill : StarIntroArt.ButtonFill);
			int hovered = num2;
			AddHit(rt, () =>
			{
				BeginClose(applied: true, hovered, "玩家选择 " + hovered);
			}, (bool on) =>
			{
				if (bg != null)
				{
					bg.color = (on ? StarIntroArt.ButtonFillHot : baseFill);
				}
				if (label != null)
				{
					label.color = ((on | isCurrent) ? StarIntroArt.Gold : StarIntroArt.TextMain);
				}
				if (rt != null && rt.gameObject != null)
				{
					rt.localScale = (on ? new Vector3(1.07f, 1.07f, 1f) : Vector3.one);
				}
			});
		}
	}

	private void BuildPortraits(Transform parent)
	{
		Sprite sprite = StarIntroArtwork.Preview8003();
		Sprite sprite2 = StarIntroArtwork.Preview5166();
		if (!(sprite == null) || !(sprite2 == null))
		{
			AddPortrait(parent, sprite, "Finale Star Emperor", -440f, 0f);
			AddPortrait(parent, sprite2, "Ultimate Meteor Emperor", 440f, 2.1f);
		}
	}

	private void AddPortrait(Transform parent, Sprite sprite, string label, float x, float phase)
	{
		if (!(sprite == null))
		{
			RectTransform rectTransform = NewUI("Portrait_" + label, parent);
			rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
			rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
			rectTransform.pivot = new Vector2(0.5f, 0.5f);
			rectTransform.sizeDelta = new Vector2(190f, 172f);
			rectTransform.anchoredPosition = new Vector2(x, 30f);
			RectTransform rectTransform2 = NewUI("PortraitHalo", rectTransform);
			rectTransform2.sizeDelta = new Vector2(323f, 292.4f);
			rectTransform2.anchoredPosition = Vector2.zero;
			Image image = rectTransform2.gameObject.AddComponent<Image>();
			image.sprite = StarIntroArt.Glow();
			image.color = new Color(1f, 0.45f, 0.38f, 0.22f);
			image.raycastTarget = false;
			_graphics.Add(image);
			RectTransform rectTransform3 = NewUI("PortraitImage", rectTransform);
			rectTransform3.sizeDelta = new Vector2(190f, 172f);
			rectTransform3.anchoredPosition = Vector2.zero;
			Image image2 = rectTransform3.gameObject.AddComponent<Image>();
			image2.sprite = sprite;
			image2.preserveAspect = true;
			image2.raycastTarget = false;
			_graphics.Add(image2);
			MakeText(rectTransform, "PortraitLabel", label, 18, StarIntroArt.GoldSoft, FontStyle.Bold, TextAnchor.MiddleCenter, new Vector2(0f, -102f), new Vector2(240f, 26f));
			_portraits.Add(new Portrait
			{
				Rt = rectTransform,
				X = x,
				Phase = phase
			});
		}
	}

	private void BuildToggle()
	{
		_dontAskAgain = false;
		RectTransform rectTransform = NewUI("ToggleRow", _card);
		rectTransform.sizeDelta = new Vector2(320f, 40f);
		rectTransform.anchoredPosition = new Vector2(-142f, -126f);
		Image rowBg = rectTransform.gameObject.AddComponent<Image>();
		rowBg.sprite = ToggleSprite();
		rowBg.color = new Color(StarIntroArt.ButtonFill.r, StarIntroArt.ButtonFill.g, StarIntroArt.ButtonFill.b, 0.75f);
		rowBg.raycastTarget = false;
		_graphics.Add(rowBg);
		RectTransform rectTransform2 = NewUI("Box", rectTransform);
		rectTransform2.sizeDelta = new Vector2(24f, 24f);
		rectTransform2.anchoredPosition = new Vector2(-136f, 0f);
		_toggleBox = rectTransform2.gameObject.AddComponent<Image>();
		_toggleBox.sprite = BoxSprite();
		_toggleBox.color = new Color(0.3f, 0.1f, 0.11f, 0.95f);
		_toggleBox.raycastTarget = false;
		_graphics.Add(_toggleBox);
		RectTransform rectTransform3 = NewUI("Tick", rectTransform2);
		rectTransform3.sizeDelta = new Vector2(16f, 16f);
		rectTransform3.anchoredPosition = Vector2.zero;
		_toggleTick = rectTransform3.gameObject.AddComponent<Image>();
		_toggleTick.sprite = StarIntroArt.Star4();
		_toggleTick.color = new Color(StarIntroArt.Gold.r, StarIntroArt.Gold.g, StarIntroArt.Gold.b, 0f);
		_toggleTick.raycastTarget = false;
		_graphics.Add(_toggleTick);
		_toggleLabel = MakeText(rectTransform, "Label", "Don't ask again", 17, StarIntroArt.TextSub, FontStyle.Normal, TextAnchor.MiddleLeft, new Vector2(16f, 0f), new Vector2(240f, 28f));
		AddHit(rectTransform, ToggleDontAsk, (bool on) =>
		{
			if (rowBg != null)
			{
				rowBg.color = new Color(StarIntroArt.ButtonFillHot.r, StarIntroArt.ButtonFillHot.g, StarIntroArt.ButtonFillHot.b, on ? 0.95f : 0.75f);
			}
		});
	}

	private void ToggleDontAsk()
	{
		_dontAskAgain = !_dontAskAgain;
		Sfx(20, 0.4f);
		if (_toggleTick != null)
		{
			_toggleTick.color = new Color(StarIntroArt.Gold.r, StarIntroArt.Gold.g, StarIntroArt.Gold.b, _dontAskAgain ? 1f : 0f);
		}
		if (_toggleLabel != null)
		{
			_toggleLabel.color = (_dontAskAgain ? StarIntroArt.Gold : StarIntroArt.TextSub);
		}
		if (_toggleBox != null)
		{
			_toggleBox.color = (_dontAskAgain ? new Color(0.28f, 0.2f, 0.06f, 0.98f) : new Color(0.3f, 0.1f, 0.11f, 0.95f));
		}
	}

	private void AnimateAmbient(float dt)
	{
		for (int i = 0; i < _stars.Count; i++)
		{
			StarTwinkle starTwinkle = _stars[i];
			if (!(starTwinkle.Img == null))
			{
				float a = starTwinkle.BaseAlpha * (0.45f + 0.55f * Mathf.Abs(Mathf.Sin(_t * starTwinkle.Speed + starTwinkle.Phase)));
				Color color = starTwinkle.Img.color;
				starTwinkle.Img.color = new Color(color.r, color.g, color.b, a);
				if (starTwinkle.Rt != null)
				{
					starTwinkle.Rt.localRotation = Quaternion.Euler(0f, 0f, _t * starTwinkle.Spin);
				}
			}
		}
		for (int j = 0; j < _meteors.Count; j++)
		{
			Meteor meteor = _meteors[j];
			if (!(meteor.Rt == null))
			{
				meteor.Pos += meteor.Dir * (meteor.Speed * dt);
				if (meteor.Pos.x < -1400f || meteor.Pos.y < -760f)
				{
					RespawnMeteor(meteor, anywhere: false);
				}
				meteor.Rt.anchoredPosition = meteor.Pos;
			}
		}
		if (_ringOuter != null)
		{
			_ringOuter.localRotation = Quaternion.Euler(0f, 0f, _t * 7f);
		}
		if (_ringInner != null)
		{
			_ringInner.localRotation = Quaternion.Euler(0f, 0f, (0f - _t) * 11f);
		}
		if (_glowRed != null)
		{
			float num = 1f + 0.06f * Mathf.Sin(_t * 1.1f);
			_glowRed.rectTransform.localScale = new Vector3(num, num, 1f);
		}
		if (_glowGold != null)
		{
			float num2 = 1f + 0.08f * Mathf.Sin(_t * 1.6f + 1.2f);
			_glowGold.rectTransform.localScale = new Vector3(num2, num2, 1f);
		}
		if (_card != null)
		{
			float num3 = 1f + 0.01f * Mathf.Sin(_t * 2.2f);
			_card.localScale = new Vector3(num3, num3, 1f);
		}
		for (int k = 0; k < _portraits.Count; k++)
		{
			Portrait portrait = _portraits[k];
			if (!(portrait.Rt == null))
			{
				float num4 = Mathf.Sin(_t * 1.3f + portrait.Phase) * 6f;
				portrait.Rt.anchoredPosition = new Vector2(portrait.X, 30f + num4);
			}
		}
		if (_shineRt != null && _titleShine != null)
		{
			float num5 = Mathf.Repeat(_t, 2.6f) / 2.6f;
			float x = Mathf.Lerp(-330f, 330f, num5);
			_shineRt.anchoredPosition = new Vector2(x, 248f);
			float a2 = Mathf.Sin(num5 * (float)Math.PI) * 0.55f;
			_titleShine.color = new Color(1f, 0.95f, 0.8f, a2);
		}
	}

	private void StepBursts(float dt)
	{
		for (int num = _bursts.Count - 1; num >= 0; num--)
		{
			Burst burst = _bursts[num];
			if (burst.Rt == null || burst.Img == null)
			{
				_bursts.RemoveAt(num);
			}
			else
			{
				burst.T += dt;
				float num2 = Mathf.Clamp01(burst.T / 0.5f);
				float num3 = Mathf.Lerp(0.25f, 3.4f, num2);
				burst.Rt.localScale = new Vector3(num3, num3, 1f);
				burst.Img.color = new Color(StarIntroArt.BorderBright.r, StarIntroArt.BorderBright.g, StarIntroArt.BorderBright.b, (1f - num2) * 0.9f);
				if (num2 >= 1f)
				{
					UnityEngine.Object.Destroy(burst.Rt.gameObject);
					_bursts.RemoveAt(num);
				}
			}
		}
	}

	private void HandleHover()
	{
		Vector2 screenPoint = new Vector2(Input.mousePosition.x, Input.mousePosition.y);
		int num = -1;
		for (int num2 = _hits.Count - 1; num2 >= 0; num2--)
		{
			Hit hit = _hits[num2];
			if (!(hit.Rt == null))
			{
				bool flag = RectTransformUtility.RectangleContainsScreenPoint(hit.Rt, screenPoint, null);
				if (flag != hit.Hovered)
				{
					hit.Hovered = flag;
					if (hit.OnHover != null)
					{
						try
						{
							hit.OnHover(flag);
						}
						catch
						{
						}
					}
				}
			}
		}
		for (int num3 = _hits.Count - 1; num3 >= 0; num3--)
		{
			Hit hit2 = _hits[num3];
			if (!(hit2.Rt == null) && hit2.Hovered)
			{
				string text = hit2.Rt.name;
				if (!string.IsNullOrEmpty(text) && text.StartsWith("Option") && int.TryParse(text.Substring(6), out var result))
				{
					num = result;
					break;
				}
			}
		}
		if (num != _hoverValue)
		{
			_hoverValue = num;
			RefreshHint();
			RefreshMeter((num > 0) ? num : _currentValue);
		}
	}

	private void HandleClicks()
	{
		if (!Input.GetMouseButtonDown(0))
		{
			return;
		}
		Vector2 screenPoint = new Vector2(Input.mousePosition.x, Input.mousePosition.y);
		for (int num = _hits.Count - 1; num >= 0; num--)
		{
			Hit hit = _hits[num];
			if (!(hit.Rt == null) && hit.OnClick != null && RectTransformUtility.RectangleContainsScreenPoint(hit.Rt, screenPoint, null))
			{
				try
				{
					hit.OnClick();
					break;
				}
				catch (Exception ex)
				{
					HolyStarGatling.LogWarn("[终焉·撰星极帝机枪射手] 面板点击处理失败：" + ex.Message);
					break;
				}
			}
		}
	}

	private void HandleKeys()
	{
		if (Input.GetKeyDown(KeyCode.Escape))
		{
			BeginClose(applied: false, _currentValue, "玩家按 Esc 取消");
			return;
		}
		List<int> values = _values;
		for (int i = 0; i < values.Count && i < 9; i++)
		{
			if (Input.GetKeyDown((KeyCode)(49 + i)))
			{
				BeginClose(applied: true, values[i], "玩家按数字键选择 " + values[i]);
				break;
			}
		}
	}

	private void RefreshHint()
	{
		if (!(_hintText == null))
		{
			if (_hoverValue > 0)
			{
				_hintText.text = "→ " + _hoverValue + " · " + StarBulletCapSettings.HintFor(_hoverValue);
				_hintText.color = StarIntroArt.TextMain;
			}
			else
			{
				_hintText.text = "Now " + _currentValue + " · " + StarBulletCapSettings.HintFor(_currentValue);
				_hintText.color = StarIntroArt.TextDim;
			}
		}
	}

	private void RefreshMeter(int value)
	{
		int num = Mathf.Clamp(Mathf.RoundToInt((float)value / 4000f * 24f), 1, 24);
		for (int i = 0; i < _meterStars.Count; i++)
		{
			Image image = _meterStars[i];
			if (!(image == null))
			{
				image.color = ((i < num) ? new Color(StarIntroArt.Gold.r, StarIntroArt.Gold.g, StarIntroArt.Gold.b, 0.85f) : new Color(1f, 1f, 1f, 0.1f));
			}
		}
	}

	private void BeginClose(bool applied, int value, string reason)
	{
		if (_closing)
		{
			return;
		}
		_closing = true;
		_closeT = 0f;
		if (applied)
		{
			StarBulletCapSettings.ApplyCap(value);
			Sfx(29, 0.6f);
			if (_dontAskAgain)
			{
				StarBulletCapSettings.SetShowIntro(on: false);
			}
			SpawnBurstAtMouse();
			HolyStarGatling.LogVerbose("[终焉·撰星极帝机枪射手] 开场选择：上限设为 " + value + (_dontAskAgain ? "，并已设为「下次不再询问」" : "") + "（" + reason + "）");
		}
		else
		{
			Sfx(28, 0.5f);
			HolyStarGatling.LogVerbose("[终焉·撰星极帝机枪射手] 开场选择：保持 " + _currentValue + " 不变（" + reason + "）");
		}
		SnapshotForFade();
	}

	private void SnapshotForFade()
	{
		_fadeBase.Clear();
		for (int i = 0; i < _graphics.Count; i++)
		{
			Graphic graphic = _graphics[i];
			_fadeBase.Add((graphic == null) ? new Color(1f, 1f, 1f, 0f) : graphic.color);
		}
	}

	private void StepFade(float dt)
	{
		_closeT += dt;
		float num = 1f - Mathf.Clamp01(_closeT / 0.45f);
		int num2 = Mathf.Min(_fadeBase.Count, _graphics.Count);
		for (int i = 0; i < num2; i++)
		{
			Graphic graphic = _graphics[i];
			if (!(graphic == null))
			{
				Color color = _fadeBase[i];
				graphic.color = new Color(color.r, color.g, color.b, color.a * num);
			}
		}
		if (_closeT >= 0.45f)
		{
			FinishDestroy();
		}
	}

	private void SpawnBurstAtMouse()
	{
		if (_burstRoot == null)
		{
			return;
		}
		try
		{
			RectTransform rectTransform = NewUI("Burst", _burstRoot);
			rectTransform.sizeDelta = new Vector2(180f, 180f);
			if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(screenPoint: new Vector2(Input.mousePosition.x, Input.mousePosition.y), rect: _card, cam: null, localPoint: out var localPoint))
			{
				localPoint = Vector2.zero;
			}
			rectTransform.anchoredPosition = localPoint;
			Image image = rectTransform.gameObject.AddComponent<Image>();
			image.sprite = StarIntroArt.Ring();
			image.color = StarIntroArt.BorderBright;
			image.raycastTarget = false;
			_graphics.Add(image);
			_bursts.Add(new Burst
			{
				Rt = rectTransform,
				Img = image,
				T = 0f
			});
		}
		catch (Exception ex)
		{
			HolyStarGatling.LogWarn("[终焉·撰星极帝机枪射手] 星爆特效创建失败：" + ex.Message);
		}
	}

	private void FinishDestroy()
	{
		if (Current == this)
		{
			Current = null;
		}
		try
		{
			if (_canvasGo != null)
			{
				UnityEngine.Object.Destroy(_canvasGo);
			}
		}
		catch
		{
		}
		try
		{
			UnityEngine.Object.Destroy(gameObject);
		}
		catch
		{
		}
	}

	private static RectTransform NewUI(string name, Transform parent)
	{
		GameObject gameObject = new GameObject(name);
		gameObject.transform.SetParent(parent, worldPositionStays: false);
		RectTransform rectTransform = gameObject.AddComponent<RectTransform>();
		rectTransform.localScale = Vector3.one;
		rectTransform.localRotation = Quaternion.identity;
		return rectTransform;
	}

	private static void Stretch(RectTransform rt)
	{
		rt.anchorMin = Vector2.zero;
		rt.anchorMax = Vector2.one;
		rt.pivot = new Vector2(0.5f, 0.5f);
		rt.offsetMin = Vector2.zero;
		rt.offsetMax = Vector2.zero;
		rt.anchoredPosition = Vector2.zero;
		rt.sizeDelta = Vector2.zero;
	}

	private Text MakeText(Transform parent, string name, string content, int fontSize, Color color, FontStyle style, TextAnchor anchor, Vector2 pos, Vector2 size, bool bestFit = false)
	{
		RectTransform rectTransform = NewUI(name, parent);
		rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
		rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
		rectTransform.pivot = new Vector2(0.5f, 0.5f);
		rectTransform.sizeDelta = size;
		rectTransform.anchoredPosition = pos;
		Text text = rectTransform.gameObject.AddComponent<Text>();
		text.font = BuiltinFont();
		text.text = content;
		text.fontSize = fontSize;
		text.fontStyle = style;
		text.alignment = anchor;
		text.color = color;
		text.raycastTarget = false;
		text.horizontalOverflow = HorizontalWrapMode.Wrap;
		text.verticalOverflow = VerticalWrapMode.Overflow;
		text.lineSpacing = 1.05f;
		if (bestFit)
		{
			text.resizeTextForBestFit = true;
			text.resizeTextMinSize = 11;
			text.resizeTextMaxSize = fontSize;
		}
		_graphics.Add(text);
		return text;
	}

	private void AddHit(RectTransform rt, Action onClick, Action<bool> onHover)
	{
		_hits.Add(new Hit
		{
			Rt = rt,
			OnClick = onClick,
			OnHover = onHover,
			Hovered = false
		});
	}

	private static Font BuiltinFont()
	{
		if (_font == null)
		{
			_font = Resources.GetBuiltinResource<Font>("Arial.ttf");
		}
		return _font;
	}

	private static Sprite OptionSprite()
	{
		if (_optionSprite == null)
		{
			_optionSprite = StarIntroArt.Rounded(84, 56, 12);
		}
		return _optionSprite;
	}

	private static Sprite BoxSprite()
	{
		if (_boxSprite == null)
		{
			_boxSprite = StarIntroArt.Rounded(24, 24, 6);
		}
		return _boxSprite;
	}

	private static Sprite ToggleSprite()
	{
		if (_toggleSprite == null)
		{
			_toggleSprite = StarIntroArt.Rounded(320, 40, 10);
		}
		return _toggleSprite;
	}
}
