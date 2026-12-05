using Il2Cpp;
using MelonLoader;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using MengxiLib.MelonLoader;
using Il2CppTMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace ZhongLi.BepInEx;

public class ZhongLiComponent : MonoBehaviour
{
	private BigGatling? _plant;

	private TextMeshPro? _cooldownText;

	private TextMeshPro? _cooldownTextShadow;

	private bool _cooldownTextInitialized;

	private float _lastCooldownTextInitTime = -1f;

	private int _lastDisplayedCooldown = int.MinValue;

	private static PropertyInfo? _cachedHealthSliderProperty;

	private static PropertyInfo? _cachedTextHeadProperty;

	private static bool _reflectionInitialized = false;

	private float _shieldTimer;

	private const float SHIELD_INTERVAL = 12f;

	private const float SHIELD_PERCENTAGE = 0.272f;

	private const int SHIELD_AMOUNT = 8704;

	private const float SKILL_COOLDOWN_TIME = 30f;

	private float _skillCooldown;

	private bool _skillReady = true;

	private const float COOLDOWN_TEXT_FONT_SIZE = 2.5f;

	private const float COOLDOWN_TEXT_LOCAL_SCALE = 0.95f;

	private const int COOLDOWN_TEXT_SORT_ORDER = 10000;

	private const string COOLDOWN_TEXT_SORT_LAYER = "particle11";

	private static readonly Vector3 CooldownOverlayRootPos = new Vector3(0f, 0.88f, 0f);

	private static readonly Vector2 CooldownTextOffset = new Vector2(0f, 0f);

	private static readonly Vector2 CooldownShadowOffset = new Vector2(0.02f, -0.02f);

	private GameObject? _cooldownOverlayRoot;

	private GameObject? _targetFireInstance;

	private bool _isSelectingTarget;

	private Zombie? _setTarget;

	private List<GameObject> _explosionEffects = new List<GameObject>();

	private List<GameObject> _doomSuperEffects = new List<GameObject>();

	private static Dictionary<IntPtr, float> _petrifiedZombieSpeeds = new Dictionary<IntPtr, float>();

	public static Dictionary<IntPtr, GameObject> _plantShieldEffects = new Dictionary<IntPtr, GameObject>();

	private static bool _cachedHasZhongLi = false;

	private static float _lastZhongLiCheckTime = -1f;

	private const float ZHONGLI_CHECK_INTERVAL = 0.5f;

	private static float _lastShieldUpdateTime = -1f;

	private const float SHIELD_UPDATE_INTERVAL = 0.1f;

	public BigGatling? Plant
	{
		get
		{
			if ((UnityEngine.Object)(object)_plant == null)
			{
				_plant = gameObject.GetComponent<BigGatling>();
			}
			return _plant;
		}
	}

	public ZhongLiComponent()
		: base(ClassInjector.DerivedConstructorPointer<ZhongLiComponent>())
	{
		ClassInjector.DerivedConstructorBody((Il2CppObjectBase)(object)this);
	}

	public ZhongLiComponent(IntPtr i)
		: base(i)
	{
	}

	public void Awake()
	{
		_plant = gameObject.GetComponent<BigGatling>();
		_shieldTimer = 12f;
		_skillReady = true;
		_skillCooldown = 0f;
		UpdateZhongLiCache();
		transform.localScale = new Vector3(0.7f, 0.7f, 1f);
		try
		{
			if ((UnityEngine.Object)(object)_plant == null)
			{
				_plant = gameObject.AddComponent<BigGatling>();
			}
			if (gameObject.GetComponent<Collider2D>() == null)
			{
				BoxCollider2D boxCollider2D = gameObject.AddComponent<BoxCollider2D>();
				boxCollider2D.isTrigger = false;
				boxCollider2D.offset = Vector2.zero;
				boxCollider2D.size = new Vector2(0.55f, 1.2f);
			}
			int num = LayerMask.NameToLayer("Plant");
			if (num < 0)
			{
				num = LayerMask.NameToLayer("Default");
			}
			if (num >= 0)
			{
				gameObject.layer = num;
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine("[ZhongLi] 初始化可被僵尸识别的碰撞体失败: " + ex.Message);
		}
		if ((UnityEngine.Object)(object)_plant != null && ((Entity)_plant).anim != null)
		{
			((Entity)_plant).anim.SetTrigger("idle");
		}
	}

	public void Update()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)Plant == null || (UnityEngine.Object)(object)((Entity)Plant).board == null || (UnityEngine.Object)(object)Board.Instance == null || (int)GameAPP.theGameStatus != 0)
		{
			return;
		}
		_shieldTimer -= Time.deltaTime;
		if (_shieldTimer <= 0f)
		{
			_shieldTimer = 12f;
			ProvideShieldToAllPlants();
		}
		if (_lastShieldUpdateTime < 0f || Time.time - _lastShieldUpdateTime >= 0.1f)
		{
			_lastShieldUpdateTime = Time.time;
			UpdateShieldValues();
		}
		if (!_skillReady)
		{
			_skillCooldown -= Time.deltaTime;
			if (_skillCooldown <= 0f)
			{
				_skillCooldown = 0f;
				_skillReady = true;
				_lastDisplayedCooldown = int.MinValue;
				if ((UnityEngine.Object)(object)Plant != null && ((Entity)Plant).anim != null)
				{
					((Entity)Plant).anim.SetTrigger("shooting");
				}
			}
		}
		UpdateCooldownText();
		if ((UnityEngine.Object)(object)_setTarget != null && (_setTarget.theHealth <= 0 || _setTarget.beforeDying || _setTarget.isMindControlled))
		{
			_setTarget = null;
		}
		if (_skillReady && (UnityEngine.Object)(object)Plant != null && ((Entity)Plant).anim != null)
		{
			if (!((Entity)Plant).anim.GetCurrentAnimatorStateInfo(0).IsName("shooting"))
			{
				((Entity)Plant).anim.SetTrigger("shooting");
			}
		}
		else if (!_skillReady && (UnityEngine.Object)(object)Plant != null && ((Entity)Plant).anim != null && !((Entity)Plant).anim.GetCurrentAnimatorStateInfo(0).IsName("idle"))
		{
			((Entity)Plant).anim.SetTrigger("idle");
		}
	}

	private void ProvideShieldToAllPlants()
	{
		try
		{
			if ((UnityEngine.Object)(object)Board.Instance == null)
			{
				return;
			}
			UpdateZhongLiCache();
			if ((UnityEngine.Object)(object)Plant == null)
			{
				return;
			}
			int num = Mathf.RoundToInt((float)((Plant)Plant).thePlantMaxHealth * 0.272f);
			foreach (Plant componentsInChild in ((Component)(object)Board.Instance).GetComponentsInChildren<Plant>())
			{
				if (!((UnityEngine.Object)(object)componentsInChild == null) && !componentsInChild.isCrashed && componentsInChild.thePlantHealth > 0)
				{
					componentsInChild.theShieldHealth += num;
					if (_cachedHasZhongLi)
					{
						AddShieldEffect(componentsInChild);
					}
				}
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine("[ZhongLi] 提供护盾失败: " + ex.Message);
		}
	}

	private Transform? EnsureCooldownOverlayRoot()
	{
		if ((UnityEngine.Object)(object)Plant == null)
		{
			return null;
		}
		if (_cooldownOverlayRoot == null)
		{
			_cooldownOverlayRoot = new GameObject("ZhongLiCDOverlay");
			_cooldownOverlayRoot.transform.SetParent(((Component)(object)Plant).transform, worldPositionStays: false);
			_cooldownOverlayRoot.transform.localPosition = CooldownOverlayRootPos;
			_cooldownOverlayRoot.transform.localRotation = Quaternion.identity;
			_cooldownOverlayRoot.transform.localScale = Vector3.one;
			SortingGroup sortingGroup = _cooldownOverlayRoot.AddComponent<SortingGroup>();
			sortingGroup.sortingLayerName = "particle11";
			sortingGroup.sortingOrder = 10000;
		}
		return _cooldownOverlayRoot.transform;
	}

	private void InitializeCooldownText()
	{
		if ((UnityEngine.Object)(object)Plant == null)
		{
			return;
		}
		Transform transform = EnsureCooldownOverlayRoot();
		if (transform == null)
		{
			return;
		}
		if ((UnityEngine.Object)(object)_cooldownText != null && (UnityEngine.Object)(object)_cooldownTextShadow != null)
		{
			_cooldownTextInitialized = true;
			return;
		}
		try
		{
			if ((UnityEngine.Object)(object)_cooldownText == null)
			{
				_cooldownText = CreateCooldownPlantText("ZhongLiCD", new Color(1f, 0.84f, 0f), CooldownTextOffset, transform, "0", 1);
			}
			if ((UnityEngine.Object)(object)_cooldownTextShadow == null)
			{
				_cooldownTextShadow = CreateCooldownPlantText("ZhongLiCDShadow", Color.black, CooldownShadowOffset, transform, "0", 0);
			}
			if ((UnityEngine.Object)(object)_cooldownText != null && (UnityEngine.Object)(object)_cooldownTextShadow != null)
			{
				_cooldownTextInitialized = true;
				_lastDisplayedCooldown = int.MinValue;
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine("[ZhongLi] 初始化冷却文本失败: " + ex.Message);
		}
	}

	private void UpdateShieldValues()
	{
		try
		{
			if ((UnityEngine.Object)(object)Board.Instance == null)
			{
				return;
			}
			if (!HasZhongLiOnField())
			{
				foreach (KeyValuePair<IntPtr, GameObject> plantShieldEffect in _plantShieldEffects)
				{
					if (plantShieldEffect.Value != null && plantShieldEffect.Value.activeSelf)
					{
						plantShieldEffect.Value.SetActive(value: false);
					}
				}
				return;
			}
			foreach (Plant componentsInChild in ((Component)(object)Board.Instance).GetComponentsInChildren<Plant>())
			{
				if ((UnityEngine.Object)(object)componentsInChild == null || componentsInChild.isCrashed || componentsInChild.thePlantHealth <= 0)
				{
					continue;
				}
				if (componentsInChild.theShieldHealth < 0)
				{
					componentsInChild.theShieldHealth = 0;
				}
				if (componentsInChild.theShieldHealth > 0)
				{
					IntPtr pointer = ((Il2CppObjectBase)(object)componentsInChild).Pointer;
					if (_plantShieldEffects.ContainsKey(pointer))
					{
						GameObject gameObject = _plantShieldEffects[pointer];
						if (gameObject != null && !gameObject.activeSelf)
						{
							gameObject.SetActive(value: true);
						}
					}
					try
					{
						if ((UnityEngine.Object)(object)componentsInChild.healthSlider != null)
						{
							componentsInChild.UpdateText();
						}
					}
					catch (Exception ex)
					{
						Console.WriteLine("[ZhongLi] 更新护盾值显示失败: " + ex.Message);
					}
					continue;
				}
				IntPtr pointer2 = ((Il2CppObjectBase)(object)componentsInChild).Pointer;
				if (_plantShieldEffects.ContainsKey(pointer2))
				{
					GameObject gameObject2 = _plantShieldEffects[pointer2];
					if (gameObject2 != null && gameObject2.activeSelf)
					{
						gameObject2.SetActive(value: false);
					}
				}
			}
		}
		catch (Exception ex2)
		{
			Console.WriteLine("[ZhongLi] 更新护盾值失败: " + ex2.Message);
		}
	}

	private void UpdateCooldownText()
	{
		try
		{
			if ((UnityEngine.Object)(object)Plant == null || (UnityEngine.Object)(object)((Entity)Plant).board == null)
			{
				return;
			}
			if (!_cooldownTextInitialized || (UnityEngine.Object)(object)_cooldownText == null || (UnityEngine.Object)(object)_cooldownTextShadow == null)
			{
				if (_lastCooldownTextInitTime < 0f || Time.time - _lastCooldownTextInitTime >= 0.5f)
				{
					_lastCooldownTextInitTime = Time.time;
					InitializeCooldownText();
				}
				if (!_cooldownTextInitialized)
				{
					return;
				}
			}
			int num = 0;
			if (!_skillReady && _skillCooldown > 0f)
			{
				num = Mathf.CeilToInt(_skillCooldown);
				if (num < 0)
				{
					num = 0;
				}
			}
			string text = ((num > 0) ? num.ToString() : string.Empty);
			if (num != _lastDisplayedCooldown)
			{
				((TMP_Text)_cooldownText).text = text;
				((TMP_Text)_cooldownTextShadow).text = text;
				ApplyCooldownTextLayout(_cooldownText);
				ApplyCooldownTextLayout(_cooldownTextShadow);
				_lastDisplayedCooldown = num;
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine("[ZhongLi] 更新冷却文本失败: " + ex.Message);
		}
	}

	private static void UpdateZhongLiCache()
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)Board.Instance == null)
			{
				_cachedHasZhongLi = false;
				return;
			}
			foreach (Plant componentsInChild in ((Component)(object)Board.Instance).GetComponentsInChildren<Plant>())
			{
				if ((UnityEngine.Object)(object)componentsInChild != null && !componentsInChild.isCrashed && componentsInChild.thePlantHealth > 0 && (int)componentsInChild.thePlantType == 5081)
				{
					_cachedHasZhongLi = true;
					_lastZhongLiCheckTime = Time.time;
					return;
				}
			}
			_cachedHasZhongLi = false;
			_lastZhongLiCheckTime = Time.time;
		}
		catch (Exception ex)
		{
			Console.WriteLine("[ZhongLi] 更新钟离缓存失败: " + ex.Message);
			_cachedHasZhongLi = false;
		}
	}

	public static bool HasZhongLiOnField()
	{
		if (_lastZhongLiCheckTime < 0f || Time.time - _lastZhongLiCheckTime >= 0.5f)
		{
			UpdateZhongLiCache();
		}
		return _cachedHasZhongLi;
	}

	private static void AddShieldEffect(Plant plant)
	{
		if ((UnityEngine.Object)(object)plant == null || Core.ZhongLiShieldPrefab == null)
		{
			return;
		}
		if (!_cachedHasZhongLi)
		{
			IntPtr pointer = ((Il2CppObjectBase)(object)plant).Pointer;
			if (_plantShieldEffects.ContainsKey(pointer))
			{
				GameObject gameObject = _plantShieldEffects[pointer];
				if (gameObject != null && gameObject.activeSelf)
				{
					gameObject.SetActive(value: false);
				}
			}
			return;
		}
		try
		{
			IntPtr pointer2 = ((Il2CppObjectBase)(object)plant).Pointer;
			if (_plantShieldEffects.ContainsKey(pointer2))
			{
				GameObject gameObject2 = _plantShieldEffects[pointer2];
				if (gameObject2 != null && gameObject2.activeSelf)
				{
					return;
				}
				_plantShieldEffects.Remove(pointer2);
			}
			Vector3 position = ((((Entity)plant).axis != null) ? ((Entity)plant).axis.position : ((Component)(object)plant).transform.position);
			position.y += 0.5f;
			GameObject gameObject3 = UnityEngine.Object.Instantiate(Core.ZhongLiShieldPrefab, position, Quaternion.identity, ((Component)(object)plant).transform);
			if (!(gameObject3 != null))
			{
				return;
			}
			gameObject3.transform.SetParent(((Component)(object)plant).transform, worldPositionStays: false);
			gameObject3.transform.localScale = new Vector3(0.85f, 0.85f, 1f);
			SortingGroup component = ((Component)(object)plant).GetComponent<SortingGroup>();
			if (component != null)
			{
				SortingGroup sortingGroup = gameObject3.GetComponent<SortingGroup>();
				if (sortingGroup == null)
				{
					sortingGroup = gameObject3.AddComponent<SortingGroup>();
				}
				sortingGroup.sortingLayerID = component.sortingLayerID;
				sortingGroup.sortingOrder = component.sortingOrder + 1;
			}
			_plantShieldEffects[pointer2] = gameObject3;
		}
		catch (Exception ex)
		{
			Console.WriteLine("[ZhongLi] 添加护盾特效失败: " + ex.Message);
		}
	}

	public bool OnClick(Mouse mouse)
	{
		if ((UnityEngine.Object)(object)Plant == null || !_skillReady)
		{
			return false;
		}
		try
		{
			if (Core.ZhongLiTargetFirePrefab != null)
			{
				mouse.cannonPlant = (Plant)(object)Plant;
				Vector3 position = Camera.main.ScreenToWorldPoint(Input.mousePosition);
				position.z = 0f;
				GameObject gameObject = UnityEngine.Object.Instantiate(Core.ZhongLiTargetFirePrefab, position, Quaternion.identity, ((Component)(object)mouse).transform);
				gameObject.SetActive(value: true);
				gameObject.transform.localScale = new Vector3(0.15f, 0.15f, 1f);
				mouse.theItemOnMouse = gameObject;
				mouse.theItemOnMouse.name = "ZhongLiTargetFire";
				_targetFireInstance = gameObject;
				_isSelectingTarget = true;
				return true;
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine("[ZhongLi] 创建落点准星失败: " + ex.Message);
		}
		return false;
	}

	public void ReleaseClick(Mouse mouse)
	{
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		if (!_isSelectingTarget || (UnityEngine.Object)(object)Plant == null)
		{
			return;
		}
		try
		{
			Vector3 vector = Camera.main.ScreenToWorldPoint(Input.mousePosition);
			vector.z = 0f;
			RaycastHit2D[]? array = Physics2D.RaycastAll(vector, Vector2.zero);
			Zombie val = null;
			RaycastHit2D[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				RaycastHit2D raycastHit2D = array2[i];
				if (!(raycastHit2D.collider == null))
				{
					Zombie component = raycastHit2D.collider.GetComponent<Zombie>();
					if ((UnityEngine.Object)(object)component != null && !component.beforeDying && !component.isMindControlled && ((UnityEngine.Object)(object)val == null || component.theHealth > val.theHealth))
					{
						val = component;
					}
				}
			}
			if ((UnityEngine.Object)(object)val != null)
			{
				_setTarget = val;
				Console.WriteLine($"[ZhongLi] 设定攻击目标: {val.theZombieType}");
				Vector2 vector2 = ((Component)(object)val).transform.position;
				int columnFromX = Mouse.Instance.GetColumnFromX(vector2.x);
				int rowFromY = Mouse.Instance.GetRowFromY(vector2.x, vector2.y);
				float boxXFromColumn = Mouse.Instance.GetBoxXFromColumn(columnFromX);
				float boxYFromRow = Mouse.Instance.GetBoxYFromRow(rowFromY);
				Vector2 targetPos = new Vector2(boxXFromColumn, boxYFromRow);
				bool flag = false;
				bool useMoney = false;
				if (Board.Instance.theMoney >= 99999)
				{
					flag = true;
					useMoney = true;
				}
				else if (Board.Instance.theSun >= 50000)
				{
					flag = true;
					useMoney = false;
				}
				if (flag)
				{
					UseUltimate(targetPos, columnFromX, rowFromY, useMoney);
				}
				else
				{
					UseNormalSkill(targetPos, columnFromX, rowFromY);
				}
			}
			else
			{
				int columnFromX2 = Mouse.Instance.GetColumnFromX(vector.x);
				int rowFromY2 = Mouse.Instance.GetRowFromY(vector.x, vector.y);
				float boxXFromColumn2 = Mouse.Instance.GetBoxXFromColumn(columnFromX2);
				float boxYFromRow2 = Mouse.Instance.GetBoxYFromRow(rowFromY2);
				Vector2 targetPos2 = new Vector2(boxXFromColumn2, boxYFromRow2);
				bool flag2 = false;
				bool useMoney2 = false;
				if (Board.Instance.theMoney >= 99999)
				{
					flag2 = true;
					useMoney2 = true;
				}
				else if (Board.Instance.theSun >= 50000)
				{
					flag2 = true;
					useMoney2 = false;
				}
				if (flag2)
				{
					UseUltimate(targetPos2, columnFromX2, rowFromY2, useMoney2);
				}
				else
				{
					UseNormalSkill(targetPos2, columnFromX2, rowFromY2);
				}
			}
			if (_targetFireInstance != null)
			{
				UnityEngine.Object.Destroy(_targetFireInstance);
				_targetFireInstance = null;
			}
			_isSelectingTarget = false;
			if ((UnityEngine.Object)(object)Plant != null)
			{
				Extensions.StartCoroutine((MonoBehaviour)(object)Plant, CleanupExplosionEffects());
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine("[ZhongLi] 释放点击处理失败: " + ex.Message);
		}
	}

	private void UseNormalSkill(Vector2 targetPos, int column, int row)
	{
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			Vector2 targetPos2 = targetPos;
			int column2 = column;
			int row2 = row;
			if ((UnityEngine.Object)(object)_setTarget != null && !_setTarget.beforeDying && !_setTarget.isMindControlled)
			{
				Vector2 vector = ((Component)(object)_setTarget).transform.position;
				targetPos2 = new Vector2(vector.x, vector.y);
				column2 = Mouse.Instance.GetColumnFromX(targetPos2.x);
				row2 = Mouse.Instance.GetRowFromY(targetPos2.x, targetPos2.y);
				Console.WriteLine($"[ZhongLi] 普通技能使用设定目标位置: {_setTarget.theZombieType}");
			}
			if (Core.DoomMusicClip != null && (UnityEngine.Object)(object)Plant != null)
			{
				AudioSource audioSource = ((Component)(object)Plant).gameObject.GetComponent<AudioSource>();
				if (audioSource == null)
				{
					audioSource = ((Component)(object)Plant).gameObject.AddComponent<AudioSource>();
				}
				audioSource.clip = Core.DoomMusicClip;
				audioSource.Play();
			}
			if (Core.DoomSuperPrefab != null && (UnityEngine.Object)(object)((Entity)Plant).board != null)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(Core.DoomSuperPrefab, new Vector3(targetPos2.x, targetPos2.y, 0f), Quaternion.identity, ((Component)(object)((Entity)Plant).board).transform);
				gameObject.transform.localScale = new Vector3(0.1f, 0.1f, 1f);
				_doomSuperEffects.Add(gameObject);
				Extensions.StartCoroutine((MonoBehaviour)(object)Plant, DestroyEffectAfterDelay(gameObject, 2f));
			}
			if (Core.ZhongLiBoomPrefab != null)
			{
				Vector2 startPos = new Vector2(targetPos2.x - 5f, targetPos2.y + 8f);
				GameObject? gameObject2 = UnityEngine.Object.Instantiate(Core.ZhongLiBoomPrefab, new Vector3(startPos.x, startPos.y, 0f), Quaternion.identity, ((Component)(object)((Entity)Plant).board).transform);
				gameObject2.transform.localScale = new Vector3(0.1f, 0.1f, 1f);
				ZhongLiBoomBehaviour component = gameObject2.GetComponent<ZhongLiBoomBehaviour>();
				if (component != null)
				{
					component.Init(this, startPos, targetPos2, 1.6f);
				}
			}
			if ((UnityEngine.Object)(object)Plant != null)
			{
				Extensions.StartCoroutine((MonoBehaviour)(object)Plant, DelayedExplosion(targetPos2, column2, row2, isUltimate: false, _setTarget));
			}
			if ((UnityEngine.Object)(object)_setTarget != null)
			{
				_setTarget = null;
			}
			_skillReady = false;
			_skillCooldown = 30f;
			_lastDisplayedCooldown = int.MinValue;
			if ((UnityEngine.Object)(object)Plant != null && ((Entity)Plant).anim != null)
			{
				((Entity)Plant).anim.SetTrigger("idle");
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine("[ZhongLi] 使用普通技能失败: " + ex.Message);
		}
	}

	private void UseUltimate(Vector2 targetPos, int column, int row, bool useMoney)
	{
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (useMoney)
			{
				Board instance = Board.Instance;
				instance.theMoney -= Board.Instance.theMoney;
			}
			else
			{
				Board instance2 = Board.Instance;
				instance2.theSun -= Board.Instance.theSun;
			}
			Vector2 finalTargetPos = targetPos;
			int finalColumn = column;
			int finalRow = row;
			if ((UnityEngine.Object)(object)_setTarget != null && !_setTarget.beforeDying && !_setTarget.isMindControlled)
			{
				Vector2 vector = ((Component)(object)_setTarget).transform.position;
				finalTargetPos = new Vector2(vector.x, vector.y);
				finalColumn = Mouse.Instance.GetColumnFromX(finalTargetPos.x);
				finalRow = Mouse.Instance.GetRowFromY(finalTargetPos.x, finalTargetPos.y);
				Console.WriteLine($"[ZhongLi] 使用设定目标位置: {_setTarget.theZombieType}");
			}
			_skillReady = false;
			_skillCooldown = 30f;
			_lastDisplayedCooldown = int.MinValue;
			if ((UnityEngine.Object)(object)Plant != null && ((Entity)Plant).anim != null)
			{
				((Entity)Plant).anim.SetTrigger("idle");
			}
			if ((UnityEngine.Object)(object)Plant != null)
			{
				Extensions.StartCoroutine((MonoBehaviour)(object)Plant, DelayedUltimateLogic(finalTargetPos, finalColumn, finalRow));
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine("[ZhongLi] 使用大招失败: " + ex.Message);
		}
	}

	[HideFromIl2Cpp]
	private IEnumerator DelayedUltimateLogic(Vector2 finalTargetPos, int finalColumn, int finalRow)
	{
		if ((UnityEngine.Object)(object)Plant == null || (UnityEngine.Object)(object)((Entity)Plant).board == null || ((Plant)Plant).isCrashed)
		{
			yield break;
		}
		if (Core.DoomMusicClip != null && (UnityEngine.Object)(object)Plant != null)
		{
			AudioSource audioSource = ((Component)(object)Plant).gameObject.GetComponent<AudioSource>();
			if (audioSource == null)
			{
				audioSource = ((Component)(object)Plant).gameObject.AddComponent<AudioSource>();
			}
			audioSource.clip = Core.DoomMusicClip;
			audioSource.Play();
		}
		if (Core.DoomSuperPrefab != null && (UnityEngine.Object)(object)((Entity)Plant).board != null)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(Core.DoomSuperPrefab, new Vector3(finalTargetPos.x, finalTargetPos.y, 0f), Quaternion.identity, ((Component)(object)((Entity)Plant).board).transform);
			gameObject.transform.localScale = new Vector3(0.1f, 0.1f, 1f);
			_doomSuperEffects.Add(gameObject);
			Extensions.StartCoroutine((MonoBehaviour)(object)Plant, DestroyEffectAfterDelay(gameObject, 2f));
		}
		if (Core.ZhongLiBoomPrefab != null)
		{
			Vector2 startPos = new Vector2(finalTargetPos.x - 5f, finalTargetPos.y + 8f);
			GameObject? gameObject2 = UnityEngine.Object.Instantiate(Core.ZhongLiBoomPrefab, new Vector3(startPos.x, startPos.y, 0f), Quaternion.identity, ((Component)(object)((Entity)Plant).board).transform);
			gameObject2.transform.localScale = new Vector3(0.1f, 0.1f, 1f);
			ZhongLiBoomBehaviour component = gameObject2.GetComponent<ZhongLiBoomBehaviour>();
			if (component != null)
			{
				component.Init(this, startPos, finalTargetPos, 1.6f, ultimate: true);
			}
		}
		Extensions.StartCoroutine((MonoBehaviour)(object)Plant, DelayedExplosion(finalTargetPos, finalColumn, finalRow, isUltimate: true, _setTarget));
		if ((UnityEngine.Object)(object)_setTarget != null)
		{
			_setTarget = null;
		}
	}

	[HideFromIl2Cpp]
	private IEnumerator DelayedExplosion(Vector2 targetPos, int column, int row, bool isUltimate, Zombie? setTarget = null)
	{
		yield return new WaitForSeconds(0.8f);
		if ((UnityEngine.Object)(object)Plant == null || (UnityEngine.Object)(object)((Entity)Plant).board == null)
		{
			yield break;
		}
		if (isUltimate)
		{
			foreach (Collider2D item2 in Physics2D.OverlapCircleAll(targetPos, 1.5f, LayerMask.GetMask("Zombie")))
			{
				if (!(item2 != null))
				{
					continue;
				}
				Zombie component = item2.GetComponent<Zombie>();
				if ((UnityEngine.Object)(object)component != null && !component.beforeDying && !component.isMindControlled)
				{
					try
					{
						component.Die(0);
					}
					catch (Exception ex)
					{
						Console.WriteLine("[ZhongLi] 秒杀僵尸失败: " + ex.Message);
					}
				}
			}
			try
			{
				global::MengxiLib.MelonLoader.ParticleBridge.SpawnLegacy(100, new Vector3(targetPos.x, targetPos.y, 0f), row, true);
			}
			catch (Exception ex2)
			{
				Console.WriteLine("[ZhongLi] 额外光爆触发失败: " + ex2.Message);
			}
		}
		if ((UnityEngine.Object)(object)setTarget != null && !setTarget.beforeDying && !setTarget.isMindControlled)
		{
			try
			{
				int theDamage = ((((Plant)Plant).attackDamage > 0) ? (((Plant)Plant).attackDamage * 50) : 3600) * 3;
				int mask = LayerMask.GetMask("Zombie");
				for (int i = -1; i <= 1; i++)
				{
					for (int j = -1; j <= 1; j++)
					{
						int num = column + i;
						int num2 = row + j;
						if (num < 0 || num2 < 0 || (UnityEngine.Object)(object)Board.Instance == null || num >= Board.Instance.columnNum || num2 >= Board.Instance.rowNum)
						{
							continue;
						}
						foreach (Collider2D item3 in Physics2D.OverlapCircleAll(new Vector2(Mouse.Instance.GetBoxXFromColumn(num), Mouse.Instance.GetBoxYFromRow(num2)), 1.5f, mask))
						{
							if (!(item3 == null))
							{
								Zombie component2 = item3.GetComponent<Zombie>();
								if (!((UnityEngine.Object)(object)component2 == null) && !component2.beforeDying && !component2.isMindControlled)
								{
									component2.TakeDamage(DmgType.Explode, theDamage, (PlantType)(-1));
								}
							}
						}
					}
				}
			}
			catch (Exception ex3)
			{
				Console.WriteLine("[ZhongLi] 选定靶点3x3范围三倍伤害失败: " + ex3.Message);
			}
		}
		int explosionCount = 150;
		float num3 = 3f;
		float delayBetweenExplosions = num3 / (float)explosionCount;
		HashSet<Vector2Int> usedPositions = new HashSet<Vector2Int>();
		for (int k = 0; k < explosionCount; k++)
		{
			if ((UnityEngine.Object)(object)Plant == null)
			{
				break;
			}
			if ((UnityEngine.Object)(object)((Entity)Plant).board == null)
			{
				break;
			}
			if (((Plant)Plant).isCrashed)
			{
				break;
			}
			int num4 = UnityEngine.Random.Range(0, Board.Instance.columnNum);
			int num5 = UnityEngine.Random.Range(0, Board.Instance.rowNum);
			Vector2Int item = new Vector2Int(num4, num5);
			int num6 = 0;
			while (usedPositions.Contains(item) && num6 < 10)
			{
				num4 = UnityEngine.Random.Range(0, Board.Instance.columnNum);
				num5 = UnityEngine.Random.Range(0, Board.Instance.rowNum);
				item = new Vector2Int(num4, num5);
				num6++;
			}
			usedPositions.Add(item);
			Vector2 point = new Vector2(Mouse.Instance.GetBoxXFromColumn(num4), Mouse.Instance.GetBoxYFromRow(num5));
			global::MengxiLib.MelonLoader.ParticleBridge.SpawnLegacy(100, new Vector3(point.x, point.y, 0f), num5, true);
			try
			{
				GameAPP.PlaySound(40, 0.5f, 1f);
			}
			catch (Exception ex4)
			{
				Console.WriteLine("[ZhongLi] 播放爆炸音效失败: " + ex4.Message);
			}
			LayerMask layerMask = 128;
			Collider2D[]? array = Physics2D.OverlapCircleAll(point, 2f, layerMask);
			int theDamage2 = ((((Plant)Plant).attackDamage > 0) ? (((Plant)Plant).attackDamage * 50) : 3600);
			Collider2D[] array2 = array;
			for (int l = 0; l < array2.Length; l++)
			{
				if (array2[l].gameObject.TryGetComponent<Zombie>(out var component3) && (UnityEngine.Object)(object)component3 != null && !component3.beforeDying && !component3.isMindControlled)
				{
					component3.TakeDamage(DmgType.Explode, theDamage2, (PlantType)(-1));
				}
			}
			yield return new WaitForSeconds(delayBetweenExplosions);
		}
	}

	[HideFromIl2Cpp]
	private IEnumerator CleanupExplosionEffects()
	{
		yield return new WaitForSeconds(2f);
		foreach (GameObject explosionEffect in _explosionEffects)
		{
			if (explosionEffect != null)
			{
				UnityEngine.Object.Destroy(explosionEffect);
			}
		}
		_explosionEffects.Clear();
	}

	[HideFromIl2Cpp]
	public IEnumerator DestroyEffectAfterDelay(GameObject effect, float delay)
	{
		yield return new WaitForSeconds(delay);
		if ((UnityEngine.Object)(object)Plant == null || ((Plant)Plant).isCrashed)
		{
			if (effect != null)
			{
				UnityEngine.Object.Destroy(effect);
			}
			yield break;
		}
		Vector3 position = Vector3.zero;
		if (effect != null)
		{
			position = effect.transform.position;
		}
		try
		{
			if (Core.IceDoomPrefab != null && (UnityEngine.Object)(object)Board.Instance != null)
			{
				UnityEngine.Object.Instantiate(Core.IceDoomPrefab, position, Quaternion.identity, ((Component)(object)Board.Instance).transform).transform.localScale = new Vector3(0.1f, 0.1f, 1f);
			}
			try
			{
				GameAPP.PlaySound(41, 0.5f, 1f);
			}
			catch
			{
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine("[ZhongLi] Doom_Super 触发爆炸特效失败: " + ex.Message);
		}
		if (effect != null)
		{
			UnityEngine.Object.Destroy(effect);
		}
	}

	[HideFromIl2Cpp]
	public IEnumerator UltimateMeteorGlobalDamage(Vector3 center)
	{
		if ((UnityEngine.Object)(object)Plant == null || (UnityEngine.Object)(object)((Entity)Plant).board == null)
		{
			yield break;
		}
		try
		{
			int mask = LayerMask.GetMask("Zombie");
			foreach (Collider2D item in Physics2D.OverlapCircleAll(center, 100f, mask))
			{
				if (!(item == null))
				{
					Zombie component = item.GetComponent<Zombie>();
					if (!((UnityEngine.Object)(object)component == null) && !component.beforeDying && !component.isMindControlled)
					{
						component.BodyTakeDamage(1800);
						ApplyPetrifyEffect(component, 12f);
					}
				}
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine("[ZhongLi] 陨星全屏真伤结算失败: " + ex.Message);
		}
		for (int i = 0; i < 8; i++)
		{
			yield return new WaitForSeconds(0.5f);
			if ((UnityEngine.Object)(object)Plant == null || (UnityEngine.Object)(object)((Entity)Plant).board == null || ((Plant)Plant).isCrashed || (UnityEngine.Object)(object)Board.Instance == null || (int)GameAPP.theGameStatus != 0)
			{
				break;
			}
			try
			{
				int mask2 = LayerMask.GetMask("Zombie");
				foreach (Collider2D item2 in Physics2D.OverlapCircleAll(center, 100f, mask2))
				{
					if (!(item2 == null))
					{
						Zombie component2 = item2.GetComponent<Zombie>();
						if (!((UnityEngine.Object)(object)component2 == null) && !component2.beforeDying && !component2.isMindControlled)
						{
							component2.TakeDamage(DmgType.Explode, 1800, (PlantType)(-1));
						}
					}
				}
			}
			catch (Exception ex2)
			{
				Console.WriteLine("[ZhongLi] 陨星全屏DOT伤害结算失败: " + ex2.Message);
			}
		}
	}

	[HideFromIl2Cpp]
	private void ApplyPetrifyEffect(Zombie zombie, float duration)
	{
		try
		{
			if ((UnityEngine.Object)(object)zombie == null || zombie.theHealth <= 0 || zombie is ZombieBoss || zombie is ZombieBoss2)
			{
				return;
			}
			Il2CppArrayBase<SpriteRenderer> componentsInChildren = ((Component)(object)zombie).GetComponentsInChildren<SpriteRenderer>(true);
			if (componentsInChildren != null && componentsInChildren.Length > 0)
			{
				Color color = new Color(0.7f, 0.7f, 0.7f, 1f);
				foreach (SpriteRenderer item in componentsInChildren)
				{
					if (item != null)
					{
						item.color = color;
					}
				}
			}
			IntPtr pointer = ((Il2CppObjectBase)(object)zombie).Pointer;
			if (!_petrifiedZombieSpeeds.ContainsKey(pointer))
			{
				_petrifiedZombieSpeeds[pointer] = zombie.theOriginSpeed;
			}
			zombie.theSpeed = 0f;
			zombie.theOriginSpeed = 0f;
			if (((Entity)zombie).anim != null)
			{
				((Entity)zombie).anim.SetFloat("Speed", 0f);
			}
			if ((UnityEngine.Object)(object)Plant != null)
			{
				Extensions.StartCoroutine((MonoBehaviour)(object)Plant, PetrifyRecoverCoroutine(zombie, duration));
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine("[ZhongLi] 施加石化效果失败: " + ex.Message);
		}
	}

	[HideFromIl2Cpp]
	private IEnumerator PetrifyRecoverCoroutine(Zombie zombie, float duration)
	{
		float elapsed = 0f;
		IntPtr zombiePtr = ((Il2CppObjectBase)(object)zombie).Pointer;
		while (elapsed < duration)
		{
			yield return null;
			elapsed += Time.deltaTime;
			if ((UnityEngine.Object)(object)zombie == null || zombie.beforeDying || zombie.isMindControlled || zombie.theHealth <= 0)
			{
				try
				{
					if ((UnityEngine.Object)(object)zombie != null)
					{
						Il2CppArrayBase<SpriteRenderer> componentsInChildren = ((Component)(object)zombie).GetComponentsInChildren<SpriteRenderer>(true);
						if (componentsInChildren != null && componentsInChildren.Length > 0)
						{
							Color white = Color.white;
							foreach (SpriteRenderer item in componentsInChildren)
							{
								if (item != null)
								{
									item.color = white;
								}
							}
						}
						if (_petrifiedZombieSpeeds.ContainsKey(zombiePtr))
						{
							float value = (zombie.theOriginSpeed = (zombie.theSpeed = _petrifiedZombieSpeeds[zombiePtr]));
							if (((Entity)zombie).anim != null)
							{
								((Entity)zombie).anim.SetFloat("Speed", value);
							}
						}
					}
				}
				catch
				{
				}
				_petrifiedZombieSpeeds.Remove(zombiePtr);
				yield break;
			}
			try
			{
				zombie.theSpeed = 0f;
				zombie.theOriginSpeed = 0f;
				if (((Entity)zombie).anim != null)
				{
					((Entity)zombie).anim.SetFloat("Speed", 0f);
				}
			}
			catch
			{
				_petrifiedZombieSpeeds.Remove(zombiePtr);
				yield break;
			}
		}
		try
		{
			if ((UnityEngine.Object)(object)zombie == null || zombie.beforeDying || zombie.isMindControlled || zombie.theHealth <= 0)
			{
				_petrifiedZombieSpeeds.Remove(zombiePtr);
				yield break;
			}
			Il2CppArrayBase<SpriteRenderer> componentsInChildren2 = ((Component)(object)zombie).GetComponentsInChildren<SpriteRenderer>(true);
			if (componentsInChildren2 != null && componentsInChildren2.Length > 0)
			{
				Color white2 = Color.white;
				foreach (SpriteRenderer item2 in componentsInChildren2)
				{
					if (item2 != null)
					{
						item2.color = white2;
					}
				}
			}
			if (_petrifiedZombieSpeeds.ContainsKey(zombiePtr))
			{
				float value2 = (zombie.theOriginSpeed = (zombie.theSpeed = _petrifiedZombieSpeeds[zombiePtr]));
				if (((Entity)zombie).anim != null)
				{
					((Entity)zombie).anim.SetFloat("Speed", value2);
				}
				_petrifiedZombieSpeeds.Remove(zombiePtr);
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine("[ZhongLi] 石化恢复失败: " + ex.Message);
			_petrifiedZombieSpeeds.Remove(zombiePtr);
		}
	}

	public void OnDestroy()
	{
		UpdateZhongLiCache();
		if (_targetFireInstance != null)
		{
			UnityEngine.Object.Destroy(_targetFireInstance);
			_targetFireInstance = null;
		}
		foreach (GameObject explosionEffect in _explosionEffects)
		{
			if (explosionEffect != null)
			{
				UnityEngine.Object.Destroy(explosionEffect);
			}
		}
		_explosionEffects.Clear();
		foreach (GameObject doomSuperEffect in _doomSuperEffects)
		{
			if (doomSuperEffect != null)
			{
				UnityEngine.Object.Destroy(doomSuperEffect);
			}
		}
		_doomSuperEffects.Clear();
	}

	[HideFromIl2Cpp]
	private TextMeshPro? CreateCooldownPlantText(string name, Color color, Vector2 offset, Transform anchor, string text, int order)
	{
		if ((UnityEngine.Object)(object)Plant == null || anchor == null)
		{
			return null;
		}
		return TryCreateCooldownPlantText(name, color, offset, anchor, text, order);
	}

	[HideFromIl2Cpp]
	private void ApplyCooldownTextLayout(TextMeshPro? textMeshPro)
	{
		if ((UnityEngine.Object)(object)textMeshPro == null)
		{
			return;
		}
		try
		{
			if ((UnityEngine.Object)(object)GameAPP.font != null)
			{
				((TMP_Text)textMeshPro).font = GameAPP.font;
			}
			((TMP_Text)textMeshPro).fontSize = 2.5f;
			((TMP_Text)textMeshPro).enableWordWrapping = false;
			((Graphic)(object)textMeshPro).raycastTarget = false;
			textMeshPro.transform.localScale = Vector3.one * 0.95f;
			int sortingOrder = (textMeshPro.sortingOrder = 10000 + ((!((Component)(object)textMeshPro).gameObject.name.Contains("Shadow")) ? 1 : 0));
			MeshRenderer component = ((Component)(object)textMeshPro).GetComponent<MeshRenderer>();
			if (component != null)
			{
				component.sortingLayerName = "particle11";
				component.sortingOrder = sortingOrder;
			}
			SortingGroup sortingGroup = ((Component)(object)textMeshPro).GetComponent<SortingGroup>();
			if (sortingGroup == null)
			{
				sortingGroup = ((Component)(object)textMeshPro).gameObject.AddComponent<SortingGroup>();
			}
			sortingGroup.sortingLayerName = "particle11";
			sortingGroup.sortingOrder = sortingOrder;
		}
		catch
		{
		}
	}

	[HideFromIl2Cpp]
	private void ConfigureCooldownPlantText(TextMeshPro textMeshPro, Color color, Vector2 offset, int order)
	{
		if ((UnityEngine.Object)(object)textMeshPro == null)
		{
			return;
		}
		try
		{
			((Graphic)(object)textMeshPro).color = color;
			((TMP_Text)textMeshPro).alignment = (TextAlignmentOptions)514;
			textMeshPro.transform.localPosition = new Vector3(offset.x, offset.y, -0.01f);
			ApplyCooldownTextLayout(textMeshPro);
		}
		catch
		{
		}
	}

	[HideFromIl2Cpp]
	private TextMeshPro? TryCreateCooldownPlantText(string name, Color color, Vector2 offset, Transform anchor, string text, int order)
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
			}
			((TMP_Text)val).text = text;
			ConfigureCooldownPlantText(val, color, offset, order);
			return val;
		}
		catch
		{
			return null;
		}
	}
}
