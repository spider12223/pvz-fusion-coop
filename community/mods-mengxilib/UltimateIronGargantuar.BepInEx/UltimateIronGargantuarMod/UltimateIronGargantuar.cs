using Il2Cpp;
using MelonLoader;
using System;
using System.Collections;
using System.Collections.Generic;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP.Utils;
using Il2CppSystem.Collections.Generic;
using MengxiLib.MelonLoader;
using UnityEngine;
using UnityEngine.Rendering;

namespace UltimateIronGargantuarMod;

public class UltimateIronGargantuar : MonoBehaviour
{
	private Animator anim;

	private bool isInitialized;

	private float originalSpeed;

	private float speed = 0.005f;

	public System.Collections.Generic.List<Zombie> summonZombies = new System.Collections.Generic.List<Zombie>();

	private GodzillaLaserComponent laserComponent;

	private Transform laserNode;

	public bool isLaserActive;

	private float laserCooldownTimer = UnityEngine.Random.Range(0f, 15f);

	private const float LASER_COOLDOWN = 55f;

	private const float BERSERK_LASER_COOLDOWN = 40f;

	private const float LASER_MIN_DUR = 5f;

	private const float LASER_MAX_DUR = 10f;

	public bool isRandomLaserActive;

	private float randomLaserCooldownTimer = UnityEngine.Random.Range(0f, 15f);

	private const float RANDOM_LASER_COOLDOWN = 55f;

	private const float RANDOM_LASER_DURATION = 15f;

	public bool isHealLaserActive;

	private float healLaserCooldownTimer;

	private const float HEAL_LASER_COOLDOWN = 55f;

	private const float HEAL_LASER_DURATION = 14f;

	private Zombie currentHealTarget;

	public static System.Collections.Generic.HashSet<int> healingZombieIds = new System.Collections.Generic.HashSet<int>();

	public bool isLaser1Active;

	private float laser1CooldownTimer = UnityEngine.Random.Range(0f, 15f);

	private const float LASER1_COOLDOWN = 55f;

	private const float LASER1_TOTAL_DURATION = 16f;

	private const float LASER1_START_TIME = 0.3f;

	private const float LASER1_END_TIME = 14f;

	private const float LASER1_FIRE_DURATION = 13.7f;

	private const float LASER1_END_LOCK_DURATION = 4f;

	public bool isKickActive;

	private float kickCooldownTimer;

	private const float KICK_COOLDOWN = 10f;

	private const float KICK_RANGE = 1.4f;

	private const float KICK_ANIM_DURATION = 1.5f;

	private const float NORMAL_SPEED_MUL = 1f;

	private const float BERSERK_SPEED_MUL = 2f;

	private float crushTimer;

	private const float CRUSH_INTERVAL = 1f;

	private const int CRUSH_DAMAGE = 1000;

	private float laserFlameTimer;

	private Vector2 lastFlamePos;

	private const float FLAME_INTERVAL = 0.3f;

	private const float MIN_FLAME_DIST = 0.5f;

	private Animator animator;

	private Rigidbody2D rb;

	private float rootMotionTargetX;

	private bool rootMotionInited;

	private const float MAX_WALK_SPEED = 0.4f;

	private const float WALK_CROSSFADE_BLEND = 0.15f;

	private const float WALK_LOOP_THRESHOLD = 0.88f;

	private bool isCrossFading;

	public bool isSmashActive;

	private float smashCooldownTimer;

	private const float SMASH_COOLDOWN = 20f;

	private const float SMASH_TOTAL_DURATION = 2f;

	private const float SMASH_HIT_TIME = 1.5f;

	private Vector3 lastDeltaPosition = Vector3.zero;

	private const float MAX_DELTA_PER_FRAME = 0.02f;

	public bool isGrapActive;

	private float grapCooldownTimer;

	private const float GRAP_COOLDOWN = 10f;

	private const float GRAP_TOTAL_DURATION = 2f;

	private const float GRAP_HIT_TIME = 1.5f;

	private const float GRAP_SEARCH_RADIUS_X = 3f;

	private const float GRAP_SEARCH_RADIUS_Y = 3f;

	private const int GRAP_SPLASH_DAMAGE = 1000;

	private const float GRAP_SPLASH_CELL = 0.5f;

	public bool isGrap1Active;

	private float grap1CooldownTimer;

	private const float GRAP1_COOLDOWN = 10f;

	private const float GRAP1_TOTAL_DURATION = 1.2f;

	private const float GRAP1_HIT_TIME = 0.4f;

	private Transform bone16Node;

	private Transform bone2Node;

	private bool isSummonActive;

	private float summonCooldownTimer;

	private const float SUMMON_COOLDOWN = 30f;

	private const float SUMMON_TOTAL_DURATION = 2f;

	public TurtleShieldComponent activeShield;

	private bool isGoDieActive;

	private const float GODIE_TOTAL_DURATION = 1f;

	private const float GODIE_DESTROY_DELAY = 30f;

	private Transform bone4Node;

	private Transform bone5Node;

	private bool goDieTriggered;

	private Plant currentLaserTarget;

	private Transform bone6Node;

	private bool isAiming;

	private const float MIN_HEAD_ROTATION = 110f;

	private const float MAX_HEAD_ROTATION = 200f;

	private const float HEAD_ROTATION_SPEED = 90f;

	private const float AIM_DURATION = 1f;

	private Quaternion originalHeadRotation;

	private bool headRotationInitialized;

	private const float jawClosedAngle = 8.5908f;

	private const float jawOpenAngle = 28.7f;

	private bool isRecoverActive;

	private const float RECOVER_TOTAL_DURATION = 1.2f;

	private int pendingFlag1;

	private int pendingFlag2;

	private Transform detachedHeadRoot;

	private Rigidbody2D detachedHeadRb;

	private bool headDetached;

	private float detachedHeadLandY;

	private bool goDieLaserFiring;

	private float goDieLaserDmgMultiplier = 1f;

	private float goDieTorqueForce = 10f;

	private float goDieGroundFriction = 0.92f;

	private float goDieMaxHorizontalOffset = 0.9f;

	private float goDieHeadMoveHeight = 1.8f;

	private float goDieHeadMoveDuration = 0.2f;

	private Coroutine HeadMoveCoroutine;

	private float detachedHeadBaseX;

	private bool detachedHeadGrounded;

	public bool isFlagActive1;

	public bool isFlagActive2;

	private float flagCooldownTimer;

	private const float FLAG_ANIM_DURATION = 1.2f;

	private const float FLAG_LAND_TIME = 1f;

	private Transform flag1Node;

	private Transform flag2Node;

	private const float FLAG_EXIST_DURATION = 60f;

	public bool flag1Used;

	public bool flag2Used;

	private float actionCooldownTimer;

	private const float ACTION_MIN_INTERVAL = 5f;

	private float lastActionTime;

	private Transform shadow1Node;

	private Transform shadow2Node;

	private GameObject detachedShadow1;

	private GameObject detachedShadow2;

	private bool wasAudioPaused1;

	private bool wasAudioPaused2;

	private float savedAudioTime1;

	private float savedAudioTime2;

	private float savedVolume1 = 0.5f;

	private float savedVolume2 = 0.5f;

	private bool wasAnimationPaused;

	private float savedAnimSpeed = 1f;

	private AudioSource currentLaserAudio1;

	private AudioSource currentLaserAudio2;

	private System.Collections.Generic.List<GameObject> hiddenBones = new System.Collections.Generic.List<GameObject>();

	public IronGargantuar zombie => gameObject.GetComponent<IronGargantuar>();

	private bool isGamePaused
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Invalid comparison between Unknown and I4
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Invalid comparison between Unknown and I4
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Invalid comparison between Unknown and I4
			if ((int)GameAPP.theGameStatus != 1 && (int)GameAPP.theGameStatus != 3)
			{
				return (int)GameAPP.theGameStatus == 4;
			}
			return true;
		}
	}

	private void HandleAudioPauseResume1()
	{
		if (currentLaserAudio1 == null)
		{
			return;
		}
		if (isGamePaused && !wasAudioPaused1)
		{
			if (currentLaserAudio1.isPlaying)
			{
				savedAudioTime1 = currentLaserAudio1.time;
				savedVolume1 = currentLaserAudio1.volume;
				currentLaserAudio1.Pause();
				currentLaserAudio1.volume = 0f;
				wasAudioPaused1 = true;
			}
		}
		else if (!isGamePaused && wasAudioPaused1)
		{
			currentLaserAudio1.volume = savedVolume1;
			currentLaserAudio1.time = savedAudioTime1;
			currentLaserAudio1.UnPause();
			if (!currentLaserAudio1.isPlaying)
			{
				currentLaserAudio1.Play();
			}
			wasAudioPaused1 = false;
		}
	}

	private void HandleAudioPauseResume2()
	{
		if (currentLaserAudio2 == null)
		{
			return;
		}
		if (isGamePaused && !wasAudioPaused2)
		{
			if (currentLaserAudio2.isPlaying)
			{
				savedAudioTime2 = currentLaserAudio2.time;
				savedVolume2 = currentLaserAudio2.volume;
				currentLaserAudio2.Pause();
				currentLaserAudio2.volume = 0f;
				wasAudioPaused2 = true;
			}
		}
		else if (!isGamePaused && wasAudioPaused2)
		{
			currentLaserAudio2.volume = savedVolume2;
			currentLaserAudio2.time = savedAudioTime2;
			currentLaserAudio2.UnPause();
			if (!currentLaserAudio2.isPlaying)
			{
				currentLaserAudio2.Play();
			}
			wasAudioPaused2 = false;
		}
	}

	private void HandleAnimationPause()
	{
		if (!(anim == null))
		{
			if (isGamePaused && !wasAnimationPaused)
			{
				savedAnimSpeed = anim.speed;
				anim.speed = 0f;
				wasAnimationPaused = true;
			}
			else if (!isGamePaused && wasAnimationPaused)
			{
				anim.speed = savedAnimSpeed;
				wasAnimationPaused = false;
			}
		}
	}

	public void Awake()
	{
		try
		{
			anim = GetComponent<Animator>() ?? GetComponentInChildren<Animator>();
			if ((UnityEngine.Object)(object)zombie != null)
			{
				Initialize();
			}
		}
		catch (Exception ex)
		{
			ManualLogSource log = Plugin.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(7, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("Awake: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	private void Start()
	{
		ManualLogSource log = Plugin.Log;
		if (log != null)
		{
			bool isEnabled = true;
			BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(30, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("UltimateIronGargantuar Start: ");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted<IronGargantuar>(zombie);
			}
			log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
		}
		animator = GetComponent<Animator>();
		anim.SetBool("isWalk", value: false);
		anim.SetBool("isWait", value: true);
	}

	private void Initialize()
	{
		if (isInitialized)
		{
			return;
		}
		try
		{
			((Component)(object)zombie).transform.localScale = new Vector3(0.6f, 0.6f, 0.6f);
			flag1Node = FindChild(((Component)(object)zombie).transform, "bone_12");
			flag2Node = FindChild(((Component)(object)zombie).transform, "bone_11");
			shadow1Node = FindChild(((Component)(object)zombie).transform, "Shadow1");
			shadow2Node = FindChild(((Component)(object)zombie).transform, "Shadow2");
			bone16Node = FindChild(((Component)(object)zombie).transform, "bone_16");
			bone2Node = FindChild(((Component)(object)zombie).transform, "bone_2");
			bone4Node = FindChild(((Component)(object)zombie).transform, "bone_4");
			bone5Node = FindChild(((Component)(object)zombie).transform, "bone_5");
			bone6Node = FindChild(((Component)(object)zombie).transform, "bone_6");
			if (flag1Node == null)
			{
				Plugin.Log?.LogError("flag1 node (bone_12) not found");
			}
			if (flag2Node == null)
			{
				Plugin.Log?.LogError("flag2 node (bone_11) not found");
			}
			if (shadow1Node == null)
			{
				Plugin.Log?.LogWarning("Shadow1 not found");
			}
			if (shadow2Node == null)
			{
				Plugin.Log?.LogWarning("Shadow2 not found");
			}
			if (bone16Node == null)
			{
				Plugin.Log?.LogError("bone_16 node (left hand) not found");
			}
			if (bone2Node == null)
			{
				Plugin.Log?.LogError("bone_2 node (flag parent) not found");
			}
			if (bone4Node == null)
			{
				Plugin.Log?.LogError("bone_4 node (head) not found");
			}
			if (bone5Node == null)
			{
				Plugin.Log?.LogError("bone_5 node (lower jaw) not found");
			}
			if (bone6Node == null)
			{
				Plugin.Log?.LogError("bone_6 node (lower jaw) not found");
			}
			laserNode = FindChild(transform, "laser");
			if (laserNode == null)
			{
				Plugin.Log?.LogError("laser node not found");
				return;
			}
			laserComponent = laserNode.GetComponent<GodzillaLaserComponent>() ?? laserNode.gameObject.AddComponent<GodzillaLaserComponent>();
			laserComponent.zombie = zombie;
			laserComponent.Initialize();
			laserComponent.SetDamage(CalcLaserDmg());
			if (bone4Node != null && !headRotationInitialized)
			{
				originalHeadRotation = bone4Node.localRotation;
				headRotationInitialized = true;
			}
			animator = ((Component)(object)zombie).GetComponent<Animator>();
			rb = ((Component)(object)zombie).GetComponent<Rigidbody2D>();
			isInitialized = true;
		}
		catch (Exception ex)
		{
			ManualLogSource log = Plugin.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(12, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("Initialize: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	public bool SummonZombieIsAlive()
	{
		bool result = false;
		for (int num = summonZombies.Count - 1; num >= 0; num--)
		{
			Zombie val = summonZombies[num];
			if ((UnityEngine.Object)(object)val == null)
			{
				summonZombies.RemoveAt(num);
			}
			else if (val.theHealth <= 0)
			{
				summonZombies.RemoveAt(num);
			}
			else if (val.theHealth > 0)
			{
				result = true;
			}
		}
		return result;
	}

	public void Recover()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		if (!((UnityEngine.Object)(object)zombie != null) || !(anim != null) || !isGoDieActive)
		{
			return;
		}
		foreach (Zombie allZombie in Lawnf.GetAllZombies(false))
		{
			if ((UnityEngine.Object)(object)allZombie != null && allZombie.theZombieType == Plugin.theNewZombieType_b)
			{
				IronGuardGargantuar component = ((Component)(object)allZombie).GetComponent<IronGuardGargantuar>();
				if (component != null && component.gameObject != null)
				{
					UnityEngine.Object.Destroy(component.gameObject);
				}
				break;
			}
		}
		StartRecoverAction();
	}

	private int CalcLaserDmg()
	{
		int result = 600;
		if (flag1Used)
		{
			result = 1200;
		}
		return result;
	}

	private float GetLaserCooldown(float baseCooldown)
	{
		if (!flag1Used)
		{
			return baseCooldown;
		}
		return 40f;
	}

	private void ClampLaserCooldownsForBerserk()
	{
		if (laserCooldownTimer > 40f)
		{
			laserCooldownTimer = 40f;
		}
		if (randomLaserCooldownTimer > 40f)
		{
			randomLaserCooldownTimer = 40f;
		}
		if (healLaserCooldownTimer > 40f)
		{
			healLaserCooldownTimer = 40f;
		}
		if (laser1CooldownTimer > 40f)
		{
			laser1CooldownTimer = 40f;
		}
	}

	private void Update()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Invalid comparison between Unknown and I4
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Invalid comparison between Unknown and I4
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Invalid comparison between Unknown and I4
		if (!isInitialized || (UnityEngine.Object)(object)zombie == null || ((Zombie)zombie).beforeDying)
		{
			return;
		}
		try
		{
			HandleAudioPauseResume1();
			HandleAudioPauseResume2();
			HandleAnimationPause();
			if ((int)GameAPP.theGameStatus == 1 || (int)GameAPP.theGameStatus == 3 || (int)GameAPP.theGameStatus == 4)
			{
				return;
			}
			if (CheckGoDieTrigger())
			{
				StartGoDieAction();
			}
			else
			{
				if (isRandomLaserActive || isHealLaserActive || isGoDieActive || isRecoverActive)
				{
					return;
				}
				if (laserCooldownTimer > 0f)
				{
					laserCooldownTimer -= Time.deltaTime;
				}
				if (laser1CooldownTimer > 0f)
				{
					laser1CooldownTimer -= Time.deltaTime;
				}
				if (kickCooldownTimer > 0f)
				{
					kickCooldownTimer -= Time.deltaTime;
				}
				if (smashCooldownTimer > 0f)
				{
					smashCooldownTimer -= Time.deltaTime;
				}
				if (grapCooldownTimer > 0f)
				{
					grapCooldownTimer -= Time.deltaTime;
				}
				if (grap1CooldownTimer > 0f)
				{
					grap1CooldownTimer -= Time.deltaTime;
				}
				if (summonCooldownTimer > 0f)
				{
					summonCooldownTimer -= Time.deltaTime;
				}
				if (randomLaserCooldownTimer > 0f)
				{
					randomLaserCooldownTimer -= Time.deltaTime;
				}
				if (healLaserCooldownTimer > 0f)
				{
					healLaserCooldownTimer -= Time.deltaTime;
				}
				if (actionCooldownTimer > 0f)
				{
					actionCooldownTimer -= Time.deltaTime;
				}
				int num = (int)((Zombie)zombie).theHealth;
				int num2 = (int)((Zombie)zombie).theMaxHealth;
				if (!flag1Used && flag1Node != null && num <= num2 / 2)
				{
					flag1Used = true;
					ClampLaserCooldownsForBerserk();
					pendingFlag1 = 1;
				}
				if (!flag2Used && flag2Node != null && num <= num2 / 3)
				{
					flag2Used = true;
					pendingFlag2 = 1;
				}
				bool flag = IsAnyAnimationActive();
				if (!flag)
				{
					if (pendingFlag1 == 1)
					{
						pendingFlag1 = 2;
						StartFlagAttack(1);
						return;
					}
					if (pendingFlag2 == 1)
					{
						pendingFlag2 = 2;
						StartFlagAttack(2);
						return;
					}
				}
				if (flag)
				{
					return;
				}
				if (!isLaserActive && !isLaser1Active && !isRandomLaserActive && !isHealLaserActive && HasNearbyZombies())
				{
					if (kickCooldownTimer <= 0f && HasKickTarget())
					{
						StartKickAttack();
						Plugin.Log?.LogInfo("Update: 触发踢人攻击（附近有僵尸）");
						return;
					}
					if (grapCooldownTimer <= 0f && HasGrapTarget())
					{
						StartGrapAttack();
						Plugin.Log?.LogInfo("Update: 触发grap攻击（附近有僵尸）");
						return;
					}
					if (grap1CooldownTimer <= 0f && HasGrap1Target())
					{
						StartGrap1Attack();
						Plugin.Log?.LogInfo("Update: 触发grap1攻击（附近有僵尸）");
						return;
					}
					if (smashCooldownTimer <= 0f && UnityEngine.Random.value < 0.15f)
					{
						StartSmashAttack();
						return;
					}
				}
				if (randomLaserCooldownTimer <= 0f)
				{
					if ((double)UnityEngine.Random.Range(0f, 1f) < 0.08)
					{
						StartRandomLaser();
					}
					return;
				}
				if (healLaserCooldownTimer <= 0f)
				{
					StartHealLaser(null);
					return;
				}
				if (flag1Used)
				{
					if (flagCooldownTimer >= 30f)
					{
						StartSummonAction();
						flagCooldownTimer = 0f;
					}
					else
					{
						flagCooldownTimer += Time.deltaTime;
					}
				}
				if (Time.time - lastActionTime < 5f)
				{
					crushTimer += Time.deltaTime;
				}
				else if (laserCooldownTimer <= 0f)
				{
					if ((double)UnityEngine.Random.Range(0f, 1f) < 0.08)
					{
						StartLaserAttack();
					}
				}
				else if (laser1CooldownTimer <= 0f)
				{
					if ((double)UnityEngine.Random.Range(0f, 1f) < 0.08)
					{
						StartLaser1Attack();
					}
				}
				else if (kickCooldownTimer <= 0f && HasKickTarget())
				{
					StartKickAttack();
				}
				else if (smashCooldownTimer <= 0f && UnityEngine.Random.value < 0.05f)
				{
					StartSmashAttack();
				}
				else if (grapCooldownTimer <= 0f && HasGrapTarget())
				{
					StartGrapAttack();
				}
				else if (grap1CooldownTimer <= 0f && HasGrap1Target() && UnityEngine.Random.value < 0.55f)
				{
					StartGrap1Attack();
				}
				else
				{
					crushTimer += Time.deltaTime;
				}
			}
		}
		catch (Exception ex)
		{
			ManualLogSource log = Plugin.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(8, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("Update: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	private bool HasNearbyZombies()
	{
		try
		{
			Vector2 point = ((((Entity)zombie).axis != null) ? ((Entity)zombie).axis.position : ((Component)(object)zombie).transform.position);
			Collider2D[] array = Physics2D.OverlapCircleAll(point, 4.5f, LayerMask.GetMask("Zombie"));
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].TryGetComponent<Zombie>(out var component) && !((UnityEngine.Object)(object)component == null) && !((UnityEngine.Object)(object)component == (UnityEngine.Object)(object)zombie) && !component.beforeDying && !component.isMindControlled && Mathf.Abs(((Entity)component).axis.position.x - point.x) < 3f)
				{
					return true;
				}
			}
		}
		catch
		{
		}
		return false;
	}

	private bool IsAnyAnimationActive()
	{
		if (!isLaserActive && !isLaser1Active && !isKickActive && !isSmashActive && !isGrapActive && !isGrap1Active && !isSummonActive && !isFlagActive1 && !isFlagActive2 && !isRecoverActive && !isGoDieActive && !isRandomLaserActive)
		{
			return isHealLaserActive;
		}
		return true;
	}

	private void StartFlagAttack(int flagIndex)
	{
		try
		{
			if (!isLaserActive && !isLaser1Active && !isRandomLaserActive && !isHealLaserActive && !(anim == null))
			{
				if (flagIndex == 1)
				{
					isFlagActive1 = true;
				}
				else
				{
					isFlagActive2 = true;
				}
				lastDeltaPosition = Vector3.zero;
				if (flagIndex == 1)
				{
					anim.SetBool("isFlag1", value: true);
					Invoke("ResetFlag1Bool", 0.05f);
					MonoBehaviourExtensions.StartCoroutine(this, FlagCoroutine(1, flag1Node));
				}
				else
				{
					anim.SetBool("isFlag2", value: true);
					Invoke("ResetFlag2Bool", 0.05f);
					MonoBehaviourExtensions.StartCoroutine(this, FlagCoroutine(2, flag2Node));
				}
			}
		}
		catch (Exception ex)
		{
			ManualLogSource log = Plugin.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(17, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("StartFlagAttack: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	private void ResetFlag1Bool()
	{
		if (anim != null)
		{
			anim.SetBool("isFlag1", value: false);
		}
	}

	private void ResetFlag2Bool()
	{
		if (anim != null)
		{
			anim.SetBool("isFlag2", value: false);
		}
	}

	private IEnumerator FlagCoroutine(int flagIndex, Transform flagNode)
	{
		yield return new WaitForSeconds(0.3f);
		if ((UnityEngine.Object)(object)zombie == null || ((Zombie)zombie).beforeDying)
		{
			OnFlagEnd(flagIndex);
			yield break;
		}
		HideOriginalFlagNode(flagIndex);
		yield return new WaitForSeconds(0.7f);
		if ((UnityEngine.Object)(object)zombie == null || ((Zombie)zombie).beforeDying)
		{
			OnFlagEnd(flagIndex);
			yield break;
		}
		GameObject gameObject = DetachFlag(flagIndex, flagNode);
		if (gameObject != null)
		{
			if (flagIndex == 1)
			{
				Plugin.detachedFlag1 = gameObject;
				ExecuteFlag1();
			}
			else
			{
				Plugin.detachedFlag2 = gameObject;
				ExecuteFlag2(isSummon: false);
			}
		}
		yield return new WaitForSeconds(0.20000005f);
		_ = (UnityEngine.Object)(object)zombie != null;
		OnFlagEnd(flagIndex);
	}

	private void HideOriginalFlagNode(int flagIndex)
	{
		try
		{
			if (bone2Node == null)
			{
				return;
			}
			string text = ((flagIndex == 1) ? "bone_12" : "bone_11");
			Transform transform = FindChild(bone2Node, text);
			if (!(transform != null))
			{
				return;
			}
			SpriteRenderer component = transform.GetComponent<SpriteRenderer>();
			if (component != null)
			{
				component.enabled = false;
			}
			if (transform.childCount > 0)
			{
				transform.GetChild(0).gameObject.SetActive(value: true);
				if (transform.childCount > 1)
				{
					transform.GetChild(1).gameObject.SetActive(value: false);
				}
			}
			transform.gameObject.SetActive(value: false);
		}
		catch (Exception ex)
		{
			ManualLogSource log = Plugin.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(22, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("HideOriginalFlagNode: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	private void ExecuteFlag1()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		summonZombies.Clear();
		if (!((UnityEngine.Object)(object)zombie != null) || !(((Component)(object)zombie).transform != null))
		{
			return;
		}
		Zombie val = CreateZombie.Instance.SetZombie(((Zombie)zombie).theZombieRow, Plugin.theNewZombieType_b, ((Component)(object)zombie).transform.position.x - 1f, false);
		if ((UnityEngine.Object)(object)val != null)
		{
			Zombie component = ((Component)(object)val).GetComponent<Zombie>();
			if ((UnityEngine.Object)(object)component != null)
			{
				summonZombies.Add(component);
			}
		}
	}

	private void ExecuteFlag2(bool isSummon)
	{
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Invalid comparison between Unknown and I4
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ef: Invalid comparison between Unknown and I4
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f8: Invalid comparison between Unknown and I4
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_0430: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Invalid comparison between Unknown and I4
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_031d: Unknown result type (might be due to invalid IL or missing references)
		//IL_030f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Invalid comparison between Unknown and I4
		//IL_0324: Unknown result type (might be due to invalid IL or missing references)
		//IL_032b: Invalid comparison between Unknown and I4
		//IL_033b: Unknown result type (might be due to invalid IL or missing references)
		//IL_032d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0334: Invalid comparison between Unknown and I4
		//IL_0342: Unknown result type (might be due to invalid IL or missing references)
		//IL_0349: Invalid comparison between Unknown and I4
		//IL_0359: Unknown result type (might be due to invalid IL or missing references)
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0352: Invalid comparison between Unknown and I4
		//IL_0360: Unknown result type (might be due to invalid IL or missing references)
		//IL_0367: Invalid comparison between Unknown and I4
		//IL_0377: Unknown result type (might be due to invalid IL or missing references)
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		//IL_0370: Invalid comparison between Unknown and I4
		//IL_037e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0385: Invalid comparison between Unknown and I4
		//IL_0395: Unknown result type (might be due to invalid IL or missing references)
		//IL_0387: Unknown result type (might be due to invalid IL or missing references)
		//IL_038e: Invalid comparison between Unknown and I4
		//IL_039c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a3: Invalid comparison between Unknown and I4
		//IL_03b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ac: Invalid comparison between Unknown and I4
		//IL_03b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03be: Invalid comparison between Unknown and I4
		//IL_03ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c7: Invalid comparison between Unknown and I4
		//IL_03d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d9: Invalid comparison between Unknown and I4
		//IL_03e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03db: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e2: Invalid comparison between Unknown and I4
		//IL_03ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f4: Invalid comparison between Unknown and I4
		//IL_0404: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fd: Invalid comparison between Unknown and I4
		//IL_0408: Unknown result type (might be due to invalid IL or missing references)
		//IL_040f: Invalid comparison between Unknown and I4
		//IL_041f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0411: Unknown result type (might be due to invalid IL or missing references)
		//IL_0418: Invalid comparison between Unknown and I4
		Il2CppSystem.Collections.Generic.List<Zombie> allZombies = Lawnf.GetAllZombies(false);
		Board instance = Board.Instance;
		int rowNum = instance.rowNum;
		if (isSummon)
		{
			new System.Collections.Generic.List<ZombieType>
			{
				(ZombieType)0,
				(ZombieType)2,
				(ZombieType)4,
				(ZombieType)9,
				(ZombieType)15,
				(ZombieType)10,
				(ZombieType)30,
				(ZombieType)34,
				(ZombieType)109,
				(ZombieType)61,
				(ZombieType)66,
				(ZombieType)35,
				(ZombieType)21
			};
			System.Collections.Generic.List<ZombieType> collection = new System.Collections.Generic.List<ZombieType>
			{
				(ZombieType)16,
				(ZombieType)18,
				(ZombieType)31,
				(ZombieType)33,
				(ZombieType)36,
				(ZombieType)38,
				(ZombieType)39,
				(ZombieType)50,
				(ZombieType)51,
				(ZombieType)52,
				(ZombieType)108,
				(ZombieType)112,
				(ZombieType)110,
				(ZombieType)114,
				(ZombieType)118,
				(ZombieType)119
			};
			System.Collections.Generic.List<ZombieType> list = new System.Collections.Generic.List<ZombieType>
			{
				(ZombieType)301,
				(ZombieType)304,
				(ZombieType)308,
				(ZombieType)319,
				(ZombieType)322,
				(ZombieType)325,
				(ZombieType)328,
				(ZombieType)331,
				(ZombieType)215
			};
			list.AddRange(collection);
			for (int i = 0; i < rowNum; i++)
			{
				if (instance.roadType == null)
				{
					break;
				}
				if ((int)instance.roadType[i] != 1)
				{
					UnityEngine.Random.Range(0, 1);
					ZombieType randomItem = list.GetRandomItem();
					CreateZombie instance2 = CreateZombie.Instance;
					instance2.SetZombie(i, randomItem, 9.9f, false);
					instance2.SetZombie(i, (ZombieType)215, 9.9f, false);
				}
			}
		}
		else
		{
			if (allZombies.Count <= 0)
			{
				return;
			}
			foreach (Zombie item in allZombies)
			{
				if ((UnityEngine.Object)(object)item == null || item.beforeDying || TypeMgr.IsBossZombie(item.theZombieType) || TypeMgr.UltimateZombie(item.theZombieType) || TypeMgr.IsLeaderZombie(item.theZombieType))
				{
					continue;
				}
				int theZombieRow = item.theZombieRow;
				int column = item.Column;
				ZombieType theZombieType = item.theZombieType;
				_ = ((Entity)item).axis.position;
				if (IsInRange3x3(item))
				{
					item.Die(0);
					float num = UnityEngine.Random.Range(0f, 1f);
					ZombieType val = (ZombieType)304;
					if (num < 0.33f)
					{
						val = (ZombieType)305;
					}
					else if (num > 0.66f)
					{
						val = (ZombieType)306;
					}
					CreateZombie.Instance.SetZombie(theZombieRow, val, Mouse.Instance.GetBoxXFromColumn(column), false);
					continue;
				}
				ZombieType val2 = theZombieType;
				if ((int)theZombieType == 321 || (int)theZombieType == 322)
				{
					val2 = (ZombieType)323;
				}
				else if ((int)theZombieType == 307 || (int)theZombieType == 308)
				{
					val2 = (ZombieType)309;
				}
				else if ((int)theZombieType == 324 || (int)theZombieType == 325)
				{
					val2 = (ZombieType)326;
				}
				else if ((int)theZombieType == 303 || (int)theZombieType == 304)
				{
					val2 = (ZombieType)305;
				}
				else if ((int)theZombieType == 330 || (int)theZombieType == 331)
				{
					val2 = (ZombieType)332;
				}
				else if ((int)theZombieType == 300 || (int)theZombieType == 301)
				{
					val2 = (ZombieType)302;
				}
				else if ((int)theZombieType == 333 || (int)theZombieType == 334)
				{
					val2 = (ZombieType)335;
				}
				else if ((int)theZombieType == 315 || (int)theZombieType == 316)
				{
					val2 = (ZombieType)317;
				}
				else if ((int)theZombieType == 318 || (int)theZombieType == 319)
				{
					val2 = (ZombieType)320;
				}
				else if ((int)theZombieType == 310 || (int)theZombieType == 311)
				{
					val2 = (ZombieType)313;
				}
				else if ((int)theZombieType == 327 || (int)theZombieType == 328)
				{
					val2 = (ZombieType)329;
				}
				item.Die(2);
				CreateZombie.Instance.SetZombie(theZombieRow, val2, Mouse.Instance.GetBoxXFromColumn(column) - 0.5f, false);
			}
		}
	}

	public bool IsInRange3x3(Zombie z)
	{
		int theZombieRow = z.theZombieRow;
		int theZombieRow2 = ((Zombie)zombie).theZombieRow;
		if (theZombieRow != theZombieRow2 && theZombieRow != theZombieRow2 + 1 && theZombieRow != theZombieRow2 - 1)
		{
			return false;
		}
		int column = z.Column;
		int column2 = ((Zombie)zombie).Column;
		if (column != column2 && column != column2 + 1)
		{
			return column == column2 - 1;
		}
		return true;
	}

	private static void SetChildActive(GameObject parent, int childIndex, bool active)
	{
		if (!(parent == null))
		{
			parent.transform.GetChild(childIndex)?.gameObject.SetActive(active);
		}
	}

	private GameObject DetachFlag(int flagIndex, Transform flagNode)
	{
		if (flagNode == null)
		{
			return null;
		}
		float num = 0f;
		float num2 = UnityEngine.Random.Range(2f, 6.1f);
		float num3 = UnityEngine.Random.Range(2f, 6.1f);
		num = ((flagIndex != 1) ? (((Component)(object)zombie).transform.position.x - num3) : (((Component)(object)zombie).transform.position.x - num2));
		int num4 = ((flagIndex == 1) ? (((Zombie)zombie).theZombieRow + 1) : (((Zombie)zombie).theZombieRow - 1));
		float landY = Mouse.Instance.GetLandY(num, num4);
		Vector3 position = new Vector3(num, landY, 0f);
		GameObject gameObject = ((flagIndex == 1) ? Plugin.flag1Prefab : Plugin.flag2Prefab);
		if (gameObject == null)
		{
			return null;
		}
		GameObject gameObject2 = UnityEngine.Object.Instantiate(gameObject, position, Quaternion.identity, ((Component)(object)Board.Instance).transform);
		if (gameObject2 == null)
		{
			return null;
		}
		gameObject2.transform.localScale = Vector3.one * 0.6f;
		SortingGroup sortingGroup = gameObject2.gameObject.GetComponent<SortingGroup>();
		if (sortingGroup == null)
		{
			sortingGroup = gameObject2.gameObject.AddComponent<SortingGroup>();
		}
		if (sortingGroup != null)
		{
			sortingGroup.sortingLayerName = "UI";
			sortingGroup.sortingOrder = 1500;
		}
		gameObject2.layer = LayerMask.NameToLayer("Default");
		FlagTriggerComponent flagTriggerComponent = gameObject2.AddComponent<FlagTriggerComponent>();
		flagTriggerComponent.owner = this;
		flagTriggerComponent.flagIndex = flagIndex;
		Vector2 size = (flagTriggerComponent.detectionSize = (flag2Used ? new Vector2(1.2f, 2.5f) : new Vector2(0.6f, 1.25f)));
		Collider2D component = gameObject2.GetComponent<Collider2D>();
		if (component != null)
		{
			component.isTrigger = true;
		}
		BoxCollider2D boxCollider2D = gameObject2.GetComponent<BoxCollider2D>();
		if (boxCollider2D == null)
		{
			boxCollider2D = gameObject2.AddComponent<BoxCollider2D>();
		}
		boxCollider2D.isTrigger = true;
		boxCollider2D.size = size;
		if (flagNode != null && flagNode.gameObject != null)
		{
			flagNode.gameObject.transform.localScale = new Vector3(0f, 0f, 0f);
			flagNode.gameObject.SetActive(value: false);
		}
		Transform transform = ((flagIndex == 1) ? shadow1Node : shadow2Node);
		if (transform != null && transform.gameObject != null)
		{
			transform.gameObject.transform.localScale = new Vector3(0f, 0f, 0f);
			transform.gameObject.SetActive(value: false);
		}
		return gameObject2;
	}

	private GameObject DetachShadow(int shadowIndex, Transform shadowNode, float targetX)
	{
		try
		{
			if (shadowNode == null)
			{
				return null;
			}
			int theZombieRow = ((Zombie)zombie).theZombieRow;
			float landY = Mouse.Instance.GetLandY(targetX, theZombieRow);
			Vector3 position = new Vector3(targetX, landY, 0f);
			Vector3 lossyScale = shadowNode.lossyScale;
			shadowNode.SetParent(null, worldPositionStays: true);
			shadowNode.localScale = lossyScale * 0.6f;
			foreach (Animator componentsInChild in shadowNode.GetComponentsInChildren<Animator>())
			{
				componentsInChild.enabled = false;
			}
			shadowNode.position = position;
			shadowNode.rotation = Quaternion.identity;
			GameObject result = shadowNode.gameObject;
			if (shadowIndex == 1)
			{
				shadow1Node = null;
			}
			else
			{
				shadow2Node = null;
			}
			return result;
		}
		catch (Exception)
		{
			return null;
		}
	}

	private void OnFlagEnd(int index)
	{
		try
		{
			ResetAllAnimBools();
			anim?.SetFloat("Speed", 0.5f);
			lastDeltaPosition = Vector3.zero;
			if (index == 1)
			{
				isFlagActive1 = false;
				return;
			}
			isFlagActive2 = false;
			StartSummonAction();
		}
		catch (Exception ex)
		{
			ManualLogSource log = Plugin.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(11, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("OnFlagEnd: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	private void ResetAllAnimBools()
	{
		if (!(anim == null))
		{
			anim.SetBool("isShoot", value: false);
			anim.SetBool("isShoot1", value: false);
			anim.SetBool("isKick", value: false);
			anim.SetBool("isGrap1", value: false);
			anim.SetBool("isSheid", value: false);
			anim.SetBool("isFlag1", value: false);
			anim.SetBool("isFlag2", value: false);
			anim.SetBool("isSmash", value: false);
			anim.SetBool("isGrap", value: false);
			actionCooldownTimer = 5f;
		}
	}

	private bool HasGrapTarget()
	{
		return (UnityEngine.Object)(object)FindGrapTarget() != null;
	}

	private Zombie FindGrapTarget()
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			foreach (Collider2D item in Physics2D.OverlapBoxAll(new Vector2(((Component)(object)zombie).transform.position.x - 0.5f, ((Component)(object)zombie).transform.position.y + 1.5f), new Vector2(3f, 3f), 1f))
			{
				if (item.TryGetComponent<Zombie>(out var component) && !((UnityEngine.Object)(object)component == null) && !((UnityEngine.Object)(object)component == (UnityEngine.Object)(object)zombie) && !component.beforeDying && !component.isMindControlled && TypeMgr.IsAirZombie(component.theZombieType))
				{
					return component;
				}
			}
		}
		catch (Exception ex)
		{
			ManualLogSource log = Plugin.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(16, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("FindGrapTarget: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
		return null;
	}

	private void StartGrapAttack()
	{
		try
		{
			if (!(anim == null))
			{
				isGrapActive = true;
				lastActionTime = Time.time;
				lastDeltaPosition = Vector3.zero;
				anim.SetFloat("Speed", 0f);
				anim.SetBool("isGrap", value: true);
				Invoke("ResetGrapBool", 0.05f);
				MonoBehaviourExtensions.StartCoroutine(this, GrapCoroutine());
			}
		}
		catch (Exception ex)
		{
			ManualLogSource log = Plugin.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(17, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("StartGrapAttack: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	private void ResetGrapBool()
	{
		if (anim != null)
		{
			anim.SetBool("isGrap", value: false);
		}
	}

	private IEnumerator GrapCoroutine()
	{
		yield return new WaitForSeconds(0.3f);
		if ((UnityEngine.Object)(object)zombie == null || ((Zombie)zombie).beforeDying)
		{
			OnGrapEnd();
			yield break;
		}
		yield return new WaitForSeconds(1.2f);
		if ((UnityEngine.Object)(object)zombie == null || ((Zombie)zombie).beforeDying)
		{
			OnGrapEnd();
			yield break;
		}
		ExecuteGrap();
		yield return new WaitForSeconds(0.5f);
		OnGrapEnd();
	}

	private void ExecuteGrap()
	{
		try
		{
			Zombie val = FindGrapTarget();
			if ((UnityEngine.Object)(object)val == null)
			{
				Plugin.Log?.LogInfo("ExecuteGrap: 未找到目标");
				return;
			}
			Plant val2 = FindRandomPlantInLaserRange();
			if ((UnityEngine.Object)(object)val2 == null)
			{
				Plugin.Log?.LogInfo("ExecuteGrap: 未找到目标植物");
				return;
			}
			GameObject gameObject = UnityEngine.Object.Instantiate(Plugin.shadowPrefab, ((Entity)val2).axis.position, Quaternion.identity, ((Component)(object)Board.Instance).transform);
			gameObject.transform.localScale = Vector3.one;
			SortingGroup sortingGroup = gameObject.gameObject.GetComponent<SortingGroup>();
			if (sortingGroup == null)
			{
				sortingGroup = gameObject.gameObject.AddComponent<SortingGroup>();
			}
			if (sortingGroup != null)
			{
				_ = $"Row{11}";
				sortingGroup.sortingLayerName = "Row_12";
				sortingGroup.sortingOrder = 10000;
			}
			Vector2 vector = new Vector2(((Component)(object)zombie).transform.position.x - 1f, ((Component)(object)zombie).transform.position.y + 1.5f);
			Vector2 vector2 = new Vector2(((Component)(object)val2).transform.position.x, ((Component)(object)val2).transform.position.y);
			float num = Vector2.Distance(vector, vector2);
			int num2 = (int)val.TotalAllHealth;
			float num3 = (flag2Used ? ((float)num2 * 0.7f) : ((float)num2 * 0.5f));
			int num4 = Mathf.RoundToInt(num * 50f + num3);
			int totalDamage = 1000 + num4;
			float num5 = 1.2f;
			float[] array = Plugin.CalculateProjectileParameters(vector, 0f, vector, num5, vector2, num5);
			KickedZombieBoostComponent kickedZombieBoostComponent = ((Component)(object)val).gameObject.GetComponent<KickedZombieBoostComponent>() ?? ((Component)(object)val).gameObject.AddComponent<KickedZombieBoostComponent>();
			float direction = ((vector2.x < vector.x) ? (-1f) : 1f);
			if (array != null && array.Length > 3)
			{
				kickedZombieBoostComponent.ApplyBoostWithProjectile(1f, 1f, vector, vector2.x, direction, array[1], array[2], array[3], ((Zombie)zombie).theZombieRow, num5);
			}
			else
			{
				kickedZombieBoostComponent.ApplyBoost(1f, 1f, vector2.x, direction);
			}
			MonoBehaviourExtensions.StartCoroutine(this, GrapShadowGrowCoroutine(gameObject, num5));
			MonoBehaviourExtensions.StartCoroutine(this, GrapImpactCoroutine(val, val2, vector2, num5, totalDamage, gameObject));
			GameAPP.PlaySound(43, 0.8f, 1f);
		}
		catch (Exception ex)
		{
			ManualLogSource log = Plugin.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(13, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("ExecuteGrap: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	private IEnumerator GrapImpactCoroutine(Zombie airship, Plant targetPlant, Vector2 impactPos, float flightTime, int totalDamage, GameObject shadow)
	{
		yield return new WaitForSeconds(flightTime);
		try
		{
			if (shadow != null)
			{
				UnityEngine.Object.Destroy(shadow);
			}
			if ((UnityEngine.Object)(object)targetPlant != null && !targetPlant.dying)
			{
				targetPlant.Die((Plant.DieReason)0);
			}
			if ((UnityEngine.Object)(object)airship != null && !airship.beforeDying)
			{
				airship.Die(2);
				if (TypeMgr.IsAirZombie(airship.theZombieType))
				{
					ApplyGrapSplash(impactPos, totalDamage);
				}
				else if ((UnityEngine.Object)(object)targetPlant != null && !targetPlant.dying)
				{
					targetPlant.TakeDamage(totalDamage);
					targetPlant.FlashOnce();
				}
			}
			GameAPP.PlaySound(UnityEngine.Random.Range(54, 56), 0.6f, 1f);
		}
		catch (Exception ex)
		{
			ManualLogSource log = Plugin.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(21, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("GrapImpactCoroutine: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	private IEnumerator GrapShadowGrowCoroutine(GameObject shadow, float duration)
	{
		if (shadow == null)
		{
			yield break;
		}
		float elapsed = 0f;
		float num = 1.5f;
		Vector3 targetScale = Vector3.one * num;
		while (elapsed < duration)
		{
			if (shadow == null)
			{
				yield break;
			}
			if ((int)GameAPP.theGameStatus != 1 && (int)GameAPP.theGameStatus != 3 && (int)GameAPP.theGameStatus != 4)
			{
				elapsed += Time.deltaTime;
				float num2 = elapsed / duration;
				float t = num2 * num2;
				shadow.transform.localScale = Vector3.Lerp(Vector3.zero, targetScale, t);
			}
			yield return null;
		}
		if (shadow != null)
		{
			shadow.transform.localScale = targetScale;
		}
	}

	private void ApplyGrapSplash(Vector2 center, int totalDamage)
	{
		try
		{
			for (int i = -1; i <= 1; i++)
			{
				for (int j = -1; j <= 1; j++)
				{
					Collider2D[] array = Physics2D.OverlapCircleAll(new Vector2(center.x + (float)i * 0.5f, center.y + (float)j * 0.5f), 0.25f, LayerMask.GetMask("Plant", "TorchWood"));
					for (int k = 0; k < array.Length; k++)
					{
						if (array[k].TryGetComponent<Plant>(out var component) && !((UnityEngine.Object)(object)component == null) && !component.dying)
						{
							component.TakeDamage(totalDamage);
							component.FlashOnce();
						}
					}
				}
			}
		}
		catch (Exception ex)
		{
			ManualLogSource log = Plugin.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(17, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("ApplyGrapSplash: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	private Plant FindRandomPlantInLaserRange()
	{
		try
		{
			Vector2 a = new Vector2(((Component)(object)zombie).transform.position.x, ((Component)(object)zombie).transform.position.y);
			Vector2 laserEndPos = GetLaserEndPos();
			System.Collections.Generic.List<Plant> list = new System.Collections.Generic.List<Plant>();
			for (int i = 0; i < 8; i++)
			{
				float t = (float)i / 4f;
				Collider2D[] array = Physics2D.OverlapCircleAll(Vector2.Lerp(a, laserEndPos, t), 2f, LayerMask.GetMask("Plant", "TorchWood"));
				for (int j = 0; j < array.Length; j++)
				{
					if (array[j].TryGetComponent<Plant>(out var component) && !((UnityEngine.Object)(object)component == null) && !component.dying && !list.Contains(component))
					{
						list.Add(component);
					}
				}
			}
			if (list.Count == 0)
			{
				return null;
			}
			return list[UnityEngine.Random.Range(0, list.Count)];
		}
		catch (Exception)
		{
			return null;
		}
	}

	private void OnGrapEnd()
	{
		try
		{
			ResetAllAnimBools();
			if (anim != null)
			{
				anim.SetFloat("Speed", 0.5f);
			}
			lastDeltaPosition = Vector3.zero;
			isGrapActive = false;
			grapCooldownTimer = 10f;
			lastActionTime = Time.time - 5f + 2f;
		}
		catch (Exception ex)
		{
			ManualLogSource log = Plugin.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(11, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("OnGrapEnd: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	private bool HasGrap1Target()
	{
		return (UnityEngine.Object)(object)FindGrap1Target() != null;
	}

	private Zombie FindGrap1Target()
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (bone16Node == null)
			{
				return null;
			}
			foreach (Collider2D item in Physics2D.OverlapBoxAll(new Vector2(bone16Node.position.x - 1f, bone16Node.position.y), new Vector2(3f, 3f), 1f))
			{
				if (item.TryGetComponent<Zombie>(out var component) && !((UnityEngine.Object)(object)component == null) && !((UnityEngine.Object)(object)component == (UnityEngine.Object)(object)zombie) && !component.beforeDying && !component.isMindControlled && !TypeMgr.WaterZombie(component.theZombieType) && !TypeMgr.IsLeaderZombie(component.theZombieType) && !TypeMgr.IsBossZombie(component.theZombieType) && !TypeMgr.UltimateZombie(component.theZombieType))
				{
					return component;
				}
			}
		}
		catch (Exception ex)
		{
			ManualLogSource log = Plugin.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(17, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("FindGrap1Target: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
		return null;
	}

	private void StartGrap1Attack()
	{
		try
		{
			if (!isLaserActive && !isLaser1Active && !isKickActive && !isSmashActive && !isGrapActive && !isGrap1Active && !isSummonActive && !isFlagActive1 && !isFlagActive2 && !isRecoverActive && !isGoDieActive && !isRandomLaserActive && !isHealLaserActive && !(anim == null))
			{
				isGrap1Active = true;
				lastActionTime = Time.time;
				lastDeltaPosition = Vector3.zero;
				anim.SetFloat("Speed", 0f);
				anim.SetBool("isGrap1", value: true);
				Invoke("ResetGrap1Bool", 0.05f);
				MonoBehaviourExtensions.StartCoroutine(this, Grap1Coroutine());
			}
		}
		catch (Exception ex)
		{
			ManualLogSource log = Plugin.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(18, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("StartGrap1Attack: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	private void ResetGrap1Bool()
	{
		if (anim != null)
		{
			anim.SetBool("isGrap1", value: false);
		}
	}

	private IEnumerator Grap1Coroutine()
	{
		yield return new WaitForSeconds(0.4f);
		if ((UnityEngine.Object)(object)zombie == null || ((Zombie)zombie).beforeDying)
		{
			OnGrap1End();
			yield break;
		}
		ExecuteGrap1();
		yield return new WaitForSeconds(0.8000001f);
		OnGrap1End();
	}

	private void ExecuteGrap1()
	{
		try
		{
			Zombie val = FindGrap1Target();
			if ((UnityEngine.Object)(object)val == null)
			{
				Plugin.Log?.LogInfo("ExecuteGrap1: 未找到目标僵尸");
				return;
			}
			Plant val2 = FindRandomPlantInLaserRange();
			if ((UnityEngine.Object)(object)val2 == null)
			{
				Plugin.Log?.LogInfo("ExecuteGrap1: 未找到目标植物");
				return;
			}
			GameObject gameObject = UnityEngine.Object.Instantiate(Plugin.shadowPrefab, ((Entity)val2).axis.position, Quaternion.identity, ((Component)(object)Board.Instance).transform);
			gameObject.SetActive(value: true);
			gameObject.transform.localScale = Vector3.one;
			SortingGroup sortingGroup = gameObject.GetComponent<SortingGroup>();
			if (sortingGroup == null)
			{
				sortingGroup = gameObject.AddComponent<SortingGroup>();
			}
			if (sortingGroup != null)
			{
				sortingGroup.sortingLayerName = "Row_12";
				sortingGroup.sortingOrder = 10000;
			}
			for (int i = 0; i < gameObject.transform.childCount; i++)
			{
				gameObject.transform.GetChild(i).gameObject.SetActive(value: true);
			}
			Vector2 vector = ((bone16Node != null) ? new Vector2(bone16Node.position.x, bone16Node.position.y) : new Vector2(((Component)(object)zombie).transform.position.x - 1f, ((Component)(object)zombie).transform.position.y));
			float num = UnityEngine.Random.Range(-1f, -0.5f);
			float num2 = UnityEngine.Random.Range(-0.5f, 0.5f);
			Vector2 vector2 = new Vector2(((Entity)val2).axis.position.x + num, ((Entity)val2).axis.position.y + num2);
			float num3 = Vector2.Distance(vector, vector2);
			int num4 = (int)val.TotalAllHealth;
			float num5 = (flag2Used ? ((float)num4 * 0.7f) : ((float)num4 * 0.5f));
			int num6 = Mathf.RoundToInt(num3 * 30f + num5);
			int totalDamage = 1000 + num6;
			float num7 = 1f;
			float[] array = Plugin.CalculateProjectileParameters(vector, 0f, vector, num7, vector2, num7);
			KickedZombieBoostComponent kickedZombieBoostComponent = ((Component)(object)val).gameObject.GetComponent<KickedZombieBoostComponent>() ?? ((Component)(object)val).gameObject.AddComponent<KickedZombieBoostComponent>();
			float direction = ((vector2.x < vector.x) ? (-1f) : 1f);
			if (array != null && array.Length > 3)
			{
				kickedZombieBoostComponent.ApplyBoostWithProjectile(1f, 1f, vector, vector2.x, direction, array[1], array[2], array[3], ((Zombie)zombie).theZombieRow, num7);
			}
			else
			{
				kickedZombieBoostComponent.ApplyBoost(1f, 1f, vector2.x, direction);
			}
			MonoBehaviourExtensions.StartCoroutine(this, Grap1ShadowGrowCoroutine(gameObject, num7));
			MonoBehaviourExtensions.StartCoroutine(this, Grap1ImpactCoroutine(val, val2, vector2, num7, totalDamage, val, gameObject));
			GameAPP.PlaySound(43, 0.8f, 1f);
		}
		catch (Exception ex)
		{
			ManualLogSource log = Plugin.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(14, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("ExecuteGrap1: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	private IEnumerator Grap1ImpactCoroutine(Zombie thrownZombie, Plant targetPlant, Vector2 impactPos, float flightTime, int totalDamage, Zombie target, GameObject shadow)
	{
		yield return new WaitForSeconds(flightTime);
		try
		{
			if (shadow != null)
			{
				UnityEngine.Object.Destroy(shadow);
			}
			if ((UnityEngine.Object)(object)target != null)
			{
				target.Die(2);
			}
			if ((UnityEngine.Object)(object)targetPlant != null && !targetPlant.dying)
			{
				targetPlant.TakeDamage(totalDamage);
				targetPlant.FlashOnce();
			}
			ApplyGrap1Splash(impactPos, totalDamage);
			GameAPP.PlaySound(UnityEngine.Random.Range(54, 56), 0.6f, 1f);
		}
		catch (Exception ex)
		{
			ManualLogSource log = Plugin.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(22, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("Grap1ImpactCoroutine: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	private IEnumerator Grap1ShadowGrowCoroutine(GameObject shadow, float duration)
	{
		if (shadow == null)
		{
			yield break;
		}
		float elapsed = 0f;
		float num = 2f;
		Vector3 targetScale = Vector3.one * num;
		while (elapsed < duration)
		{
			if (shadow == null)
			{
				yield break;
			}
			if ((int)GameAPP.theGameStatus != 1 && (int)GameAPP.theGameStatus != 3 && (int)GameAPP.theGameStatus != 4)
			{
				elapsed += Time.deltaTime;
				float num2 = elapsed / duration;
				float t = num2 * num2;
				shadow.transform.localScale = Vector3.Lerp(Vector3.zero, targetScale, t);
			}
			yield return null;
		}
		if (shadow != null)
		{
			shadow.transform.localScale = targetScale;
		}
	}

	private void ApplyGrap1Splash(Vector2 center, int totalDamage)
	{
		try
		{
			for (int i = -1; i <= 1; i++)
			{
				for (int j = -1; j <= 1; j++)
				{
					Collider2D[] array = Physics2D.OverlapCircleAll(new Vector2(center.x + (float)i * 0.5f, center.y + (float)j * 0.5f), 0.25f, LayerMask.GetMask("Plant", "TorchWood"));
					for (int k = 0; k < array.Length; k++)
					{
						if (array[k].TryGetComponent<Plant>(out var component) && !((UnityEngine.Object)(object)component == null) && !component.dying)
						{
							component.TakeDamage(totalDamage / 2);
							component.FlashOnce();
						}
					}
				}
			}
		}
		catch (Exception ex)
		{
			ManualLogSource log = Plugin.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(18, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("ApplyGrap1Splash: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	private void OnGrap1End()
	{
		try
		{
			ResetAllAnimBools();
			if (anim != null)
			{
				anim.SetFloat("Speed", 0.5f);
			}
			lastDeltaPosition = Vector3.zero;
			isGrap1Active = false;
			grap1CooldownTimer = 10f;
			lastActionTime = Time.time - 5f + 2f;
		}
		catch (Exception ex)
		{
			ManualLogSource log = Plugin.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(12, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("OnGrap1End: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	private void StartSmashAttack()
	{
		try
		{
			if (!IsAnyAnimationActive() && !(anim == null))
			{
				Plant val = SearchPlant();
				if (!((UnityEngine.Object)(object)val == null) && !val.dying)
				{
					isSmashActive = true;
					lastActionTime = Time.time;
					lastDeltaPosition = Vector3.zero;
					anim.SetFloat("Speed", 0f);
					anim.SetBool("isSmash", value: true);
					Invoke("ResetSmashBool", 0.05f);
					MonoBehaviourExtensions.StartCoroutine(this, SmashCoroutine());
				}
			}
		}
		catch (Exception ex)
		{
			ManualLogSource log = Plugin.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(18, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("StartSmashAttack: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	private void ResetSmashBool()
	{
		if (anim != null)
		{
			anim.SetBool("isSmash", value: false);
		}
	}

	private IEnumerator SmashCoroutine()
	{
		yield return new WaitForSeconds(0.3f);
		if ((UnityEngine.Object)(object)zombie == null || ((Zombie)zombie).beforeDying)
		{
			OnSmashEnd();
			yield break;
		}
		yield return new WaitForSeconds(1.2f);
		if ((UnityEngine.Object)(object)zombie == null || ((Zombie)zombie).beforeDying)
		{
			OnSmashEnd();
			yield break;
		}
		ExecuteSmash();
		yield return new WaitForSeconds(0.5f);
		OnSmashEnd();
	}

	private Plant SearchPlant()
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		Board instance = Board.Instance;
		if ((UnityEngine.Object)(object)instance == null || (UnityEngine.Object)(object)zombie == null || ((Entity)zombie).axis == null)
		{
			return null;
		}
		Il2CppSystem.Collections.Generic.List<Plant> plantArray = instance.boardEntity.plants;
		if (plantArray == null)
		{
			return null;
		}
		for (int num = instance.columnNum; num >= 0; num--)
		{
			foreach (Plant item in plantArray)
			{
				if (!((UnityEngine.Object)(object)item == null) && item.thePlantColumn == num && item.thePlantRow == ((Zombie)zombie).theZombieRow && !item.plantTag.flyingPlant && !TypeMgr.IsPickaxeStar(item.thePlantType) && !(((Entity)item).axis == null))
				{
					float x = ((Entity)item).axis.position.x;
					float x2 = ((Entity)zombie).axis.position.x;
					bool flag = (float)Math.Abs(((Zombie)zombie).Column - item.thePlantColumn) <= 2f;
					if ((x2 >= x) & flag)
					{
						return item;
					}
				}
			}
		}
		return null;
	}

	private void ExecuteSmash()
	{
		try
		{
			Plant val = SearchPlant();
			if ((UnityEngine.Object)(object)val != null && !val.dying)
			{
				val.TakeDamage(10000000);
				val.RealTakeDamage(10000000);
				val.Crashed(0, 0, (Zombie)null);
				val.Die((Plant.DieReason)0);
			}
			if (!((UnityEngine.Object)(object)zombie == null))
			{
				_ = ((Zombie)zombie).beforeDying;
			}
		}
		catch (Exception ex)
		{
			ManualLogSource log = Plugin.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(14, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("ExecuteSmash: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	private void OnSmashEnd()
	{
		try
		{
			ResetAllAnimBools();
			if (anim != null)
			{
				anim.SetFloat("Speed", 0.5f);
			}
			lastDeltaPosition = Vector3.zero;
			isSmashActive = false;
			smashCooldownTimer = 20f;
		}
		catch (Exception ex)
		{
			ManualLogSource log = Plugin.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(12, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("OnSmashEnd: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	private void StartLaserAttack()
	{
		try
		{
			if (!IsAnyAnimationActive() && !(anim == null))
			{
				isLaserActive = true;
				lastActionTime = Time.time;
				lastDeltaPosition = Vector3.zero;
				anim.SetFloat("Speed", 0f);
				anim.SetBool("isShoot", value: true);
				MonoBehaviourExtensions.StartCoroutine(this, LaserFireCoroutine());
				laserFlameTimer = 0f;
			}
		}
		catch (Exception ex)
		{
			ManualLogSource log = Plugin.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(18, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("StartLaserAttack: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	private void StopLaserAudio1()
	{
		try
		{
			if (currentLaserAudio1 != null)
			{
				currentLaserAudio1.Stop();
				if (currentLaserAudio1.gameObject != null)
				{
					UnityEngine.Object.Destroy(currentLaserAudio1.gameObject);
				}
				currentLaserAudio1 = null;
			}
		}
		catch (Exception ex)
		{
			ManualLogSource log = Plugin.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(17, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("StopLaserAudio·: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	private void StopLaserAudio2()
	{
		try
		{
			if (currentLaserAudio2 != null)
			{
				currentLaserAudio2.Stop();
				if (currentLaserAudio2.gameObject != null)
				{
					UnityEngine.Object.Destroy(currentLaserAudio2.gameObject);
				}
				currentLaserAudio2 = null;
			}
		}
		catch (Exception ex)
		{
			ManualLogSource log = Plugin.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(17, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("StopLaserAudio2: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	private IEnumerator LaserFireCoroutine()
	{
		yield return new WaitForSeconds(0.3f);
		GameObject gameObject = new GameObject("LightningAudio1");
		currentLaserAudio1 = gameObject.AddComponent<AudioSource>();
		currentLaserAudio1.volume = 0.1f;
		savedVolume1 = 0.1f;
		currentLaserAudio1.clip = Plugin.laserVoice1;
		currentLaserAudio1.Play();
		if ((UnityEngine.Object)(object)zombie == null || ((Zombie)zombie).beforeDying)
		{
			OnLaserEnd();
			yield break;
		}
		float num = 12f;
		laserComponent.SetDamage(CalcLaserDmg());
		laserComponent.FireLaser(num, OnLaserEnd);
		yield return new WaitForSeconds(num);
		OnLaserEnd();
	}

	private void OnLaserEnd()
	{
		try
		{
			if (isLaserActive && !(laserComponent == null))
			{
				laserComponent.StopLaser();
				StopLaserAudio1();
				ResetAllAnimBools();
				if (anim != null)
				{
					anim.SetFloat("Speed", 0.5f);
					anim.SetBool("isShoot", value: false);
				}
				lastDeltaPosition = Vector3.zero;
				isLaserActive = false;
				laserCooldownTimer = GetLaserCooldown(55f);
			}
		}
		catch (Exception ex)
		{
			ManualLogSource log = Plugin.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(12, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("OnLaserEnd: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	private Zombie FindZombieNeedRescue()
	{
		try
		{
			foreach (Zombie summonZombie in summonZombies)
			{
				if (!((UnityEngine.Object)(object)summonZombie == null))
				{
					IronGuardGargantuar component = ((Component)(object)summonZombie).GetComponent<IronGuardGargantuar>();
					if (component != null && component.isInDeathDelay)
					{
						return summonZombie;
					}
				}
			}
			Il2CppSystem.Collections.Generic.List<Zombie> allZombies = Lawnf.GetAllZombies(true);
			Vector3 position = ((Entity)zombie).axis.position;
			foreach (Zombie item in allZombies)
			{
				if (!((UnityEngine.Object)(object)item == null) && !((UnityEngine.Object)(object)item == (UnityEngine.Object)(object)zombie) && !item.beforeDying && !item.isMindControlled && ((Entity)item).axis.position.x < position.x)
				{
					return item;
				}
			}
		}
		catch (Exception ex)
		{
			ManualLogSource log = Plugin.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(22, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("FindZombieNeedRescue: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
		return null;
	}

	private void StartRandomLaser()
	{
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (anim == null)
			{
				return;
			}
			isRandomLaserActive = true;
			Plant randomPlantInRange = GetRandomPlantInRange();
			if ((UnityEngine.Object)(object)randomPlantInRange == null)
			{
				OnRandomLaserEnd();
				return;
			}
			lastActionTime = Time.time;
			lastDeltaPosition = Vector3.zero;
			if (anim != null)
			{
				anim.SetFloat("Speed", 0f);
				anim.enabled = false;
			}
			MonoBehaviourExtensions.StartCoroutine(this, RandomLaserCoroutine());
			ManualLogSource log = Plugin.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(33, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExInfoLogInterpolatedStringHandler.AppendLiteral("StartRandomLaser: 开始随机定点激光，目标植物=");
					bepInExInfoLogInterpolatedStringHandler.AppendFormatted<PlantType>(randomPlantInRange.thePlantType);
					bepInExInfoLogInterpolatedStringHandler.AppendLiteral("°");
				}
				log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
			}
		}
		catch (Exception)
		{
		}
	}

	private Plant GetRandomPlantInRange()
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)Board.Instance == null)
		{
			return null;
		}
		Il2CppSystem.Collections.Generic.List<Plant> allPlants = Lawnf.GetAllPlants();
		if (allPlants == null || allPlants.Count == 0)
		{
			return null;
		}
		System.Collections.Generic.List<Plant> list = new System.Collections.Generic.List<Plant>();
		foreach (Plant item in allPlants)
		{
			if (!((UnityEngine.Object)(object)item == null) && !item.dying && !(((Component)(object)item).transform == null) && !TypeMgr.IsPickaxeStar(item.thePlantType))
			{
				list.Add(item);
			}
		}
		if (list.Count == 0)
		{
			return null;
		}
		int index = UnityEngine.Random.Range(0, list.Count);
		return list[index];
	}

	private IEnumerator RandomLaserCoroutine()
	{
		yield return new WaitForSeconds(0.3f);
		GameObject gameObject = new GameObject("RandomLaserAudio");
		currentLaserAudio1 = gameObject.AddComponent<AudioSource>();
		currentLaserAudio1.volume = 0.1f;
		savedVolume1 = 0.1f;
		currentLaserAudio1.clip = Plugin.laserVoice1;
		currentLaserAudio1.Play();
		if ((UnityEngine.Object)(object)zombie == null || ((Zombie)zombie).beforeDying)
		{
			OnRandomLaserEnd();
			yield break;
		}
		if (laserComponent != null && bone4Node != null)
		{
			laserComponent.SetTargetMode(enabled: true, bone4Node);
		}
		if (laserComponent != null)
		{
			laserComponent.SetHealMode(heal: false);
			laserComponent.SetDamage(CalcLaserDmg());
		}
		yield return MonoBehaviourExtensions.StartCoroutine(this, RandomLaserAttackCoroutine(15f));
		OnRandomLaserEnd();
	}

	private IEnumerator RandomLaserAttackCoroutine(float duration)
	{
		if (laserComponent == null || bone4Node == null)
		{
			yield break;
		}
		float elapsed = 0f;
		float attackInterval = 2f;
		float nextAngleChangeTime = attackInterval;
		Quaternion originalHeadRotation = bone4Node.localRotation;
		_ = bone4Node.localRotation.eulerAngles;
		if (bone5Node != null)
		{
			Vector3 eulerAngles = bone5Node.localRotation.eulerAngles;
			bone5Node.localRotation = Quaternion.Euler(eulerAngles.x, eulerAngles.y, 28.7f);
		}
		if (laserComponent != null)
		{
			laserComponent.FireLaser(duration, null);
		}
		float currentTargetAngle = 163f;
		float idx = UnityEngine.Random.Range(0f, 1f);
		while (elapsed < duration)
		{
			if ((int)GameAPP.theGameStatus != 1 && (int)GameAPP.theGameStatus != 3 && (int)GameAPP.theGameStatus != 4)
			{
				elapsed += Time.deltaTime;
				if (elapsed >= nextAngleChangeTime)
				{
					currentTargetAngle = ((!(idx <= 0.5f)) ? UnityEngine.Random.Range(180f, 210f) : UnityEngine.Random.Range(110f, 180f));
					nextAngleChangeTime += attackInterval;
				}
				Vector3 eulerAngles2 = bone4Node.localRotation.eulerAngles;
				Quaternion b = Quaternion.Euler(eulerAngles2.x, eulerAngles2.y, currentTargetAngle);
				bone4Node.localRotation = Quaternion.Slerp(bone4Node.localRotation, b, Time.deltaTime * 2f);
				if (bone5Node != null)
				{
					Vector3 eulerAngles3 = bone5Node.localRotation.eulerAngles;
					bone5Node.localRotation = Quaternion.Euler(eulerAngles3.x, eulerAngles3.y, 28.7f);
				}
			}
			yield return null;
		}
		float resetElapsed = 0f;
		float resetDuration = 0.5f;
		while (resetElapsed < resetDuration)
		{
			if ((int)GameAPP.theGameStatus != 1 && (int)GameAPP.theGameStatus != 3 && (int)GameAPP.theGameStatus != 4)
			{
				resetElapsed += Time.deltaTime;
				bone4Node.localRotation = Quaternion.Slerp(bone4Node.localRotation, originalHeadRotation, resetElapsed / resetDuration);
			}
			yield return null;
		}
		bone4Node.localRotation = originalHeadRotation;
	}

	private Vector3 GetMouthPosition()
	{
		if (laserNode != null)
		{
			Vector3 position = laserNode.position;
			position.y += 0.35f;
			return position;
		}
		return ((Component)(object)zombie).transform.position;
	}

	private void OnRandomLaserEnd()
	{
		try
		{
			if (isRandomLaserActive)
			{
				if (laserComponent != null)
				{
					laserComponent.SetTargetMode(enabled: false, null);
					laserComponent.StopLaser();
				}
				StopLaserAudio1();
				if (bone5Node != null)
				{
					Vector3 eulerAngles = bone5Node.localRotation.eulerAngles;
					bone5Node.localRotation = Quaternion.Euler(eulerAngles.x, eulerAngles.y, 8.5908f);
				}
				if (!isGoDieActive && bone4Node != null && headRotationInitialized)
				{
					bone4Node.localRotation = originalHeadRotation;
				}
				ResetAllAnimBools();
				if (!isGoDieActive && anim != null)
				{
					anim.enabled = true;
					anim.SetFloat("Speed", 0.5f);
				}
				lastDeltaPosition = Vector3.zero;
				isRandomLaserActive = false;
				randomLaserCooldownTimer = GetLaserCooldown(55f);
			}
		}
		catch (Exception ex)
		{
			ManualLogSource log = Plugin.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(18, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("OnRandomLaserEnd: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	private bool VaildHealZombie(Zombie z)
	{
		if (z.theHealth >= z.theMaxHealth && z.theFirstArmorHealth >= z.theFirstArmorMaxHealth)
		{
			return z.theSecondArmorHealth < z.theSecondArmorMaxHealth;
		}
		return true;
	}

	private void StartHealLaser(Zombie target)
	{
		try
		{
			isHealLaserActive = true;
			bool flag = false;
			Il2CppSystem.Collections.Generic.List<Zombie> allZombies = Lawnf.GetAllZombies(false);
			Vector3 position = ((Entity)zombie).axis.position;
			int num = 0;
			foreach (Zombie item in allZombies)
			{
				if (!((UnityEngine.Object)(object)item == null) && !((UnityEngine.Object)(object)item == (UnityEngine.Object)(object)zombie) && !item.beforeDying && !item.isMindControlled)
				{
					num++;
					bool flag2 = ((Entity)item).axis.position.x < position.x;
					bool flag3 = VaildHealZombie(item);
					if (flag2 & flag3)
					{
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				OnHealLaserEnd();
				return;
			}
			currentHealTarget = null;
			lastActionTime = Time.time;
			lastDeltaPosition = Vector3.zero;
			if (anim != null)
			{
				anim.SetFloat("Speed", 0f);
				anim.enabled = false;
			}
			MonoBehaviourExtensions.StartCoroutine(this, HealLaserCoroutine());
		}
		catch (Exception)
		{
		}
	}

	private IEnumerator HealLaserCoroutine()
	{
		yield return new WaitForSeconds(0.3f);
		GameObject gameObject = new GameObject("HealLaserAudio");
		currentLaserAudio1 = gameObject.AddComponent<AudioSource>();
		currentLaserAudio1.volume = 0.1f;
		savedVolume1 = 0.1f;
		currentLaserAudio1.clip = Plugin.laserVoice1;
		currentLaserAudio1.Play();
		if ((UnityEngine.Object)(object)zombie == null || ((Zombie)zombie).beforeDying)
		{
			OnHealLaserEnd();
			yield break;
		}
		if (laserComponent != null && bone4Node != null)
		{
			laserComponent.SetTargetMode(enabled: true, bone4Node);
		}
		if (laserComponent != null)
		{
			laserComponent.SetHealMode(heal: true);
			laserComponent.SetDamage(CalcLaserDmg());
		}
		MonoBehaviourExtensions.StartCoroutine(this, HealLaserHeadRotationCoroutine(14f));
		float startTime = Time.time;
		while (Time.time - startTime < 14f)
		{
			if (isGamePaused)
			{
				startTime += Time.deltaTime;
			}
			yield return null;
		}
		OnHealLaserEnd();
	}

	private IEnumerator HealLaserHeadRotationCoroutine(float duration)
	{
		if (laserComponent == null || bone4Node == null)
		{
			yield break;
		}
		float elapsed = 0f;
		float currentAngle = UnityEngine.Random.Range(110f, 200f);
		float targetAngle = UnityEngine.Random.Range(110f, 200f);
		float rotationSpeed = 10f;
		Quaternion originalHeadRotation = bone4Node.localRotation;
		_ = bone4Node.localRotation.eulerAngles;
		if (bone5Node != null)
		{
			Vector3 eulerAngles = bone5Node.localRotation.eulerAngles;
			bone5Node.localRotation = Quaternion.Euler(eulerAngles.x, eulerAngles.y, 28.7f);
		}
		if (laserComponent != null)
		{
			laserComponent.FireLaser(duration, null);
		}
		Zombie currentHealingZombie = null;
		float healStartTime = 0f;
		float lastHealTime = 0f;
		bool isHealing = false;
		float lockedAngle = currentAngle;
		while (elapsed < duration)
		{
			if ((int)GameAPP.theGameStatus != 1 && (int)GameAPP.theGameStatus != 3 && (int)GameAPP.theGameStatus != 4)
			{
				elapsed += Time.deltaTime;
				if (!isHealing)
				{
					if (Mathf.Abs(targetAngle - currentAngle) < 0.5f)
					{
						targetAngle = UnityEngine.Random.Range(110f, 200f);
					}
					if (Mathf.Abs(targetAngle - currentAngle) > 0.1f)
					{
						float maxDelta = rotationSpeed * Time.deltaTime;
						currentAngle = Mathf.MoveTowards(currentAngle, targetAngle, maxDelta);
					}
					Vector3 eulerAngles2 = bone4Node.localRotation.eulerAngles;
					bone4Node.localRotation = Quaternion.Euler(eulerAngles2.x, eulerAngles2.y, currentAngle);
				}
				else
				{
					Vector3 eulerAngles3 = bone4Node.localRotation.eulerAngles;
					bone4Node.localRotation = Quaternion.Euler(eulerAngles3.x, eulerAngles3.y, lockedAngle);
				}
				if (bone5Node != null)
				{
					Vector3 eulerAngles4 = bone5Node.localRotation.eulerAngles;
					bone5Node.localRotation = Quaternion.Euler(eulerAngles4.x, eulerAngles4.y, 28.7f);
				}
				Zombie healHitZombie = laserComponent.HealHitZombie;
				bool isEnhancedMode = laserComponent.IsEnhancedMode;
				if ((UnityEngine.Object)(object)healHitZombie == null && (UnityEngine.Object)(object)currentHealingZombie != null)
				{
					currentHealingZombie = null;
					isHealing = false;
					targetAngle = UnityEngine.Random.Range(110f, 200f);
				}
				if ((UnityEngine.Object)(object)healHitZombie != null && (UnityEngine.Object)(object)healHitZombie != (UnityEngine.Object)(object)currentHealingZombie)
				{
					if (VaildHealZombie(healHitZombie))
					{
						currentHealingZombie = healHitZombie;
						healStartTime = elapsed;
						isHealing = true;
						lockedAngle = currentAngle;
						int instanceID = ((UnityEngine.Object)(object)healHitZombie).GetInstanceID();
						if (!healingZombieIds.Contains(instanceID))
						{
							healingZombieIds.Add(instanceID);
						}
					}
				}
				else if ((!((UnityEngine.Object)(object)healHitZombie != null) || !((UnityEngine.Object)(object)healHitZombie == (UnityEngine.Object)(object)currentHealingZombie)) && (UnityEngine.Object)(object)healHitZombie == null && (UnityEngine.Object)(object)currentHealingZombie != null && !isHealing)
				{
					currentHealingZombie = null;
				}
				if ((UnityEngine.Object)(object)currentHealingZombie != null && !currentHealingZombie.beforeDying)
				{
					if (elapsed - lastHealTime >= 0.5f)
					{
						int num = (int)((float)currentHealingZombie.TotalAllHealth * 0.05f);
						if (isEnhancedMode)
						{
							num *= 2;
						}
						IronGuardGargantuar component = ((Component)(object)currentHealingZombie).GetComponent<IronGuardGargantuar>();
						if (component != null)
						{
							component.ApplyHealLaserTick(num, isEnhancedMode);
						}
						else
						{
							currentHealingZombie.Recover((float)num);
						}
						lastHealTime = elapsed;
					}
					if (elapsed - healStartTime >= 5f)
					{
						int instanceID2 = ((UnityEngine.Object)(object)currentHealingZombie).GetInstanceID();
						if (healingZombieIds.Contains(instanceID2))
						{
							healingZombieIds.Remove(instanceID2);
						}
						currentHealingZombie = null;
						isHealing = false;
					}
				}
				else if ((UnityEngine.Object)(object)currentHealingZombie != null && currentHealingZombie.beforeDying)
				{
					int instanceID3 = ((UnityEngine.Object)(object)currentHealingZombie).GetInstanceID();
					if (healingZombieIds.Contains(instanceID3))
					{
						healingZombieIds.Remove(instanceID3);
					}
					currentHealingZombie = null;
					isHealing = false;
				}
			}
			yield return null;
		}
		float resetElapsed = 0f;
		float resetDuration = 0.5f;
		while (resetElapsed < resetDuration)
		{
			if ((int)GameAPP.theGameStatus != 1 && (int)GameAPP.theGameStatus != 3 && (int)GameAPP.theGameStatus != 4)
			{
				resetElapsed += Time.deltaTime;
				bone4Node.localRotation = Quaternion.Slerp(bone4Node.localRotation, originalHeadRotation, resetElapsed / resetDuration);
			}
			yield return null;
		}
		bone4Node.localRotation = originalHeadRotation;
	}

	private void OnHealLaserEnd()
	{
		try
		{
			if (isHealLaserActive)
			{
				if (laserComponent != null)
				{
					laserComponent.SetTargetMode(enabled: false, null);
					laserComponent.StopLaser();
				}
				StopLaserAudio1();
				if (bone5Node != null)
				{
					Vector3 eulerAngles = bone5Node.localRotation.eulerAngles;
					bone5Node.localRotation = Quaternion.Euler(eulerAngles.x, eulerAngles.y, 8.5908f);
				}
				if (!isGoDieActive && bone4Node != null && headRotationInitialized)
				{
					bone4Node.localRotation = originalHeadRotation;
				}
				ResetAllAnimBools();
				if (!isGoDieActive && anim != null)
				{
					anim.enabled = true;
					anim.SetFloat("Speed", 0.5f);
				}
				healingZombieIds.Clear();
				lastDeltaPosition = Vector3.zero;
				isHealLaserActive = false;
				currentHealTarget = null;
				healLaserCooldownTimer = GetLaserCooldown(55f);
			}
		}
		catch (Exception)
		{
		}
	}

	private Plant FindLaserTarget()
	{
		try
		{
			if ((UnityEngine.Object)(object)Board.Instance == null || Board.Instance.boardEntity == null)
			{
				return null;
			}
			Il2CppSystem.Collections.Generic.List<Plant> plantArray = Board.Instance.boardEntity.plants;
			if (plantArray == null || plantArray.Count == 0)
			{
				return null;
			}
			Plant result = null;
			float num = 0f;
			foreach (Plant item in plantArray)
			{
				if (!((UnityEngine.Object)(object)item == null) && !item.dying && Mathf.Abs(item.thePlantRow - ((Zombie)zombie).theZombieRow) <= 2)
				{
					float num2 = CalculateTargetScore(item);
					if (num2 > num)
					{
						num = num2;
						result = item;
					}
				}
			}
			return result;
		}
		catch (Exception)
		{
			return null;
		}
	}

	private float CalculateTargetScore(Plant plant)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		float num = 0f;
		float num2 = Mathf.Abs(((Component)(object)plant).transform.position.x - ((Component)(object)zombie).transform.position.x);
		num += Mathf.Max(0f, 10f - num2) * 10f;
		num += GetPlantThreatLevel(plant.thePlantType) * 50f;
		if ((float)plant.thePlantHealth < (float)plant.thePlantMaxHealth * 0.3f)
		{
			num += 30f;
		}
		if (plant.thePlantRow == ((Zombie)zombie).theZombieRow)
		{
			num += 20f;
		}
		float angleToTarget = GetAngleToTarget(((Component)(object)plant).transform.position);
		if (Mathf.Abs(angleToTarget) > 200f || Mathf.Abs(angleToTarget) < 110f)
		{
			num *= 0.3f;
		}
		return num;
	}

	private float GetPlantThreatLevel(PlantType type)
	{
		return 1f;
	}

	private float GetAngleToTarget(Vector3 targetPos)
	{
		if (bone4Node == null)
		{
			return 0f;
		}
		Vector2 normalized = new Vector2(targetPos.x - bone4Node.position.x, targetPos.y - bone4Node.position.y).normalized;
		float target = Mathf.Atan2(normalized.y, normalized.x) * 57.29578f;
		return Mathf.DeltaAngle(bone4Node.localRotation.eulerAngles.z, target);
	}

	private float GetTargetAngle(Vector3 targetPos)
	{
		if (bone4Node == null)
		{
			return 0f;
		}
		Vector2 normalized = new Vector2(targetPos.x - bone4Node.position.x, targetPos.y - bone4Node.position.y).normalized;
		float num = Mathf.Atan2(normalized.y, normalized.x) * 57.29578f;
		if (num < 0f)
		{
			num += 360f;
		}
		return num;
	}

	private IEnumerator AimAtTarget(Plant target, float duration)
	{
		if (!((UnityEngine.Object)(object)target == null) && !(bone4Node == null))
		{
			float elapsed = 0f;
			Quaternion startRotation = bone4Node.localRotation;
			while (elapsed < duration && !((UnityEngine.Object)(object)target == null) && !target.dying)
			{
				elapsed += Time.deltaTime;
				float t = elapsed / duration;
				Vector2 normalized = new Vector2(((Component)(object)target).transform.position.x - bone4Node.position.x, ((Component)(object)target).transform.position.y - bone4Node.position.y).normalized;
				float target2 = Mathf.Atan2(normalized.y, normalized.x) * 57.29578f;
				float z = originalHeadRotation.eulerAngles.z;
				float z2 = Mathf.Clamp(Mathf.DeltaAngle(z, target2), 110f, 200f) + z;
				Quaternion b = Quaternion.Euler(0f, 0f, z2);
				bone4Node.localRotation = Quaternion.Slerp(startRotation, b, t);
				yield return null;
			}
			isAiming = true;
		}
	}

	private void UpdateAimAtTarget(Plant target)
	{
		if (!((UnityEngine.Object)(object)target == null) && !(bone4Node == null) && isAiming)
		{
			Vector2 normalized = new Vector2(((Component)(object)target).transform.position.x - bone4Node.position.x, ((Component)(object)target).transform.position.y - bone4Node.position.y).normalized;
			float target2 = Mathf.Atan2(normalized.y, normalized.x) * 57.29578f;
			float z = originalHeadRotation.eulerAngles.z;
			float z2 = Mathf.Clamp(Mathf.DeltaAngle(z, target2), 110f, 200f) + z;
			Quaternion to = Quaternion.Euler(0f, 0f, z2);
			bone4Node.localRotation = Quaternion.RotateTowards(bone4Node.localRotation, to, 90f * Time.deltaTime);
		}
	}

	private IEnumerator ResetHeadRotation()
	{
		if (!(bone4Node == null))
		{
			float duration = 0.5f;
			float elapsed = 0f;
			Quaternion startRotation = bone4Node.localRotation;
			while (elapsed < duration)
			{
				elapsed += Time.deltaTime;
				float t = elapsed / duration;
				bone4Node.localRotation = Quaternion.Slerp(startRotation, originalHeadRotation, t);
				yield return null;
			}
			bone4Node.localRotation = originalHeadRotation;
		}
	}

	private void StartLaser1Attack()
	{
		try
		{
			if (!IsAnyAnimationActive() && !(anim == null))
			{
				isLaser1Active = true;
				lastActionTime = Time.time;
				lastDeltaPosition = Vector3.zero;
				ResetAllAnimBools();
				anim.SetFloat("Speed", 0f);
				anim.SetBool("isShoot1", value: true);
				MonoBehaviourExtensions.StartCoroutine(this, Laser1FireCoroutine());
				laserFlameTimer = 0f;
			}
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
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("StartLaser1Attack: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	private void ResetShoot1Bool()
	{
		if (anim != null)
		{
			anim.SetBool("isShoot1", value: false);
		}
	}

	private IEnumerator Laser1FireCoroutine()
	{
		yield return new WaitForSeconds(0.3f);
		GameObject gameObject = new GameObject("LightningAudio2");
		currentLaserAudio2 = gameObject.AddComponent<AudioSource>();
		currentLaserAudio2.volume = 0.1f;
		savedVolume2 = 0.1f;
		currentLaserAudio2.clip = Plugin.laserVoice2;
		currentLaserAudio2.Play();
		if ((UnityEngine.Object)(object)zombie == null || ((Zombie)zombie).beforeDying)
		{
			OnLaser1End();
			yield break;
		}
		laserComponent.SetDamage(CalcLaserDmg());
		laserComponent.FireLaser(13.7f, null);
		yield return new WaitForSeconds(13.7f);
		if (!((UnityEngine.Object)(object)zombie == null))
		{
			_ = ((Zombie)zombie).beforeDying;
		}
		OnLaser1End();
	}

	private void OnLaser1End()
	{
		try
		{
			if (isLaser1Active)
			{
				laserComponent.StopLaser();
				ResetAllAnimBools();
				if (anim != null)
				{
					anim.SetFloat("Speed", 0.5f);
				}
				lastDeltaPosition = Vector3.zero;
				isLaser1Active = false;
				laser1CooldownTimer = GetLaserCooldown(55f);
				StopLaserAudio2();
			}
		}
		catch (Exception ex)
		{
			ManualLogSource log = Plugin.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(13, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("OnLaser1End: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	private void StartSummonAction()
	{
		try
		{
			if (!IsAnyAnimationActive() && !(anim == null))
			{
				isSummonActive = true;
				lastActionTime = Time.time;
				lastDeltaPosition = Vector3.zero;
				anim.SetFloat("Speed", 0f);
				anim.SetBool("isSheid", value: true);
				Invoke("ResetSheidBool", 0.05f);
				MonoBehaviourExtensions.StartCoroutine(this, SheidCoroutine());
			}
		}
		catch (Exception ex)
		{
			ManualLogSource log = Plugin.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(18, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("StartSheidAction: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	private void ResetSheidBool()
	{
		if (anim != null)
		{
			anim.SetBool("isSheid", value: false);
		}
	}

	private IEnumerator SheidCoroutine()
	{
		UnityEngine.Random.Range(0f, 1f);
		_ = 0.5f;
		ExecuteFlag2(isSummon: true);
		float elapsed = 0f;
		while (elapsed < 2f)
		{
			if ((UnityEngine.Object)(object)zombie == null || ((Zombie)zombie).beforeDying)
			{
				OnSheidEnd();
				yield break;
			}
			elapsed += Time.deltaTime;
			yield return null;
		}
		ExecuteSheidEffect();
		OnSheidEnd();
	}

	private void ExecuteSheidEffect()
	{
		try
		{
			GameAPP.PlaySound(UnityEngine.Random.Range(54, 56), 0.5f, 1f);
		}
		catch (Exception ex)
		{
			ManualLogSource log = Plugin.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(20, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("ExecuteSheidEffect: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	private void CreateShield()
	{
		try
		{
			if (!((UnityEngine.Object)(object)zombie == null))
			{
				GameObject gameObject = new GameObject("TurtleShield");
				gameObject.transform.SetParent(((Component)(object)zombie).transform, worldPositionStays: false);
				gameObject.transform.localPosition = new Vector3(-1.5f, 1f, -0.1f);
				gameObject.transform.localScale = Vector3.one * 1.5f;
				TurtleShieldComponent turtleShieldComponent = gameObject.AddComponent<TurtleShieldComponent>();
				turtleShieldComponent.Initialize((Zombie)(object)zombie);
				activeShield = turtleShieldComponent;
			}
		}
		catch (Exception ex)
		{
			ManualLogSource log = Plugin.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(14, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("CreateShield: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	private void OnSheidEnd()
	{
		bool isEnabled = true;
		try
		{
			ManualLogSource log = Plugin.Log;
			if (log != null)
			{
				BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(47, 2, ref isEnabled);
				if (isEnabled)
				{
					bepInExInfoLogInterpolatedStringHandler.AppendLiteral("OnSheidEnd: 开始执行，isSummonActive=");
					bepInExInfoLogInterpolatedStringHandler.AppendFormatted(isSummonActive);
					bepInExInfoLogInterpolatedStringHandler.AppendLiteral(", activeShield=");
					bepInExInfoLogInterpolatedStringHandler.AppendFormatted(activeShield != null);
				}
				log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
			}
			ResetAllAnimBools();
			if (anim != null)
			{
				anim.SetFloat("Speed", 0.5f);
			}
			lastDeltaPosition = Vector3.zero;
			isSummonActive = false;
			summonCooldownTimer = 30f;
		}
		catch (Exception ex)
		{
			ManualLogSource log = Plugin.Log;
			if (log != null)
			{
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(12, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("OnSheidEnd: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	private bool CheckGoDieTrigger()
	{
		if (isGoDieActive || goDieTriggered)
		{
			return false;
		}
		if ((UnityEngine.Object)(object)zombie == null)
		{
			return false;
		}
		if (((Zombie)zombie).theHealth <= 0)
		{
			return true;
		}
		return false;
	}

	private void StartGoDieAction()
	{
		try
		{
			if (isGoDieActive || anim == null)
			{
				return;
			}
			StopAllCoroutines();
			if (isHealLaserActive)
			{
				isHealLaserActive = false;
				if (laserComponent != null)
				{
					laserComponent.StopLaser();
					laserComponent.SetHealMode(heal: false);
				}
				if ((UnityEngine.Object)(object)currentHealTarget != null)
				{
					int instanceID = ((UnityEngine.Object)(object)currentHealTarget).GetInstanceID();
					if (healingZombieIds.Contains(instanceID))
					{
						healingZombieIds.Remove(instanceID);
					}
					currentHealTarget = null;
				}
			}
			if (isRandomLaserActive)
			{
				isRandomLaserActive = false;
				if (laserComponent != null)
				{
					laserComponent.StopLaser();
				}
			}
			if (isLaserActive)
			{
				isLaserActive = false;
				if (laserComponent != null)
				{
					laserComponent.StopLaser();
				}
				if (currentLaserAudio1 != null)
				{
					currentLaserAudio1.Stop();
					currentLaserAudio1 = null;
				}
			}
			if (isLaser1Active)
			{
				isLaser1Active = false;
				if (laserComponent != null)
				{
					laserComponent.StopLaser();
				}
				if (currentLaserAudio2 != null)
				{
					currentLaserAudio2.Stop();
					currentLaserAudio2 = null;
				}
			}
			if (anim != null && !anim.enabled)
			{
				anim.enabled = true;
			}
			if (bone4Node != null && headRotationInitialized)
			{
				bone4Node.localRotation = originalHeadRotation;
			}
			if (bone5Node != null)
			{
				bone5Node.localRotation = Quaternion.Euler(0f, 0f, 8.5908f);
			}
			isGoDieActive = true;
			goDieTriggered = true;
			lastDeltaPosition = Vector3.zero;
			anim.SetFloat("Speed", 0f);
			anim.SetTrigger("goDie");
			MonoBehaviourExtensions.StartCoroutine(this, GoDieCoroutine());
		}
		catch (Exception ex)
		{
			ManualLogSource log = Plugin.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(18, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("StartGoDieAction: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	private IEnumerator GoDieCoroutine()
	{
		yield return new WaitForSeconds(1f);
		if (!((UnityEngine.Object)(object)zombie == null))
		{
			DestroyOtherBones();
			if (anim != null)
			{
				anim.enabled = false;
			}
			Animator component = ((Component)(object)zombie).GetComponent<Animator>();
			if (component != null && component != anim)
			{
				component.enabled = false;
			}
			ExecuteGoDieEffect();
			yield return new WaitForSeconds(30f);
			if (laserComponent != null)
			{
				laserComponent.StopLaser();
			}
			if (detachedHeadRoot != null)
			{
				UnityEngine.Object.Destroy(detachedHeadRoot.gameObject);
				detachedHeadRoot = null;
			}
			if ((UnityEngine.Object)(object)zombie != null && ((Component)(object)zombie).gameObject != null)
			{
				UnityEngine.Object.Destroy(((Component)(object)zombie).gameObject);
			}
		}
	}

	private void ExecuteGoDieEffect()
	{
		try
		{
			if (bone4Node == null)
			{
				Plugin.Log?.LogError("ExecuteGoDieEffect: bone4Node 为 null");
			}
			else
			{
				if ((UnityEngine.Object)(object)zombie == null || ((Component)(object)zombie).transform == null)
				{
					return;
				}
				Vector3 position = ((Component)(object)zombie).transform.position;
				float landY = Mouse.Instance.GetLandY(position.x, ((Zombie)zombie).theZombieRow);
				detachedHeadBaseX = position.x - 2.8f;
				detachedHeadLandY = landY;
				Vector3 position2 = new Vector3(detachedHeadBaseX, landY + 0.08f, bone4Node.position.z);
				GameObject gameObject = new GameObject("DetachedHeadRoot");
				detachedHeadRoot = gameObject.transform;
				detachedHeadRoot.position = position2;
				detachedHeadRoot.rotation = bone4Node.rotation;
				detachedHeadRoot.localScale = Vector3.one;
				detachedHeadRb = gameObject.AddComponent<Rigidbody2D>();
				if (!(detachedHeadRb == null))
				{
					detachedHeadRb.bodyType = RigidbodyType2D.Dynamic;
					detachedHeadRb.gravityScale = 1.2f;
					detachedHeadRb.mass = 1.5f;
					detachedHeadRb.drag = 0.8f;
					detachedHeadRb.angularDrag = 2.2f;
					detachedHeadRb.constraints = RigidbodyConstraints2D.None;
					detachedHeadRb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
					detachedHeadRb.interpolation = RigidbodyInterpolation2D.Interpolate;
					CircleCollider2D circleCollider2D = gameObject.AddComponent<CircleCollider2D>();
					if (circleCollider2D != null)
					{
						circleCollider2D.radius = 0.5f;
						circleCollider2D.isTrigger = true;
					}
					gameObject.name = $"DetachedHead_{((UnityEngine.Object)(object)zombie).GetInstanceID()}";
					bone4Node.SetParent(detachedHeadRoot, worldPositionStays: true);
					bone4Node.position = position2;
					if (laserNode != null)
					{
						laserNode.SetParent(bone4Node, worldPositionStays: true);
					}
					headDetached = true;
					goDieLaserFiring = false;
					goDieLaserDmgMultiplier = 1f;
					detachedHeadGrounded = true;
					MonoBehaviourExtensions.StartCoroutine(this, IntermittentLaserCoroutine());
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private void DestroyOtherBones()
	{
		try
		{
			if ((UnityEngine.Object)(object)zombie == null || ((Component)(object)zombie).transform == null)
			{
				return;
			}
			hiddenBones.Clear();
			int childCount = ((Component)(object)zombie).transform.childCount;
			for (int i = 0; i < childCount; i++)
			{
				Transform child = ((Component)(object)zombie).transform.GetChild(i);
				if (!(child == null) && !(child == bone4Node) && !IsChildOf(child, bone4Node))
				{
					child.gameObject.SetActive(value: false);
					hiddenBones.Add(child.gameObject);
				}
			}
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
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("DestroyOtherBones: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	private void RestoreHiddenBones()
	{
	}

	private bool IsChildOf(Transform child, Transform parent)
	{
		if (child == null || parent == null)
		{
			return false;
		}
		Transform parent2 = child.parent;
		while (parent2 != null)
		{
			if (parent2 == parent)
			{
				return true;
			}
			parent2 = parent2.parent;
		}
		return false;
	}

	private IEnumerator IntermittentLaserCoroutine()
	{
		float elapsed = 0f;
		float fireInterval = 2.2f;
		float nextCycleTime = 0f;
		int cycleCount = 0;
		while (elapsed < 30f && detachedHeadRoot != null)
		{
			elapsed += Time.deltaTime;
			UpdateDetachedHeadPhysicsState();
			if (!goDieLaserFiring && elapsed >= nextCycleTime)
			{
				goDieLaserFiring = true;
				cycleCount++;
				float a = 4.2f + (float)(cycleCount - 1) * 1.8f;
				a = Mathf.Min(a, 12f);
				if (detachedHeadRb != null)
				{
					Vector2 velocity = detachedHeadRb.velocity;
					detachedHeadRb.velocity = new Vector2(velocity.x, 0f);
				}
				MonoBehaviourExtensions.StartCoroutine(this, GoDieHeadRotationRoutine(a));
				if (detachedHeadRoot != null)
				{
					MonoBehaviourExtensions.StartCoroutine(this, GoDieHeadMoveRoutine(a));
				}
				Plugin.FlagDestory();
				MonoBehaviourExtensions.StartCoroutine(this, DelayedLaserStart(0.15f, a));
				MonoBehaviourExtensions.StartCoroutine(this, GoDieFirePhysicsCoroutine(a));
				nextCycleTime = elapsed + a + fireInterval;
			}
			yield return null;
		}
		if (laserComponent != null)
		{
			laserComponent.StopLaser();
		}
		goDieLaserFiring = false;
		OnHeadAnimationComplete();
	}

	private void OnHeadAnimationComplete()
	{
	}

	private void StartRecoverAction()
	{
		try
		{
			if (!isRecoverActive && isGoDieActive && !(anim == null))
			{
				isRecoverActive = true;
				lastDeltaPosition = Vector3.zero;
				if (anim != null)
				{
					anim.enabled = true;
				}
				Animator component = ((Component)(object)zombie).GetComponent<Animator>();
				if (component != null && component != anim)
				{
					component.enabled = true;
				}
				if (laserComponent != null)
				{
					laserComponent.StopLaser();
				}
				anim.SetTrigger("goRecover");
				MonoBehaviourExtensions.StartCoroutine(this, RecoverCoroutine());
			}
		}
		catch (Exception ex)
		{
			ManualLogSource log = Plugin.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(20, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("StartRecoverAction: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	private IEnumerator RecoverCoroutine()
	{
		yield return new WaitForSeconds(1.2f);
		if ((UnityEngine.Object)(object)zombie == null)
		{
			yield break;
		}
		try
		{
			if (Plugin.detachedFlag1 != null)
			{
				UnityEngine.Object.Destroy(Plugin.detachedFlag1);
				Plugin.detachedFlag1 = null;
			}
			if (Plugin.detachedFlag2 != null)
			{
				UnityEngine.Object.Destroy(Plugin.detachedFlag2);
				Plugin.detachedFlag2 = null;
			}
			int theZombieRow = ((Zombie)zombie).theZombieRow;
			float boxXFromColumn = Mouse.Instance.GetBoxXFromColumn(((Zombie)zombie).Column);
			if (laserComponent != null)
			{
				laserComponent.StopLaser();
			}
			if ((UnityEngine.Object)(object)Plugin.ironZombie == (UnityEngine.Object)(object)zombie)
			{
				Plugin.ironZombie = null;
			}
			UnityEngine.Object.Destroy(((Component)(object)zombie).gameObject);
			CreateZombie.Instance.SetZombie(theZombieRow, Plugin.theNewZombieType_a, boxXFromColumn, false);
		}
		catch (Exception ex)
		{
			ManualLogSource log = Plugin.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(19, 2, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("RecoverCoroutine: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("\n");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.StackTrace);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	private void ExecuteRecoverEffect()
	{
		try
		{
			if (detachedHeadRoot != null)
			{
				if (bone4Node != null)
				{
					bone4Node.SetParent(((Component)(object)zombie).transform, worldPositionStays: true);
				}
				UnityEngine.Object.Destroy(detachedHeadRoot.gameObject);
				detachedHeadRoot = null;
				detachedHeadRb = null;
				headDetached = false;
			}
			RestoreHiddenBones();
			if (anim != null)
			{
				anim.enabled = true;
			}
			Animator component = ((Component)(object)zombie).GetComponent<Animator>();
			if (component != null && component != anim)
			{
				component.enabled = true;
			}
			((Zombie)zombie).theHealth = ((Zombie)zombie).theMaxHealth;
			goDieTriggered = false;
			isGoDieActive = false;
			goDieLaserFiring = false;
			_ = (Vector2)((Component)(object)zombie).transform.position;
			GameAPP.PlaySound(UnityEngine.Random.Range(54, 56), 0.8f, 1f);
		}
		catch (Exception ex)
		{
			ManualLogSource log = Plugin.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(23, 2, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("ExecuteRecoverEffect: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("\n");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.StackTrace);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	private void OnRecoverEnd()
	{
		try
		{
			ResetAllAnimBools();
			if (anim != null)
			{
				anim.SetFloat("Speed", 0.5f);
			}
			lastDeltaPosition = Vector3.zero;
			isRecoverActive = false;
		}
		catch (Exception ex)
		{
			ManualLogSource log = Plugin.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(14, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("OnRecoverEnd: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	private IEnumerator GoDieHeadRotationRoutine(float duration)
	{
		if (!(detachedHeadRoot == null))
		{
			float elapsed = 0f;
			Quaternion startRotation = detachedHeadRoot.rotation;
			while (elapsed < duration && detachedHeadRoot != null)
			{
				elapsed += Time.deltaTime;
				float num = elapsed / duration;
				float z = -90f * num;
				detachedHeadRoot.rotation = startRotation * Quaternion.Euler(0f, 0f, z);
				yield return null;
			}
			if (detachedHeadRoot != null)
			{
				detachedHeadRoot.rotation = startRotation;
			}
		}
	}

	private IEnumerator GoDieFirePhysicsCoroutine(float duration)
	{
		float timer = 0f;
		while (timer < duration && detachedHeadRoot != null && detachedHeadRb != null)
		{
			timer += Time.deltaTime;
			if (detachedHeadRb == null || detachedHeadRoot == null)
			{
				break;
			}
			try
			{
				detachedHeadRb.AddTorque(goDieTorqueForce * Time.deltaTime, ForceMode2D.Force);
			}
			catch (Exception ex)
			{
				ManualLogSource log = Plugin.Log;
				if (log != null)
				{
					bool isEnabled = true;
					BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(37, 1, ref isEnabled);
					if (isEnabled)
					{
						bepInExErrorLogInterpolatedStringHandler.AppendLiteral("GoDieFirePhysicsCoroutine AddTorque: ");
						bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					}
					log.LogError(bepInExErrorLogInterpolatedStringHandler);
				}
			}
			yield return null;
		}
		goDieLaserFiring = false;
		if (laserComponent != null)
		{
			laserComponent.StopLaser();
		}
		Plugin.Log?.LogInfo("GoDie激光: 发射阶段结束");
	}

	private IEnumerator GoDieHeadMoveRoutine(float totalDuration)
	{
		if (isRecoverActive)
		{
			Plugin.Log?.LogInfo("GoDieHeadMoveRoutine: 复活动画激活中，跳过头部移动");
			yield break;
		}
		if (detachedHeadRoot == null)
		{
			Plugin.Log?.LogWarning("GoDieHeadMoveRoutine: detachedHeadRoot 为 null，跳过头部移动");
			yield break;
		}
		float elapsed = 0f;
		float baseY = detachedHeadLandY + 0.02f;
		float num = UnityEngine.Random.Range(0.8f, 1.8f);
		float targetY = baseY + num;
		float moveUpDuration = 0.3f;
		healingZombieIds.Clear();
		bool isEnabled = true;
		while (elapsed < moveUpDuration && detachedHeadRoot != null && !isRecoverActive)
		{
			elapsed += Time.deltaTime;
			float t = elapsed / moveUpDuration;
			float t2 = Mathf.SmoothStep(0f, 1f, t);
			if (detachedHeadRoot == null || isRecoverActive)
			{
				ManualLogSource log = Plugin.Log;
				if (log != null)
				{
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(65, 2, ref isEnabled);
					if (isEnabled)
					{
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("GoDieHeadMoveRoutine: 中断（阶段1） detachedHeadRoot=");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(detachedHeadRoot != null);
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral(", isRecoverActive=");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(isRecoverActive);
					}
					log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
				yield break;
			}
			Vector3 position = detachedHeadRoot.position;
			position.y = Mathf.Lerp(baseY, targetY, t2);
			detachedHeadRoot.position = position;
			if (detachedHeadRb != null && detachedHeadRb.simulated)
			{
				Vector2 velocity = detachedHeadRb.velocity;
				detachedHeadRb.velocity = new Vector2(velocity.x * 0.98f, 0f);
			}
			yield return null;
		}
		float holdDuration = totalDuration - moveUpDuration - 0.3f;
		float holdElapsed = 0f;
		while (holdElapsed < holdDuration && detachedHeadRoot != null && !isRecoverActive)
		{
			holdElapsed += Time.deltaTime;
			if (detachedHeadRoot == null || isRecoverActive)
			{
				ManualLogSource log = Plugin.Log;
				if (log != null)
				{
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(65, 2, ref isEnabled);
					if (isEnabled)
					{
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("GoDieHeadMoveRoutine: 中断（阶段2） detachedHeadRoot=");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(detachedHeadRoot != null);
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral(", isRecoverActive=");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(isRecoverActive);
					}
					log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
				yield break;
			}
			Vector3 position2 = detachedHeadRoot.position;
			position2.y = targetY;
			detachedHeadRoot.position = position2;
			if (detachedHeadRb != null && detachedHeadRb.simulated)
			{
				Vector2 velocity2 = detachedHeadRb.velocity;
				detachedHeadRb.velocity = new Vector2(velocity2.x * 0.98f, 0f);
			}
			yield return null;
		}
		float moveDownDuration = 0.3f;
		float downElapsed = 0f;
		while (downElapsed < moveDownDuration && detachedHeadRoot != null && !isRecoverActive)
		{
			downElapsed += Time.deltaTime;
			float t3 = downElapsed / moveDownDuration;
			float t4 = Mathf.SmoothStep(0f, 1f, t3);
			if (detachedHeadRoot == null || isRecoverActive)
			{
				ManualLogSource log = Plugin.Log;
				if (log != null)
				{
					BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(65, 2, ref isEnabled);
					if (isEnabled)
					{
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral("GoDieHeadMoveRoutine: 中断（阶段3） detachedHeadRoot=");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(detachedHeadRoot != null);
						bepInExWarningLogInterpolatedStringHandler.AppendLiteral(", isRecoverActive=");
						bepInExWarningLogInterpolatedStringHandler.AppendFormatted(isRecoverActive);
					}
					log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				}
				yield break;
			}
			Vector3 position3 = detachedHeadRoot.position;
			position3.y = Mathf.Lerp(targetY, baseY, t4);
			detachedHeadRoot.position = position3;
			if (detachedHeadRb != null && detachedHeadRb.simulated)
			{
				Vector2 velocity3 = detachedHeadRb.velocity;
				detachedHeadRb.velocity = new Vector2(velocity3.x * 0.98f, 0f);
			}
			yield return null;
		}
		if (detachedHeadRoot != null && !isRecoverActive)
		{
			Vector3 position4 = detachedHeadRoot.position;
			position4.y = baseY;
			detachedHeadRoot.position = position4;
		}
	}

	private void UpdateDetachedHeadPhysicsState()
	{
		if (detachedHeadRoot == null || detachedHeadRb == null)
		{
			return;
		}
		try
		{
			Vector3 position = detachedHeadRoot.position;
			Vector2 velocity = detachedHeadRb.velocity;
			float num = detachedHeadLandY + 0.02f;
			float num2 = detachedHeadBaseX + goDieMaxHorizontalOffset;
			float num3 = detachedHeadBaseX - goDieMaxHorizontalOffset;
			if (position.y <= num)
			{
				position.y = num;
				detachedHeadRoot.position = position;
				if (velocity.y < 0f)
				{
					velocity.y = 0f;
				}
				velocity.x *= goDieGroundFriction;
				detachedHeadRb.velocity = velocity;
				detachedHeadGrounded = true;
			}
			else
			{
				detachedHeadGrounded = false;
			}
			position = detachedHeadRoot.position;
			velocity = detachedHeadRb.velocity;
			if (position.x < num3)
			{
				position.x = num3;
				detachedHeadRoot.position = position;
				if (velocity.x < 0f)
				{
					velocity.x = 0f;
				}
				detachedHeadRb.velocity = velocity;
			}
			else if (position.x > num2)
			{
				position.x = num2;
				detachedHeadRoot.position = position;
				if (velocity.x > 0f)
				{
					velocity.x = 0f;
				}
				detachedHeadRb.velocity = velocity;
			}
		}
		catch (Exception ex)
		{
			ManualLogSource log = Plugin.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(32, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("UpdateDetachedHeadPhysicsState: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	private IEnumerator DelayedLaserStart(float delay, float duration)
	{
		yield return new WaitForSeconds(delay);
		if (laserComponent == null || detachedHeadRoot == null)
		{
			yield break;
		}
		try
		{
			goDieLaserDmgMultiplier *= 0.9f;
			int damage = Mathf.RoundToInt((float)CalcLaserDmg() * goDieLaserDmgMultiplier);
			laserComponent.SetDamage(damage);
			laserComponent.FireLaser(duration, null);
			if (bone5Node != null)
			{
				Vector3 eulerAngles = bone5Node.localRotation.eulerAngles;
				bone5Node.localRotation = Quaternion.Euler(eulerAngles.x, eulerAngles.y, 28.7f);
				MonoBehaviourExtensions.StartCoroutine(this, JawMovementCoroutine(duration));
			}
		}
		catch (Exception ex)
		{
			ManualLogSource log = Plugin.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(20, 2, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("DelayedLaserStart: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("\n");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.StackTrace);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	private IEnumerator MoveHeadCoroutine(Vector3 targetPos, float speed, bool isMovingUp)
	{
		if (detachedHeadRoot == null)
		{
			yield break;
		}
		Vector3 startPos = detachedHeadRoot.position;
		float moveTime = 0f;
		float maxMoveTime = 0.4f;
		while (detachedHeadRoot != null && moveTime < maxMoveTime)
		{
			moveTime += Time.deltaTime;
			float t = Mathf.Clamp01(moveTime / maxMoveTime);
			float t2 = (isMovingUp ? Mathf.SmoothStep(0f, 1f, t) : Mathf.Lerp(0f, 1f, t));
			Vector3 vector = Vector3.Lerp(startPos, targetPos, t2);
			if (detachedHeadRb != null)
			{
				detachedHeadRb.MovePosition(vector);
			}
			else
			{
				detachedHeadRoot.position = vector;
			}
			if (Vector3.Distance(detachedHeadRoot.position, targetPos) < 0.02f)
			{
				break;
			}
			yield return new WaitForFixedUpdate();
		}
		if (detachedHeadRoot != null)
		{
			if (detachedHeadRb != null)
			{
				detachedHeadRb.MovePosition(targetPos);
			}
			else
			{
				detachedHeadRoot.position = targetPos;
			}
		}
		_ = isMovingUp;
	}

	private IEnumerator EyeCoroutine(float duration)
	{
		bone6Node.localScale = Vector3.one;
		yield return new WaitForSeconds(duration);
		bone6Node.localScale = Vector3.zero;
	}

	private IEnumerator JawMovementCoroutine(float duration)
	{
		if (bone5Node == null)
		{
			yield break;
		}
		float elapsed = 0f;
		Vector3 eulerAngles = bone5Node.localRotation.eulerAngles;
		float fixedX = eulerAngles.x;
		float fixedY = eulerAngles.y;
		while (elapsed < duration)
		{
			elapsed += Time.deltaTime;
			if (bone5Node == null)
			{
				yield break;
			}
			try
			{
				bone5Node.localRotation = Quaternion.Euler(fixedX, fixedY, 28.7f);
			}
			catch (Exception)
			{
				yield break;
			}
			yield return null;
		}
		if (!(bone5Node != null))
		{
			yield break;
		}
		try
		{
			bone5Node.localRotation = Quaternion.Euler(fixedX, fixedY, 8.5908f);
		}
		catch (Exception ex2)
		{
			ManualLogSource log = Plugin.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(25, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("JawMovementCoroutine 恢复: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex2.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	private Vector2 GetLaserEndPos()
	{
		if (laserComponent != null)
		{
			return laserComponent.GetLaserEndPos();
		}
		if (laserNode != null)
		{
			return new Vector2(laserNode.position.x - 5f, laserNode.position.y);
		}
		return (Vector2)((Component)(object)zombie).transform.position + Vector2.left * 5f;
	}

	private bool HasKickTarget()
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		foreach (Collider2D item in Physics2D.OverlapCircleAll(new Vector2(((Component)(object)zombie).transform.position.x - 1.4f, ((Component)(object)zombie).transform.position.y), 1.2f))
		{
			if (item.TryGetComponent<Zombie>(out var component) && component.theZombieType != Plugin.theNewZombieType_b && CanKick(component))
			{
				return true;
			}
		}
		return false;
	}

	private void StartKickAttack()
	{
		try
		{
			if (!(anim == null))
			{
				isKickActive = true;
				lastActionTime = Time.time;
				lastDeltaPosition = Vector3.zero;
				anim.SetBool("isKick", value: true);
				Invoke("ResetKickBool", 0.05f);
				MonoBehaviourExtensions.StartCoroutine(this, KickCoroutine());
			}
		}
		catch (Exception ex)
		{
			ManualLogSource log = Plugin.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(17, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("StartKickAttack: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	private IEnumerator KickCoroutine()
	{
		yield return new WaitForSeconds(1.3f);
		ExecuteKick();
		yield return new WaitForSeconds(1.5f);
		ResetAllAnimBools();
		isKickActive = false;
		kickCooldownTimer = 10f;
	}

	private void ResetKickBool()
	{
		if (anim != null)
		{
			anim.SetBool("isKick", value: false);
		}
	}

	private void EndKick()
	{
		isKickActive = false;
		kickCooldownTimer = 10f;
	}

	private void ExecuteKick()
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			foreach (Collider2D item in Physics2D.OverlapCircleAll(new Vector2(((Component)(object)zombie).transform.position.x - 1.4f, ((Component)(object)zombie).transform.position.y), 1f))
			{
				if (item.TryGetComponent<Zombie>(out var component) && component.theZombieType != Plugin.theNewZombieType_b && CanKick(component) && (flag2Used || (!TypeMgr.IsLeaderZombie(component.theZombieType) && !TypeMgr.IsBossZombie(component.theZombieType) && !TypeMgr.UltimateZombie(component.theZombieType))))
				{
					KickZombie(component);
					break;
				}
			}
		}
		catch (Exception ex)
		{
			ManualLogSource log = Plugin.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(13, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("ExecuteKick: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	private bool CanKick(Zombie t)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Invalid comparison between Unknown and I4
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)t != null && (UnityEngine.Object)(object)t != (UnityEngine.Object)(object)zombie && !t.beforeDying && (int)t.theStatus != 1 && !TypeMgr.IsAirZombie(t.theZombieType) && ((Zombie)zombie).theZombieRow == t.theZombieRow)
		{
			return ((Zombie)zombie).theZombieType != Plugin.theNewZombieType_b;
		}
		return false;
	}

	private static Il2CppSystem.Collections.Generic.List<T> GetComponentsInChildrenSafe<T>(Transform root) where T : Component
	{
		Il2CppSystem.Collections.Generic.List<T> result = new Il2CppSystem.Collections.Generic.List<T>();
		Collect(root, result);
		return result;
		static void Collect(Transform current, Il2CppSystem.Collections.Generic.List<T> list)
		{
			T component = current.GetComponent<T>();
			if (component != null)
			{
				list.Add(component);
			}
			for (int i = 0; i < current.childCount; i++)
			{
				Collect(current.GetChild(i), list);
			}
		}
	}

	public static void SetAllChildCollidersEnabled(GameObject root, bool enabled)
	{
		foreach (Collider2D item in GetComponentsInChildrenSafe<Collider2D>(root.transform))
		{
			item.enabled = enabled;
		}
	}

	private void KickZombie(Zombie target)
	{
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (target.isMindControlled)
			{
				target.Die(2);
				return;
			}
			float num = UnityEngine.Random.Range(4f, 6f);
			float num2 = UnityEngine.Random.Range(6f, 8f);
			float num3 = (flag2Used ? num2 : num);
			float num4 = -1f;
			Vector2 startPosition = new Vector2(((Component)(object)zombie).transform.position.x - 1f, Mouse.Instance.GetLandY(((Component)(object)zombie).transform.position.x - 1f, ((Zombie)zombie).theZombieRow));
			float num5 = startPosition.x + num3 * num4;
			float landY = Mouse.Instance.GetLandY(num5, ((Zombie)zombie).theZombieRow);
			float num6 = 1.2f;
			float[] array = Plugin.CalculateProjectileParameters(startPosition, 0f, new Vector2(startPosition.x, startPosition.y), num6, new Vector2(num5, landY), num6);
			KickedZombieBoostComponent kickedZombieBoostComponent = ((Component)(object)target).gameObject.GetComponent<KickedZombieBoostComponent>() ?? ((Component)(object)target).gameObject.AddComponent<KickedZombieBoostComponent>();
			float num7 = (flag2Used ? 2f : 1.2f);
			if (array.Length > 3)
			{
				kickedZombieBoostComponent.ApplyBoostWithProjectile(num7, num7, startPosition, num5, num4, array[1], array[2], array[3], ((Zombie)zombie).theZombieRow, num6);
			}
			else
			{
				kickedZombieBoostComponent.ApplyBoost(num7, num7, num5, num4);
			}
			float num8 = UnityEngine.Random.Range(0f, 1f);
			if (flag2Used && !TypeMgr.IsBossZombie(target.theZombieType) && !TypeMgr.UltimateZombie(target.theZombieType) && TypeMgr.IsLeaderZombie(target.theZombieType) && !TypeMgr.IsGargantuar(target.theZombieType) && num8 > 0.66f)
			{
				Vector3 position = ((Component)(object)target).transform.position;
				int theZombieRow = target.theZombieRow;
				bool isMindControlled = target.isMindControlled;
				target.Die(2);
				CreateZombie instance = CreateZombie.Instance;
				if (instance != null)
				{
					instance.SetZombie(theZombieRow, (ZombieType)305, position.x, isMindControlled);
				}
			}
			GameAPP.PlaySound(43, 0.7f, 1.2f);
		}
		catch (Exception ex)
		{
			ManualLogSource log = Plugin.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(12, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("KickZombie: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	private void CrushPlants()
	{
		try
		{
			foreach (Collider2D item in Physics2D.OverlapCircleAll(((Component)(object)zombie).transform.position, 0.8f, LayerMask.GetMask("Plant", "TorchWood")))
			{
				if (item.TryGetComponent<Plant>(out var component) && !((UnityEngine.Object)(object)component == null) && !component.dying && component.thePlantRow == ((Zombie)zombie).theZombieRow && crushTimer >= 1f)
				{
					component.TakeDamage(1000);
					crushTimer = 0f;
					(((Component)(object)component).gameObject.GetComponent<PlantCrushDamageComponent>() ?? ((Component)(object)component).gameObject.AddComponent<PlantCrushDamageComponent>()).StartDamage(1000);
				}
			}
		}
		catch (Exception ex)
		{
			ManualLogSource log = Plugin.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(13, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("CrushPlants: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	private static Transform FindChild(Transform t, string name)
	{
		if (t == null)
		{
			return null;
		}
		if (t.name == name)
		{
			return t;
		}
		for (int i = 0; i < t.childCount; i++)
		{
			Transform transform = FindChild(t.GetChild(i), name);
			if (transform != null)
			{
				return transform;
			}
		}
		return null;
	}

	private void OnDestroy()
	{
		try
		{
			if (summonZombies != null && summonZombies.Count > 0)
			{
				foreach (Zombie item in new System.Collections.Generic.List<Zombie>(summonZombies))
				{
					if (!((UnityEngine.Object)(object)item == null) && !(((Component)(object)item).gameObject == null))
					{
						if (((Component)(object)item).GetComponent<IronGuardGargantuar>() != null)
						{
							UnityEngine.Object.Destroy(((Component)(object)item).gameObject);
						}
						else
						{
							UnityEngine.Object.Destroy(((Component)(object)item).gameObject);
						}
					}
				}
				summonZombies.Clear();
			}
			if ((UnityEngine.Object)(object)Plugin.ironZombie == (UnityEngine.Object)(object)zombie)
			{
				Plugin.ironZombie = null;
			}
			laserComponent?.StopLaser();
			ResetAllAnimBools();
			if ((UnityEngine.Object)(object)zombie != null)
			{
				SpriteRenderer component = ((Component)(object)zombie).GetComponent<SpriteRenderer>();
				if (component != null)
				{
					component.color = Color.white;
				}
			}
			if (anim != null)
			{
				anim.SetBool("isSmash", value: false);
				anim.SetBool("isGrap", value: false);
				anim.SetBool("isGrap1", value: false);
				anim.SetBool("isSheid", value: false);
				anim.SetBool("isFlag1", value: false);
				anim.SetBool("isFlag2", value: false);
			}
			Transform[] array = new Transform[7] { flag1Node, flag2Node, shadow1Node, shadow2Node, bone16Node, bone4Node, bone5Node };
			for (int i = 0; i < array.Length; i++)
			{
				_ = array[i] == null;
			}
			Plugin.FlagDestory();
		}
		catch (Exception ex)
		{
			ManualLogSource log = Plugin.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(11, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("OnDestroy: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	private void OnDrawGizmos()
	{
		if (isInitialized)
		{
			Gizmos.color = Color.yellow;
			Gizmos.DrawWireSphere(transform.position + Vector3.left * 1.4f, 0.6f);
			Gizmos.color = Color.red;
			Gizmos.DrawWireSphere(transform.position, 0.8f);
			if (isLaserActive && laserNode != null)
			{
				Gizmos.color = Color.green;
				Gizmos.DrawLine(laserNode.position, laserNode.position + new Vector3(-8f, -6f, 0f));
			}
		}
	}
}
