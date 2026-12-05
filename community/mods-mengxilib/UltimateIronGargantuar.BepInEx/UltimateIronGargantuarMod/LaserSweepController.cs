using Il2Cpp;
using MelonLoader;
using System;
using System.Collections;
using System.Collections.Generic;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using Il2CppTMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace UltimateIronGargantuarMod;

public class LaserSweepController : MonoBehaviour
{
	private class SplashUpdateData
	{
		public GameObject root;

		public LineRenderer[] rays;

		public LineRenderer glow;

		public float maxLength;

		public float duration;

		public float startTime;

		public float[] rayAngles;

		public OrbData[] orbs;
	}

	private class OrbData
	{
		public GameObject go;

		public SpriteRenderer glowSr;

		public SpriteRenderer coreSr;

		public Vector2 startPos;

		public Vector2 velocity;

		public float startSize;
	}

	public IronGargantuar zombie;

	public UltimateIronGargantuar ultimateComponent;

	public GodzillaBeamWaveEffect beamEffect;

	private const float MOUTH_OFFSET_X = 0f;

	private const float MOUTH_OFFSET_Y = 0.35f;

	private const float VISUAL_START_FORWARD = 0.22f;

	private int baseDamage;

	private int _originalBaseDamage;

	private LayerMask plantLayer;

	private LineRenderer existingLineRenderer;

	private ParticleSystem beamParticle;

	private const float BEAM_LENGTH = 15f;

	private const float SWEEP_RANGE = 80f;

	private float sweepTimer;

	private float sweepDuration;

	private float currentSweepOffset;

	private bool isSweeping;

	private Action onComplete;

	private float damageTimer;

	private const float DMG_INTERVAL = 0.5f;

	private const float DMG_INTERVAL_BERSERK = 0.3f;

	private Material laserMaterial;

	private const float SPLASH_RADIUS = 1f;

	private const float SPLASH_DMG_MIN = 0.3f;

	private const float SPLASH_DMG_MAX = 0.5f;

	private float pulseTimer;

	private const float PULSE_SPEED = 3f;

	private LineRenderer[] lightningLines;

	private float lightningTimer;

	private const float LIGHTNING_AMPLITUDE = 0.55f;

	private const float LIGHTNING_SPEED = 22f;

	private const int LIGHTNING_SEGMENTS = 14;

	private static readonly Color LASER_RED_GLOW = new Color(1f, 0.4f, 0.3f, 0.85f);

	private static readonly Color LIGHTNING_COLOR = new Color(1f, 0.5f, 0.5f, 0.75f);

	private LineRenderer coreLineRenderer;

	private LineRenderer glowLineRenderer;

	private static readonly Color LASER_GLOW_OUTER = new Color(1f, 0.15f, 0.05f, 0.35f);

	private static readonly Color LASER_RED_CORE = new Color(1f, 0.25f, 0.12f, 1f);

	private static readonly Color LASER_CORE_WHITE = new Color(1f, 0.92f, 0.88f, 1f);

	private static readonly Color LASER_CORE_WHITE_END = new Color(1f, 0.7f, 0.6f, 0.85f);

	private static readonly Color HEAL_GLOW_OUTER = new Color(0.15f, 1f, 0.25f, 0.35f);

	private static readonly Color HEAL_GREEN_CORE = new Color(0.25f, 1f, 0.35f, 1f);

	private static readonly Color HEAL_CORE_WHITE = new Color(0.88f, 1f, 0.92f, 1f);

	private static readonly Color HEAL_CORE_WHITE_END = new Color(0.7f, 1f, 0.8f, 0.85f);

	private bool isHealMode;

	public bool isEnhancedMode;

	private static readonly Color ENHANCED_GLOW_OUTER = new Color(0.1f, 0.3f, 1f, 0.4f);

	private static readonly Color ENHANCED_BLUE_CORE = new Color(0.2f, 0.5f, 1f, 1f);

	private static readonly Color ENHANCED_CORE_WHITE = new Color(0.8f, 0.9f, 1f, 1f);

	private static readonly Color ENHANCED_CORE_WHITE_END = new Color(0.5f, 0.7f, 1f, 0.85f);

	private static readonly Color ENHANCED_HEAL_GLOW = new Color(1f, 0.85f, 0.1f, 0.8f);

	private static readonly Color ENHANCED_HEAL_CORE = new Color(1f, 0.95f, 0.25f, 1f);

	private static readonly Color ENHANCED_HEAL_WHITE = new Color(1f, 1f, 0.85f, 1f);

	private static readonly Color ENHANCED_HEAL_WHITE_END = new Color(1f, 0.95f, 0.55f, 0.95f);

	private readonly Dictionary<int, int> berserkBoostedZombies = new Dictionary<int, int>();

	private readonly HashSet<int> _sweepBoostedZombies = new HashSet<int>();

	private readonly HashSet<int> _sweepSpeedBoostedGuards = new HashSet<int>();

	private float _sweepResetTimer;

	private const float SWEEP_RESET_INTERVAL = 120f;

	private const float GLOW_START_W = 0.42f;

	private const float GLOW_END_W = 0.6f;

	private const float BASE_START_W = 0.14f;

	private const float BASE_END_W = 0.35f;

	private const float CORE_START_W = 0.08f;

	private const float CORE_END_W = 0.2f;

	private const float PULSE_AMPLITUDE = 0.04f;

	private static Sprite _glowCircleSprite;

	private LaserBulletKiller bulletKiller;

	private GameObject startOrbGlow;

	private GameObject startOrbCore;

	private SpriteRenderer startOrbGlowSr;

	private SpriteRenderer startOrbCoreSr;

	private bool targetTrackingMode;

	private Transform headBone;

	private bool ignoreRotation;

	private float guardHealTimer;

	private const float GUARD_HEAL_INTERVAL = 1f;

	public Zombie _healHitZombie;

	private readonly List<SplashUpdateData> pendingSplashes = new List<SplashUpdateData>();

	private bool IsEnhancedModeActive
	{
		get
		{
			if (isEnhancedMode && ultimateComponent != null)
			{
				return ultimateComponent.flag1Used;
			}
			return false;
		}
	}

	public void SetTargetMode(bool enabled, Transform bone)
	{
		targetTrackingMode = enabled;
		headBone = bone;
	}

	public void SetIgnoreRotation(bool ignore)
	{
		ignoreRotation = ignore;
	}

	public void Initialize(int dmg)
	{
		ManualLogSource log = Plugin.Log;
		if (log != null)
		{
			bool isEnabled = true;
			BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(31, 0, ref isEnabled);
			if (isEnabled)
			{
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("LaserSweepController Initialize");
			}
			log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
		}
		plantLayer = LayerMask.GetMask("Plant", "TorchWood");
		if ((UnityEngine.Object)(object)zombie != null)
		{
			ultimateComponent = ((Component)(object)zombie).GetComponent<UltimateIronGargantuar>();
			if (ultimateComponent != null)
			{
				Plugin.Log?.LogInfo("LaserSweepController: 成功获取UltimateIronGargantuar组件引用");
			}
		}
		bulletKiller = base.gameObject.GetComponent<LaserBulletKiller>() ?? base.gameObject.AddComponent<LaserBulletKiller>();
		bulletKiller.Initialize();
		existingLineRenderer = base.gameObject.GetComponent<LineRenderer>();
		if (existingLineRenderer == null)
		{
			Plugin.Log?.LogError("laser 节点上未找到 LineRenderer");
		}
		else
		{
			existingLineRenderer.useWorldSpace = true;
			existingLineRenderer.positionCount = 2;
			existingLineRenderer.enabled = false;
			existingLineRenderer.alignment = LineAlignment.View;
			existingLineRenderer.numCapVertices = 16;
			existingLineRenderer.numCornerVertices = 8;
			Plugin.Log?.LogInfo("已获取 laser 节点上的 LineRenderer");
		}
		laserMaterial = existingLineRenderer.material;
		beamParticle = GetComponentInChildren<ParticleSystem>(includeInactive: true);
		if (beamParticle != null)
		{
			beamParticle.emission.enabled = false;
			beamParticle.Stop();
			Plugin.Log?.LogInfo("已获取 Particle System_1，默认关闭");
		}
		GameObject gameObject = new GameObject("LaserGlow");
		gameObject.transform.SetParent(transform, worldPositionStays: false);
		glowLineRenderer = gameObject.AddComponent<LineRenderer>();
		glowLineRenderer.positionCount = 2;
		glowLineRenderer.useWorldSpace = true;
		glowLineRenderer.shadowCastingMode = ShadowCastingMode.Off;
		glowLineRenderer.receiveShadows = false;
		glowLineRenderer.startWidth = 0.42f;
		glowLineRenderer.endWidth = 0.6f;
		glowLineRenderer.alignment = LineAlignment.View;
		glowLineRenderer.numCapVertices = 16;
		glowLineRenderer.numCornerVertices = 8;
		Shader shader = Shader.Find("Sprites/Default") ?? Shader.Find("Unlit/Color");
		if (shader != null)
		{
			Material material = new Material(shader)
			{
				renderQueue = 3001
			};
			material.SetInt("_SrcBlend", 5);
			material.SetInt("_DstBlend", 1);
			material.SetInt("_ZWrite", 0);
			glowLineRenderer.material = material;
		}
		glowLineRenderer.startColor = LASER_GLOW_OUTER;
		glowLineRenderer.endColor = new Color(1f, 0.1f, 0.05f, 0.15f);
		SortingGroup sortingGroup = gameObject.AddComponent<SortingGroup>();
		sortingGroup.sortingLayerName = "particle11";
		sortingGroup.sortingOrder = 10001;
		glowLineRenderer.enabled = false;
		GameObject gameObject2 = new GameObject("LaserCore");
		gameObject2.transform.SetParent(transform, worldPositionStays: false);
		coreLineRenderer = gameObject2.AddComponent<LineRenderer>();
		coreLineRenderer.positionCount = 2;
		coreLineRenderer.useWorldSpace = true;
		coreLineRenderer.shadowCastingMode = ShadowCastingMode.Off;
		coreLineRenderer.receiveShadows = false;
		coreLineRenderer.startWidth = 0.08f;
		coreLineRenderer.endWidth = 0.2f;
		coreLineRenderer.alignment = LineAlignment.View;
		coreLineRenderer.numCapVertices = 16;
		coreLineRenderer.numCornerVertices = 8;
		if ((Shader.Find("Sprites/Default") ?? Shader.Find("Unlit/Color")) != null)
		{
			Material material2 = new Material(shader)
			{
				renderQueue = 3003
			};
			material2.SetInt("_SrcBlend", 5);
			material2.SetInt("_DstBlend", 1);
			material2.SetInt("_ZWrite", 0);
			if (material2.HasProperty("_Color"))
			{
				material2.SetColor("_Color", LASER_CORE_WHITE);
			}
			coreLineRenderer.material = material2;
		}
		coreLineRenderer.startColor = LASER_CORE_WHITE;
		coreLineRenderer.endColor = LASER_CORE_WHITE_END;
		gameObject2.AddComponent<SortingGroup>();
		sortingGroup.sortingLayerName = "particle11";
		sortingGroup.sortingOrder = 10003;
		coreLineRenderer.enabled = false;
		CreateStartOrb();
	}

	private void CreateStartOrb()
	{
		Sprite glowCircleSprite = GetGlowCircleSprite();
		startOrbGlow = new GameObject("LaserStartOrbGlow");
		startOrbGlow.transform.SetParent(transform, worldPositionStays: false);
		startOrbGlow.transform.localScale = Vector3.one * 2f;
		startOrbGlowSr = startOrbGlow.AddComponent<SpriteRenderer>();
		startOrbGlowSr.sprite = glowCircleSprite;
		startOrbGlowSr.color = new Color(1f, 0.3f, 0.15f, 0.85f);
		SortingGroup sortingGroup = startOrbGlow.AddComponent<SortingGroup>();
		sortingGroup.sortingLayerName = "particle11";
		sortingGroup.sortingOrder = 10001;
		startOrbCore = new GameObject("LaserStartOrbCore");
		startOrbCore.transform.SetParent(startOrbGlow.transform, worldPositionStays: false);
		startOrbCore.transform.localScale = Vector3.one * 0.5f;
		startOrbCoreSr = startOrbCore.AddComponent<SpriteRenderer>();
		startOrbCoreSr.sprite = glowCircleSprite;
		startOrbCoreSr.color = new Color(1f, 0.95f, 0.85f, 1f);
		SortingGroup sortingGroup2 = startOrbCore.AddComponent<SortingGroup>();
		sortingGroup2.sortingLayerName = "particle11";
		sortingGroup2.sortingOrder = 10002;
		startOrbGlow.SetActive(value: false);
	}

	private void OnDestroy()
	{
		DestroyLightning();
		ClearAllSplashEffects();
	}

	public static void UpdateZombieAttackBoostText(Zombie z, int originalDamage)
	{
		if ((UnityEngine.Object)(object)z == null || originalDamage <= 0)
		{
			return;
		}
		string text = $"AttackBoostText_{((UnityEngine.Object)(object)z).GetInstanceID()}";
		AttackBoostTextTracker component = ((Component)(object)z).GetComponent<AttackBoostTextTracker>();
		if (component != null)
		{
			component.originalDamage = originalDamage;
			return;
		}
		GameObject gameObject = new GameObject(text);
		gameObject.transform.SetParent(((Component)(object)Board.Instance).transform, worldPositionStays: false);
		gameObject.transform.localScale = new Vector3(0.45f, 0.45f, 0.45f);
		TextMeshPro val = gameObject.AddComponent<TextMeshPro>();
		((TMP_Text)val).font = GameAPP.font;
		((TMP_Text)val).fontSize = 8f;
		((TMP_Text)val).fontStyle = (FontStyles)1;
		((TMP_Text)val).alignment = (TextAlignmentOptions)514;
		((Graphic)(object)val).color = Color.red;
		((TMP_Text)val).outlineColor = new Color(0f, 0f, 0f, 1f);
		((TMP_Text)val).outlineWidth = 0.2f;
		MeshRenderer component2 = ((Component)(object)val).GetComponent<MeshRenderer>();
		if (component2 != null)
		{
			component2.sortingLayerName = "particle11";
			component2.sortingOrder = 10000;
		}
		SortingGroup sortingGroup = gameObject.AddComponent<SortingGroup>();
		sortingGroup.sortingLayerName = "particle11";
		sortingGroup.sortingOrder = 10000;
		if (((TMP_Text)val).fontSharedMaterial != null)
		{
			((TMP_Text)val).fontSharedMaterial.renderQueue = 5000;
		}
		((Component)(object)z).gameObject.AddComponent<AttackBoostTextTracker>().Initialize(z, originalDamage, gameObject, val);
	}

	private static Sprite GetGlowCircleSprite()
	{
		if (_glowCircleSprite != null)
		{
			return _glowCircleSprite;
		}
		Texture2D texture2D = new Texture2D(64, 64, TextureFormat.RGBA32, mipChain: false);
		texture2D.filterMode = FilterMode.Bilinear;
		Vector2 b = new Vector2(32f, 32f);
		float num = 32f;
		for (int i = 0; i < 64; i++)
		{
			for (int j = 0; j < 64; j++)
			{
				float num2 = Mathf.Clamp01(Vector2.Distance(new Vector2(j, i), b) / num);
				float a = Mathf.Pow(1f - num2, 1.8f);
				texture2D.SetPixel(j, i, new Color(1f, 1f, 1f, a));
			}
		}
		texture2D.Apply();
		_glowCircleSprite = Sprite.Create(texture2D, new Rect(0f, 0f, 64f, 64f), new Vector2(0.5f, 0.5f), 64f);
		return _glowCircleSprite;
	}

	public void SetDamage(int d)
	{
		baseDamage = d;
		_originalBaseDamage = d;
	}

	public void SetHealMode(bool heal)
	{
		isHealMode = heal;
	}

	public void StartSweep(float duration, Action cb)
	{
		sweepDuration = duration;
		sweepTimer = 0f;
		isSweeping = true;
		onComplete = cb;
		damageTimer = 0f;
		pulseTimer = 0f;
		isEnhancedMode = false;
		_originalBaseDamage = baseDamage;
		if (existingLineRenderer != null)
		{
			existingLineRenderer.startWidth = 0.14f;
			existingLineRenderer.endWidth = 0.35f;
			existingLineRenderer.enabled = true;
			if (glowLineRenderer != null)
			{
				glowLineRenderer.enabled = true;
			}
			if (coreLineRenderer != null)
			{
				coreLineRenderer.enabled = true;
			}
			Color startColor = (isHealMode ? HEAL_GLOW_OUTER : LASER_GLOW_OUTER);
			Color color = (isHealMode ? HEAL_GREEN_CORE : LASER_RED_CORE);
			Color startColor2 = (isHealMode ? HEAL_CORE_WHITE : LASER_CORE_WHITE);
			Color endColor = (isHealMode ? HEAL_CORE_WHITE_END : LASER_CORE_WHITE_END);
			if (existingLineRenderer.material != null)
			{
				existingLineRenderer.material.color = color;
				if (existingLineRenderer.material.HasProperty("_Color"))
				{
					existingLineRenderer.material.SetColor("_Color", color);
				}
				if (existingLineRenderer.material.HasProperty("_TintColor"))
				{
					existingLineRenderer.material.SetColor("_TintColor", color);
				}
			}
			existingLineRenderer.startColor = color;
			existingLineRenderer.endColor = new Color(color.r, color.g, color.b, 0.5f);
			if (glowLineRenderer != null)
			{
				glowLineRenderer.startColor = startColor;
				glowLineRenderer.endColor = new Color(startColor.r, startColor.g, startColor.b, 0.15f);
			}
			if (coreLineRenderer != null)
			{
				coreLineRenderer.startColor = startColor2;
				coreLineRenderer.endColor = endColor;
			}
		}
		if (beamParticle != null)
		{
			beamParticle.emission.enabled = true;
			beamParticle.main.startColor = (isHealMode ? new Color(0.35f, 1f, 0.45f, 0.9f) : new Color(1f, 0.35f, 0.2f, 0.9f));
			beamParticle.Play();
		}
		bulletKiller?.SetActive(v: true);
		InitLightning();
		if (startOrbGlow != null)
		{
			startOrbGlow.SetActive(value: true);
			if (isHealMode)
			{
				startOrbGlowSr.color = new Color(0.3f, 1f, 0.4f, 0.85f);
				startOrbCoreSr.color = new Color(0.85f, 1f, 0.95f, 1f);
			}
			else
			{
				startOrbGlowSr.color = new Color(1f, 0.3f, 0.15f, 0.85f);
				startOrbCoreSr.color = new Color(1f, 0.95f, 0.85f, 1f);
			}
		}
	}

	public void StopSweep()
	{
		if (!isSweeping)
		{
			return;
		}
		if (IsEnhancedModeActive)
		{
			baseDamage = _originalBaseDamage;
			ManualLogSource log = Plugin.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(33, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExInfoLogInterpolatedStringHandler.AppendLiteral("StopSweep: 增强模式结束，baseDamage 还原为 ");
					bepInExInfoLogInterpolatedStringHandler.AppendFormatted(baseDamage);
				}
				log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
			}
		}
		_sweepBoostedZombies.Clear();
		_sweepSpeedBoostedGuards.Clear();
		isSweeping = false;
		isHealMode = false;
		isEnhancedMode = false;
		ignoreRotation = false;
		sweepTimer = 0f;
		damageTimer = 0f;
		pulseTimer = 0f;
		if (existingLineRenderer != null)
		{
			existingLineRenderer.enabled = false;
		}
		if (glowLineRenderer != null)
		{
			glowLineRenderer.enabled = false;
		}
		if (coreLineRenderer != null)
		{
			coreLineRenderer.enabled = false;
		}
		if (beamParticle != null)
		{
			beamParticle.emission.enabled = false;
			beamParticle.Stop();
		}
		bulletKiller?.SetActive(v: false);
		DestroyLightning();
		ClearAllSplashEffects();
		if (startOrbGlow != null)
		{
			startOrbGlow.SetActive(value: false);
		}
		Plugin.Log?.LogInfo("LaserSweepController: StopSweep 已执行");
	}

	private Vector3 GetMouthWorldPosition()
	{
		Vector3 position = transform.position;
		position.x += 0f;
		position.y += 0.35f;
		position.z = -10f;
		return position;
	}

	private Vector2 GetCurrentBeamDirection()
	{
		if (ignoreRotation)
		{
			return new Vector2(-1f, 0f);
		}
		Vector3 right = transform.right;
		return new Vector2(0f - right.x, 0f - right.y).normalized;
	}

	public Vector2 GetLaserEndPosition()
	{
		Vector2 currentBeamDirection = GetCurrentBeamDirection();
		return (Vector2)transform.position + currentBeamDirection * 15f;
	}

	private Vector2 AngleToDir(float deg)
	{
		float f = deg * ((float)Math.PI / 180f);
		return new Vector2(0f - Mathf.Cos(f), Mathf.Sin(f));
	}

	private void Update()
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Invalid comparison between Unknown and I4
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Invalid comparison between Unknown and I4
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Invalid comparison between Unknown and I4
		//IL_0a62: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a70: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a7a: Invalid comparison between Unknown and I4
		//IL_0a7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c8c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c91: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_056d: Unknown result type (might be due to invalid IL or missing references)
		//IL_078a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0824: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ea9: Unknown result type (might be due to invalid IL or missing references)
		//IL_08cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_07da: Unknown result type (might be due to invalid IL or missing references)
		UpdateSplashAnimations();
		_sweepResetTimer += Time.deltaTime;
		if (_sweepResetTimer >= 120f)
		{
			_sweepResetTimer = 0f;
			_sweepBoostedZombies.Clear();
			_sweepSpeedBoostedGuards.Clear();
		}
		if (!isSweeping || (UnityEngine.Object)(object)zombie == null || (int)GameAPP.theGameStatus == 1 || (int)GameAPP.theGameStatus == 3 || (int)GameAPP.theGameStatus == 4)
		{
			return;
		}
		if (((Zombie)zombie).beforeDying)
		{
			StopSweep();
			return;
		}
		sweepTimer += Time.deltaTime;
		float num = Mathf.Clamp01(sweepTimer / sweepDuration);
		Vector3 mouthWorldPosition = GetMouthWorldPosition();
		Vector2 currentBeamDirection = GetCurrentBeamDirection();
		Vector3 vector = mouthWorldPosition + new Vector3(currentBeamDirection.x, currentBeamDirection.y, 0f) * 0.22f;
		vector.z = -10f;
		bool flag = ultimateComponent != null && ultimateComponent.flag1Used;
		Vector3 vector2 = Vector3.zero;
		_ = Vector2.zero;
		RaycastHit2D[] array = new RaycastHit2D[0];
		bool isEnabled = true;
		if (isHealMode)
		{
			_healHitZombie = null;
			int mask = LayerMask.GetMask("Zombie");
			RaycastHit2D[]? array2 = Physics2D.RaycastAll(new Vector2(mouthWorldPosition.x, mouthWorldPosition.y), currentBeamDirection, 15f, mask);
			Array.Sort(array2, (RaycastHit2D raycastHit2D5, RaycastHit2D b) => raycastHit2D5.distance.CompareTo(b.distance));
			bool flag2 = false;
			RaycastHit2D[] array3 = array2;
			for (int num2 = 0; num2 < array3.Length; num2++)
			{
				RaycastHit2D raycastHit2D = array3[num2];
				if (raycastHit2D.collider == null)
				{
					continue;
				}
				Zombie component = raycastHit2D.collider.GetComponent<Zombie>();
				if ((UnityEngine.Object)(object)component == null || (UnityEngine.Object)(object)component == (UnityEngine.Object)(object)zombie || component.beforeDying)
				{
					continue;
				}
				if (component.isMindControlled)
				{
					int instanceID = ((UnityEngine.Object)(object)component).GetInstanceID();
					if (_sweepBoostedZombies.Contains(instanceID))
					{
						continue;
					}
					_sweepBoostedZombies.Add(instanceID);
					component.theAttackDamage /= 3;
					ManualLogSource log = Plugin.Log;
					if (log != null)
					{
						BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(8, 0, ref isEnabled);
						if (isEnabled)
						{
							bepInExInfoLogInterpolatedStringHandler.AppendLiteral("攻击力衰减1/3");
						}
						log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
					}
				}
				else
				{
					if (!((UnityEngine.Object)(object)component != null) || !((UnityEngine.Object)(object)component != (UnityEngine.Object)(object)zombie) || component.beforeDying || component.isMindControlled)
					{
						continue;
					}
					vector2 = new Vector3(raycastHit2D.point.x - 0.5f, raycastHit2D.point.y, -10f);
					flag2 = true;
					_healHitZombie = component;
					if (flag && !isEnhancedMode)
					{
						int instanceID2 = ((UnityEngine.Object)(object)component).GetInstanceID();
						bool num3 = berserkBoostedZombies.ContainsKey(instanceID2) && component.theAttackDamage >= berserkBoostedZombies[instanceID2] * 2;
						bool flag3 = _sweepSpeedBoostedGuards.Contains(instanceID2);
						if (num3 | flag3)
						{
							TryActivateEnhancedMode(doubleDamage: false, "治疗激光触碰已加成僵尸");
						}
					}
					break;
				}
			}
			if (!flag2)
			{
				Vector2 vector3 = new Vector2(mouthWorldPosition.x, mouthWorldPosition.y) + currentBeamDirection * 15f;
				vector2 = new Vector3(vector3.x, vector3.y, -10f);
			}
		}
		else
		{
			array = Physics2D.RaycastAll(new Vector2(mouthWorldPosition.x, mouthWorldPosition.y), currentBeamDirection, 15f, plantLayer.value);
			Array.Sort(array, (RaycastHit2D raycastHit2D5, RaycastHit2D b) => raycastHit2D5.distance.CompareTo(b.distance));
			if (flag)
			{
				int mask2 = LayerMask.GetMask("Zombie");
				RaycastHit2D[]? array4 = Physics2D.RaycastAll(new Vector2(mouthWorldPosition.x, mouthWorldPosition.y), currentBeamDirection, 15f, mask2);
				Array.Sort(array4, (RaycastHit2D raycastHit2D5, RaycastHit2D b) => raycastHit2D5.distance.CompareTo(b.distance));
				bool flag4 = false;
				RaycastHit2D[] array3 = array4;
				for (int num2 = 0; num2 < array3.Length; num2++)
				{
					RaycastHit2D raycastHit2D2 = array3[num2];
					if (raycastHit2D2.collider == null)
					{
						continue;
					}
					Zombie component2 = raycastHit2D2.collider.GetComponent<Zombie>();
					if ((UnityEngine.Object)(object)component2 == null || (UnityEngine.Object)(object)component2 == (UnityEngine.Object)(object)zombie || component2.beforeDying || !((UnityEngine.Object)(object)component2 != null) || !((UnityEngine.Object)(object)component2 != (UnityEngine.Object)(object)zombie) || component2.beforeDying || component2.isMindControlled)
					{
						continue;
					}
					vector2 = new Vector3(raycastHit2D2.point.x, raycastHit2D2.point.y, -10f);
					float x = ((Entity)component2).axis.position.x;
					ManualLogSource log;
					if (((Entity)zombie).axis.position.x - 0.5f < x)
					{
						log = Plugin.Log;
						if (log != null)
						{
							BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(28, 1, ref isEnabled);
							if (isEnabled)
							{
								bepInExInfoLogInterpolatedStringHandler.AppendLiteral("ApplyGuardSpeedBoost: ");
								bepInExInfoLogInterpolatedStringHandler.AppendFormatted<ZombieType>(component2.theZombieType);
								bepInExInfoLogInterpolatedStringHandler.AppendLiteral("右侧僵尸忽略");
							}
							log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
						}
						continue;
					}
					IronGuardGargantuar component3 = ((Component)(object)component2).GetComponent<IronGuardGargantuar>();
					if (component3 != null || component2.theZombieType == Plugin.theNewZombieType_b)
					{
						if ((UnityEngine.Object)(object)component3.zombie == null)
						{
							continue;
						}
						int instanceID3 = ((UnityEngine.Object)(object)component2).GetInstanceID();
						if (!_sweepSpeedBoostedGuards.Contains(instanceID3) && !component3.isInDeathDelay)
						{
							if (!berserkBoostedZombies.ContainsKey(instanceID3))
							{
								berserkBoostedZombies[instanceID3] = component2.theAttackDamage;
							}
							int num4 = berserkBoostedZombies[instanceID3];
							int num5 = num4 * 2;
							if (component2.theAttackDamage < num5)
							{
								float num6 = UnityEngine.Random.Range(0.3f, 0.4f);
								int num7 = (int)((float)num4 * num6);
								component2.theAttackDamage = Mathf.Min(component2.theAttackDamage + num7, num5);
								component2.FlashUpdate(UnityEngine.Time.deltaTime);
								log = Plugin.Log;
								if (log != null)
								{
									BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(64, 3, ref isEnabled);
									if (isEnabled)
									{
										bepInExInfoLogInterpolatedStringHandler.AppendLiteral("ApplyGuardAttackBoost: IronGuardGargantuar 攻击力加成30%-40% (");
										bepInExInfoLogInterpolatedStringHandler.AppendFormatted(component2.theAttackDamage - num7);
										bepInExInfoLogInterpolatedStringHandler.AppendLiteral("→");
										bepInExInfoLogInterpolatedStringHandler.AppendFormatted(component2.theAttackDamage);
										bepInExInfoLogInterpolatedStringHandler.AppendLiteral(", 上限=");
										bepInExInfoLogInterpolatedStringHandler.AppendFormatted(num5);
										bepInExInfoLogInterpolatedStringHandler.AppendLiteral(")");
									}
									log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
								}
							}
							_sweepSpeedBoostedGuards.Add(instanceID3);
						}
						else if (_sweepSpeedBoostedGuards.Contains(instanceID3) && !isEnhancedMode)
						{
							TryActivateEnhancedMode(doubleDamage: true, "守卫僵尸已加成");
						}
						flag4 = true;
						break;
					}
					int instanceID4 = ((UnityEngine.Object)(object)component2).GetInstanceID();
					if (!berserkBoostedZombies.ContainsKey(instanceID4))
					{
						berserkBoostedZombies[instanceID4] = component2.theAttackDamage;
					}
					int num8 = berserkBoostedZombies[instanceID4];
					int num9 = num8 * 2;
					if (component2.theAttackDamage >= num9)
					{
						if (!isEnhancedMode)
						{
							TryActivateEnhancedMode(doubleDamage: true, $"{component2.theZombieType}攻击力已达上限");
						}
						log = Plugin.Log;
						if (log != null)
						{
							BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(34, 1, ref isEnabled);
							if (isEnabled)
							{
								bepInExInfoLogInterpolatedStringHandler.AppendLiteral("ApplyGuardSpeedBoost: ");
								bepInExInfoLogInterpolatedStringHandler.AppendFormatted<ZombieType>(component2.theZombieType);
								bepInExInfoLogInterpolatedStringHandler.AppendLiteral("攻击力已达上限，激光穿透");
							}
							log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
						}
						continue;
					}
					if (_sweepBoostedZombies.Contains(instanceID4))
					{
						if (!isEnhancedMode)
						{
							TryActivateEnhancedMode(doubleDamage: true, $"{component2.theZombieType}本次已加强");
						}
						flag4 = true;
						break;
					}
					float num10 = UnityEngine.Random.Range(0.3f, 0.4f);
					int num11 = (int)((float)num8 * num10);
					component2.theAttackDamage = Mathf.Min(component2.theAttackDamage + num11, num9);
					component2.FlashUpdate(UnityEngine.Time.deltaTime);
					UpdateZombieAttackBoostText(component2, num8);
					_sweepBoostedZombies.Add(instanceID4);
					log = Plugin.Log;
					if (log != null)
					{
						BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(43, 4, ref isEnabled);
						if (isEnabled)
						{
							bepInExInfoLogInterpolatedStringHandler.AppendLiteral("ApplyGuardSpeedBoost: ");
							bepInExInfoLogInterpolatedStringHandler.AppendFormatted<ZombieType>(component2.theZombieType);
							bepInExInfoLogInterpolatedStringHandler.AppendLiteral("增加攻击力30%-40% (");
							bepInExInfoLogInterpolatedStringHandler.AppendFormatted(component2.theAttackDamage - num11);
							bepInExInfoLogInterpolatedStringHandler.AppendLiteral("→");
							bepInExInfoLogInterpolatedStringHandler.AppendFormatted(component2.theAttackDamage);
							bepInExInfoLogInterpolatedStringHandler.AppendLiteral(", 上限=");
							bepInExInfoLogInterpolatedStringHandler.AppendFormatted(num9);
							bepInExInfoLogInterpolatedStringHandler.AppendLiteral(")");
						}
						log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
					}
					flag4 = true;
					break;
				}
				if (!flag4)
				{
					Vector2 vector4 = new Vector2(mouthWorldPosition.x, mouthWorldPosition.y) + currentBeamDirection * 15f;
					vector2 = new Vector3(vector4.x, vector4.y, -10f);
				}
			}
			else
			{
				RaycastHit2D[] array3;
				if (array.Length != 0 && array[0].collider != null)
				{
					int mask3 = LayerMask.GetMask("Plant", "TorchWood");
					RaycastHit2D[]? array5 = Physics2D.RaycastAll(new Vector2(mouthWorldPosition.x, mouthWorldPosition.y), currentBeamDirection, 15f, mask3);
					Array.Sort(array5, (RaycastHit2D raycastHit2D5, RaycastHit2D b) => raycastHit2D5.distance.CompareTo(b.distance));
					array3 = array5;
					for (int num2 = 0; num2 < array3.Length; num2++)
					{
						RaycastHit2D raycastHit2D3 = array3[num2];
						if (!(raycastHit2D3.collider == null))
						{
							Plant component4 = raycastHit2D3.collider.GetComponent<Plant>();
							if (!((UnityEngine.Object)(object)component4 == null) && !component4.dying && !TypeMgr.IsPickaxeStar(component4.thePlantType) && (int)component4.thePlantType != 978 && !TypeMgr.IsCaltrop(component4.thePlantType))
							{
								vector2 = new Vector3(raycastHit2D3.point.x, raycastHit2D3.point.y, -10f);
								break;
							}
						}
					}
				}
				else
				{
					Vector2 vector5 = new Vector2(mouthWorldPosition.x, mouthWorldPosition.y) + currentBeamDirection * 15f;
					vector2 = new Vector3(vector5.x, vector5.y, -10f);
				}
				float distance = Vector2.Distance(new Vector2(mouthWorldPosition.x, mouthWorldPosition.y), new Vector2(vector2.x, vector2.y));
				array = Physics2D.RaycastAll(new Vector2(mouthWorldPosition.x, mouthWorldPosition.y), currentBeamDirection, distance, plantLayer.value);
				Array.Sort(array, (RaycastHit2D raycastHit2D5, RaycastHit2D b) => raycastHit2D5.distance.CompareTo(b.distance));
				int mask4 = LayerMask.GetMask("Zombie");
				RaycastHit2D[]? array6 = Physics2D.RaycastAll(new Vector2(mouthWorldPosition.x, mouthWorldPosition.y), currentBeamDirection, distance, mask4);
				Array.Sort(array6, (RaycastHit2D raycastHit2D5, RaycastHit2D b) => raycastHit2D5.distance.CompareTo(b.distance));
				array3 = array6;
				for (int num2 = 0; num2 < array3.Length; num2++)
				{
					RaycastHit2D raycastHit2D4 = array3[num2];
					if (raycastHit2D4.collider == null)
					{
						continue;
					}
					Zombie component5 = raycastHit2D4.collider.GetComponent<Zombie>();
					if ((UnityEngine.Object)(object)component5 == null || (UnityEngine.Object)(object)component5 == (UnityEngine.Object)(object)zombie || component5.beforeDying || component5.isMindControlled)
					{
						continue;
					}
					float x2 = ((Entity)component5).axis.position.x;
					if (((Entity)zombie).axis.position.x - 0.5f < x2)
					{
						continue;
					}
					IronGuardGargantuar component6 = ((Component)(object)component5).GetComponent<IronGuardGargantuar>();
					ManualLogSource log;
					if (component6 != null || component5.theZombieType == Plugin.theNewZombieType_b)
					{
						if ((UnityEngine.Object)(object)component6.zombie == null)
						{
							continue;
						}
						int instanceID5 = ((UnityEngine.Object)(object)component5).GetInstanceID();
						if (_sweepSpeedBoostedGuards.Contains(instanceID5) || component6.isInDeathDelay)
						{
							continue;
						}
						if (!berserkBoostedZombies.ContainsKey(instanceID5))
						{
							berserkBoostedZombies[instanceID5] = component5.theAttackDamage;
						}
						int num12 = berserkBoostedZombies[instanceID5];
						int num13 = num12 * 2;
						if (component5.theAttackDamage < num13)
						{
							float num14 = UnityEngine.Random.Range(0.3f, 0.4f);
							int num15 = (int)((float)num12 * num14);
							component5.theAttackDamage = Mathf.Min(component5.theAttackDamage + num15, num13);
							component5.FlashUpdate(UnityEngine.Time.deltaTime);
							log = Plugin.Log;
							if (log != null)
							{
								BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(49, 2, ref isEnabled);
								if (isEnabled)
								{
									bepInExInfoLogInterpolatedStringHandler.AppendLiteral("NormalLaser: IronGuardGargantuar 攻击力加成30%-40% (");
									bepInExInfoLogInterpolatedStringHandler.AppendFormatted(component5.theAttackDamage - num15);
									bepInExInfoLogInterpolatedStringHandler.AppendLiteral("→");
									bepInExInfoLogInterpolatedStringHandler.AppendFormatted(component5.theAttackDamage);
									bepInExInfoLogInterpolatedStringHandler.AppendLiteral(")");
								}
								log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
							}
						}
						_sweepSpeedBoostedGuards.Add(instanceID5);
						continue;
					}
					int instanceID6 = ((UnityEngine.Object)(object)component5).GetInstanceID();
					if (!berserkBoostedZombies.ContainsKey(instanceID6))
					{
						berserkBoostedZombies[instanceID6] = component5.theAttackDamage;
					}
					int num16 = berserkBoostedZombies[instanceID6];
					int num17 = num16 * 2;
					if (component5.theAttackDamage >= num17 || _sweepBoostedZombies.Contains(instanceID6))
					{
						continue;
					}
					float num18 = UnityEngine.Random.Range(0.3f, 0.4f);
					int num19 = (int)((float)num16 * num18);
					component5.theAttackDamage = Mathf.Min(component5.theAttackDamage + num19, num17);
					component5.FlashUpdate(UnityEngine.Time.deltaTime);
					UpdateZombieAttackBoostText(component5, num16);
					_sweepBoostedZombies.Add(instanceID6);
					log = Plugin.Log;
					if (log != null)
					{
						BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(30, 3, ref isEnabled);
						if (isEnabled)
						{
							bepInExInfoLogInterpolatedStringHandler.AppendLiteral("NormalLaser: ");
							bepInExInfoLogInterpolatedStringHandler.AppendFormatted<ZombieType>(component5.theZombieType);
							bepInExInfoLogInterpolatedStringHandler.AppendLiteral(" 攻击力加成30%-40% (");
							bepInExInfoLogInterpolatedStringHandler.AppendFormatted(component5.theAttackDamage - num19);
							bepInExInfoLogInterpolatedStringHandler.AppendLiteral("→");
							bepInExInfoLogInterpolatedStringHandler.AppendFormatted(component5.theAttackDamage);
							bepInExInfoLogInterpolatedStringHandler.AppendLiteral(")");
						}
						log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
					}
				}
			}
		}
		Vector3 vector6 = vector;
		if (Vector2.Dot(vector2 - vector6, currentBeamDirection) <= 0f)
		{
			vector6 = mouthWorldPosition;
		}
		if (existingLineRenderer != null)
		{
			existingLineRenderer.enabled = true;
			Vector3 vector7 = vector6;
			pulseTimer += Time.deltaTime * 3f;
			float num20 = ((IsEnhancedModeActive && isHealMode) ? 1f : 0f);
			float num21 = 1f + num20 * 1.5f;
			float num22 = Mathf.Sin(pulseTimer * num21) * (0.04f + num20 * 0.06f);
			float num23 = 1f + Mathf.Sin(pulseTimer * 2f) * (0.18f + num20 * 0.18f);
			float num24 = 1f + num20 * 0.2f;
			Color color;
			if (IsEnhancedModeActive)
			{
				color = (isHealMode ? ENHANCED_HEAL_CORE : ENHANCED_BLUE_CORE);
			}
			else
			{
				color = (isHealMode ? HEAL_GREEN_CORE : LASER_RED_CORE);
			}
			Color color2;
			if (IsEnhancedModeActive)
			{
				color2 = (isHealMode ? ENHANCED_HEAL_GLOW : ENHANCED_GLOW_OUTER);
			}
			else
			{
				color2 = (isHealMode ? HEAL_GLOW_OUTER : LASER_GLOW_OUTER);
			}
			Color color3;
			if (IsEnhancedModeActive)
			{
				color3 = (isHealMode ? ENHANCED_HEAL_WHITE : ENHANCED_CORE_WHITE);
			}
			else
			{
				color3 = (isHealMode ? HEAL_CORE_WHITE : LASER_CORE_WHITE);
			}
			Color color4;
			if (IsEnhancedModeActive)
			{
				color4 = (isHealMode ? ENHANCED_HEAL_WHITE_END : ENHANCED_CORE_WHITE_END);
			}
			else
			{
				color4 = (isHealMode ? HEAL_CORE_WHITE_END : LASER_CORE_WHITE_END);
			}
			Color color5 = new Color(Mathf.Clamp01(color.r * num23), Mathf.Clamp01(color.g * num23), Mathf.Clamp01(color.b * num23), 1f);
			existingLineRenderer.startWidth = (0.14f + num22 * 0.5f) * num24;
			existingLineRenderer.endWidth = (0.35f + num22) * num24;
			existingLineRenderer.startColor = color5;
			existingLineRenderer.endColor = new Color(color5.r, color5.g * 0.5f, color5.b * 0.5f, 0.6f);
			if (existingLineRenderer.material != null)
			{
				if (existingLineRenderer.material.HasProperty("_Color"))
				{
					existingLineRenderer.material.SetColor("_Color", color5);
				}
				if (existingLineRenderer.material.HasProperty("_TintColor"))
				{
					existingLineRenderer.material.SetColor("_TintColor", color5);
				}
			}
			existingLineRenderer.SetPosition(0, vector7);
			existingLineRenderer.SetPosition(1, vector2);
			bulletKiller?.UpdateCollider(vector7, vector2);
			if (bulletKiller != null)
			{
				bulletKiller.CurrentDamage = baseDamage;
			}
			if (glowLineRenderer != null)
			{
				glowLineRenderer.startWidth = (0.42f + num22 * 1.2f) * num24;
				glowLineRenderer.endWidth = (0.6f + num22 * 1.5f) * num24;
				float num25 = ((IsEnhancedModeActive && isHealMode) ? (0.7f + Mathf.Abs(Mathf.Sin(pulseTimer * num21)) * 0.25f) : (0.3f + Mathf.Abs(Mathf.Sin(pulseTimer)) * 0.15f));
				glowLineRenderer.startColor = new Color(color2.r, color2.g, color2.b, num25);
				glowLineRenderer.endColor = new Color(color2.r, color2.g, color2.b, num25 * 0.5f);
				glowLineRenderer.SetPosition(0, vector7);
				glowLineRenderer.SetPosition(1, vector2);
			}
			if (coreLineRenderer != null)
			{
				float startWidth = (0.08f + Mathf.Abs(num22) * 0.3f) * num24;
				coreLineRenderer.startWidth = startWidth;
				coreLineRenderer.endWidth = (0.2f + Mathf.Abs(num22) * 0.5f) * num24;
				float num26 = 0.85f + Mathf.Sin(pulseTimer * 3f) * (0.12f + num20 * 0.1f);
				coreLineRenderer.startColor = new Color(color3.r, color3.g, color3.b, num26);
				coreLineRenderer.endColor = new Color(color4.r, color4.g, color4.b, num26 * 0.8f);
				coreLineRenderer.SetPosition(0, vector7);
				coreLineRenderer.SetPosition(1, vector2);
			}
			UpdateLightning(vector7, vector2);
		}
		if (beamParticle != null)
		{
			beamParticle.transform.position = vector2;
		}
		if (startOrbGlow != null && startOrbGlow.activeSelf)
		{
			Vector2 currentBeamDirection2 = GetCurrentBeamDirection();
			float num27 = 0.05f;
			Vector3 position = new Vector3(vector.x + currentBeamDirection2.x * num27, vector.y + currentBeamDirection2.y * num27, -10f);
			startOrbGlow.transform.position = position;
			float num28 = 2f + Mathf.Sin(pulseTimer * 2f) * 0.4f;
			startOrbGlow.transform.localScale = Vector3.one * num28;
			if (startOrbGlowSr != null && startOrbCoreSr != null)
			{
				float a = 0.75f + Mathf.Sin(pulseTimer * 2.5f) * 0.2f;
				float a2 = 0.95f + Mathf.Sin(pulseTimer * 3f) * 0.05f;
				if (isHealMode)
				{
					startOrbGlowSr.color = new Color(0.3f, 1f, 0.4f, a);
					startOrbCoreSr.color = new Color(0.85f, 1f, 0.95f, a2);
				}
				else
				{
					startOrbGlowSr.color = new Color(1f, 0.3f, 0.15f, a);
					startOrbCoreSr.color = new Color(1f, 0.95f, 0.85f, a2);
				}
			}
		}
		damageTimer += Time.deltaTime;
		float num29 = ((ultimateComponent != null && ultimateComponent.flag2Used) ? 0.3f : 0.5f);
		if (damageTimer >= num29)
		{
			damageTimer = 0f;
			if (isHealMode)
			{
				TriggerSplash(new Vector2(vector2.x, vector2.y), null);
			}
			else
			{
				ApplyDamage(array, flag);
			}
		}
		if (num >= 1f)
		{
			if (onComplete != null)
			{
				Action action = onComplete;
				onComplete = null;
				action();
			}
			StopSweep();
		}
	}

	private void SetupLineRenderer(LineRenderer lr, float startW, float endW, int sortOrder)
	{
		lr.positionCount = 2;
		lr.useWorldSpace = true;
		lr.shadowCastingMode = ShadowCastingMode.Off;
		lr.receiveShadows = false;
		lr.startWidth = startW;
		lr.endWidth = endW;
		lr.numCapVertices = 16;
		lr.numCornerVertices = 8;
		Shader shader = Shader.Find("Sprites/Default") ?? Shader.Find("Unlit/Color");
		if (shader != null)
		{
			Material material = new Material(shader)
			{
				renderQueue = 3000 + sortOrder
			};
			material.SetInt("_SrcBlend", 5);
			material.SetInt("_DstBlend", 1);
			material.SetInt("_ZWrite", 0);
			lr.material = material;
		}
		SortingGroup sortingGroup = lr.gameObject.AddComponent<SortingGroup>();
		sortingGroup.sortingLayerName = "particle11";
		sortingGroup.sortingOrder = sortOrder;
	}

	private void ApplySplitLaserDamage(Vector2 start, Vector2 dir, float length, int damage)
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Invalid comparison between Unknown and I4
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Invalid comparison between Unknown and I4
		RaycastHit2D[]? array = Physics2D.RaycastAll(start, dir, length, plantLayer.value);
		Array.Sort(array, (RaycastHit2D a, RaycastHit2D b) => a.distance.CompareTo(b.distance));
		bool flag = false;
		RaycastHit2D[] array2 = array;
		for (int num = 0; num < array2.Length; num++)
		{
			RaycastHit2D raycastHit2D = array2[num];
			if ((raycastHit2D.collider == null) | flag)
			{
				break;
			}
			if (raycastHit2D.collider.TryGetComponent<Plant>(out var component) && !((UnityEngine.Object)(object)component == null) && !component.dying && !TypeMgr.IsPickaxeStar(component.thePlantType))
			{
				if ((int)component.thePlantType == 251 && (int)component.theStatus == 27)
				{
					flag = true;
					continue;
				}
				((Entity)component).TakeDamage(damage, (IDamageMaker)null, (DamageType)0, (PlantType)(-1), false);
				component.FlashOnce();
				TriggerSplash(raycastHit2D.point, component);
				flag = true;
			}
		}
	}

	private void InitLightning()
	{
		DestroyLightning();
		lightningLines = new LineRenderer[2];
		for (int i = 0; i < 2; i++)
		{
			GameObject gameObject = new GameObject($"LaserLightning_{i}");
			gameObject.transform.SetParent(transform);
			LineRenderer lineRenderer = gameObject.AddComponent<LineRenderer>();
			lineRenderer.positionCount = 14;
			lineRenderer.startWidth = 0.05f;
			lineRenderer.endWidth = 0.025f;
			lineRenderer.useWorldSpace = true;
			lineRenderer.shadowCastingMode = ShadowCastingMode.Off;
			lineRenderer.receiveShadows = false;
			Gradient gradient = new Gradient();
			gradient.SetKeys(new GradientColorKey[3]
			{
				new GradientColorKey(new Color(1f, 0.45f, 0.25f), 0f),
				new GradientColorKey(new Color(1f, 0.95f, 0.85f), 0.5f),
				new GradientColorKey(new Color(1f, 0.45f, 0.25f), 1f)
			}, new GradientAlphaKey[4]
			{
				new GradientAlphaKey(0f, 0f),
				new GradientAlphaKey(0.9f, 0.1f),
				new GradientAlphaKey(0.9f, 0.9f),
				new GradientAlphaKey(0f, 1f)
			});
			lineRenderer.colorGradient = gradient;
			if (Plugin.lightningPrefab != null)
			{
				Material material = Plugin.lightningPrefab.transform.Find("glow").GetComponent<ParticleSystemRenderer>().material;
				lineRenderer.material = material;
			}
			SortingGroup sortingGroup = gameObject.AddComponent<SortingGroup>();
			sortingGroup.sortingLayerName = "particle11";
			sortingGroup.sortingOrder = 10002;
			lightningLines[i] = lineRenderer;
		}
	}

	private void UpdateLightning(Vector3 start, Vector3 end)
	{
		if (lightningLines == null)
		{
			return;
		}
		Vector3 normalized = (end - start).normalized;
		Vector3 vector = Vector3.Cross(normalized, Vector3.forward).normalized;
		if (vector == Vector3.zero)
		{
			vector = Vector3.up;
		}
		for (int i = 0; i < lightningLines.Length; i++)
		{
			LineRenderer lineRenderer = lightningLines[i];
			if (!(lineRenderer == null))
			{
				float num = (float)i * (float)Math.PI;
				for (int j = 0; j < 14; j++)
				{
					float num2 = (float)j / 13f;
					float num3 = (Mathf.PerlinNoise(num2 * 5f + Time.time * 22f * 0.08f + (float)i * 3.7f, Time.time * 22f * 0.05f + (float)i) - 0.5f) * 2f * 0.55f;
					Vector3 vector2 = Quaternion.AngleAxis((Time.time * 22f + num + num2 * (float)Math.PI * 3f) * 57.29578f, normalized) * vector;
					Vector3 position = Vector3.Lerp(start, end, num2) + vector2 * num3;
					lineRenderer.SetPosition(j, position);
				}
				float num4 = 0.4f + 0.6f * Mathf.Abs(Mathf.Sin(Time.time * 22f * 0.9f + num));
				Color endColor = (lineRenderer.startColor = ((IsEnhancedModeActive && isHealMode) ? new Color(1f, 0.7f + num4 * 0.3f, 0f + num4 * 0.2f, num4 * 0.95f) : new Color(1f, 0.5f + num4 * 0.45f, 0.35f + num4 * 0.55f, num4 * 0.9f)));
				lineRenderer.endColor = endColor;
				float num5 = ((IsEnhancedModeActive && isHealMode) ? 1.8f : 1f);
				lineRenderer.startWidth = (0.05f + num4 * 0.08f) * num5;
				lineRenderer.endWidth = (0.025f + num4 * 0.04f) * num5;
			}
		}
	}

	private void DestroyLightning()
	{
		if (lightningLines == null)
		{
			return;
		}
		LineRenderer[] array = lightningLines;
		foreach (LineRenderer lineRenderer in array)
		{
			if (lineRenderer != null)
			{
				UnityEngine.Object.Destroy(lineRenderer.gameObject);
			}
		}
		lightningLines = null;
	}

	private void ApplyDamage(RaycastHit2D[] hits, bool isBerserkMode = false)
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Invalid comparison between Unknown and I4
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Invalid comparison between Unknown and I4
		if (hits == null || hits.Length == 0)
		{
			return;
		}
		for (int i = 0; i < hits.Length; i++)
		{
			RaycastHit2D raycastHit2D = hits[i];
			if (raycastHit2D.collider == null)
			{
				break;
			}
			if (raycastHit2D.collider.TryGetComponent<Zombie>(out var component) && (UnityEngine.Object)(object)component != null && !component.beforeDying && component.isMindControlled)
			{
				((Entity)component).TakeDamage(baseDamage, (IDamageMaker)null, (DamageType)0, (PlantType)(-1), false);
			}
			if (raycastHit2D.collider.TryGetComponent<Plant>(out var component2) && !((UnityEngine.Object)(object)component2 == null) && !component2.dying && !TypeMgr.IsPickaxeStar(component2.thePlantType) && (isBerserkMode || (int)component2.thePlantType != 251 || (int)component2.theStatus != 27))
			{
				if ((UnityEngine.Object)(object)component2.Pumpkin == null || component2.plantTag.pumpkinPlant)
				{
					((Entity)component2).TakeDamage(baseDamage, (IDamageMaker)null, (DamageType)0, (PlantType)(-1), false);
					component2.FlashOnce();
				}
				if (!isBerserkMode)
				{
					TriggerSplash(raycastHit2D.point, component2);
				}
			}
		}
	}

	private void ApplyMindControlledZombieDamage(Vector2 start, Vector2 end)
	{
		Vector2 vector = end - start;
		float magnitude = vector.magnitude;
		if (magnitude <= 0.01f)
		{
			return;
		}
		int mask = LayerMask.GetMask("Zombie");
		RaycastHit2D[]? array = Physics2D.RaycastAll(start, vector.normalized, magnitude, mask);
		HashSet<int> hashSet = new HashSet<int>();
		RaycastHit2D[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			RaycastHit2D raycastHit2D = array2[i];
			if (raycastHit2D.collider == null || !raycastHit2D.collider.TryGetComponent<Zombie>(out var component) || (UnityEngine.Object)(object)component == null || (UnityEngine.Object)(object)component == (UnityEngine.Object)(object)zombie || component.beforeDying || !component.isMindControlled)
			{
				continue;
			}
			int instanceID = ((UnityEngine.Object)(object)component).GetInstanceID();
			if (hashSet.Contains(instanceID))
			{
				continue;
			}
			hashSet.Add(instanceID);
			((Entity)component).TakeDamage(baseDamage, (IDamageMaker)null, (DamageType)0, (PlantType)(-1), false);
			ManualLogSource log = Plugin.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(46, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExInfoLogInterpolatedStringHandler.AppendLiteral("ApplyMindControlledZombieDamage: 对被魅惑僵尸造成激光伤害 ");
					bepInExInfoLogInterpolatedStringHandler.AppendFormatted(baseDamage);
				}
				log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
			}
		}
	}

	private void TryActivateEnhancedMode(bool doubleDamage, string reason)
	{
		if (IsEnhancedModeActive || ultimateComponent == null || !ultimateComponent.flag1Used)
		{
			return;
		}
		isEnhancedMode = true;
		if (doubleDamage)
		{
			baseDamage *= 2;
		}
		string t = (doubleDamage ? $"攻击力翻倍={baseDamage}" : "治疗量翻倍");
		ManualLogSource log = Plugin.Log;
		if (log != null)
		{
			bool isEnabled = true;
			BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(9, 2, ref isEnabled);
			if (isEnabled)
			{
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("增强模式激活（");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(reason);
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("）：");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(t);
			}
			log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
		}
	}

	public bool IsEnhancedModeEnabled()
	{
		return IsEnhancedModeActive;
	}

	private void TriggerSplash(Vector2 hitPoint, Plant hitPlant)
	{
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Invalid comparison between Unknown and I4
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Invalid comparison between Unknown and I4
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		SpawnSplashEffect(hitPoint);
		Collider2D[] array;
		if (isHealMode)
		{
			array = Physics2D.OverlapCircleAll(hitPoint, 1f);
			foreach (Collider2D collider2D in array)
			{
				if (collider2D == null || !collider2D.TryGetComponent<Zombie>(out var component) || (UnityEngine.Object)(object)component == null || component.beforeDying || component.isMindControlled)
				{
					continue;
				}
				int num = (int)((float)component.TotalAllHealth * 0.01f);
				if (IsEnhancedModeActive)
				{
					num *= 2;
				}
				int num2 = Mathf.RoundToInt(num);
				component.Recover((float)num2);
				ManualLogSource log = Plugin.Log;
				if (log != null)
				{
					bool isEnabled = true;
					BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(29, 2, ref isEnabled);
					if (isEnabled)
					{
						bepInExInfoLogInterpolatedStringHandler.AppendLiteral("TriggerSplash: 治疗模式溅射治疗僵尸 ");
						bepInExInfoLogInterpolatedStringHandler.AppendFormatted<ZombieType>(component.theZombieType);
						bepInExInfoLogInterpolatedStringHandler.AppendLiteral("，回复");
						bepInExInfoLogInterpolatedStringHandler.AppendFormatted(num2);
					}
					log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
				}
				SpawnSplashEffect(((Component)(object)component).transform.position, isSecondary: true);
			}
			return;
		}
		Collider2D[]? array2 = Physics2D.OverlapCircleAll(hitPoint, 1f, plantLayer.value);
		int num3 = Mathf.RoundToInt((float)baseDamage * UnityEngine.Random.Range(0.3f, 0.5f));
		array = array2;
		foreach (Collider2D collider2D2 in array)
		{
			if (collider2D2 == null)
			{
				continue;
			}
			if (collider2D2.TryGetComponent<Zombie>(out var component2) && (UnityEngine.Object)(object)component2 != null && !component2.beforeDying && component2.isMindControlled)
			{
				((Entity)component2).TakeDamage(baseDamage, (IDamageMaker)null, (DamageType)6, (PlantType)(-1), false);
			}
			if (collider2D2.TryGetComponent<Plant>(out var component3) && !((UnityEngine.Object)(object)component3 == null) && !component3.dying && !((UnityEngine.Object)(object)component3 == (UnityEngine.Object)(object)hitPlant) && ((int)component3.thePlantType != 251 || (int)component3.theStatus != 27))
			{
				if ((UnityEngine.Object)(object)component3.Pumpkin == null || component3.plantTag.pumpkinPlant)
				{
					((Entity)component3).TakeDamage(num3, (IDamageMaker)null, (DamageType)0, (PlantType)(-1), false);
					component3.FlashOnce();
				}
				SpawnSplashEffect(((Component)(object)component3).transform.position, isSecondary: true);
			}
		}
	}

	private void SpawnSplashEffect(Vector2 center, bool isSecondary = false)
	{
		try
		{
			int num = (isSecondary ? 3 : 7);
			float maxInclusive = (isSecondary ? 0.3f : 0.7f);
			float duration = (isSecondary ? 0.35f : 0.55f);
			float minInclusive = (isSecondary ? 0.08f : 0.12f);
			float maxInclusive2 = (isSecondary ? 0.2f : 0.45f);
			GameObject gameObject = new GameObject("LaserSplash");
			gameObject.transform.position = new Vector3(center.x, center.y, -10f);
			Sprite glowCircleSprite = GetGlowCircleSprite();
			OrbData[] array = new OrbData[num];
			Color color;
			Color color2;
			if (isHealMode)
			{
				color = new Color(0.22f, 1f, 0.3f, 0.55f);
				color2 = new Color(0.72f, 1f, 0.8f, 0.95f);
			}
			else
			{
				color = new Color(1f, 0.22f, 0.1f, 0.55f);
				color2 = new Color(1f, 0.8f, 0.72f, 0.95f);
			}
			for (int i = 0; i < num; i++)
			{
				float f = UnityEngine.Random.Range(0f, 360f) * ((float)Math.PI / 180f);
				float num2 = UnityEngine.Random.Range(0f, maxInclusive);
				Vector2 startPos = new Vector2(Mathf.Cos(f), Mathf.Sin(f)) * num2;
				float num3 = UnityEngine.Random.Range(minInclusive, maxInclusive2);
				float num4 = UnityEngine.Random.Range(0.6f, 2f);
				Vector2 velocity = new Vector2(Mathf.Cos(f), Mathf.Sin(f)) * num4;
				GameObject gameObject2 = new GameObject($"Orb_{i}");
				gameObject2.transform.SetParent(gameObject.transform, worldPositionStays: false);
				gameObject2.transform.localPosition = new Vector3(startPos.x, startPos.y, 0f);
				gameObject2.transform.localScale = Vector3.one * num3 * 1.8f;
				SpriteRenderer spriteRenderer = gameObject2.AddComponent<SpriteRenderer>();
				spriteRenderer.sprite = glowCircleSprite;
				spriteRenderer.color = color;
				SortingGroup sortingGroup = gameObject2.AddComponent<SortingGroup>();
				sortingGroup.sortingLayerName = "particle11";
				sortingGroup.sortingOrder = 10000;
				GameObject gameObject3 = new GameObject("Core");
				gameObject3.transform.SetParent(gameObject2.transform, worldPositionStays: false);
				gameObject3.transform.localScale = Vector3.one * 0.48f;
				SpriteRenderer spriteRenderer2 = gameObject3.AddComponent<SpriteRenderer>();
				spriteRenderer2.sprite = glowCircleSprite;
				spriteRenderer2.color = color2;
				SortingGroup sortingGroup2 = gameObject3.AddComponent<SortingGroup>();
				sortingGroup2.sortingLayerName = "particle11";
				sortingGroup2.sortingOrder = 10001;
				array[i] = new OrbData
				{
					go = gameObject2,
					glowSr = spriteRenderer,
					coreSr = spriteRenderer2,
					startPos = startPos,
					velocity = velocity,
					startSize = num3 * 1.8f
				};
			}
			pendingSplashes.Add(new SplashUpdateData
			{
				root = gameObject,
				rays = null,
				glow = null,
				duration = duration,
				startTime = Time.time,
				orbs = array
			});
		}
		catch (Exception ex)
		{
			ManualLogSource log = Plugin.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(19, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("SpawnSplashEffect: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	private float[] GenerateAngles(int count)
	{
		float[] array = new float[count];
		for (int i = 0; i < count; i++)
		{
			array[i] = 360f / (float)count * (float)i * ((float)Math.PI / 180f);
		}
		return array;
	}

	private void FadeOutSplash(GameObject root, LineRenderer[] rays, LineRenderer glow, float maxLength, float duration)
	{
		if (!(root == null))
		{
			float time = Time.time;
			InvokeRepeating_FadeStep(root, rays, glow, maxLength, duration, time);
		}
	}

	private void InvokeRepeating_FadeStep(GameObject root, LineRenderer[] rays, LineRenderer glow, float maxLength, float duration, float startTime)
	{
		if (root == null)
		{
			return;
		}
		float num = Mathf.Clamp01((Time.time - startTime) / duration);
		float num2 = Mathf.Lerp(0f, maxLength, num);
		float a = Mathf.Lerp(1f, 0f, num);
		foreach (LineRenderer lineRenderer in rays)
		{
			if (!(lineRenderer == null))
			{
				lineRenderer.SetPosition(1, lineRenderer.GetPosition(1).normalized * num2);
				Color startColor = lineRenderer.startColor;
				startColor.a = a;
				lineRenderer.startColor = startColor;
				Color endColor = lineRenderer.endColor;
				endColor.a = 0f;
				lineRenderer.endColor = endColor;
			}
		}
		if (glow != null)
		{
			float endWidth = (glow.startWidth = Mathf.Lerp(glow.startWidth, 0f, num));
			glow.endWidth = endWidth;
			Color startColor2 = glow.startColor;
			startColor2.a = a;
			glow.startColor = startColor2;
			Color endColor2 = glow.endColor;
			endColor2.a = a;
			glow.endColor = endColor2;
		}
		if (num < 1f)
		{
			float time = 0.016f;
			Invoke("DoNothing", time);
			pendingSplashes.Add(new SplashUpdateData
			{
				root = root,
				rays = rays,
				glow = glow,
				maxLength = maxLength,
				duration = duration,
				startTime = startTime
			});
		}
		else if (root != null)
		{
			UnityEngine.Object.Destroy(root);
		}
	}

	private void DoNothing()
	{
	}

	private void ClearAllSplashEffects()
	{
		foreach (SplashUpdateData pendingSplash in pendingSplashes)
		{
			if (pendingSplash.root != null)
			{
				UnityEngine.Object.Destroy(pendingSplash.root);
			}
		}
		pendingSplashes.Clear();
	}

	private void UpdateSplashAnimations()
	{
		if (pendingSplashes.Count == 0)
		{
			return;
		}
		for (int num = pendingSplashes.Count - 1; num >= 0; num--)
		{
			SplashUpdateData splashUpdateData = pendingSplashes[num];
			if (splashUpdateData.root == null)
			{
				pendingSplashes.RemoveAt(num);
			}
			else
			{
				float num2 = Time.time - splashUpdateData.startTime;
				float num3 = Mathf.Clamp01(num2 / splashUpdateData.duration);
				float num4 = Mathf.Lerp(1f, 0f, num3);
				if (splashUpdateData.orbs != null)
				{
					OrbData[] orbs = splashUpdateData.orbs;
					foreach (OrbData orbData in orbs)
					{
						if (!(orbData.go == null))
						{
							Vector2 vector = orbData.startPos + orbData.velocity * num2 * (1f - num3 * 0.5f);
							orbData.go.transform.localPosition = new Vector3(vector.x, vector.y, 0f);
							float num5 = ((num3 < 0.4f) ? Mathf.Lerp(1f, 1.35f, num3 / 0.4f) : Mathf.Lerp(1.35f, 0f, (num3 - 0.4f) / 0.6f));
							orbData.go.transform.localScale = Vector3.one * orbData.startSize * num5;
							if (orbData.glowSr != null)
							{
								Color color = orbData.glowSr.color;
								color.a = 0.55f * num4;
								orbData.glowSr.color = color;
							}
							if (orbData.coreSr != null)
							{
								Color color2 = orbData.coreSr.color;
								color2.a = 0.95f * num4;
								orbData.coreSr.color = color2;
							}
						}
					}
				}
				if (num3 >= 1f)
				{
					if (splashUpdateData.root != null)
					{
						UnityEngine.Object.Destroy(splashUpdateData.root);
					}
					pendingSplashes.RemoveAt(num);
				}
			}
		}
	}

	private IEnumerator HitSplash(Vector2 pos)
	{
		GameObject root = new GameObject("HitSplash");
		root.transform.position = new Vector3(pos.x, pos.y, -10f);
		SortingGroup sortingGroup = root.AddComponent<SortingGroup>();
		sortingGroup.sortingLayerName = "particle11";
		sortingGroup.sortingOrder = 10001;
		SpriteRenderer[] srs = new SpriteRenderer[6];
		float[] angs = new float[6];
		float[] spds = new float[6];
		for (int i = 0; i < 6; i++)
		{
			GameObject gameObject = new GameObject("p");
			gameObject.transform.SetParent(root.transform, worldPositionStays: false);
			gameObject.transform.localScale = Vector3.one * UnityEngine.Random.Range(0.06f, 0.14f);
			srs[i] = gameObject.AddComponent<SpriteRenderer>();
			srs[i].color = new Color(0.5f, 1f, 0.3f, 0.9f);
			SortingGroup sortingGroup2 = gameObject.AddComponent<SortingGroup>();
			sortingGroup2.sortingLayerName = "particle11";
			sortingGroup2.sortingOrder = 10002;
			angs[i] = UnityEngine.Random.Range(0f, 360f);
			spds[i] = UnityEngine.Random.Range(1.5f, 3.5f);
		}
		float elapsed = 0f;
		float dur = 0.25f;
		while (elapsed < dur && root != null)
		{
			elapsed += Time.deltaTime;
			float num = elapsed / dur;
			for (int j = 0; j < 6; j++)
			{
				if (!(srs[j] == null))
				{
					float f = angs[j] * ((float)Math.PI / 180f);
					srs[j].transform.localPosition = new Vector3(Mathf.Cos(f) * spds[j] * num, Mathf.Sin(f) * spds[j] * num, 0f);
					Color color = srs[j].color;
					color.a = Mathf.Lerp(0.9f, 0f, num);
					srs[j].color = color;
				}
			}
			yield return null;
		}
		if (root != null)
		{
			UnityEngine.Object.Destroy(root);
		}
	}
}
