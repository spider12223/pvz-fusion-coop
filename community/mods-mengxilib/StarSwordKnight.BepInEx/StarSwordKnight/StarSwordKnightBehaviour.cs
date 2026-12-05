using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Reflection;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem.Collections.Generic;
using MengxiLib.MelonLoader;
using UnityEngine;
using UnityEngine.Rendering;

namespace StarSwordKnight;

public class StarSwordKnightBehaviour : MonoBehaviour
{
	private static MethodInfo _loseHeadMethod;

	private Vector3 _baseScale;

	private bool _inited;

	private float _t;

	private static Sprite _slashSprite;

	private static readonly System.Collections.Generic.List<SlashData> _slashes = new System.Collections.Generic.List<SlashData>();

	private static readonly System.Collections.Generic.HashSet<Collider2D> _recentCleared = new System.Collections.Generic.HashSet<Collider2D>();

	private static float _lastRecentClear = -1f;

	private Transform _targetZombie;

	private AudioSource _fxAudio;

	private float _attackTimer = -1f;

	private float _lastAngle = -1f;

	private float _boostT = -1f;

	private bool _boosted;

	private float _toughness;

	private static int _zombieSortingLayerID = int.MinValue;

	private static int _zombieSortingOrder = int.MinValue;

	private float _lastSfxTime = -10f;

	private static bool _bulletTypeDumped;

	private float _lastObjectScan = -1f;

	private float _lastLockPhys = -1f;

	private static float _lastNoColliderScan = -1f;

	private static bool _zombieFieldsDumped;

	private static System.Collections.Generic.Dictionary<int, int> _hitCounts;

	private static System.Collections.Generic.HashSet<int> _headLostIds;

	private static float _lastHitCountClean;

	private static IDamageMaker _selfMaker;

	private const float ATTACK_INTERVAL = 0.15f;

	private const float BOOST_DELAY = 5f;

	private static readonly System.Collections.Generic.List<EnergyFxData> _energyFx = new System.Collections.Generic.List<EnergyFxData>();

	private static readonly System.Collections.Generic.List<EnergyFxData> _fxPool = new System.Collections.Generic.List<EnergyFxData>();

	private static Sprite _energySprite;

	private static bool _attackDisabled = false;

	private CircleCollider2D _interceptCollider;

	private SpriteRenderer _crushSword;

	private bool _crushActive;

	private float _crushT;

	private float _crushStart = -1f;

	private static bool _crushSwordTried;

	private Transform _knockTarget;

	private float _knockTime;

	private float _knockStart = -1f;

	private float _lastKnockMove = -1f;

	private System.Collections.Generic.Dictionary<SpriteRenderer, Sprite> _spriteSnapshot;

	private Vector3 _rootScaleSnapshot;

	private int _tickCount;

	private bool _hasTarget;

	private bool _prevTarget;

	private bool _showingFirst = true;

	private Vector3 _sheathBasePos;

	private Vector3 _sheathPos;

	private float _sheathT;

	private float _sheathStart = -1f;

	private const float SHEATH_TIME = 0.5f;

	private static readonly Vector3 SHEATH_OFFSET = new Vector3(-0.6f, 0.6f, 0f);

	private float _lastScanGate;

	private static readonly System.Collections.Generic.Dictionary<string, System.Collections.Generic.KeyValuePair<ParticleType, SoundType>> _bulletFxCache = new System.Collections.Generic.Dictionary<string, System.Collections.Generic.KeyValuePair<ParticleType, SoundType>>();

	private static Sprite SlashSprite
	{
		get
		{
			if (_slashSprite == null && Core.JianLightTex != null)
			{
				try
				{
					Texture2D jianLightTex = Core.JianLightTex;
					_slashSprite = Sprite.Create(jianLightTex, new Rect(0f, 0f, jianLightTex.width, jianLightTex.height), new Vector2(0.5f, 0.5f), 100f);
				}
				catch (Exception ex)
				{
					Core.Err("[邪剑仙] 刀光sprite创建失败: " + ex.Message);
				}
			}
			return _slashSprite;
		}
	}

	private static Sprite EnergySprite
	{
		get
		{
			if (_energySprite == null && Core.EnergyTex != null)
			{
				try
				{
					Texture2D energyTex = Core.EnergyTex;
					_energySprite = Sprite.Create(energyTex, new Rect(0f, 0f, energyTex.width, energyTex.height), new Vector2(0.5f, 0.5f), 100f);
				}
				catch (Exception ex)
				{
					Core.Err("[邪剑仙] 能量sprite创建失败: " + ex.Message);
				}
			}
			return _energySprite;
		}
	}

	public StarSwordKnightBehaviour()
		: base(ClassInjector.DerivedConstructorPointer<StarSwordKnightBehaviour>())
	{
		ClassInjector.DerivedConstructorBody(this);
	}

	public StarSwordKnightBehaviour(IntPtr i)
		: base(i)
	{
	}

	private static void InvokeLoseHead(Zombie z)
	{
		try
		{
			if (_loseHeadMethod == null)
			{
				_loseHeadMethod = typeof(Zombie).GetMethod("LoseHeadEvent", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			}
			if (_loseHeadMethod != null)
			{
				_loseHeadMethod.Invoke(z, null);
			}
		}
		catch (Exception)
		{
		}
	}

	public void Awake()
	{
		try
		{
			if (_attackDisabled)
			{
				InvokeRepeating("AnimTick", 0.05f, 0.05f);
				TakeCrushSnapshot();
				return;
			}
			InvokeRepeating("ScanTick", 0.05f, 0.05f);
			InvokeRepeating("AnimTick", 0.05f, 0.05f);
			InvokeRepeating("CurseTick", 0.2f, 0.2f);
			SetupInterceptCollider();
			AdjustMainCollider();
			TakeCrushSnapshot();
		}
		catch (Exception ex)
		{
			Core.Err("[邪剑仙] InvokeRepeating失败: " + ex.Message);
		}
	}

	private void TakeCrushSnapshot()
	{
		try
		{
			if (_spriteSnapshot != null)
			{
				return;
			}
			_spriteSnapshot = new System.Collections.Generic.Dictionary<SpriteRenderer, Sprite>();
			foreach (SpriteRenderer componentsInChild in GetComponentsInChildren<SpriteRenderer>(includeInactive: true))
			{
				if (componentsInChild != null)
				{
					_spriteSnapshot[componentsInChild] = componentsInChild.sprite;
				}
			}
			_rootScaleSnapshot = transform.localScale;
		}
		catch (Exception ex)
		{
			Core.Err("[邪剑仙] 快照: " + ex.Message);
		}
	}

	private void RestoreCrushVisual()
	{
		try
		{
			if (_spriteSnapshot == null)
			{
				TakeCrushSnapshot();
			}
			if (_spriteSnapshot != null)
			{
				foreach (System.Collections.Generic.KeyValuePair<SpriteRenderer, Sprite> item in _spriteSnapshot)
				{
					if (item.Key != null)
					{
						item.Key.sprite = item.Value;
					}
				}
			}
			transform.localScale = _rootScaleSnapshot;
		}
		catch
		{
		}
	}

	private void SetupInterceptCollider()
	{
		try
		{
			Vector3 vector = ComputeGridCenter();
			CircleCollider2D circleCollider2D = gameObject.AddComponent<CircleCollider2D>();
			circleCollider2D.isTrigger = true;
			circleCollider2D.radius = 2.7f;
			circleCollider2D.offset = vector - transform.position;
			_interceptCollider = circleCollider2D;
		}
		catch (Exception ex)
		{
			Core.Err("[邪剑仙] 拦截碰撞箱: " + ex.Message);
		}
	}

	private void AdjustMainCollider()
	{
		try
		{
			foreach (Collider2D componentsInChild in GetComponentsInChildren<Collider2D>(includeInactive: true))
			{
				if (componentsInChild == null || componentsInChild.isTrigger)
				{
					continue;
				}
				BoxCollider2D boxCollider2D = componentsInChild as BoxCollider2D;
				if (boxCollider2D != null)
				{
					boxCollider2D.offset = new Vector2(boxCollider2D.offset.x, boxCollider2D.offset.y + 0.6f);
					continue;
				}
				CapsuleCollider2D capsuleCollider2D = componentsInChild as CapsuleCollider2D;
				if (capsuleCollider2D != null)
				{
					capsuleCollider2D.offset = new Vector2(capsuleCollider2D.offset.x, capsuleCollider2D.offset.y + 0.6f);
					continue;
				}
				CircleCollider2D circleCollider2D = componentsInChild as CircleCollider2D;
				if (circleCollider2D != null)
				{
					circleCollider2D.offset = new Vector2(circleCollider2D.offset.x, circleCollider2D.offset.y + 0.6f);
					continue;
				}
				PolygonCollider2D polygonCollider2D = componentsInChild as PolygonCollider2D;
				if (polygonCollider2D != null)
				{
					polygonCollider2D.offset = new Vector2(polygonCollider2D.offset.x, polygonCollider2D.offset.y + 0.6f);
				}
			}
		}
		catch (Exception ex)
		{
			Core.Err("[邪剑仙] 主碰撞体调整: " + ex.Message);
		}
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		TryIntercept(other);
	}

	private void OnTriggerStay2D(Collider2D other)
	{
		TryIntercept(other);
	}

	private void TryIntercept(Collider2D other)
	{
		if (other == null)
		{
			return;
		}
		GameObject gameObject = other.gameObject;
		if (!(gameObject == null) && !_recentCleared.Contains(other))
		{
			int bulletKind = GetBulletKind(gameObject);
			if (bulletKind >= 0)
			{
				ClearOne(other, bulletKind);
			}
		}
	}

	private void CurseTick()
	{
		CurseState.Tick();
	}

	public void TriggerCrushCounter()
	{
		TriggerCrushCounter(null);
	}

	public void TriggerCrushCounter(Zombie crushingZombie)
	{
		try
		{
			EnsureCrushSword();
			if (_crushSword != null)
			{
				_crushStart = Time.time;
				_crushT = 0f;
				_crushActive = true;
				_crushSword.enabled = true;
			}
			RestoreCrushVisual();
			Core.PlayCrushSfx();
			if ((UnityEngine.Object)(object)crushingZombie != null && ((Component)(object)crushingZombie).gameObject != null)
			{
				KnockbackOneZombie(crushingZombie);
			}
			else
			{
				KnockbackCrushingZombie();
			}
		}
		catch (Exception ex)
		{
			Core.Err("[邪剑仙] 碾压反击: " + ex.Message);
		}
	}

	private void EnsureCrushSword()
	{
		if (_crushSword != null || _crushSwordTried)
		{
			return;
		}
		_crushSwordTried = true;
		try
		{
			Sprite sprite = Core.LoadEmbeddedSprite("assets.parts.jian_crush.png", new Vector2(0.5f, 0.5f), 100f);
			if (sprite == null)
			{
				sprite = Core.LoadEmbeddedSprite("assets.parts.jian.png", new Vector2(0.5f, 0.5f), 100f);
			}
			if (sprite == null)
			{
				Core.Err("[邪剑仙] 反击剑素材空");
				return;
			}
			GameObject gameObject = new GameObject("CrushSword");
			gameObject.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
			gameObject.transform.localScale = new Vector3(0.165f, 0.165f, 1f);
			SpriteRenderer spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
			spriteRenderer.sprite = sprite;
			spriteRenderer.enabled = false;
			_crushSword = spriteRenderer;
			Core.Info("[邪剑仙] 反击剑已建 ppu=" + sprite.pixelsPerUnit);
		}
		catch (Exception ex)
		{
			Core.Err("[邪剑仙] 反击剑创建: " + ex.Message);
		}
	}

	private void KnockbackOneZombie(Zombie best)
	{
		try
		{
			if (!((UnityEngine.Object)(object)best == null))
			{
				try
				{
					best.RealKnockBack(1f);
				}
				catch (Exception ex)
				{
					Core.Err("[邪剑仙] 击退: " + ex.Message);
				}
				try
				{
					((Component)(object)best).transform.position += new Vector3(1f, 0f, 0f);
				}
				catch
				{
				}
				_knockTarget = ((Component)(object)best).transform;
				_knockStart = -1f;
				_lastKnockMove = -1f;
				_knockTime = 0f;
			}
		}
		catch (Exception ex2)
		{
			Core.Err("[邪剑仙] 击退: " + ex2.Message);
		}
	}

	private void UpdateCrushSword()
	{
		if (_crushSword != null && _crushActive)
		{
			int num = int.MinValue;
			int num2 = 0;
			foreach (SpriteRenderer componentsInChild in GetComponentsInChildren<SpriteRenderer>())
			{
				if (componentsInChild.sortingOrder > num)
				{
					num = componentsInChild.sortingOrder;
				}
				if (componentsInChild.sortingLayerID > num2)
				{
					num2 = componentsInChild.sortingLayerID;
				}
			}
			if (num == int.MinValue)
			{
				num = 0;
			}
			_crushSword.sortingLayerID = num2;
			_crushSword.sortingOrder = num + 1;
			_crushSword.transform.position = ComputeGridCenter() + new Vector3(1.1f, 0.9f, 0f);
			_crushT = Time.time - _crushStart;
			float value;
			if (_crushT < 0.5f)
			{
				value = _crushT / 0.5f;
			}
			else
			{
				value = ((!(_crushT < 2f)) ? 0f : (1f - (_crushT - 0.5f) / 1.5f));
			}
			Color color = _crushSword.color;
			color.a = Mathf.Clamp01(value);
			_crushSword.color = color;
			if (_crushT >= 2f)
			{
				_crushActive = false;
				_crushSword.enabled = false;
			}
		}
		if (!(_knockTarget != null))
		{
			return;
		}
		if (_knockStart < 0f)
		{
			_knockStart = Time.time;
		}
		_knockTime = Time.time - _knockStart;
		if (_lastKnockMove < 0f)
		{
			_lastKnockMove = Time.time;
		}
		float num3 = Time.time - _lastKnockMove;
		_lastKnockMove = Time.time;
		if (num3 > 0f && num3 < 0.5f)
		{
			try
			{
				_knockTarget.position += new Vector3(4f * num3, 0f, 0f);
			}
			catch
			{
			}
		}
		if (_knockTime > 0.25f)
		{
			_knockTarget = null;
		}
	}

	private void OnDestroy()
	{
		try
		{
			if (_crushSword != null && _crushSword.gameObject != null)
			{
				UnityEngine.Object.Destroy(_crushSword.gameObject);
			}
		}
		catch
		{
		}
	}

	private void KnockbackCrushingZombie()
	{
		try
		{
			Il2CppReferenceArray<Collider2D> il2CppReferenceArray = Physics2D.OverlapBoxAll(ComputeGridCenter(), new Vector2(4f, 4f), 0f);
			Zombie val = null;
			float num = 999999f;
			if (il2CppReferenceArray != null)
			{
				foreach (Collider2D item in il2CppReferenceArray)
				{
					if (item == null)
					{
						continue;
					}
					Zombie componentInParent = item.GetComponentInParent<Zombie>();
					if (!((UnityEngine.Object)(object)componentInParent == null) && !(((Component)(object)componentInParent).gameObject == null) && ((Component)(object)componentInParent).gameObject.activeInHierarchy)
					{
						float sqrMagnitude = (((Component)(object)componentInParent).transform.position - transform.position).sqrMagnitude;
						if (sqrMagnitude < num)
						{
							num = sqrMagnitude;
							val = componentInParent;
						}
					}
				}
			}
			if ((UnityEngine.Object)(object)val == null)
			{
				Il2CppReferenceArray<Collider2D> il2CppReferenceArray2 = Physics2D.OverlapBoxAll(new Vector3(0f, 0f, 0f), new Vector2(100f, 60f), 0f);
				if (il2CppReferenceArray2 != null)
				{
					num = 999999f;
					foreach (Collider2D item2 in il2CppReferenceArray2)
					{
						if (item2 == null)
						{
							continue;
						}
						Zombie componentInParent2 = item2.GetComponentInParent<Zombie>();
						if (!((UnityEngine.Object)(object)componentInParent2 == null) && !(((Component)(object)componentInParent2).gameObject == null) && ((Component)(object)componentInParent2).gameObject.activeInHierarchy)
						{
							float sqrMagnitude2 = (((Component)(object)componentInParent2).transform.position - transform.position).sqrMagnitude;
							if (sqrMagnitude2 < num)
							{
								num = sqrMagnitude2;
								val = componentInParent2;
							}
						}
					}
				}
			}
			if ((UnityEngine.Object)(object)val != null)
			{
				KnockbackOneZombie(val);
			}
		}
		catch (Exception ex)
		{
			Core.Err("[邪剑仙] 击退扫描: " + ex.Message);
		}
	}

	private void ScanTick()
	{
		_tickCount++;
		UpdateCrushSword();
		if (_tickCount % 2 == 0)
		{
			UpdateTarget();
		}
		ScanAndClearBullets(3f);
	}

	private void ScanWide()
	{
		ScanAndClearBullets(3.2f);
	}

	private void UpdateTarget()
	{
		try
		{
			_hasTarget = false;
			_targetZombie = null;
			if (_boosted)
			{
				float num = 999999f;
				if ((UnityEngine.Object)(object)Board.Instance == null)
				{
					return;
				}
				Il2CppSystem.Collections.Generic.List<Zombie> zombieArray = Board.Instance.zombieArray;
				if (zombieArray == null)
				{
					return;
				}
				float num2;
				try
				{
					num2 = Lawnf.GetBoxXFromColumn(9);
				}
				catch
				{
					num2 = 8f;
				}
				for (int i = 0; i < zombieArray.Count; i++)
				{
					Zombie val;
					try
					{
						val = zombieArray[i];
						if ((UnityEngine.Object)(object)val == null || ((Component)(object)val).gameObject == null || !((Component)(object)val).gameObject.activeInHierarchy)
						{
							continue;
						}
						goto IL_00a2;
					}
					catch
					{
					}
					continue;
					IL_00ec:
					_hasTarget = true;
					float x = ((Component)(object)val).transform.position.x;
					if (x < num)
					{
						num = x;
						_targetZombie = ((Component)(object)val).transform;
					}
					continue;
					IL_00a2:
					if (val.beforeDying)
					{
						continue;
					}
					try
					{
						int rowFromY = Lawnf.GetRowFromY(((Component)(object)val).transform.position.y);
						if (rowFromY < 0 || rowFromY >= 5 || ((Component)(object)val).transform.position.x > num2)
						{
							continue;
						}
						goto IL_00ec;
					}
					catch
					{
					}
				}
			}
			else
			{
				if ((UnityEngine.Object)(object)Board.Instance == null)
				{
					return;
				}
				Vector3 vector = ComputeGridCenter();
				float num3 = 1.8f;
				try
				{
					int columnFromX = Lawnf.GetColumnFromX(vector.x);
					num3 = Lawnf.GetBoxXFromColumn(columnFromX + 1) - Lawnf.GetBoxXFromColumn(columnFromX);
				}
				catch
				{
				}
				Il2CppReferenceArray<Collider2D> il2CppReferenceArray = Physics2D.OverlapBoxAll(vector + new Vector3(num3 * 0.5f, 0f, 0f), new Vector2(5.4f + num3, 8.4f), 0f);
				float num4 = 999999f;
				if (il2CppReferenceArray == null)
				{
					return;
				}
				{
					foreach (Collider2D item in il2CppReferenceArray)
					{
						if (item == null)
						{
							continue;
						}
						Zombie componentInParent;
						try
						{
							componentInParent = item.GetComponentInParent<Zombie>();
						}
						catch
						{
							continue;
						}
						if (!((UnityEngine.Object)(object)componentInParent == null) && !(((Component)(object)componentInParent).gameObject == null) && ((Component)(object)componentInParent).gameObject.activeInHierarchy && !componentInParent.beforeDying)
						{
							_hasTarget = true;
							float x2 = ((Component)(object)componentInParent).transform.position.x;
							if (x2 < num4)
							{
								num4 = x2;
								_targetZombie = ((Component)(object)componentInParent).transform;
							}
						}
					}
					return;
				}
			}
		}
		catch (Exception ex)
		{
			_hasTarget = false;
			Core.Err("[邪剑仙] 锁敌异常: " + ex.Message);
		}
	}

	private void LateUpdate()
	{
		try
		{
			Transform transform = base.transform.Find("Starfruit_body/jianqiao_3/jian_3");
			if (transform == null)
			{
				return;
			}
			Animator animator = GetComponent<Animator>();
			if (animator == null)
			{
				animator = GetComponentInChildren<Animator>();
			}
			if (_hasTarget && !_prevTarget)
			{
				TrySlashNearbyPlant();
				SetSwordSet(firstSet: false);
				AlignSecondToFirst();
				_sheathBasePos = transform.localPosition;
				_sheathPos = _sheathBasePos;
				_sheathT = 0f;
				_sheathStart = -1f;
				if (animator != null)
				{
					animator.enabled = false;
				}
			}
			_prevTarget = _hasTarget;
			if (_hasTarget)
			{
				if (_sheathStart < 0f)
				{
					_sheathStart = Time.time;
				}
				_sheathT = Mathf.Clamp01((Time.time - _sheathStart) / 0.5f);
			}
			else
			{
				if (_sheathStart < 0f)
				{
					_sheathStart = Time.time;
				}
				_sheathT = Mathf.Clamp01(1f - (Time.time - _sheathStart) / 0.5f);
			}
			float t = EaseInOutCubic(_sheathT);
			Vector3 sheathPos = Vector3.Lerp(_sheathBasePos, _sheathBasePos + SHEATH_OFFSET, t);
			_sheathPos = sheathPos;
			transform.localPosition = _sheathPos;
			if (!_hasTarget && _sheathT <= 0f && !_showingFirst)
			{
				SetSwordSet(firstSet: true);
				if (animator != null && !animator.enabled)
				{
					animator.enabled = true;
				}
			}
		}
		catch
		{
		}
	}

	private void AlignSecondToFirst()
	{
		try
		{
			Transform transform = base.transform.Find("Starfruit_body/jianqiao_2");
			Transform transform2 = base.transform.Find("Starfruit_body/jianqiao_2/jian_2");
			Transform transform3 = base.transform.Find("Starfruit_body/jianqiao_3");
			Transform transform4 = base.transform.Find("Starfruit_body/jianqiao_3/jian_3");
			if (transform != null && transform3 != null)
			{
				transform3.localPosition = transform.localPosition;
				transform3.localRotation = transform.localRotation;
				transform3.localScale = transform.localScale;
			}
			if (transform2 != null && transform4 != null)
			{
				transform4.localPosition = transform2.localPosition;
				transform4.localRotation = transform2.localRotation;
				transform4.localScale = transform2.localScale;
			}
			Transform transform5 = base.transform.Find("Starfruit_body");
			int num = 0;
			if (transform5 != null)
			{
				SpriteRenderer component = transform5.GetComponent<SpriteRenderer>();
				if (component != null)
				{
					num = component.sortingOrder;
				}
			}
			SetTreeSortingOrder(transform3, num - 1);
			SetTreeSortingOrder(transform4, num - 2);
		}
		catch
		{
		}
	}

	private static void SetTreeSortingOrder(Transform t, int order)
	{
		if (t == null)
		{
			return;
		}
		SpriteRenderer component = t.GetComponent<SpriteRenderer>();
		if (component != null)
		{
			component.sortingOrder = order;
		}
		for (int i = 0; i < t.childCount; i++)
		{
			SpriteRenderer component2 = t.GetChild(i).GetComponent<SpriteRenderer>();
			if (component2 != null)
			{
				component2.sortingOrder = order;
			}
		}
	}

	private void SetSwordSet(bool firstSet)
	{
		Transform transform = base.transform.Find("Starfruit_body/jianqiao_2");
		Transform transform2 = base.transform.Find("Starfruit_body/jianqiao_3");
		if (transform != null && transform.gameObject.activeSelf != firstSet)
		{
			transform.gameObject.SetActive(firstSet);
		}
		if (transform2 != null && transform2.gameObject.activeSelf != !firstSet)
		{
			transform2.gameObject.SetActive(!firstSet);
		}
		_showingFirst = firstSet;
	}

	private float EaseInOutCubic(float t)
	{
		if (!(t < 0.5f))
		{
			return 1f - Mathf.Pow(-2f * t + 2f, 3f) / 2f;
		}
		return 4f * t * t * t;
	}

	private void AnimTick()
	{
		try
		{
			if (_attackDisabled)
			{
				if (!_inited)
				{
					_baseScale = base.transform.localScale;
					_inited = true;
				}
				_t = Time.time;
				float num = Mathf.Sin(_t * 2.2f);
				float num2 = 1f + 0.04f * num;
				float num3 = 1f - 0.02f * num;
				base.transform.localScale = new Vector3(_baseScale.x * num3, _baseScale.y * num2, _baseScale.z);
				return;
			}
			if (!_inited)
			{
				_baseScale = base.transform.localScale;
				Transform transform = base.transform.Find("Starfruit_body/jianqiao_3/jian_3");
				if (transform != null)
				{
					_sheathBasePos = transform.localPosition;
					_sheathPos = _sheathBasePos;
				}
				_inited = true;
			}
			float num4 = Mathf.Sin(Time.time * 2.2f);
			float num5 = 1f + 0.04f * num4;
			float num6 = 1f - 0.02f * num4;
			base.transform.localScale = new Vector3(_baseScale.x * num6, _baseScale.y * num5, _baseScale.z);
			UpdateSlashes();
			UpdateEnergyFx();
			if (_hasTarget)
			{
				if (_boostT < 0f)
				{
					_boostT = Time.time;
				}
				if (Time.time - _boostT >= 5f)
				{
					_boosted = true;
				}
				float num7 = (_boosted ? 0.1f : 0.15f);
				if (!(Time.time - _attackTimer >= num7))
				{
					return;
				}
				_attackTimer = Time.time;
				if (_boosted)
				{
					EmitEnergyFullscreen(10);
				}
				else
				{
					if (!(_targetZombie != null) || !(_targetZombie.gameObject != null))
					{
						return;
					}
					Vector3 pos = _targetZombie.position;
					try
					{
						SpriteRenderer componentInChildren = _targetZombie.GetComponentInChildren<SpriteRenderer>();
						if (componentInChildren != null)
						{
							pos = componentInChildren.bounds.center;
						}
					}
					catch
					{
					}
					EmitEnergy(pos);
				}
			}
			else
			{
				_boostT = -1f;
				_boosted = false;
				_attackTimer = -1f;
			}
		}
		catch (Exception ex)
		{
			Core.Err("[邪剑仙] AnimTick异常: " + ex.Message);
		}
	}

	private void UpdateSlashes()
	{
		for (int num = _slashes.Count - 1; num >= 0; num--)
		{
			SlashData slashData = _slashes[num];
			if (slashData == null || slashData.go == null)
			{
				_slashes.RemoveAt(num);
			}
			else
			{
				slashData.age = Time.time - slashData.created;
				if (slashData.age >= slashData.life)
				{
					UnityEngine.Object.Destroy(slashData.go);
					_slashes.RemoveAt(num);
				}
				else
				{
					float num2 = slashData.age / slashData.life;
					float num3 = Mathf.Clamp01(num2 / 0.35f);
					float num4 = slashData.scale * (0.25f + 0.75f * num3);
					slashData.go.transform.localScale = new Vector3(num4, num4, 1f);
					float num5 = 1f - Mathf.Clamp01((num2 - 0.25f) / 0.75f);
					num5 *= num5;
					if (slashData.sr != null)
					{
						Color color = slashData.sr.color;
						color.a = num5;
						slashData.sr.color = color;
					}
				}
			}
		}
		if (Time.time - _lastRecentClear > 0.5f)
		{
			_lastRecentClear = Time.time;
			_recentCleared.Clear();
		}
	}

	private void ScanAndClearBullets(float radius)
	{
		try
		{
			if (Time.time - _lastObjectScan < 0.1f)
			{
				return;
			}
			_lastObjectScan = Time.time;
			Vector3 vector = ComputeGridCenter();
			float num = radius + 1.5f;
			Il2CppReferenceArray<Collider2D> il2CppReferenceArray = Physics2D.OverlapBoxAll(vector, new Vector2(radius * 2f, num * 2f), 0f);
			System.Collections.Generic.HashSet<GameObject> hashSet = new System.Collections.Generic.HashSet<GameObject>();
			if (il2CppReferenceArray != null)
			{
				foreach (Collider2D item in il2CppReferenceArray)
				{
					if (!(item == null))
					{
						Bullet componentInParent = item.GetComponentInParent<Bullet>();
						if ((UnityEngine.Object)(object)componentInParent != null && ((Component)(object)componentInParent).gameObject != null)
						{
							hashSet.Add(((Component)(object)componentInParent).gameObject);
						}
						ZombieBall componentInParent2 = item.GetComponentInParent<ZombieBall>();
						if ((UnityEngine.Object)(object)componentInParent2 != null && ((Component)(object)componentInParent2).gameObject != null)
						{
							hashSet.Add(((Component)(object)componentInParent2).gameObject);
						}
						BrickBall componentInParent3 = item.GetComponentInParent<BrickBall>();
						if ((UnityEngine.Object)(object)componentInParent3 != null && ((Component)(object)componentInParent3).gameObject != null)
						{
							hashSet.Add(((Component)(object)componentInParent3).gameObject);
						}
					}
				}
			}
			foreach (GameObject item2 in hashSet)
			{
				if (item2 == null)
				{
					continue;
				}
				int bulletKind = GetBulletKind(item2);
				if (bulletKind < 0)
				{
					continue;
				}
				Vector3 position = item2.transform.position;
				if (Mathf.Abs(position.x - vector.x) > radius || Mathf.Abs(position.y - vector.y) > num)
				{
					continue;
				}
				Collider2D component = item2.GetComponent<Collider2D>();
				if (!(component != null) || !_recentCleared.Contains(component))
				{
					if (component != null)
					{
						ClearOne(component, bulletKind);
					}
					else
					{
						ClearBulletDirect(item2, bulletKind, position);
					}
				}
			}
		}
		catch (Exception ex)
		{
			Core.Err("[邪剑仙] 扫描清除异常: " + ex.Message);
		}
	}

	private static void ClearBulletDirect(GameObject go, int kind, Vector3 pos)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			System.Collections.Generic.KeyValuePair<ParticleType, SoundType> keyValuePair = ResolveBulletFx(go, kind);
			PlayHitEffect(pos, keyValuePair.Key, 1.5f, keyValuePair.Value);
			switch (kind)
			{
			case 0:
				((Obstacle)go.GetComponent<ZombieBall>()).Die();
				break;
			case 1:
				go.GetComponent<BrickBall>().Die();
				break;
			default:
				go.GetComponent<Bullet>().Die();
				break;
			}
		}
		catch (Exception ex)
		{
			Core.Err("[邪剑仙] 直清失败: " + ex.Message);
		}
	}

	private Vector3 ComputeGridCenter()
	{
		try
		{
			int columnFromX = Lawnf.GetColumnFromX(transform.position.x);
			int rowFromY = Lawnf.GetRowFromY(transform.position.y);
			float boxXFromColumn = Lawnf.GetBoxXFromColumn(columnFromX);
			float boxYFromRow = Lawnf.GetBoxYFromRow(rowFromY, 5);
			return new Vector3(boxXFromColumn, boxYFromRow, transform.position.z);
		}
		catch (Exception ex)
		{
			Core.Err("[邪剑仙] 中心换算: " + ex.Message);
		}
		return transform.position;
	}

	private void TrySlashNearbyPlant()
	{
		try
		{
			Vector3 vector = ComputeGridCenter();
			int columnFromX = Lawnf.GetColumnFromX(vector.x);
			int rowFromY = Lawnf.GetRowFromY(vector.y);
			Il2CppReferenceArray<Collider2D> il2CppReferenceArray = Physics2D.OverlapBoxAll(vector, new Vector2(5.4f, 8.4f), 0f);
			if (il2CppReferenceArray == null)
			{
				return;
			}
			foreach (Collider2D item in il2CppReferenceArray)
			{
				if (item == null)
				{
					continue;
				}
				Plant componentInParent = item.GetComponentInParent<Plant>();
				if ((UnityEngine.Object)(object)componentInParent == null || ((Component)(object)componentInParent).gameObject == null || ((Component)(object)componentInParent).gameObject == gameObject)
				{
					continue;
				}
				try
				{
					int columnFromX2 = Lawnf.GetColumnFromX(((Component)(object)componentInParent).transform.position.x);
					int rowFromY2 = Lawnf.GetRowFromY(((Component)(object)componentInParent).transform.position.y);
					if (Mathf.Abs(columnFromX2 - columnFromX) <= 1 && Mathf.Abs(rowFromY2 - rowFromY) <= 1)
					{
						Vector3 pos = ((Component)(object)componentInParent).transform.position;
						SpriteRenderer componentInChildren = ((Component)(object)componentInParent).GetComponentInChildren<SpriteRenderer>();
						if (componentInChildren != null)
						{
							pos = componentInChildren.bounds.center;
						}
						EmitEnergy(pos);
						try
						{
							componentInParent.thePlantHealth -= 500;
						}
						catch (Exception ex)
						{
							Core.Err("[邪剑仙] 植物受伤: " + ex.Message);
						}
						_boosted = true;
					}
				}
				catch (Exception ex2)
				{
					Core.Err("[邪剑仙] 植物斩击: " + ex2.Message);
				}
			}
		}
		catch (Exception ex3)
		{
			Core.Err("[邪剑仙] 植物斩击扫描: " + ex3.Message);
		}
	}

	public void AddToughness(float v)
	{
		_toughness += v;
	}

	private void PlaySlashSfx()
	{
		try
		{
			Core.PlaySlash();
		}
		catch (Exception ex)
		{
			Core.Err("[邪剑仙] 音效播放: " + ex.ToString());
		}
	}

	private static int GetBulletKind(GameObject go)
	{
		if ((UnityEngine.Object)(object)go.GetComponent<ZombieBall>() != null)
		{
			return 0;
		}
		if ((UnityEngine.Object)(object)go.GetComponent<BrickBall>() != null)
		{
			return 1;
		}
		Bullet component = go.GetComponent<Bullet>();
		if ((UnityEngine.Object)(object)component != null)
		{
			bool flag = component.shootByZombie || (UnityEngine.Object)(object)component.from_zombie != null;
			if (!flag)
			{
				string text = go.name;
				if (text.Contains("Iron") || text.Contains("iron") || text.Contains("Steel") || text.Contains("steel"))
				{
					try
					{
						Rigidbody2D component2 = go.GetComponent<Rigidbody2D>();
						if (component2 != null && component2.velocity.x < -0.05f)
						{
							flag = true;
						}
					}
					catch
					{
					}
				}
			}
			if (flag)
			{
				return 2;
			}
		}
		return -1;
	}

	private void ClearOne(Collider2D col, int kind)
	{
		System.Collections.Generic.List<Vector3> list = new System.Collections.Generic.List<Vector3>();
		DoClear(col, kind, list);
		if (list.Count > 0)
		{
			EmitSlash(list);
		}
	}

	private static System.Collections.Generic.KeyValuePair<ParticleType, SoundType> ResolveBulletFx(GameObject go, int kind)
	{
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		string key = kind switch
		{
			0 => "ZOMBIEBALL", 
			1 => "BRICKBALL", 
			_ => go.name, 
		};
		if (_bulletFxCache.TryGetValue(key, out var value))
		{
			return value;
		}
		ParticleType key2 = (ParticleType)58;
		SoundType value2 = (SoundType)0;
		try
		{
			switch (kind)
			{
			case 0:
				key2 = (ParticleType)65;
				value2 = (SoundType)0;
				break;
			case 1:
				key2 = (ParticleType)92;
				value2 = (SoundType)2;
				break;
			default:
			{
				Bullet component = go.GetComponent<Bullet>();
				if ((UnityEngine.Object)(object)component != null)
				{
					try
					{
						key2 = component.ParticleType;
					}
					catch
					{
					}
				}
				string text = go.name;
				if (text.Contains("Cherry") || text.Contains("cherry"))
				{
					key2 = (ParticleType)4;
					value2 = (SoundType)40;
				}
				else if (text.Contains("Bomb") || text.Contains("bomb") || text.Contains("Explode") || text.Contains("explode") || text.Contains("Boom"))
				{
					key2 = (ParticleType)2;
					value2 = (SoundType)43;
				}
				else if (text.Contains("Fire") || text.Contains("fire"))
				{
					key2 = (ParticleType)33;
					value2 = (SoundType)59;
				}
				else if (text.Contains("snow") || text.Contains("Snow") || text.Contains("Ice") || text.Contains("ice") || text.Contains("Frozen"))
				{
					key2 = (ParticleType)24;
					value2 = (SoundType)67;
				}
				else if (text.Contains("melon") || text.Contains("Melon"))
				{
					key2 = (ParticleType)55;
					value2 = (SoundType)104;
				}
				else if (text.Contains("star") || text.Contains("Star"))
				{
					key2 = (ParticleType)44;
					value2 = (SoundType)0;
				}
				else if (text.Contains("iron") || text.Contains("Iron"))
				{
					key2 = (ParticleType)18;
					value2 = (SoundType)0;
				}
				else if (text.Contains("steel") || text.Contains("Steel"))
				{
					key2 = (ParticleType)83;
					value2 = (SoundType)0;
				}
				else if (text.Contains("pea") || text.Contains("Pea"))
				{
					key2 = (ParticleType)0;
					value2 = (SoundType)0;
				}
				break;
			}
			}
		}
		catch (Exception ex)
		{
			Core.Err("[邪剑仙] 特效映射失败: " + ex.Message);
		}
		System.Collections.Generic.KeyValuePair<ParticleType, SoundType> keyValuePair = new System.Collections.Generic.KeyValuePair<ParticleType, SoundType>(key2, value2);
		_bulletFxCache[key] = keyValuePair;
		return keyValuePair;
	}

	private static void DoClear(Collider2D col, int kind, System.Collections.Generic.List<Vector3> cleared)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		GameObject gameObject = col.gameObject;
		if (gameObject == null)
		{
			return;
		}
		Vector3 position = col.transform.position;
		System.Collections.Generic.KeyValuePair<ParticleType, SoundType> keyValuePair = ResolveBulletFx(gameObject, kind);
		PlayHitEffect(position, keyValuePair.Key, 1.5f, keyValuePair.Value);
		try
		{
			switch (kind)
			{
			case 0:
				((Obstacle)gameObject.GetComponent<ZombieBall>()).Die();
				break;
			case 1:
				gameObject.GetComponent<BrickBall>().Die();
				break;
			default:
				gameObject.GetComponent<Bullet>().Die();
				break;
			}
		}
		catch (Exception ex)
		{
			Core.Err("[邪剑仙] 子弹Die失败: " + ex.Message);
		}
		_recentCleared.Add(col);
		cleared.Add(position);
	}

	private static void PlayHitEffect(Vector3 pos, ParticleType pt, float scale, SoundType st = (SoundType)0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			ParticleManager instance = ParticleManager.Instance;
			if ((UnityEngine.Object)(object)instance != null)
			{
				instance.SetParticle(pt, new Vector2(pos.x, pos.y), 11, true, scale);
			}
		}
		catch (Exception ex)
		{
			Core.Err("[邪剑仙] 命中粒子失败: " + ex.Message);
		}
		try
		{
			GameAPP.PlaySound(st, 0.5f, 1f);
		}
		catch (Exception ex2)
		{
			Core.Err("[邪剑仙] 命中音效失败: " + ex2.Message);
		}
	}

	private void EmitSlash(System.Collections.Generic.List<Vector3> bulletPos)
	{
		if (SlashSprite == null)
		{
			return;
		}
		int num = Mathf.Min(bulletPos.Count, 3);
		for (int i = 0; i < num; i++)
		{
			try
			{
				GameObject gameObject = new GameObject("StarSlash");
				gameObject.transform.position = bulletPos[i];
				gameObject.transform.rotation = Quaternion.Euler(0f, 0f, UnityEngine.Random.Range(0f, 360f));
				SpriteRenderer spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
				spriteRenderer.sprite = SlashSprite;
				spriteRenderer.sortingOrder = 9999;
				SlashData slashData = new SlashData();
				slashData.created = Time.time;
				slashData.go = gameObject;
				slashData.sr = spriteRenderer;
				slashData.age = 0f;
				slashData.life = 0.55f;
				slashData.scale = UnityEngine.Random.Range(1f, 3f);
				_slashes.Add(slashData);
			}
			catch (Exception ex)
			{
				Core.Err("[邪剑仙] 刀光创建异常: " + ex.Message);
			}
		}
	}

	private void EmitEnergyFullscreen(int n)
	{
		try
		{
			if ((UnityEngine.Object)(object)Board.Instance == null)
			{
				return;
			}
			Il2CppSystem.Collections.Generic.List<Zombie> zombieArray = Board.Instance.zombieArray;
			if (zombieArray == null)
			{
				return;
			}
			float num;
			try
			{
				num = Lawnf.GetBoxXFromColumn(9);
			}
			catch
			{
				num = 8f;
			}
			System.Collections.Generic.List<Zombie> list = new System.Collections.Generic.List<Zombie>();
			for (int i = 0; i < zombieArray.Count; i++)
			{
				Zombie val;
				try
				{
					val = zombieArray[i];
					if ((UnityEngine.Object)(object)val == null || ((Component)(object)val).gameObject == null || !((Component)(object)val).gameObject.activeInHierarchy)
					{
						continue;
					}
					goto IL_0080;
				}
				catch
				{
				}
				continue;
				IL_00c9:
				list.Add(val);
				continue;
				IL_0080:
				if (val.beforeDying)
				{
					continue;
				}
				try
				{
					int rowFromY = Lawnf.GetRowFromY(((Component)(object)val).transform.position.y);
					if (rowFromY < 0 || rowFromY >= 5 || ((Component)(object)val).transform.position.x > num)
					{
						continue;
					}
					goto IL_00c9;
				}
				catch
				{
				}
			}
			list.Sort((Zombie a, Zombie b) => ((Component)(object)a).transform.position.x.CompareTo(((Component)(object)b).transform.position.x));
			int num2 = 0;
			foreach (Zombie item in list)
			{
				Vector3 pos = ((Component)(object)item).transform.position;
				try
				{
					SpriteRenderer componentInChildren = ((Component)(object)item).GetComponentInChildren<SpriteRenderer>();
					if (componentInChildren != null)
					{
						pos = componentInChildren.bounds.center;
					}
				}
				catch
				{
				}
				EmitEnergy(pos);
				num2++;
				if (num2 >= n)
				{
					break;
				}
			}
		}
		catch (Exception ex)
		{
			Core.Err("[邪剑仙] 全屏攻击异常: " + ex.Message);
		}
	}

	private void EmitEnergy(Vector3 pos)
	{
		if (EnergySprite == null)
		{
			return;
		}
		try
		{
			PlaySlashSfx();
			_toughness += 50f;
			EnergyFxData energyFxData = null;
			for (int num = _fxPool.Count - 1; num >= 0; num--)
			{
				EnergyFxData energyFxData2 = _fxPool[num];
				if (energyFxData2 == null || energyFxData2.go == null)
				{
					_fxPool.RemoveAt(num);
				}
				else if (!energyFxData2.go.activeSelf)
				{
					energyFxData = energyFxData2;
					break;
				}
			}
			while (_fxPool.Count > 32)
			{
				EnergyFxData energyFxData3 = _fxPool[0];
				if (energyFxData3 != null && energyFxData3.go != null)
				{
					UnityEngine.Object.Destroy(energyFxData3.go);
				}
				_fxPool.RemoveAt(0);
			}
			if (energyFxData == null)
			{
				GameObject gameObject = new GameObject("EnergyBlast");
				SpriteRenderer spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
				spriteRenderer.sprite = EnergySprite;
				try
				{
					if (_zombieSortingLayerID == int.MinValue)
					{
						Il2CppArrayBase<Zombie> il2CppArrayBase = UnityEngine.Object.FindObjectsOfType<Zombie>();
						if (il2CppArrayBase != null)
						{
							foreach (Zombie item in il2CppArrayBase)
							{
								if (!((UnityEngine.Object)(object)item == null))
								{
									SortingGroup componentInChildren = ((Component)(object)item).GetComponentInChildren<SortingGroup>();
									if (componentInChildren != null)
									{
										_zombieSortingLayerID = componentInChildren.sortingLayerID;
										_zombieSortingOrder = componentInChildren.sortingOrder;
										break;
									}
									SpriteRenderer componentInChildren2 = ((Component)(object)item).GetComponentInChildren<SpriteRenderer>();
									if (componentInChildren2 != null)
									{
										_zombieSortingLayerID = componentInChildren2.sortingLayerID;
										break;
									}
								}
							}
						}
					}
					if (_zombieSortingLayerID != int.MinValue)
					{
						spriteRenderer.sortingLayerID = _zombieSortingLayerID;
						if (_zombieSortingOrder != int.MinValue)
						{
							spriteRenderer.sortingOrder = _zombieSortingOrder + 1000;
						}
					}
				}
				catch
				{
				}
				if (spriteRenderer.sortingOrder < 9999)
				{
					spriteRenderer.sortingOrder = 9999;
				}
				energyFxData = new EnergyFxData();
				energyFxData.go = gameObject;
				energyFxData.sr = spriteRenderer;
				_fxPool.Add(energyFxData);
			}
			else
			{
				SpriteRenderer spriteRenderer = energyFxData.sr;
				energyFxData.go.SetActive(value: true);
			}
			energyFxData.go.transform.position = pos;
			float num2 = UnityEngine.Random.Range(0f, 360f);
			if (_lastAngle >= 0f)
			{
				int num3 = 0;
				while (Mathf.Abs(Mathf.DeltaAngle(_lastAngle, num2)) < 50f && num3++ < 20)
				{
					num2 = UnityEngine.Random.Range(0f, 360f);
				}
			}
			_lastAngle = num2;
			energyFxData.go.transform.rotation = Quaternion.Euler(0f, 0f, num2);
			energyFxData.created = Time.time;
			energyFxData.age = 0f;
			energyFxData.life = 0.8f;
			energyFxData.scale = UnityEngine.Random.Range(3f, 5f);
			energyFxData.hitDone = false;
			_energyFx.Add(energyFxData);
		}
		catch (Exception ex)
		{
			Core.Err("[邪剑仙] 能量特效创建异常: " + ex.Message);
		}
	}

	private void UpdateEnergyFx()
	{
		for (int num = _energyFx.Count - 1; num >= 0; num--)
		{
			EnergyFxData energyFxData = _energyFx[num];
			if (energyFxData == null || energyFxData.go == null)
			{
				_energyFx.RemoveAt(num);
			}
			else
			{
				energyFxData.age = Time.time - energyFxData.created;
				if (energyFxData.age >= energyFxData.life)
				{
					if (energyFxData.go != null)
					{
						energyFxData.go.SetActive(value: false);
					}
					_energyFx.RemoveAt(num);
				}
				else
				{
					float num2 = energyFxData.age / energyFxData.life;
					float num3 = Mathf.Clamp01(num2 / 0.3f);
					float num4 = energyFxData.scale * (0.3f + 0.7f * num3);
					num4 *= 1f + 0.06f * Mathf.Sin(energyFxData.age * 22f);
					energyFxData.go.transform.localScale = new Vector3(num4, num4, 1f);
					float a = Mathf.Clamp01(num2 / 0.2f);
					float b = 1f - Mathf.Clamp01((num2 - 0.6f) / 0.4f);
					float num5 = Mathf.Min(a, b);
					if (energyFxData.sr != null)
					{
						Color color = energyFxData.sr.color;
						color.a = num5 * num5;
						energyFxData.sr.color = color;
					}
					if (!energyFxData.hitDone)
					{
						float radius = energyFxData.scale * 0.5f;
						Il2CppReferenceArray<Collider2D> il2CppReferenceArray = Physics2D.OverlapCircleAll(energyFxData.go.transform.position, radius);
						if (il2CppReferenceArray != null)
						{
							foreach (Collider2D item in il2CppReferenceArray)
							{
								if (item == null)
								{
									continue;
								}
								Zombie val = null;
								try
								{
									val = item.GetComponentInParent<Zombie>();
									if ((UnityEngine.Object)(object)val == null || ((Component)(object)val).gameObject == null || !((Component)(object)val).gameObject.activeInHierarchy || val.beforeDying)
									{
										continue;
									}
									goto IL_020e;
								}
								catch
								{
								}
								continue;
								IL_020e:
								try
								{
									if (_hitCounts == null)
									{
										_hitCounts = new System.Collections.Generic.Dictionary<int, int>();
									}
									int instanceID = ((UnityEngine.Object)(object)val).GetInstanceID();
									int value = 0;
									if (_hitCounts.TryGetValue(instanceID, out value))
									{
										value++;
										_hitCounts[instanceID] = value;
									}
									else
									{
										_hitCounts[instanceID] = 1;
									}
									if (value >= 15)
									{
										_hitCounts.Remove(instanceID);
										try
										{
											val.theHealth = 0L;
											val.Die(0);
										}
										catch
										{
											try
											{
												val.theHealth = 0L;
											}
											catch
											{
											}
										}
									}
									else
									{
										try
										{
											if (_selfMaker == null)
											{
												_selfMaker = CustomDamageMaker.GetDamageMaker();
											}
											if (_selfMaker != null)
											{
												((Entity)val).TakeDamage(1800, _selfMaker, (DamageType)0, (PlantType)2100, true);
											}
											else
											{
												Zombie val2 = val;
												val2.theHealth -= 1800;
											}
										}
										catch (Exception ex)
										{
											try
											{
												Zombie val3 = val;
												val3.theHealth -= 1800;
											}
											catch
											{
											}
											Core.Err("[邪剑仙] TakeDamage归因回退直扣: " + ex.Message);
										}
										if (val.theHealth > 0 && val.theHealth <= val.theMaxHealth / 2)
										{
											if (_headLostIds == null)
											{
												_headLostIds = new System.Collections.Generic.HashSet<int>();
											}
											if (_headLostIds.Add(((UnityEngine.Object)(object)val).GetInstanceID()))
											{
												try
												{
													InvokeLoseHead(val);
												}
												catch (Exception ex2)
												{
													Core.Err("[邪剑仙] 掉头失败: " + ex2.Message);
												}
											}
										}
										if (val.theHealth <= 0)
										{
											try
											{
												val.Die(0);
											}
											catch
											{
											}
										}
										CurseState.Apply(val);
										Jackbox_c component = ((Component)(object)val).GetComponent<Jackbox_c>();
										if ((UnityEngine.Object)(object)component != null)
										{
											try
											{
												((Jackbox_a)component).LoseJumper();
											}
											catch (Exception ex3)
											{
												Core.Err("[邪剑仙] Jackbox掉杆失败: " + ex3.ToString());
											}
										}
										else
										{
											PogoZombie component2 = ((Component)(object)val).GetComponent<PogoZombie>();
											if ((UnityEngine.Object)(object)component2 != null)
											{
												try
												{
													component2.LoseJumper(1);
												}
												catch (Exception ex4)
												{
													Core.Err("[邪剑仙] Pogo掉杆失败: " + ex4.ToString());
												}
											}
										}
									}
								}
								catch (Exception ex5)
								{
									Core.Err("[邪剑仙] 能量伤害异常: " + ex5.Message);
								}
								energyFxData.hitDone = true;
								break;
							}
						}
					}
				}
			}
		}
	}

	public static System.Collections.Generic.List<int> GetHitCountKeys()
	{
		System.Collections.Generic.List<int> list = new System.Collections.Generic.List<int>();
		if (_hitCounts != null)
		{
			foreach (System.Collections.Generic.KeyValuePair<int, int> hitCount in _hitCounts)
			{
				list.Add(hitCount.Key);
			}
		}
		return list;
	}

	public static void RemoveHitCount(int id)
	{
		if (_hitCounts != null)
		{
			_hitCounts.Remove(id);
		}
	}
}
